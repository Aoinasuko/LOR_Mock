using static Resanagia.Game;

namespace Resanagia;

public record Island(int X, int Y, int RadiusX, int RadiusY)
{
    internal readonly double Distance = Math.Sqrt(Math.Pow(X - Game.W / 2, 2) + Math.Pow(Y - Game.H / 2, 2));
}
public record Highway(int X1, int Y1, int X2, int Y2)
{
    public bool Contains(int x, int y) => x >= X1 && x <= X2 && y >= Y1 && y <= Y2;
}

public partial class Game
{
    public List<Island> Islands = [];
    public List<Highway> Roads = [];

    // Index only the regions crossed by a road. The segments alone are saved.
    readonly Dictionary<int, List<Highway>> roadGrid = [];
    int indexedRoads;
    internal Highway? RoadAt(int x, int y, bool wide)
    {
        const int span = 512;
        static int Cell(int x, int y) => (y << 8) + x;
        while (indexedRoads < Roads.Count)
        {
            var road = Roads[indexedRoads++];
            // Include the outer lanes of a bridge when indexing a segment
            // along the boundary between two 512-tile sectors.
            for (int v = (road.Y1 - 1) / span; v <= (road.Y2 + 1) / span; v++)
                for (int u = (road.X1 - 1) / span; u <= (road.X2 + 1) / span; u++)
                {
                    if (!roadGrid.TryGetValue(Cell(u, v), out var list)) roadGrid[Cell(u, v)] = list = [];
                    list.Add(road);
                }
        }
        if (roadGrid.TryGetValue(Cell(x / span, y / span), out var candidates))
            foreach (var road in candidates)
                if (road.Contains(x, y) || wide && x >= road.X1 - 1 && x <= road.X2 + 1 &&
                    y >= road.Y1 - 1 && y <= road.Y2 + 1) return road;
        return null;
    }
}

public static partial class WorldGen
{
    const int Cx = W / 2, Cy = H / 2;

    // Sampling a tile must never advance the history, combat or creature RNG.
    internal static uint Sample(int seed, int x, int y)
    {
        uint n = unchecked((uint)seed * 0x9e3779b9u + (uint)x * 0x27d4eb2du + (uint)y * 0x85ebca6bu);
        n ^= n >> 16;
        n *= 0x7feb352du;
        n ^= n >> 15;
        n *= 0x846ca68bu;
        return n ^ (n >> 16);
    }

    static double Phase(Game g, int key) => (Sample(g.Seed, key, 193) & 65535) * (Math.Tau / 65536);

    static void Landscape(Game g)
    {
        // The inward edges of the small islands stay beyond radius 40,000.
        // The outward edges leave an unbroken margin of sea on all four sides.
        var config = LandscapeSettings.Current;
        for (int i = 0; i < config.Islands; i++)
        {
            double angle = (i + .5 + g.Roll(-14, 15) / 100.0) * Math.Tau / config.Islands;
            double u = Math.Cos(angle), v = Math.Sin(angle);
            int limitExtent = Cx - config.MaxSeaWidth - (int)Math.Ceiling(config.MinRadius * 1.25);
            int extent = g.Roll(43_500, Math.Min(45_300, limitExtent));
            double radius = extent / Math.Max(Math.Abs(u), Math.Abs(v));
            int limit = (int)Math.Min((radius - 40_000) / 1.25, (Cx - config.MaxSeaWidth - extent) / 1.25);
            limit = Math.Min(limit, config.MaxRadius) + 1;
            g.Islands.Add(new(Cx + (int)(u * radius), Cy + (int)(v * radius),
                g.Roll(config.MinRadius, limit), g.Roll(config.MinRadius, limit)));
        }
    }

