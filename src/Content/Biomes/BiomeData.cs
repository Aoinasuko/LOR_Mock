using System.Xml.Linq;

namespace Resanagia;

internal sealed record BiomeDefinition(Biome Key, string Id, string Name, int Zone, int Weight,
    char Glyph, int Color, int Elevation,
    bool Wet, bool Steep, bool Oasis, int Magma, string? Wildlife, Terrain[] Cover);

internal static class BiomeData
{
    // The original ten keys are also referenced by authored content. Additional
    // entries occupy contiguous numeric slots and need no C# enum member.
    public static BiomeDefinition[] All { get; private set; } = [];
    static Dictionary<string, Biome> index = [];
    static BiomeDefinition[][] zones = [];
    static int patchSize;
    public static BiomeDefinition Of(Biome key) => All[(int)key];
    public static Biome Parse(string id) => index.TryGetValue(id, out var key) ? key :
        throw new InvalidDataException(Loc.T("Runtime.BiomeData.Parse.01", id));
    public static bool TryParse(string id, out Biome key) => index.TryGetValue(id, out key);

    public static void Load()
    {
        Read(XmlData.Root("Biomes.xml", "Biomes"));
        LandscapeSettings.Read(XmlData.Root("WorldTerrain.xml", "WorldTerrain"));
    }

    internal static void Read(XElement root)
    {
        root.Only("patchSize");
        int patch = root.Number("patchSize", 32, 5000);
        var ids = new Dictionary<string, Biome>();
        var rows = new List<BiomeDefinition>();
        int next = Enum.GetValues<Biome>().Length;
        foreach (var e in root.Elements())
        {
            if (e.Name != "Biome" || e.HasElements) throw e.Error(Loc.Text("Runtime.BiomeData.Read.01"));
            e.Only("id", "name", "zone", "weight", "glyph", "color", "elevation",
                "wet", "steep", "oasis", "magma", "wildlife", "cover");
            string id = e.Required("id"), color = e.Required("color");
            char glyph = e.Glyph();
            var key = Enum.TryParse<Biome>(id, out var b) && Enum.IsDefined(b) && b.ToString() == id ? b : (Biome)next++;
            if (!ids.TryAdd(id, key) || id.Any(char.IsWhiteSpace) || id == "*" || char.IsDigit(id[0]))
                throw e.Error(Loc.T("Runtime.BiomeData.Read.02", id));
            if (color.Length != 6 ||
                !int.TryParse(color, System.Globalization.NumberStyles.HexNumber, null, out int rgb))
                throw e.Error(Loc.Text("Runtime.BiomeData.Read.03"));
            int zone = e.Number("zone", -1, 8);
            if ((zone == -1) != (key == Biome.Ocean)) throw e.Error(Loc.Text("Runtime.BiomeData.Read.04"));
            var terrain = new Terrain[100];
            int used = 0;
            foreach (string entry in e.Required("cover").Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var pair = entry.Split(':');
                if (pair.Length != 2 || !Enum.TryParse<Terrain>(pair[0], out var t) || t.ToString() != pair[0] ||
                    (zone == -1 ? t != Terrain.Sea : t is not (Terrain.Ground or Terrain.Rock or Terrain.Tree or Terrain.Berry or Terrain.Grass or Terrain.Lava or Terrain.Oasis)) ||
                    !int.TryParse(pair[1], out int upTo) || upTo <= used || upTo > 100)
                    throw e.Error(Loc.T("Runtime.BiomeData.Read.05", entry));
                Array.Fill(terrain, t, used, upTo - used);
                used = upTo;
            }
            if (zone != -1 && terrain.All(t => t is Terrain.Rock or Terrain.Lava))
                throw e.Error(Loc.Text("Runtime.BiomeData.Read.06"));
            rows.Add(new(key, id, e.Required("name"), zone, e.Number("weight", 1, 10000), glyph, rgb,
                e.Number("elevation", 0, 90), e.Flag("wet"), e.Flag("steep"),
                e.Flag("oasis"), e.Attribute("magma") == null ? -30 : e.Number("magma", -25, 0),
                (string?)e.Attribute("wildlife"), terrain));
        }
        if (Enum.GetNames<Biome>().Any(id => !ids.ContainsKey(id))) throw root.Error(Loc.Text("Runtime.BiomeData.Read.07"));
        var groups = Enumerable.Range(0, 9).Select(n => rows.Where(r => r.Zone == n).ToArray()).ToArray();
        if (groups.Any(r => r.Length == 0)) throw root.Error(Loc.Text("Runtime.BiomeData.Read.08"));
        if (rows.Any(r => r.Wildlife != null && !ids.ContainsKey(r.Wildlife))) throw root.Error(Loc.Text("Runtime.BiomeData.Read.09"));
        index = ids; zones = groups; patchSize = patch;
        All = rows.OrderBy(r => (int)r.Key).ToArray();
    }

    public static Biome Select(int seed, int zone, int x, int y)
    {
        var choices = zones[zone];
        if (choices.Length == 1) return choices[0].Key;
        if (Math.Max(Math.Abs(x - Game.W / 2), Math.Abs(y - Game.H / 2)) < 80) return Biome.Grass;
        // Warped patch boundaries keep adjacent tiles in continuous habitats.
        int u = (int)(x + patchSize * .17 * Math.Sin(y * 6.0 / patchSize));
        int v = (int)(y + patchSize * .16 * Math.Cos(x * 5.0 / patchSize));
        long total = 0;
        foreach (var row in choices) total += row.Weight;
        long pick = WorldGen.Sample(seed ^ 17437, u / patchSize, v / patchSize) % total;
        foreach (var row in choices) if ((pick -= row.Weight) < 0) return row.Key;
        throw new InvalidOperationException();
    }
}
