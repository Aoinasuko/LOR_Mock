namespace Resanagia;

// Fit out a settlement once, after the local guilds, shop shelves, workbenches
// and occupants have been placed. Deliveries never replace a stolen fixture.
internal static class TownFurniture
{
    sealed record Rule(Facility[] Rooms, GuildService? Service, string[] Items, int Chance);
    static readonly List<Rule> rules = [];
    static readonly (int X, int Y)[] sides = [(0, 1), (1, 0), (0, -1), (-1, 0)];

    internal static void Load()
    {
        var root = XmlData.Root("TownFurniture.xml", "TownFurniture");
        root.Only();
        rules.Clear();
        HashSet<string> ids = [];
        foreach (var e in root.Elements())
        {
            e.Only("id", "service", "rooms", "items", "chance");
            if (e.Name != "Place" || e.HasElements || !ids.Add(e.Required("id")))
                throw e.Error(Loc.Text("Runtime.TownFurniture.Load.01"));
            string[] Values(string key) => e.Required(key).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var rooms = Values("rooms").Select(s => Enum.TryParse<Facility>(s, out var room) &&
                Enum.IsDefined(room) && room.ToString() == s ? room : throw e.Error(Loc.T("Runtime.TownFurniture.Load.02", s))).ToArray();
            string[] items = Values("items");
            if (rooms.Length == 0 || items.Length == 0 || rooms.Distinct().Count() != rooms.Length ||
                items.Any(id => ItemDefinitions.All.GetValueOrDefault(id)?.Behavior is not Item_TreeFurniture))
                throw e.Error(Loc.Text("Runtime.TownFurniture.Load.03"));
            rules.Add(new(rooms, e.Attribute("service") == null ? null : e.Choice<GuildService>("service"),
                items, e.IntOr("chance", 100, 0, 100)));
        }
    }

    internal static void Place(Game g, IEnumerable<Site> towns)
    {
        var occupied = g.Ground.Where(i => i.Z == 0).Select(i => (i.X, i.Y)).ToHashSet();
        foreach (var a in g.Actors.Append(g.Player).Where(a => a.Alive))
        {
            if (a.Z == 0) occupied.Add((a.X, a.Y));
            if (a.HomeZ == 0) occupied.Add((a.HomeX, a.HomeY));
        }
        foreach (var town in towns)
            if (town.IsTown && town.FixedPlan == null) Furnish(g, town, occupied);
    }

    sealed record Room(Facility Kind, List<(int X, int Y)> Spaces, GuildService? Service = null);

    static void Furnish(Game g, Site town, HashSet<(int X, int Y)> occupied)
    {
        var rng = ModApi.RandomFor(g, "Core.TownFurniture", town.Id, town.Founded);
        var branches = Guilds.Branches(g, town).Select(b => Guilds.Rules[b.Guild].Service).ToHashSet();
        var floor = new Dictionary<(int X, int Y), Facility>();
        List<Room> rooms = [];
        var square = new Room(Facility.None, []);
        foreach (var (x, y, t) in g.Cells(town, 0))
        {
            if (t.Facility != Facility.None && t.Terrain == Terrain.Floor) floor.Add((x, y), t.Facility);
            else if (t.Facility == Facility.None && t.Terrain is Terrain.Floor or Terrain.Ground &&
                Util_Grid.Chebyshev(x, y, town.X, town.Y) == 2 && Free(x, y))
                square.Spaces.Add((x, y));
        }

        // Group the full floor first. A table or a bed cannot split a house.
        HashSet<(int X, int Y)> visited = [];
        foreach (var (start, kind) in floor)
        {
            if (!visited.Add(start)) continue;
            var room = new Room(kind, [], Guilds.Room(g, g.At(start.X, start.Y))?.Service);
            Queue<(int X, int Y)> queue = new();
            queue.Enqueue(start);
            while (queue.TryDequeue(out var p))
            {
                if (Free(p.X, p.Y)) room.Spaces.Add(p);
                foreach (var d in sides)
                {
                    var next = (p.X + d.X, p.Y + d.Y);
                    if (floor.GetValueOrDefault(next) == kind && visited.Add(next)) queue.Enqueue(next);
                }
            }
            rooms.Add(room);
        }
        rooms.Add(square);

        foreach (var rule in rules)
        {
            if (rule.Service is { } service && !branches.Contains(service)) continue;
            foreach (var kind in rule.Rooms)
            {
                bool found = false;
                foreach (var room in rooms)
                {
                    if (room.Kind != kind || room.Spaces.Count == 0 ||
                        kind == Facility.Guild && rule.Service != null && rule.Service != room.Service ||
                        rng.Next(100) >= rule.Chance) continue;
                    int index = rng.Next(room.Spaces.Count);
                    var (x, y) = room.Spaces[index];
                    room.Spaces.RemoveAt(index);
                    var item = ItemDefinitions.Supply(g, rule.Items[rng.Next(rule.Items.Length)]);
                    Workstations.Install(g, item, x, y, 0, 0, town.Id);
                    found = true;
                    if (rule.Service != null) break;
                }
                if (found && rule.Service != null) break;
            }
        }

        bool Free(int x, int y)
        {
            if (occupied.Contains((x, y)) || g.At(x, y) is not { Up: false, Down: false, Lift: false,
                    ShelfId: 0, BoardId: 0, BandId: 0, Pillar: null, Trap: null, Flood: null, FaithAltar: null,
                    VillageCrop: null, SecretDoor: false } ||
                Construction.At(g, x, y, 0) != null || Heritage.At(g, x, y, 0) != null) return false;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (g.At(x + dx, y + dy).Terrain == Terrain.Door) return false;
            return true;
        }
    }
}