    // The coast follows the outer sea band. Cut a bay through to open water
    // for each island before adding its own shoreline back into the sea.
    static int Coast(Game g, int x, int y, out double margin)
    {
        double dx = x - Cx, dy = y - Cy;
        double r = Math.Sqrt(dx * dx + dy * dy);
        if (r < 37_000) { margin = 2000; return 0; }
        var cfg = LandscapeSettings.Current;
        double angle = Math.Atan2(dy, dx);
        double wave = .5 + .26 * Math.Sin(19 * angle + Phase(g, 1))
            + .16 * Math.Sin(59 * angle + Phase(g, 2)) + .08 * Math.Sin(291 * angle + Phase(g, 3));
        double sea = cfg.MinSeaWidth + wave * (cfg.MaxSeaWidth - cfg.MinSeaWidth);
        const int rounding = 6500;
        double u = rounding - Math.Min(x, W - 1 - x), v = rounding - Math.Min(y, H - 1 - y);
        margin = rounding - sea - (u > 0 && v > 0 ? Math.Sqrt(u * u + v * v) : Math.Max(u, v));
        double offshore = double.NegativeInfinity;
        for (int i = 0; i < g.Islands.Count; i++)
        {
            var a = g.Islands[i];
            int ix = a.X - Cx, iy = a.Y - Cy;
            if (dx * ix + dy * iy <= 0) continue;
            double offset = Math.Abs(dx * iy - dy * ix) / a.Distance;
            double channel = offset - Math.Max(a.RadiusX, a.RadiusY) * 1.25 - 450 - wave * 240;
            margin = Math.Min(margin, Math.Max(39_000 - r, channel));
            double nx = (x - a.X) / (double)a.RadiusX, ny = (y - a.Y) / (double)a.RadiusY;
            if (Math.Abs(nx) > 2.5 || Math.Abs(ny) > 2.5) continue;
            double t = Math.Atan2(ny, nx);
            double edge = 1 + .13 * Math.Sin(3 * t + i) + .07 * Math.Cos(7 * t - i) + .04 * Math.Sin(15 * t + i);
            double d = (edge - Math.Sqrt(nx * nx + ny * ny)) * Math.Min(a.RadiusX, a.RadiusY);
            if (d >= 0) { margin = d; return i + 1; }
            offshore = Math.Max(offshore, d);
        }
        if (margin >= 0) return 0;
        margin = Math.Max(margin, offshore);
        return -1;
    }

    public static int Landmass(Game g, int x, int y) => !g.Inside(x, y) ? -1 : Coast(g, x, y, out _);
    public static bool IsMainland(Game g, int x, int y) => Landmass(g, x, y) == 0;
    public static bool IsLand(Game g, int x, int y)
    {
        if (!g.Inside(x, y)) return false;
        var channel = Natural(g, x, y).Channel;
        return channel == Terrain.Lava || SurfaceData.Of(channel).Layer != TerrainLayer.Liquid;
    }

    static Biome Climate(Game g, int x, int y)
    {
        double u = x - Cx + 3400 * Math.Sin(y / 6400.0 + Phase(g, 9))
            + 1230 * Math.Sin(x / 1950.0 + y / 1100.0) + 125 * Math.Cos((x - y) / 73.0);
        double v = y - Cy + 3650 * Math.Cos(x / 5960.0 + Phase(g, 10))
            + 1340 * Math.Cos(y / 1640.0 - x / 1210.0) + 115 * Math.Sin((x + y) / 62.0);
        if ((g.Seed & 1) != 0) u = -u;
        if ((g.Seed & 2) != 0) v = -v;
        return BiomeData.Select(g.Seed, u, v, x, y);
    }

