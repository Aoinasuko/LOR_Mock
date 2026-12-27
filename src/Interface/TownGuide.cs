using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    static readonly (int X, int Y)[] Across = [(-1, 0), (1, 0), (0, -1), (0, 1)];
    static readonly (int X, int Y)[] StallSignOffsets = [.. Across, (-1, -1), (1, -1), (-1, 1), (1, 1)];
    readonly record struct TownPlace(int X, int Y, Tile Interior, bool Enclosed)
    {
        public Facility Type => Interior.Facility;
    }

    static string FacilityLabel(Tile t)
    {
        string name = ShopProfiles.Name(t);
        if (name.Length == 0) name = Facilities[(int)t.Facility];
        return t.Stall ? Loc.T("Town.OpenShop", Loc.T("Market.Stall"), name) : name;
    }

    string FacilityLabel(Actor resident)
    {
        if (resident.Facility != Facility.None && g.Site(resident.SiteId)?.FixedPlanId != null)
        {
            var home = g.At(resident.HomeX, resident.HomeY, resident.HomeZ);
            if (home.Facility == resident.Facility) return FacilityLabel(home);
        }
        return Markets.Fixed(resident) ? ShopProfiles.For(g, resident).Label : Facilities[(int)resident.Facility];
    }

    static int StallColor(Tile t, bool visible) =>
        Mix(Ink.Void, FacilityMark(t.Facility).Color, visible ? .19 : .09);

    IEnumerable<TownPlace> Doors(Site town) => TownPlaces(town, P.Z).Where(p => p.Enclosed);

    IEnumerable<TownPlace> TownPlaces(Site town, int z)
    {
        // Each open house has one sign, even on floors that also contain enclosed homes.
        var homes = town.FixedPlan?.Lots.Where(p => p.Z == z && p.Open && p.Facility == Facility.Home)
            .Select(p => (town.X + p.Plot.Left + 1, town.Y + p.Plot.Top + 1)).ToHashSet();
        foreach (var (x, y, tile) in g.Cells(town, z))
        {
            if (tile.Terrain == Terrain.Door)
            {
                foreach (var (dx, dy) in Across)
                {
                    var room = g.At(x + dx, y + dy, z);
                    if (room.SiteId != town.Id || room.Facility == Facility.None || room.Stall) continue;
                    yield return new(x, y, room, true);
                    break;
                }
                continue;
            }
            if (tile.Stall && tile.ShelfId != 0) yield return new(x, y, tile, false);
            if (tile.Facility == Facility.Home && homes?.Contains((x, y)) == true)
                yield return new(x, y, tile, false);
        }
    }

    Dictionary<(int X, int Y), Facility> TownSigns(Site town, int z)
    {
        Dictionary<(int, int), Facility> signs = [];
        foreach (var place in TownPlaces(town, z))
        {
            var position = (place.X, place.Y);
            foreach (var (dx, dy) in place.Interior.Stall ? StallSignOffsets : Across)
            {
                int x = place.X + dx, y = place.Y + dy;
                if (signs.ContainsKey((x, y))) continue;
                var cell = g.At(x, y, z);
                if (place.Interior.Stall)
                {
                    if (cell.ShopZone != place.Interior.ShopZone || !Markets.StallSpace(g, x, y, z, cell)) continue;
                }
                else if (place.Enclosed)
                {
                    if (cell.Terrain != Terrain.Wall || Construction.At(g, x, y, z) is { PlanId: not "treeWall" }) continue;
                }
                else if (cell.Terrain != Terrain.Floor || cell.Facility != place.Type ||
                    cell.ShelfId != 0 || Construction.At(g, x, y, z) != null || Heritage.At(g, x, y, z) != null) continue;
                position = (x, y);
                break;
            }
            // A packed stall still displays the shelf even without a free spot for a sign.
            if (g.At(position.Item1, position.Item2, z).ShelfId == 0)
                signs.TryAdd(position, place.Type);
        }
        return signs;
    }

    Actor? VisibleShopkeeper(int x, int y, Tile tile)
    {
        if (tile.ShopZone == 0 && tile.ShelfId == 0 && tile.Terrain != Terrain.Door) return null;
        return g.Actors.FirstOrDefault(a => a.SiteId == tile.SiteId && a.Alive && a.Z == P.Z &&
            Markets.Fixed(a) && Markets.InsideShop(g, a, x, y, P.Z) && Sim.CanSee(g, a));
    }

    string ShopkeeperDirection(Actor owner) => Loc.T("Town.Shopkeeper", Bearing(owner.X, owner.Y));

    void TownGuide(Site s)
    {
        var records = new List<Row>();
        foreach (var place in TownPlaces(s, P.Z).OrderBy(d => d.Type == Facility.Tavern ? 0 : (int)d.Type))
        {
            var mark = FacilityMark(place.Type);
            string label = FacilityLabel(place.Interior);
            string details = place.Interior.Stall && place.Type == Facility.Tavern ? Loc.T("Town.TavernStall") :
                place.Interior.StockProfile != null ? label : Service(place.Type);
            if (place.Interior.Stall || place.Interior.StockProfile != null)
            {
                var owner = g.Actors.FirstOrDefault(a => a.SiteId == s.Id && a.Alive &&
                    Markets.Fixed(a) && Markets.InsideShop(g, a, place.X, place.Y, P.Z));
                if (owner?.Shop is { } shelf)
                {
                    details += "\n" + Loc.T("Town.Shelf", Bearing(shelf.X, shelf.Y));
                    if (Sim.CanSee(g, owner)) details += "\n" + ShopkeeperDirection(owner);
                }
            }
            else if (place.Enclosed) details += Loc.T("UI.Records.Guide.01") + SiteInfo(s);
            records.Add(new Row($"{label}   {mark.Glyph}   {Bearing(place.X, place.Y)}", details,
                () => Travel(place.X, place.Y, toShelf: place.Interior.Stall), mark.Color));
        }
        if (s.MaxZ > 0)
            foreach (var (x, y, tile) in g.Cells(s, P.Z).Where(c => c.Tile.Lift))
            {
                var lift = Construction.Plans["lift"];
                records.Add(new Row($"{lift.Name}   {lift.Glyph}   {Bearing(x, y)}", Storeys.Description(tile),
                    () => Travel(x, y), lift.Color));
            }
        if (P.Z == 0) records.Add(BoardGuide(s));
        records.Add(new Row(Loc.T("UI.Records.Guide.03"), Loc.T("UI.Records.Guide.04"), () => LocalDecor(s), Lilac));
        string title = s.MaxZ == 0 ? s.Name : $"{s.Name}  {Game.LevelName(P.Z)}";
        Open(title + Loc.T("UI.Records.Guide.02"), records);
    }
}
