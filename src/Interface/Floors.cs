using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    int diagramZ, stair;
    const int StairPage = 5;
    Ravine? Valley => g.RavineAt(P.X, P.Y);
    bool HasLevels => !Here.Aquatic && (Here.Rope != null || Here.BuiltSteps || Here.Mine || P.Z != 0 || Local?.EndZ is < 0 or > 0 || Valley != null);
    bool PlayerStorey => P.Z > 0 && Local == null || Here.StairAbove != null && P.Z == 0 && Local?.EndZ is null or 0;
    string LevelSite => PlayerStorey ? Loc.T("UI.Floors.LevelSite.01") : Here.Mine ? Loc.T("UI.Floors.LevelSite.02") : Local?.Name ?? Loc.T("UI.Floors.LevelSite.03");
    (int X, int Y, int Min, int Max) Bounds3D
    {
        get
        {
            var rope = Here.Rope;
            (int, int, int, int) WithRope(int x, int y, int min, int max)
            {
                if (rope == null) return (x, y, min, max);
                if (Math.Abs(x - P.X) > 6 || Math.Abs(y - P.Y) > 5) (x, y) = (P.X, P.Y);
                return (x, y, Math.Min(min, rope.Bottom), Math.Max(max, rope.Top));
            }
            if (Here.Mine || PlayerStorey)
            {
                int min = Math.Min(0, P.Z), max = Math.Max(0, P.Z);
                for (int y = P.Y - 5; y <= P.Y + 5; y++) for (int x = P.X - 6; x <= P.X + 6; x++)
                    if (g.Inside(x, y))
                    {
                        long key = Game.Index(x, y, 0);
                        min = Math.Min(min, g.MineDepth.GetValueOrDefault(key));
                        max = Math.Max(max, g.BuiltHeight.GetValueOrDefault(key));
                    }
                return WithRope(P.X, P.Y, min, max);
            }
            if (Local is { } s) return WithRope(s.IsTown ? P.X : s.X, s.IsTown ? P.Y : s.Y, s.MinZ, s.MaxZ);
            var r = Valley;
            return WithRope(r?.X ?? P.X, r?.Y ?? P.Y, -1, 0);
        }
    }

    bool OnChart(int x, int y, int z, TerrainMark mark)
    {
        if (x == P.X && y == P.Y && Here.Rope?.Connects(z) == true) return true;
        return Here.Mine || PlayerStorey
            ? z == 0 || (z < 0 ? mark.Mine : mark.Built)
            : mark.SiteId == Here.SiteId && (z == 0 || mark.Mine == Here.Mine);
    }

    List<(int X, int Y, int Dz)> Stairs(int z)
    {
        var (cx, cy, _, _) = Bounds3D;
        var site = Local;
        bool town = site is { IsTown: true };
        var signs = town && z == P.Z ? TownSigns(site!, z) : [];
        int rx = town ? site!.RadiusX : 6, ry = town ? site!.RadiusY : 5;
        if (town) (cx, cy) = (site!.X, site.Y);
        List<(int X, int Y, int Dz)> list = [];
        for (int y = cy - ry; y <= cy + ry; y++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                if (TerrainAt(x, y, z, site, signs, out _) is not { } mark ||
                    !mark.Up && !mark.Down || !OnChart(x, y, z, mark)) continue;
                if (mark.Up) list.Add((x, y, 1));
                if (mark.Down) list.Add((x, y, -1));
            }
        return list;
    }
    void OpenFloors()
    {
        diagramZ = P.Z; stair = 0; page = Page.Floors;
    }
    void TowardSurface()
    {
        if (Here.Aquatic) { Act(() => Sim.Climb(g, 1)); return; }
        if (Here.Mine && P.Z < 0 || PlayerStorey && P.Z > 0)
        {
            // Search the connected tunnel, including ladders beyond the chart.
            var queue = new Queue<(int X, int Y)>();
            var visited = new HashSet<(int, int)> { (P.X, P.Y) };
            Dictionary<(int, int), Facility> signs = [];
            var site = Local;
            queue.Enqueue((P.X, P.Y));
            while (queue.TryDequeue(out var tile))
            {
                var step = TerrainAt(tile.X, tile.Y, P.Z, site, signs, out _);
                if (P.Z < 0 ? step?.Up == true : step?.Down == true) { GoToStair((tile.X, tile.Y, -Math.Sign(P.Z))); return; }
                for (int y = tile.Y - 1; y <= tile.Y + 1; y++) for (int x = tile.X - 1; x <= tile.X + 1; x++)
                    if (visited.Add((x, y)) && TerrainAt(x, y, P.Z, site, signs, out _) is { } known &&
                        OnChart(x, y, P.Z, known) && SafeStep(g.At(x, y, P.Z)))
                        queue.Enqueue((x, y));
            }
            g.Log(Loc.T("Log.Floors.TowardSurface.01")); return;
        }
        var exits = Stairs(P.Z).Where(s => s.Dz == -Math.Sign(P.Z)).OrderBy(s => P.Distance(s.X, s.Y)).ToArray();
        if (exits.Length == 0) { g.Log(Loc.T("Log.Floors.TowardSurface.02")); return; }
        GoToStair(exits[0]);
    }
    void GoToStair((int X, int Y, int Dz) s)
    {
        if (P.Distance(s.X, s.Y) == 0) ChangeFloor(s.Dz);
        else Travel(s.X, s.Y);
    }
    void ChangeFloor(int direction)
    {
        if (Here.Lift)
        {
            var stops = Storeys.Stops(g, P.X, P.Y, P.Z, direction).ToArray();
            if (stops.Length > 1)
            {
                int origin = P.Z;
                Open(Loc.T("Storeys.Destination", Game.LevelName(origin)), stops.Select(stop =>
                    new Row(Game.LevelName(stop), Loc.T("Storeys.Trip", Game.LevelName(origin), Game.LevelName(stop)),
                        () => Act(() => Sim.Climb(g, stop - origin)), Aqua)));
                return;
            }
        }
        Act(() => Sim.Climb(g, direction));
    }
    void FloorKey(Keys k, bool shift)
    {
        if (k is Keys.Escape or Keys.V) { CloseMenu(); return; }
        var b = Bounds3D;
        int dz = k switch
        {
            Keys.Up or Keys.W => 1,
            Keys.Down or Keys.S => -1,
            Keys.PageUp => 10,
            Keys.PageDown => -10,
            Keys.Home => P.Z - diagramZ,
            _ => 0
        };
        if (dz != 0) { diagramZ = Math.Clamp(diagramZ + dz, b.Min, b.Max); stair = 0; return; }
        var steps = Stairs(diagramZ);
        if (k is >= Keys.A and <= Keys.Z)
        {
            int first = MenuLetters.Start(stair, StairPage);
            int choice = MenuLetters.Index(k, Math.Min(steps.Count - first, StairPage));
            if (choice < 0) return;
            stair = first + choice;
            if (P.Z == diagramZ) k = Keys.Enter;
        }
        if (k == Keys.Enter && P.Z != diagramZ) { notice = Loc.T("UI.Floors.FloorKey.01"); return; }
        if (steps.Count == 0) { notice = Loc.T("UI.Floors.FloorKey.02"); return; }
        if (k is Keys.Tab or Keys.Left or Keys.Right) stair = Cycle(stair + (shift || k == Keys.Left ? -1 : 1), steps.Count);
        if (k == Keys.Enter) GoToStair(steps[stair]);
    }


    void DrawFloors(Grid c)
    {
        c.Clear();
        var b = Bounds3D;
        c.Print(6, 2, Grid.Cut(Loc.T("UI.Floors.DrawFloors.01") + LevelSite, 90), Gold);
        c.Print(98, 2, Loc.T("UI.Floors.DrawFloors.02") + Game.LevelName(P.Z), Aqua);
        var steps = Stairs(diagramZ);
        for (int j = -1; j <= 1; j++)
        {
            int z = diagramZ - j, left = 6 + (j + 1) * 42;
            bool main = j == 0;
            if (z < b.Min || z > b.Max)
            {
                c.Center(left, 16, 40, z > b.Max ? Loc.T("UI.Floors.DrawFloors.03") : Loc.T("UI.Floors.DrawFloors.04"), Dim);
                continue;
            }
            c.Center(left + 1, 9, 38, main ? "[" + Game.LevelName(z) + "]" : Game.LevelName(z), main ? Aqua : Dim);
            var site = Local;
            var signs = z == P.Z && site is { IsTown: true } town ? TownSigns(town, z) : [];
            bool any = false;
            for (int dy = -5; dy <= 5; dy++) for (int dx = -6; dx <= 6; dx++)
            {
                int x = b.X + dx, y = b.Y + dy;
                if (TerrainAt(x, y, z, site, signs, out var current) is not { } mark || !OnChart(x, y, z, mark)) continue;
                any = true;
                var (glyph, fg, bg) = (mark.Glyph, mark.Color, mark.Background);
                if (current == null)
                {
                    fg = Mix(Ink.Void, fg, .35);
                    bg = Mix(Ink.Void, bg, .35);
                }
                if (main && stair < steps.Count && steps[stair].X == x && steps[stair].Y == y && !mark.RopeUp && !mark.RopeDown)
                    fg = Sun;
                if (P.Distance(x, y, z) == 0) { glyph = '@'; fg = Aqua; }
                c.Put(left + 19 + 2 * dx, 17 + dy, glyph, main ? fg : Mix(fg, Dim, .4), bg, span: 2);
            }
            if (!any) c.Center(left + 1, 16, 38, Loc.T("UI.Floors.DrawFloors.05"), Faint);
            if (z == P.Z) c.Center(left + 1, 24, 38, Loc.T("UI.Floors.DrawFloors.06"), Aqua);
        }
        var lift = Construction.Plans.GetValueOrDefault("lift");
        char up = SurfaceData.Named("StairsUp").Glyph, down = SurfaceData.Named("StairsDown").Glyph;
        char both = SurfaceData.Of(Terrain.Stairs).Glyph;
        string legend = new string(Loc.T("UI.Floors.DrawFloors.07").Select(ch => ch switch
        {
            '<' => up, '>' => down, '↕' => both, '○' => SurfaceData.Of(Terrain.Chasm).Glyph,
            '▼' => SurfaceData.Of(Terrain.Cliff).Glyph, 'O' => SurfaceData.Pillar.Glyph,
            '=' => SurfaceData.Of(Terrain.Bridge).Glyph, _ => ch
        }).ToArray()) + (lift == null ? "" : $"  {lift.Glyph} {lift.Name}");
        string ropeLegend = $"{up} {down} {both} " + Loc.T("UI.Rope.Name");
        string altarLegend = Altars.Glyph + " " + Loc.T("Altars.Legend");
        int leftEdge = (Grid.W - Grid.Width(legend) - Grid.Width(ropeLegend) - Grid.Width(altarLegend) - 6) / 2;
        c.Print(leftEdge, 28, legend, Dim);
        c.Print(leftEdge + Grid.Width(legend) + 3, 28, ropeLegend, RopeColor);
        c.Print(leftEdge + Grid.Width(legend) + Grid.Width(ropeLegend) + 6, 28, altarLegend, Gold);
        if (steps.Count == 0) c.Center(0, 33, Grid.W, Loc.T("UI.Floors.DrawFloors.08"), Dim);
        int firstStep = MenuLetters.Start(stair, StairPage);
        if (steps.Count > StairPage) c.Print(99, 31, $"{stair + 1} / {steps.Count}", Dim);
        for (int i = firstStep; i < Math.Min(firstStep + StairPage, steps.Count); i++)
        {
            var s = steps[i];
            if (g.Recalled(s.X, s.Y, diagramZ) is not { } t) continue;
            bool usesRope = s.Dz > 0 ? t.RopeUp : t.RopeDown;
            string target = t.Lift && !usesRope ? Loc.T(s.Dz > 0 ? "Storeys.Ascend" : "Storeys.Descend")
                : usesRope ? $"{t.Glyph}  " + Loc.T(s.Dz > 0 ? "UI.Rope.Ascend" : "UI.Rope.Descend")
                : Loc.T(s.Dz > 0 ? "UI.Floors.DrawFloors.09" : "UI.Floors.DrawFloors.10");
            string position = P.Distance(s.X, s.Y) > 0 ? Bearing(s.X, s.Y)
                : diagramZ == P.Z ? Loc.T("UI.Floors.DrawFloors.11") : diagramZ > P.Z ? Loc.T("UI.Floors.DrawFloors.12") : Loc.T("UI.Floors.DrawFloors.13");
            if (diagramZ != P.Z) position += Loc.T("UI.Floors.DrawFloors.14");
            int row = i - firstStep;
            if (i == stair) c.Print(39, 31 + row, ">", Aqua);
            c.Print(41, 31 + row, Loc.T("UI.Floors.DrawFloors.15", MenuLetters.Label(row), target,
                Game.LevelName(diagramZ + s.Dz), position), usesRope ? RopeColor : i == stair ? Aqua : Paper);
        }
        string keys = Ui("Floor");
        if (steps.Count > 0) keys += "  " + Ui("Stairs") + (diagramZ == P.Z ? "  " + Ui("Ascend") : "");
        c.Print(2, 43, keys + "  " + Ui("Back"), Aqua);
    }
}

