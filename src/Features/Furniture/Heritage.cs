namespace Resanagia;

public enum DecorKind { Ornament, Rug, Houseplant, Table, Seat, Screen, Cabinet, Bed }
public sealed record DecorDesign(int Id, int Year, int NationId, int SiteId, bool National,
    DecorKind Kind, string Name, char Glyph, int Color, string Material, string Story);

public partial class Game
{
    // Designs are permanent, even when no copy survives. A room only needs
    // the one-based index of its design for each furnished square.
    public List<DecorDesign> Decor = [];
    public Dictionary<long, int> Interiors = [];
}

internal static class Heritage
{
    internal const char HouseplantGlyph = '}';
    static string[] Patterns => Vocabulary.Get("Heritage.Patterns");
    static readonly (string Name, int Hue)[] Dyes = [
        (Loc.Text("Runtime.Heritage.Data.01"), 0xf38e82), (Loc.Text("Runtime.Heritage.Data.02"), 0xeac05b), (Loc.Text("Runtime.Heritage.Data.03"), 0xc49eea), (Loc.Text("Runtime.Heritage.Data.04"), 0x60cecd),
        (Loc.Text("Runtime.Heritage.Data.05"), 0x7aaff9), (Loc.Text("Runtime.Heritage.Data.06"), 0xffaa89), (Loc.Text("Runtime.Heritage.Data.07"), 0xabdb81), (Loc.Text("Runtime.Heritage.Data.08"), 0xf3e1c6)];

    public static DecorDesign? At(Game g, int x, int y, int z) =>
        g.Interiors.TryGetValue(Game.Index(x, y, z), out int id) ? g.Decor[id - 1] : null;

    public static string Describe(Game g, DecorDesign d)
    {
        var town = g.Site(d.SiteId)!;
        var nation = g.Nations.First(n => n.Id == d.NationId);
        string origin = d.National ? Loc.T("Text.Heritage.Describe.01") : Loc.T("Text.Heritage.Describe.02");
        string kind = d.Kind == DecorKind.Bed ? Loc.T("Beds.Kind") : Loc.Label(d.Kind.ToString());
        return Loc.T("Text.Heritage.Describe.03", d.Glyph, kind, origin, d.Year, nation.Name, town.Name, Loc.Label(d.Material), d.Story) +
            (town.Ruined == 0 ? "" : Loc.T("Text.Heritage.Describe.04", town.Ruined));
    }

    static Random Style(Game g, Site s) => new(unchecked(g.Seed * 9311 + s.Id * 307 + g.Year * 83 + g.Decor.Count));

    static string Material(Random rng, string group)
    {
        var choices = MaterialDefinitions.All.Values.Where(m => m.Group == group).ToArray();
        return choices[rng.Next(choices.Length)].Name;
    }

    static DecorDesign Create(Game g, Site town, DecorKind kind, string name, int color,
        string material, string story, bool national = false)
    {
        char glyph = kind switch
        {
            DecorKind.Ornament => '*',
            DecorKind.Rug => '_',
            DecorKind.Houseplant => HouseplantGlyph,
            DecorKind.Table => 'o',
            DecorKind.Seat => 'h',
            DecorKind.Bed => 'b',
            DecorKind.Screen => '|',
            _ => ']'
        };
        var d = new DecorDesign(g.Decor.Count + 1, g.Year, town.NationId, town.Id, national,
            kind, name, glyph, color, material, story);
        g.Decor.Add(d);
        g.History.Add(new(g.Year, $"「{name}」{story}", town.Id, DecorId: d.Id));
        return d;
    }

    // A new settlement inherits its country's standard but commissions its
    // own textiles, woodwork and potted plants.
    internal sealed record Suite(DecorDesign Emblem, DecorDesign Rug, DecorDesign Plant, DecorDesign Table,
        DecorDesign Seat, DecorDesign Bed);
    static DecorDesign Standard(Game g, Site town, Nation nation, Random rng, string occasion)
    {
        var dye = Dyes[rng.Next(Dyes.Length)];
        string pattern = Patterns[rng.Next(Patterns.Length)];
        return Create(g, town, DecorKind.Ornament, Loc.T("Runtime.Heritage.Standard.01", nation.Name, pattern), dye.Hue, Material(rng, "cloth"),
            Loc.T("Runtime.Heritage.Standard.02", occasion, town.Name, pattern, dye.Name), true);
    }