    public static Tile Natural(Game g, int x, int y)
    {
        int area = Coast(g, x, y, out double margin);
        if (area < 0)
            return new Tile { Biome = Biome.Ocean, Terrain = Terrain.Sea, Depth = Math.Clamp(1 + (int)(-margin / LandscapeSettings.Current.SeaSlope), 1, -MinZ) };

        var biome = Climate(g, x, y);
        var region = BiomeData.Of(biome);
        bool steep = region.Steep;
        double ridge = Math.Sin(x / 50.0 - y / 31.0 + Phase(g, 11)) + Math.Sin(y / 28.0 + x / 59.0 + Phase(g, 12))
            + .45 * Math.Cos(x * .39 + y * .41);
        int height = (int)Math.Max(0, region.Elevation + (steep ? 1.6 : .8) * ridge + (steep && ridge > 1 ? 5 : 0));
        var water = area == 0 ? InlandWater.SampleAt(g, x, y) : default;
        int depth = water.Depth;
        int r = (int)(Sample(g.Seed, x, y) % 100);
        Terrain terrain = region.Cover[r];
        if (terrain == Terrain.Ground && ridge < region.Magma / 10.0) terrain = Terrain.Lava;
        if (LandscapeSettings.Current.Handler != null)
            LandscapeSettings.Sample(g, new(g.Seed, x, y, region.Id, area), ref terrain, ref height);
        if (region.Oasis)
        {
            uint oasis = Sample(g.Seed, x >> 7, y >> 7);
            int u = (x & 127) - (int)(oasis % 93) - 16;
            int v = (y & 127) - (int)((oasis >> 8) % 93) - 16;
            int distance = u * u + 2 * v * v;
            if (distance < 74) terrain = distance <= 20 ? Terrain.Oasis : r < 47 ? Terrain.Berry : Terrain.Grass;
        }
        else if (Fishing.IsPond(g.Seed, biome, x, y)) terrain = Terrain.Oasis;
        if (margin < 12) terrain = Terrain.Ground;
        if (depth > 0)
        {
            int period = LandscapeSettings.Current.FallPeriod;
            bool fall = !water.Lake && steep && ((water.Horizontal ? x : y) + g.Seed % period) % period == 0;
            terrain = fall ? Terrain.Fall : Terrain.Water;
            if (fall) depth = 0;
        }
        var tile = new Tile { Biome = biome, Terrain = terrain, Height = Math.Min(height, (int)(margin / 4)), Depth = depth };
        bool wet = terrain != Terrain.Lava && tile.Surface.Layer == TerrainLayer.Liquid;
        if (g.RoadAt(x, y, wet) is { } road)
        {
            if (wet)
            {
                // A junction between two river channels must not split a deck.
                bool wood = (Sample(g.Seed, road.X1, road.Y1) & 1) == 0;
                Bridges.Cover(tile, wood ? "hinoki" : "slate");
            }
            else if (terrain == Terrain.Lava) Bridges.Cover(tile, "slate");
            else tile.Terrain = Terrain.Road;
        }
        return tile;
    }


    static int Distance(Site a, Site b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);

    // A settlement or ruin may be the last surviving port on a volcanic
    // island. If all four gates are blocked, cut a short way out through
    // the rock or bridge the lava. Never alter a river, sea or other site.
    static void OpenTownGate(Game g, Site s)
    {
        int rx = s.RadiusX, ry = s.RadiusY;
        if (s.Primitive)
        {
            foreach (var road in g.Roads) OpenPalisade(g, s, road);
        }
        else foreach (var (dx, dy) in Directions)
        {
            var exit = g.At(s.X + dx * (rx + 1), s.Y + dy * (ry + 1));
            if (exit.Walkable && exit.Terrain != Terrain.Lava && !exit.Aquatic) return;
        }
        foreach (var (dx, dy) in Directions)
        {
            for (int i = 1; i <= 128; i++)
            {
                int x = s.X + dx * (rx + i), y = s.Y + dy * (ry + i);
                if (!g.Inside(x, y)) break;
                var t = g.At(x, y);
                if (t.SiteId != 0 || t.Open || t.Aquatic || t.Terrain == Terrain.Fall) break;
                if (!t.Walkable || t.Terrain == Terrain.Lava) continue;
                for (int step = 1; step < i; step++)
                {
                    var bridge = g.Pin(s.X + dx * (rx + step), s.Y + dy * (ry + step));
                    if (bridge.Terrain == Terrain.Lava) Bridges.Cover(bridge, "slate");
                    else bridge.Terrain = Terrain.Road;
                }
                if (!s.Primitive) return;
                break;
            }
        }
    }

    // A village may predate a highway or grow around one. Open only the
    // posts that a road crosses, never the entire side of a parallel road.
    static void OpenPalisade(Game g, Site village, Highway road)
    {
        bool vertical = road.X1 == road.X2;
        int offset = vertical ? road.X1 - village.X : road.Y1 - village.Y;
        if (Math.Abs(offset) >= (vertical ? village.RadiusX : village.RadiusY)) return;
        int centre = vertical ? village.Y : village.X, radius = vertical ? village.RadiusY : village.RadiusX;
        int start = Math.Max(centre - radius, vertical ? road.Y1 : road.X1);
        int end = Math.Min(centre + radius, vertical ? road.Y2 : road.X2);
        Tile Along(int u) => vertical ? g.At(road.X1, u) : g.At(u, road.Y1);
        for (int u = start; u <= end; u++)
        {
            var gate = Along(u);
            if (!gate.WoodFence || gate.SiteId != village.Id) continue;
            // The same highway may cross more than two arms of an E.
            var before = Along(u - 1);
            var after = Along(u + 1);
            if (before.WoodFence || after.WoodFence ||
                (before.SiteId == village.Id) == (after.SiteId == village.Id)) continue;
            gate.WoodFence = false;
            gate.Terrain = Terrain.Road;
        }
    }

