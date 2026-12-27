using static Resanagia.Game;

namespace Resanagia;

public static partial class WorldGen
{
    // Map cells are larger than a river. Test the entire rectangle, including
    // slivers of water near the corners of a chart cell or a building plot.
    public static bool RiverCrosses(Game g, int x, int y, int size) =>
        size > 0 && InlandWater.Intersects(g, Math.Max(x, 0), Math.Max(y, 0),
            Math.Min(x + size - 1, W - 1), Math.Min(y + size - 1, H - 1), checkShore: true);

    internal static class InlandWater
    {
        internal readonly record struct Column(int Depth, bool Lake = false, bool Horizontal = false);
        internal readonly record struct Basin(int X, int Y, int Radius)
        {
            public int DistanceSquared(int x, int y) => (X - x) * (X - x) + (Y - y) * (Y - y);

            // Keep an entire lake on dry land, clear of the capital and its starting bridge.
            public bool Allowed(Game g) => Math.Max(Math.Abs(X - Cx), Math.Abs(Y - Cy)) > Radius + 450 &&
                Coast(g, X, Y, out var margin) == 0 && margin > Radius + 60;
        }

        // Each deterministic sector owns a single lake whose footprint is
        // wholly contained in it. Querying a tile requires no world-wide list.
        internal static Basin Lake(Game g, int col, int row)
        {
            var cfg = LandscapeSettings.Current;
            int spacing = cfg.LakeSpacing, padding = cfg.MaxLakeRadius + 16;
            int span = spacing - 2 * padding;
            int Pick(int salt, int count) => (int)(Sample(g.Seed ^ salt, col, row) % count);
            return new(col * spacing + padding + Pick(0x25b703, span),
                row * spacing + padding + Pick(0x5f772f, span),
                cfg.MinLakeRadius + Pick(0x19a92d, cfg.MaxLakeRadius - cfg.MinLakeRadius + 1));
        }

        // North-south channels and a transverse river use identical depth,
        // bridge and intersection rules. Their largest offset is < 2,620.
        readonly record struct Channel(int Centre, int Width, int Index, bool Horizontal)
        {
            internal int Axis(Game g, int along)
            {
                double v = along - (Horizontal ? Cx : Cy);
                double a = Phase(g, Horizontal ? 37 : Index + 17);
                return Centre + (int)(1180 * (Math.Sin(a + v / 3150) - Math.Sin(a))
                    + 178 * Math.Sin(v / 465) + 17 * Math.Sin(v / 41) + 2 * Math.Sin(v / 5));
            }

            internal int HalfWidth(int along) => Width + (int)(3 * Math.Sin(Index + (along - Cy) / 220.0));

            internal int Depth(Game g, int across, int along)
            {
                if (Math.Abs(across - Centre) > 2620) return 0;
                return Math.Clamp(1 + HalfWidth(along) - Math.Abs(across - Axis(g, along)), 0, LandscapeSettings.Current.Depth);
            }

            internal bool Intersects(Game g, int lo, int hi, int start, int end, bool checkShore)
            {
                if (Centre < lo - 2620 || Centre > hi + 2620) return false;
                for (int v = start; v <= end; v++)
                {
                    int mid = Axis(g, v), half = HalfWidth(v);
                    int left = Math.Max(lo, mid - half), right = Math.Min(hi, mid + half);
                    if (left > right) continue;
                    if (!checkShore) return true;
                    for (int u = left; u <= right; u++)
                        if (Horizontal ? IsMainland(g, v, u) : IsMainland(g, u, v)) return true;
                }
                return false;
            }
        }

        static Channel River(int i) => new(Cx + 110 + i * LandscapeSettings.Current.Spacing,
            i == 0 ? LandscapeSettings.Current.CentralWidth : LandscapeSettings.Current.OuterWidth, i, false);
        static Channel Cross(Game g) => new(Cy + ((g.Seed & 4) == 0 ? 12500 : -12500),
            LandscapeSettings.Current.OuterWidth, 1, true);

        internal static Column SampleAt(Game g, int x, int y)
        {
            var cfg = LandscapeSettings.Current;
            var lake = Lake(g, x / cfg.LakeSpacing, y / cfg.LakeSpacing);
            int dist = lake.DistanceSquared(x, y);
            if (dist <= lake.Radius * lake.Radius && lake.Allowed(g))
                return new(Math.Min(1 + (lake.Radius - (int)Math.Sqrt(dist)) / 3, cfg.Depth), Lake: true);
            int i = LandscapeSettings.Basin(x - Cx - 110);
            int depth = Math.Abs(i) <= cfg.Pairs ? River(i).Depth(g, x, y) : 0;
            int across = cfg.CrossRiver ? Cross(g).Depth(g, y, x) : 0;
            return across > depth ? new(across, Horizontal: true) : new(depth);
        }

        internal static bool Intersects(Game g, int left, int top, int right, int bottom, bool checkShore = false)
        {
            if (left > right || top > bottom) return false;
            var cfg = LandscapeSettings.Current;
            if (cfg.CrossRiver && Cross(g).Intersects(g, top, bottom, left, right, checkShore)) return true;
            for (int i = -cfg.Pairs; i <= cfg.Pairs; i++)
                if (River(i).Intersects(g, left, right, top, bottom, checkShore)) return true;
            for (int col = left / cfg.LakeSpacing; col <= right / cfg.LakeSpacing; col++)
                for (int row = top / cfg.LakeSpacing; row <= bottom / cfg.LakeSpacing; row++)
                {
                    var lake = Lake(g, col, row);
                    if (lake.DistanceSquared(Math.Clamp(lake.X, left, right), Math.Clamp(lake.Y, top, bottom)) <=
                        lake.Radius * lake.Radius && lake.Allowed(g)) return true;
                }
            return false;
        }
    }
}
