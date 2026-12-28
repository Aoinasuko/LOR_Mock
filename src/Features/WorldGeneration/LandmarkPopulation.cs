namespace Resanagia;

public static partial class Society
{
    static void Put(Game g, Item i, int x, int y, int z)
    {
        if (i is { Kind: Kind.Gold, Id: 0 }) ItemDefinitions.Materialize(g, i);
        i.X = x;
        i.Y = y;
        i.Z = z;
        g.Ground.Add(i);
    }

    static bool Dry(Tile tile) => tile.Walkable && tile.Terrain is not (Terrain.Lava or Terrain.Water);

    // Leave stairs, holes and the space directly beneath a vertical drop clear.
    static List<(int X, int Y)> Spaces(Game g, Site site, int z)
    {
        var spaces = new List<(int X, int Y)>();
        if (z == 0 && site.Kind == SiteKind.Ruin) return [(site.X, site.Y)];
        foreach (var (x, y, t) in g.Cells(site, z))
        {
            if (Dry(t) && !t.Up && !t.Down && !g.At(x, y, z + 1).Open &&
                g.Player.Distance(x, y, z) != 0) spaces.Add((x, y));
        }
        return spaces;
    }

    static void Cache(Game g, Item item, Site site, int z)
    {
        int level = ItemLevels.Floor(site.Difficulty + Math.Max(0, Math.Abs(z) - 1));
        ItemLevels.Apply(item, site.BoundLevel(level + (int)item.Rarity * 4));
        if (z < 0 && item.Kind == Kind.Container) WorldGen.ArmTreasure(g, site, item, z);
        foreach (var child in item.Contents) ItemLevels.Apply(child, site.BoundLevel(level + (int)child.Rarity * 4));
        var cells = Spaces(g, site, z);
        int offset = g.Roll(cells.Count);
        for (int n = 0; n < cells.Count; ++n)
        {
            var (x, y) = cells[(offset + n) % cells.Count];
            if (g.Occupant(x, y, z) != null) continue;
            if (g.Ground.Any(i => i.X == x && i.Y == y && i.Z == z)) continue;
            Put(g, item, x, y, z);
            return;
        }
        // A tiny occupied vault may only have a single floor square left.
        var spot = cells.First(c => g.Occupant(c.X, c.Y, z) == null);
        Put(g, item, spot.X, spot.Y, z);
    }

    // A motionless resident must not block the only passage to another stair.
    static Actor Inhabitant(Game g, Site site, int z, Role role, Facility room)
    {
        var cells = Spaces(g, site, z);
        int offset = g.Roll(cells.Count);
        for (int n = 0; n < cells.Count; ++n)
        {
            var pos = cells[(offset + n) % cells.Count];
            if (g.Occupant(pos.X, pos.Y, z) != null ||
                g.Ground.Any(i => i.X == pos.X && i.Y == pos.Y && i.Z == z)) continue;
            if (WorldGen.CanBlock(g, site, pos.X, pos.Y, z))
                return Person(g, site, pos.X, pos.Y, role, room, z);
        }
        throw new InvalidOperationException(Loc.T("Runtime.SocietyCatalog.Inhabitant.01", site.Name, Game.LevelName(z)));
    }

    public static void PopulateLandmark(Game g, Site site)
    {
        if (site.IsTown || g.Catalog.Count == 0 || site.Kind == SiteKind.Lair) return;
        FixBuild.SpawnAll(g, site);
        if (site.Kind == SiteKind.Ruin)
        {
            Markets.ScatterRemnants(g, site);
            return;
        }
        int end = site.EndZ;
        if (site.Kind == SiteKind.Tower && site.Wizard)
        {
            var wizard = Inhabitant(g, site, end, Role.Merchant, Facility.Magic);
            wizard.Knowledge = 3;
            wizard.Background = Loc.T("Gen.Wizard");
            if (ShopProfiles.For(g, wizard).OpeningBook is { } rarity) wizard.Bag.Add(Copy(g, Kind.Book, (int)rarity));
            if (g.MarketsReady) Markets.Open(g, wizard);
            int arrival = Math.Max(site.Founded, g.Year - g.Roll(1, 10));
            g.History.Add(new(arrival, Loc.T("Gen.Dragon", wizard.Name, site.Name, Game.LevelName(end)), site.Id));
        }
        else if (!site.IsFlasia && end < 0 && (!g.Actors.Any(a => a.Role == Role.Captive) || g.Roll(7) == 0))
            Inhabitant(g, site, g.Roll(end, 0), Role.Captive, Facility.None);

        if (end == 0)
        {
            foreach (var item in Treasure(g, new(LootSource.Floor, site, 0, site.Difficulty, 1, null, null)))
                Cache(g, item, site, 0);
            return;
        }
        for (int depth = 1; depth <= Math.Abs(end); depth++)
        {
            int z = depth * Math.Sign(end);
            bool boxed = LootData.ChestEvery > 0 && (site.Id + depth + (long)g.Seed) % LootData.ChestEvery == 0;
            var drops = Treasure(g, new(boxed ? LootSource.Chest : LootSource.Floor, site, z,
                site.Difficulty + depth - 1, 1, null, null));
            if (boxed && drops.Count > 0)
            {
                var chest = ItemDefinitions.Supply(g, LootData.Chest);
                foreach (var item in drops)
                    if (item.Kind != Kind.Container && chest.Contents.Count < chest.Power) chest.Contents.Add(item);
                    else Cache(g, item, site, z);
                if (chest.Contents.Count < chest.Power) chest.Contents.Add(ItemDefinitions.Supply(g, LootData.Provision));
                Wands.Treasure(g, chest);
                Cache(g, chest, site, z);
            }
            else foreach (var item in drops) Cache(g, item, site, z);
            if (LootData.Chance(g, LootData.TradeEvery)) Cache(g, TradeGood(g), site, z);
        }
    }

    public static void StartingKit(Game g) => StartingKit(g, StartingKits.Select(g, g.Player.Species, g.Player.Background));
}