    // A crossing can outlive either of its founders. Record the construction
    // year now, then enter it in the chronicle when the land survey is complete.
    static void SurveyTradeRoute(Game g)
    {
        if (g.Year != 1 && g.Year % 13 != 0) return;
        if (g.Year == 1) Road(g, g.Sites[0], g.Sites[1]);
        var rng = new Random(unchecked(g.Seed * 314159 + g.Year));
        var towns = g.Sites.Where(s => s.IsTown).ToArray();
        if (towns.Length < 2) return;
        var a = towns[rng.Next(towns.Length)];
        var b = towns.Where(s => s != a && Landmass(g, a.X, a.Y) == Landmass(g, s.X, s.Y)
            && !g.Ways.Any(w => w.Connects(a.Id, s.Id))).OrderBy(s => Distance(a, s)).Take(2).ToArray();
        if (b.Length == 0) return;
        Road(g, a, b[rng.Next(b.Length)]);
        if (g.Year > g.HistoryYears) g.CommitTerrain();
    }

    // A failed survey must not add a town to the connected set. Try its next
    // neighbour, keeping every route on the same landmass.
    static void Highways(Game g)
    {
        Road(g, g.Sites[0], g.Sites[1]);
        foreach (var group in g.Sites.Where(s => s.IsTown).GroupBy(s => Landmass(g, s.X, s.Y)))
        {
            var towns = group.ToList();
            var connected = new HashSet<int>();
            var frontier = new PriorityQueue<(Site From, Site To), (int Length, int Order, int Index)>();
            void Connect(Site from)
            {
                connected.Add(from.Id);
                for (int i = 0; i < towns.Count; i++)
                {
                    var to = towns[i];
                    if (!connected.Contains(to.Id))
                        frontier.Enqueue((from, to), (Distance(from, to), connected.Count, i));
                }
            }
            Connect(towns[0]);
            while (connected.Count < towns.Count && frontier.TryDequeue(out var edge, out _))
                if (!connected.Contains(edge.To.Id) && Road(g, edge.From, edge.To)) Connect(edge.To);
        }
    }

