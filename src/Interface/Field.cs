using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    static readonly string[] Biomes = BiomeData.All.Select(b => Loc.Label(b.Name)).ToArray();
    static readonly string[] TerrainNames = [Loc.T("UI.Field.TerrainNames.Ground"), Loc.T("UI.Field.TerrainNames.Grass"), Loc.T("UI.Field.TerrainNames.Tree"), Loc.T("UI.Field.TerrainNames.Berry"), Loc.T("UI.Field.TerrainNames.Rock"), Loc.T("UI.Field.TerrainNames.River"), Loc.T("UI.Field.TerrainNames.Falls"), Loc.T("UI.Field.TerrainNames.Oasis"), Loc.T("UI.Field.TerrainNames.Lava"), Loc.T("UI.Field.TerrainNames.Road"), Loc.T("UI.Field.TerrainNames.Wall"), Loc.T("UI.Field.TerrainNames.Floor"), Loc.T("UI.Field.TerrainNames.Door"), Loc.T("UI.Field.TerrainNames.Bridge"), Loc.T("UI.Field.TerrainNames.Stairs"), Loc.T("UI.Field.TerrainNames.Chasm"), Loc.T("UI.Field.TerrainNames.Cliff"), Loc.T("UI.Field.TerrainNames.Sea")];
    static readonly string[] Facilities = [Loc.T("UI.Field.Facilities.Outdoors"), Loc.T("UI.Field.Facilities.Home"), Loc.T("UI.Field.Facilities.Tavern"), Loc.T("UI.Field.Facilities.Smith"), Loc.T("UI.Field.Facilities.Magic"), Loc.T("UI.Field.Facilities.Market"), Loc.T("UI.Field.Facilities.Inn"), Loc.T("UI.Field.Facilities.Hall"), Loc.T("UI.Field.Facilities.Barracks"), Loc.T("UI.Field.Facilities.Temple"), Loc.T("UI.Field.Facilities.Church")];
    static readonly string[] Places = [Loc.T("UI.Field.Places.Town"), Loc.T("UI.Field.Places.Village"), Loc.T("UI.Field.Places.Slum"), Loc.T("UI.Field.Places.Tribe"), Loc.T("UI.Field.Places.Ruin"), Loc.T("UI.Field.Places.Dungeon"), Loc.T("UI.Field.Places.Tower"), Loc.T("UI.Field.Places.Fort"), Loc.T("UI.Field.Places.Lair")];
    static string TileName(Tile t) => t.Terrain switch
    {
        Terrain.BurntGround => Loc.T("Fire.Ground"),
        Terrain.BurntPlant => Loc.T("Fire.Plant"),
        Terrain.Door => Loc.T(t.DoorOpen ? "DoorState.OpenName" : "DoorState.ClosedName"),
        Terrain.Wall when t.WoodFence => Loc.T("Palisade.Name"),
        Terrain.Ground when t.Tilled => Loc.T("Fields.Name"),
        Terrain.Ground when t.TowerRubble => Loc.T("Flasia.Rubble"),
        Terrain.Oasis when !BiomeData.Of(t.Biome).Oasis => Loc.T("Fishing.Pond"),
        Terrain.Stairs when t.Rope != null => Loc.T("UI.Rope.Name"),
        Terrain.Stairs when t.Lift => Construction.Plans["lift"].Name,
        Terrain.Floor when t.Sturdy => Construction.Plans["sturdyFloor"].Name,
        Terrain.Stairs when !t.Up && !t.Down => Loc.T("UI.Field.TileName.01"),
        _ => TerrainNames[(int)t.Terrain]
    };
    static readonly string[] Roles = [Loc.T("UI.Field.Roles.Player"), Loc.T("UI.Field.Roles.Resident"), Loc.T("UI.Field.Roles.Guard"), Loc.T("UI.Field.Roles.Merchant"), Loc.T("UI.Field.Roles.Recruit"), Loc.T("UI.Field.Roles.Captive"), Loc.T("UI.Field.Roles.Animal"), Loc.T("UI.Field.Roles.Monster"), Loc.T("UI.Field.Roles.Beast"), Loc.T("UI.Field.Roles.Demon"), Loc.T("UI.Field.Roles.Giant"), Loc.T("UI.Field.Roles.Boss")];
    static readonly string[] Rarities = [Loc.T("UI.Field.Rarities.Common"), Loc.T("UI.Field.Rarities.Uncommon"), Loc.T("UI.Field.Rarities.Rare"), Loc.T("UI.Field.Rarities.Epic"), Loc.T("UI.Field.Rarities.Legendary"), Loc.T("UI.Field.Rarities.Unique")];
    static readonly int[] Tints = BiomeData.All.Select(b => b.Color).ToArray();
    static int Hue(Item i) => TreeFurniture.Of(i)?.Plan.Color ??
        (i.Kind == Kind.Gold ? Gold : i.Identified ? DisplayRules.Colors[i.Rarity] : Dim);
    internal static (char Glyph, int Color) FacilityMark(Facility f) =>
        DisplayRules.Facilities.GetValueOrDefault(f, (' ', Dim));
    internal static char Symbol(Item i) => TreeFurniture.Of(i)?.Plan.Glyph ??
        (Smithing.IsBench(i) ? Construction.Plans[i.BaseId].Glyph : DisplayRules.Symbols[i.Kind]);
    const int RopeColor = Moss;
    static char StairGlyph(Tile t) => t.Up && t.Down ? '↕' : t.Up ? '<' : t.Down ? '>' : '=';
    internal static (char Ch, int Ink) TileStyle(Tile t, int hash)
    {
        if (t.FaithAltar != null) return (Altars.Glyph, Altars.Color);
        if (t.Rope != null && t.Terrain == Terrain.Stairs) return (StairGlyph(t), RopeColor);
        if (t.Pillar != null) return ('O', MaterialDefinitions.All[t.Pillar].Group == "wood" ? 0xe3ae70 : 0xd5dae9);
        int hue = Tints[(int)t.Biome];
        return t.Terrain switch
        {
            Terrain.BurntPlant or Terrain.BurntGround => ('.', 0x969696),
            Terrain.Ground when t.Tilled => ('=', 0xd1955b),
            Terrain.Ground when t.TowerRubble => ('%', 0xb59d85),
            Terrain.Ground => (".,'."[hash % 4], Mix(hue, Base, .24)),
            Terrain.Grass => ("\"',;"[hash % 4], hue),
            Terrain.Tree => ("Y♣♠"[hash % 3], hue),
            Terrain.Berry => (':', 0xf399a7),
            Terrain.Rock => ('^', 0xa7acbb),
            Terrain.Water => ('~', t.Depth > 2 ? 0x469abc : 0x74cef8),
            Terrain.Sea => (hash % 3 == 0 ? '≈' : '~', Mix(0x78e6de, 0x336aaf, t.Depth / 36.0)),
            Terrain.Fall => ('≈', 0xbdeafe),
            Terrain.Oasis => ('~', Aqua),
            Terrain.Lava => ('~', 0xff6c36),
            Terrain.Wall when t.WoodFence => (PrimitiveVillage.FenceGlyph, PrimitiveVillage.WoodColor),
            Terrain.Wall => ('#', t.Facility != Facility.None ? 0xa9a59a : 0x858995),
            Terrain.Door => (t.DoorOpen ? '_' : '+', Sun),
            Terrain.Stairs when t.Lift => (Construction.Plans["lift"].Glyph, Construction.Plans["lift"].Color),
            Terrain.Stairs => (StairGlyph(t), t.Up ? Aqua : t.Down ? Sun : Dim),
            Terrain.Chasm => ('○', Lilac),
            Terrain.Cliff => ('▼', Coral),
            Terrain.Road => ('·', 0xd3b589),
            Terrain.Bridge => ('=', Bridges.Color(t.BridgeMaterial)),
            Terrain.Floor when t.FloorMaterial != null && Construction.Plans.TryGetValue(t.Sturdy ? "sturdyFloor" : "floor", out var floor) => (floor.Glyph, floor.Color),
            Terrain.Floor => ('.', t.SiteId > 0 ? 0x978975 : Dim),
            _ => (' ', Dim)
        };
    }
    // Sky above the forest remains open for falls and construction. Outline
    // only the edge of a walkable platform on both the field and floor chart.
    internal static (char Ch, int Ink) MapTile(Game game, Site? site, Tile tile, int x, int y, int z, int hash)
    {
        if (!tile.Open || z <= 0 || site?.FixedPlanId == null) return TileStyle(tile, hash);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (game.At(x + i, y + j, z).Walkable) return ('○', 0x7779A0);
        return (' ', Ink.Void);
    }

    static string SeasonName(int day) => (day / 30 % 4) switch
    {
        0 => Loc.T("Calendar.Spring"),
        1 => Loc.T("Calendar.Summer"),
        2 => Loc.T("Calendar.Autumn"),
        _ => Loc.T("Calendar.Winter")
    };
    string Date => Loc.T("UI.Field.Date.01", g.Year, SeasonName(g.Day), g.Day % 30 + 1, g.Minute / 60, g.Minute % 60);
    string Location => Local?.Name ?? Biomes[(int)Here.Biome];
    string Bearing(int x, int y) => Game.BearingFrom(P.X, P.Y, x, y);

    const int MapHeight = 34;

    internal static int TileHash(int x, int y) => (int)((uint)(x * 73856093 ^ y * 19349663) % 277);

    // Only the visible branch may inspect live scenery. Actors, loose objects
    // and transient effects are composited later and never enter the map.
    TerrainMark? TerrainAt(int x, int y, int z, Site? site, Dictionary<(int, int), Facility> signs, out Tile? current)
    {
        current = null;
        if (P.Blind > 0 && (P.X != x || P.Y != y || P.Z != z)) return null;
        if (!Sim.WithinSight(g, x, y, z)) return g.Recalled(x, y, z);
        if (!g.Inside(x, y, z))
        {
            g.ForgetMissing(x, y, z);
            return null;
        }

        var t = current = g.At(x, y, z);
        var (glyph, color) = MapTile(g, site, t, x, y, z, TileHash(x, y));
        int bg = t.Stall ? StallColor(t) : Ink.Void;
        if (t.FaithAltar != null) bg = 0x493111;
        if (t.Terrain == Terrain.Rock && Mining.Outcrop(g, x, y, z) is { } ore) (glyph, color) = (ore.Glyph, ore.Color);
        if (Heritage.At(g, x, y, z) is { } decor) (glyph, color) = (decor.Glyph, decor.Color);
        if (t.Terrain != Terrain.Door && Construction.At(g, x, y, z) is { } work) (glyph, color) = (work.Glyph, work.Color);
        if (t.BandId != 0) (glyph, color) = ('F', Coral);
        if (t.ShelfId != 0) (glyph, color) = ('=', Sun);
        if (signs.TryGetValue((x, y), out var sign)) (glyph, color) = FacilityMark(sign);
        if (Farming.At(g, x, y, z) is { } stand)
        {
            (glyph, color) = PlantGlyph(g, stand);
            if (stand.Plot != null) bg = stand.Mature(g) ? 0x4b3620 : 0x15362c;
        }
        if (Errands.Board(g, t) != null) (glyph, color) = ('?', Gold);
        if (t.Trap is { Found: true }) (glyph, color, bg) = ('^', Coral, 0x512327);
        var mark = TerrainMark.Create(t, z, glyph, color, bg);
        g.Remember(x, y, z, t, mark);
        return mark;
    }

    void Field(Grid c)
    {
        g.TrimTerrain();
        c.Clear();
        var nearby = new List<Actor>();
        bool inspect = page == Page.Inspect;
        int radius = Sim.Radius(g);
        var actors = g.Actors.Where(a => a.Alive && a.Distance(P) <= 24 && !Perception.Hidden(P, a)).ToLookup(a => (a.X, a.Y));
        var loot = g.Ground.Where(a => P.Distance(a.X, a.Y, a.Z) <= 24).ToLookup(a => (a.X, a.Y));
        var local = Local;
        var town = local is { IsTown: true };
        var signs = town ? TownSigns(local!, P.Z) : [];
        int topY = P.Y - MapHeight / 2;
        var selectedEnemy = page == Page.Play ? g.LockedTarget : null;
        if (inspect || page == Page.Aim) topY = Math.Clamp(topY, lookY - MapHeight + 1, lookY);
        else if (page == Page.Play && g.Frames is { Count: > 0 } frames)
        {
            int focus = frames.SelectMany(f => f.Marks).MaxBy(m => Math.Abs(m.Y - P.Y)).Y;
            topY = Math.Clamp(topY, focus - MapHeight + 1, focus);
        }
        frameTop = topY;
        for (int row = 0; row < MapHeight; row++)
            for (int col = 0; col < 49; col++)
            {
                int x = P.X + col - 24, y = topY + row;
                if (TerrainAt(x, y, P.Z, local, signs, out var current) is not { } mark) continue;
                int d = P.Distance(x, y);
                var (glyph, fg, bg) = (mark.Glyph, mark.Color, mark.Background);
                if (current is not { } t)
                {
                    fg = Mix(Ink.Void, fg, .35);
                    bg = Mix(Ink.Void, bg, .35);
                }
                else
                {
                    if (P.Hallucination > 0 && Farming.At(g, x, y, P.Z) is { } stand && Illusion(stand) is { } mirage)
                        (glyph, fg) = (mirage.Glyph, mirage.Color);
                    double shadow = Construction.Lit(g, x, y, P.Z) ? .06 : Math.Pow(d / (double)Math.Max(1, radius), 2) * .54 + (radius < 20 ? .19 : 0);
                    fg = Mix(fg, Ink.Void, shadow); bg = Mix(bg, Ink.Void, shadow);
                    if (Sim.CloudAt(g, x, y, P.Z) != null && !t.Up && !t.Down) { glyph = '※'; fg = Lilac; bg = 0x372043; }
                    if (t.ShelfId == 0 && t.BandId == 0 && loot[(x, y)].FirstOrDefault() is { } i && !t.Up && !t.Down)
                    {
                        var image = Illusion(i);
                        glyph = image?.Glyph ?? Symbol(i);
                        fg = image?.Color ?? Hue(i);
                    }
                    if (g.Fields.Count > 0 && !t.Up && !t.Down && Discipline.At(g, x, y, P.Z) is { } area)
                    {
                        glyph = area.GlyphAt(x,y); fg = area.Formula.Spell ? Lilac : Aqua; bg = area.Armed ? 0x552033 : 0x143849;
                    }
                    if (g.FlowFront.Count != 0 && Sim.FlowHint(g, x, y, P.Z).Length > 0)
                        bg = t.Terrain == Terrain.Lava ? 0x973f11 : 0x136795;
                    if (Sim.Ablaze(g, x, y, P.Z)) { glyph = '*'; fg = 0xffb849; bg = 0x801f09; }
                    else if (Cooking.Burning(g, x, y, P.Z)) { glyph = '^'; fg = Sun; bg = 0x58240e; }
                    if (t.Trap is { Found: true }) { glyph = '^'; fg = Coral; bg = 0x512327; }
                    else if (loot[(x, y)].Any(i => i.Trap is { Found: true })) { glyph = '='; fg = Coral; bg = 0x512327; }
                    if (actors[(x, y)].FirstOrDefault() is { } a)
                    {
                        var image = Illusion(a);
                        glyph = image?.Glyph ?? a.Glyph;
                        fg = image?.Color ?? a.Color;
                        if (d > 0)
                        {
                            CreatureLore.Observe(g, a);
                            nearby.Add(a);
                        }
                        if (a.Companion) bg = 0x174643;
                        if (a.Sleep > 0 || a.Unconscious) fg = Mix(fg, Dim, .5);
                        if (a.Hostile) bg = 0x502129;
                        if (a == selectedEnemy) { fg = 0x111825; bg = Aqua; }
                    }
                }
                if (d == 0) { glyph = '@'; fg = 0x161814; bg = Sun; }
                if (page == Page.Aim && current != null && trace.Cells.Contains((x, y)))
                {
                    bg = (x, y) == (trace.X, trace.Y) ? 0x876423 : 0x175c67;
                    if (d == 0) fg = Sun;
                }
                if (page == Page.Aim && x == lookX && y == lookY)
                {
                    fg = 0x111825;
                    bg = trace.Error.Length == 0 ? Aqua : Coral;
                }

                c.Put(1 + col * 2, row, glyph, fg, bg, 2);
            }
        DrawSidebar(c, nearby);
        if (page == Page.Aim)
        {
            DrawAim(c);
            return;
        }
        if (inspect)
        {
            int x = 49 + (lookX - P.X) * 2, y = lookY - topY;
            char symbol = c.Cells[y * Grid.W + x].Glyph;
            c.Put(x, y, !Sim.CanSee(g, lookX, lookY) ? '?' : symbol is ' ' or '\0' ? '+' : symbol, Base, Aqua, 2);
            c.Put(x, MapHeight, '▲', Aqua, -1, 2);
            c.Put(0, y, '>', Aqua);
            c.Print(SidebarX, 20, Loc.T("UI.Field.Field.01") + Bearing(lookX, lookY), Aqua);
            c.Paragraph(SidebarX, 21, SidebarWidth, InspectText(), Paper, 13);
        }
        int logLines = page is Page.DigDirection or Page.BuildDirection ? 8 : inspect || Walking || page is Page.RunDirection or Page.SquareDirection ? 8 : 9;
        if (PendingInput) logLines -= PromptHeight;
        var lines = LogLines(logLines).ToArray();
        for (int i = 0; i < lines.Length; i++)
            c.Print(3, MapHeight + 1 + i, lines[i].Text, lines[i].Color);
        if (page is Page.DigDirection or Page.BuildDirection)
        {
            string action = Ui(page == Page.DigDirection ? "Dig" : "Build");
            c.Print(2, 43, action + "  " + Loc.T("UI.Field.Field.04") +
                (page == Page.DigDirection ? "  " + Loc.T("UI.Field.Field.05") : ""), Aqua);
        }
        else if (page == Page.SquareDirection)
            c.Print(3, 43, Grid.Cut(squareRequest?.Title ?? "", 54) + "  " + Loc.T("Local.Aim"), Aqua);
        else if (inspect || Walking || page == Page.RunDirection)
        {
            c.Print(3, 43, page == Page.RunDirection ? Loc.T("UI.Field.Field.07") : inspect ? Loc.T("UI.Field.Field.08") : WalkingHint, Aqua);
        }
    }
}