    internal static Suite Found(Game g, Site town, Nation nation)
    {
        var rng = Style(g, town);
        var emblem = g.Decor.Find(d => d.National && d.NationId == nation.Id) ??
            Standard(g, town, nation, rng, Loc.T("Runtime.Heritage.Found.01", nation.Name));
        string opening = town.PlayerFounded ? Loc.T("Runtime.Heritage.Found.02", g.Player.Name) :
            town.Tribute != "" ? Loc.T("Runtime.Heritage.Found.03", town.Tribute) :
            town.Kind == SiteKind.Slum ? Loc.Text("Runtime.Heritage.Found.04") : Loc.Text("Runtime.Heritage.Found.05");
        string pattern = Patterns[rng.Next(Patterns.Length)];
        var dye = Dyes[rng.Next(Dyes.Length)];
        var rug = Create(g, town, DecorKind.Rug, Loc.T("Runtime.Heritage.Found.06", town.Name, pattern), dye.Hue, Material(rng, "cloth"),
            Loc.T("Runtime.Heritage.Found.07", opening, town.Name, dye.Name, pattern));

        var biome = g.At(town.X, town.Y).Biome;
        var herbs = g.Plants.Where(p => p.Biomes.Contains(biome) && p.Type != "Mushroom").ToArray();
        var plant = herbs.Length > 0 ? herbs[rng.Next(herbs.Length)] : g.Plants[rng.Next(g.Plants.Count)];
        int leaf = rng.Next(4) switch { 0 => 0x83d998, 1 => 0xb6e074, 2 => 0x73d9b4, _ => 0x98c863 };
        var pot = Create(g, town, DecorKind.Houseplant, Loc.T("Runtime.Heritage.Found.08", town.Name, plant.Name), leaf,
            Loc.T("Runtime.Heritage.Found.09", Material(rng, "stone"), plant.Name),
            Loc.T("Runtime.Heritage.Found.12", town.Name, (herbs.Length > 0 ? Loc.Text("Runtime.Heritage.Found.10") : Loc.Text("Runtime.Heritage.Found.11")), plant.Name));

        string wood = Material(rng, "wood");
        var table = Create(g, town, DecorKind.Table, Loc.T("Runtime.Heritage.Found.13", town.Name, wood), 0xe5b57f, wood,
            Loc.T("Runtime.Heritage.Found.14", town.Name, wood, pattern));
        var seat = Create(g, town, DecorKind.Seat, Loc.T("Runtime.Heritage.Found.15", town.Name), 0xd0986e, wood,
            Loc.T("Runtime.Heritage.Found.16", town.Name));
        var bed = Create(g, town, DecorKind.Bed, Loc.T("Beds.Name", town.Name, Loc.Label(wood)), 0x8ddbb2,
            wood, Loc.T("Beds.Origin", town.Name, Loc.Label(wood)));
        return new(emblem, rug, pot, table, seat, bed);
    }

    // The three squares inside a tavern entrance belong to the keeper, recruit
    // and informant. Keep the next square behind the keeper free for the shelf.
    static bool TavernCounter(Game g, int x, int y) =>
        g.At(x - 1, y).Facility == Facility.Tavern && g.At(x - 2, y).Terrain == Terrain.Door ||
        g.At(x + 1, y).Facility == Facility.Tavern && g.At(x + 2, y).Terrain == Terrain.Door ||
        g.At(x, y - 1).Facility == Facility.Tavern && g.At(x, y - 2).Terrain == Terrain.Door ||
        g.At(x, y + 1).Facility == Facility.Tavern && g.At(x, y + 2).Terrain == Terrain.Door;

    // Group furniture around the centre and outer corners. Keep the doorway
    // and the three squares around its inner edge free for shopkeepers, shelves
    // and tavern staff. A piece is scenery on a walkable floor, never a wall.
    internal static void Furnish(Game g, Site town, Suite suite, Facility use, WorldGen.Plot p, int z = 0)
    {
        int left = town.X + p.Left + 1, top = town.Y + p.Top + 1;
        int right = left + p.Width - 3, bottom = top + p.Height - 3;
        int midX = (left + right) / 2, midY = (top + bottom) / 2;
        int doorX = town.X + p.DoorX, doorY = town.Y + p.DoorY;
        List<(int X, int Y)> open = [];
        for (int y = top; y <= bottom; ++y)
            for (int x = left; x <= right; ++x)
                if (Util_Grid.Chebyshev(x, y, doorX, doorY) > 1 &&
                    town.FixedPlan?.IsReserved(x - town.X, y - town.Y, z) != true &&
                    town.FixedPlan?.HasSpawn(x - town.X, y - town.Y, z) != true &&
                    (use != Facility.Tavern || !TavernCounter(g, x, y))) open.Add((x, y));
        void Put(DecorDesign design, int x, int y)
        {
            if (open.Count == 0) return;
            var spot = open.MinBy(c => Util_Grid.Manhattan(c.X, c.Y, x, y));
            open.Remove(spot);
            g.Interiors.Add(Game.Index(spot.X, spot.Y, z), design.Id);
        }
        bool gathering = use is Facility.Home or Facility.Tavern or Facility.Inn or Facility.Hall;
        Put(gathering ? suite.Table : suite.Rug, midX, midY);
        Put(suite.Emblem, doorX <= midX ? right : left, doorY <= midY ? bottom : top);
        // A small bar still needs a seat, a rug and a bed before a potted plant.
        if (use != Facility.Smith && use != Facility.Barracks &&
            open.Count > Workstations.ForShop(use).Count() + (use == Facility.Tavern ? 3 : 1))
            Put(suite.Plant, left, top);
        if (gathering)
        {
            Put(suite.Rug, doorX, doorY);
            Put(suite.Seat, midX + (doorX <= midX ? 1 : -1), midY);
        }
        else if (open.Count >= 10) Put(suite.Seat, right, bottom);
        if (open.Count >= 6 && use is Facility.Tavern or Facility.Hall or Facility.Temple or Facility.Church)
        {
            var column = open.MinBy(c => Math.Abs(c.X - midX) + Math.Abs(c.Y - (doorY <= midY ? bottom : top)));
            open.Remove(column);
            g.At(column.X, column.Y, z).Pillar = use == Facility.Tavern ? "oak" : use == Facility.Hall ? "granite" : "marble";
        }
        // Local beds use the same sparse index as the rest of the furnishings.
        // The entrance and the counter stay open even in a three-by-three shop.
        if (open.Count > 0) Put(suite.Bed, left, bottom);
        if (open.Count >= 3 && use is Facility.Home or Facility.Barracks or Facility.Inn)
            Put(suite.Bed, right, top);
        if (use == Facility.Church && open.Count > 0) Altars.Church(g, town, open, z);
    }