    static bool Road(Game g, Site a, Site b, bool surveyOnly = false)
    {
        if (g.Ways.Any(w => w.Connects(a.Id, b.Id))) return true;
        int area = Landmass(g, a.X, a.Y);
        if (area < 0 || area != Landmass(g, b.X, b.Y)) return false;
        static Highway Line(int x, int y, int u, int v)
            => new(Math.Min(x, u), Math.Min(y, v), Math.Max(x, u), Math.Max(y, v));
        bool Clear(Highway road)
        {
            if (g.Player.Z < 0 && road.Contains(g.Player.X, g.Player.Y)) return false;
            if (g.Furnishings.Values.Any(f => f.Z == 0 && road.Contains(f.X, f.Y))) return false;
            if (g.BuiltHeight.Keys.Any(k => road.Contains((int)(k % Game.W), (int)(k / Game.W)))) return false;
            if (g.MineDepth.Keys.Any(k => road.Contains((int)(k % Game.W), (int)(k / Game.W)))) return false;
            // Keep the riverbed downstream of the capital bridge available for
            // diving. New streets may cross at the bridge itself or farther off.
            if (road.Y1 <= Cy + 3 && road.Y2 >= Cy + 1 && road.X1 <= Cx + 145 && road.X2 >= Cx + 75)
                return false;
            // Check every step along a shore and both ends of the segment.
            int span = road.X2 - road.X1 + road.Y2 - road.Y1;
            for (int i = 0; ; )
            {
                if (Coast(g, road.X1 == road.X2 ? road.X1 : road.X1 + i,
                             road.Y1 == road.Y2 ? road.Y1 : road.Y1 + i, out double margin) != area) return false;
                if (i == span) return true;
                i = Math.Min(span, i + (margin < 192 ? 1 : 64));
            }
        }
        int cx = area == 0 ? Cx : g.Islands[area - 1].X;
        int cy = area == 0 ? Cy : g.Islands[area - 1].Y;
        bool TryPath(params Highway[] path)
        {
            if (!path.All(Clear)) return false;
            if (surveyOnly) return true;
            foreach (var r in path)
            {
                if (r.X1 == r.X2 && r.Y1 == r.Y2 || g.Roads.Contains(r)) continue;
                g.Roads.Add(r);
                foreach (var village in g.Sites)
                    if (village.Primitive) OpenPalisade(g, village, r);
            }
            Roads.Link(g, a, b, path);
            return true;
        }
        if (TryPath(Line(a.X, a.Y, b.X, a.Y), Line(b.X, a.Y, b.X, b.Y)) ||
            TryPath(Line(a.X, a.Y, a.X, b.Y), Line(a.X, b.Y, b.X, b.Y)) ||
            TryPath(Line(a.X, a.Y, cx, a.Y), Line(cx, a.Y, cx, b.Y), Line(cx, b.Y, b.X, b.Y)) ||
            TryPath(Line(a.X, a.Y, a.X, cy), Line(a.X, cy, b.X, cy), Line(b.X, cy, b.X, b.Y))) return true;

        // A peninsula can have an inlet on either axis. Follow the headland
        // inward in short orthogonal sections, then link the inland endpoints.
        // Roads.Link records each corner so caravans follow the same detour.
        bool Approach(Site town, out RoadPoint p, out List<Highway> path)
        {
            path = [];
            p = new(town.X, town.Y);
            int tx = cx, ty = cy;
            if (area == 0)
            {
                const int inland = 37_500;
                double x = town.X - cx, y = town.Y - cy;
                if (x * x + y * y <= (double)inland * inland) return true;
                // Each inlet has a nearly constant width. A radial line near
                // its shore can run into it as the two rays converge. Aim
                // between the neighbouring inlets, clear of both coastlines.
                double direction = Math.Atan2(y, x);
                double left = -Math.Tau, right = Math.Tau;
                foreach (var island in g.Islands)
                {
                    double delta = Math.Atan2(island.Y - cy, island.X - cx) - direction;
                    left = Math.Max(left, delta > 0 ? delta - Math.Tau : delta);
                    right = Math.Min(right, delta < 0 ? delta + Math.Tau : delta);
                }
                double course = direction + (left + right) / 2;
                tx += (int)Math.Round(inland * Math.Cos(course));
                ty += (int)Math.Round(inland * Math.Sin(course));
            }
            while (true)
            {
                double dx = p.X - tx, dy = p.Y - ty;
                double distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance < 1) return true;
                int step = Math.Min(2048, (int)Math.Round(distance));
                int minimum = Math.Min(step, 32);
                for (; step >= minimum; step /= 2)
                {
                    var next = new RoadPoint(p.X - (int)Math.Round(dx * step / distance),
                        p.Y - (int)Math.Round(dy * step / distance));
                    var first = Line(p.X, p.Y, next.X, p.Y);
                    var last = Line(next.X, p.Y, next.X, next.Y);
                    if (!Clear(first) || !Clear(last))
                    {
                        first = Line(p.X, p.Y, p.X, next.Y);
                        last = Line(p.X, next.Y, next.X, next.Y);
                        if (!Clear(first) || !Clear(last)) continue;
                    }
                    if (first.X1 != first.X2 || first.Y1 != first.Y2) path.Add(first);
                    if (last.X1 != last.X2 || last.Y1 != last.Y2) path.Add(last);
                    p = next;
                    break;
                }
                if (step < minimum) return false;
            }
        }
        if (!Approach(a, out var start, out var before) || !Approach(b, out var end, out var after)) return false;
        after.Reverse();
        return TryPath([.. before, Line(start.X, start.Y, end.X, start.Y), Line(end.X, start.Y, end.X, end.Y), .. after]) ||
            TryPath([.. before, Line(start.X, start.Y, start.X, end.Y), Line(start.X, end.Y, end.X, end.Y), .. after]);
    }
}