    // Add a later commission to an existing room. A change of rulers should
    // leave visible traces of both eras, including the former country's arms.
    static void Display(Game g, Site town, DecorDesign design, Facility preferred)
    {
        var rng = Style(g, town);
        int Score(int x, int y, Facility room)
        {
            if (At(g, x, y, 0) != null || Construction.At(g, x, y, 0) != null ||
                room == Facility.Tavern && TavernCounter(g, x, y)) return -1;
            int score = (room == preferred ? 90 : room == Facility.Home ? 50 : 40) + rng.Next(8);
            for (int v = y - 1; v <= y + 1; ++v)
                for (int u = x - 1; u <= x + 1; ++u)
                {
                    if (g.At(u, v).Terrain == Terrain.Door) return -1;
                    if (At(g, u, v, 0) != null) score -= 8;
                    if (g.At(u, v).Terrain == Terrain.Wall) score += 2;
                }
            return score;
        }
        int best = -1;
        long spot = 0;
        foreach (var (x, y, t) in g.Cells(town, 0))
        {
            if (t.Facility == Facility.None || t.Terrain != Terrain.Floor || t.ShelfId != 0 || t.Pillar != null) continue;
            int score = Score(x, y, t.Facility);
            if (score <= best || t.FaithAltar != null || !Workstations.RoomForDecor(g, town, t.Facility)) continue;
            best = score;
            spot = Game.Index(x, y, 0);
        }
        if (best >= 0) g.Interiors.Add(spot, design.Id);
    }

    public static void Accession(Game g, Site town, Nation next, Nation prior, bool independent)
    {
        var rng = Style(g, town);
        if (independent)
        {
            var standard = Standard(g, town, next, rng, Loc.T("Runtime.Heritage.Accession.01", town.Name, prior.Name, next.Name));
            Display(g, town, standard, Facility.Hall);
            return;
        }
        Display(g, town, g.Decor.First(d => d.National && d.NationId == next.Id), Facility.Barracks);
        var dye = Dyes[rng.Next(Dyes.Length)];
        var screen = Create(g, town, DecorKind.Screen, Loc.T("Runtime.Heritage.Accession.02", town.Name, g.Year), dye.Hue, Material(rng, "wood"),
            Loc.T("Runtime.Heritage.Accession.03", town.Name, prior.Name, next.Name));
        Display(g, town, screen, Facility.Hall);
    }

    public static void Commission(Game g, Site town, Site work)
    {
        if (!town.IsTown || work.Project is Project.Refuge or Project.Memorial) return;
        var rng = Style(g, town);
        string wood = Material(rng, "wood");
        var (kind, room, reason) = work.Project switch
        {
            Project.Tower => (DecorKind.Cabinet, Facility.Magic, Loc.Text("Runtime.Heritage.Commission.01")),
            Project.Observatory => (DecorKind.Screen, Facility.Hall, Loc.Text("Runtime.Heritage.Commission.02")),
            Project.Frontier => (DecorKind.Seat, Facility.Barracks, Loc.Text("Runtime.Heritage.Commission.03")),
            Project.Prospect => (DecorKind.Cabinet, Facility.Smith, Loc.Text("Runtime.Heritage.Commission.04")),
            Project.Labyrinth => (DecorKind.Screen, Facility.Temple, Loc.Text("Runtime.Heritage.Commission.05")),
            _ => (DecorKind.Seat, Facility.Market, Loc.Text("Runtime.Heritage.Commission.06"))
        };
        var d = Create(g, town, kind, Loc.T("Runtime.Heritage.Commission.07", work.Name, kind), Dyes[rng.Next(Dyes.Length)].Hue, wood,
            Loc.T("Runtime.Heritage.Commission.08", town.Name, work.Name, reason, wood, kind));
        Display(g, town, d, room);
    }
}
