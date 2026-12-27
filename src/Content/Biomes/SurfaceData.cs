using System.Globalization;
using System.Xml.Linq;

namespace Resanagia;

// Layers run from the substrate to the uppermost object. A trap occupies
// its own layer, so hiding or disarming one never changes the floor.
public enum TerrainLayer { Ground, Liquid, Floor, Object, Trap }

public sealed record TerrainSurface(
    string Id, string Label, TerrainLayer Layer, Terrain? Underlying, string Glyphs, int? Color,
    bool Walkable, bool Open, bool Opaque, bool Bearing, bool Soil, bool Vegetation,
    bool WaterColumn, bool Natural)
{
    public char Glyph => Glyphs[0];
    public char At(int hash) => Glyphs[(int)((uint)hash % Glyphs.Length)];
    public static bool TryResolve(string id, out Terrain terrain) => SurfaceData.TryParse(id, out terrain);
    public static TerrainSurface Get(Terrain terrain) => SurfaceData.Of(terrain);
}

public partial class Tile
{
    [System.Text.Json.Serialization.JsonIgnore]
    public TerrainSurface Surface => SurfaceData.Of(Terrain);

    public string? LayerID(TerrainLayer layer)
    {
        if (layer == TerrainLayer.Trap) return Trap?.Id;
        if (layer == TerrainLayer.Object && Pillar != null) return SurfaceData.Pillar.Id;
        var top = Surface;
        if (BridgeMaterial != null && layer <= TerrainLayer.Floor)
        {
            if (layer == TerrainLayer.Floor) return SurfaceData.Of(Terrain.Bridge).Id;
            top = SurfaceData.Of(UnderBridge);
        }
        while (top.Layer > layer && top.Underlying is { } below) top = SurfaceData.Of(below);
        return top.Layer == layer ? top.Id : null;
    }
}

internal static class SurfaceData
{
    static TerrainSurface[] surfaces = [];
    static Dictionary<string, Terrain> index = [];
    internal static TerrainSurface Pillar { get; private set; } = null!;
    internal static TerrainSurface Of(Terrain terrain) => surfaces[(int)terrain];
    internal static bool CanGenerate(Terrain terrain) => (uint)terrain < surfaces.Length && Of(terrain).Natural;
    internal static TerrainSurface Named(string id) => Of(index[id]);
    internal static bool TryParse(string id, out Terrain terrain) => index.TryGetValue(id, out terrain);

    internal static void Load() => Read(DefinitionCatalog.Rows("TerrainDef"));

    internal static void Read(IEnumerable<XElement> definitions)
    {
        var ids = Enum.GetValues<Terrain>().ToDictionary(t => t.ToString(), t => t, StringComparer.Ordinal);
        var rows = new Dictionary<Terrain, XElement>();
        foreach (var def in definitions)
        {
            string id = DefinitionCatalog.Value(def, "ID");
            string layer = DefinitionCatalog.Value(def, "Layer");
            bool trap = false, deposit = false;
            foreach (var part in DomainRows.Components(def))
            {
                string behavior = DefinitionCatalog.Value(part, "Class");
                trap |= behavior == "Trap";
                deposit |= behavior == "ResourceDeposit";
            }
            if (trap != (layer == "Trap") || deposit && layer != "Ground")
                throw def.Error($"TerrainDef {id}: Layer {layer}");
            if (trap || deposit) continue;
            if (!ids.TryGetValue(id, out var key)) ids.Add(id, key = (Terrain)ids.Count);
            if (!rows.TryAdd(key, def)) throw def.Error($"TerrainDef {id}");
        }

        var table = new TerrainSurface[ids.Count];
        foreach (var (id, key) in ids)
        {
            if (!rows.TryGetValue(key, out var def)) throw new InvalidDataException($"TerrainDef {id}");
            var row = DefinitionFields.Row(def, "Surface", "Variants", "Components");
            row.Only("id", "name", "layer", "underlyingID", "glyph", "color", "walkable", "open",
                "opaque", "bearing", "soil", "vegetation", "waterColumn", "natural");
            int? color = null;
            if (row.Attribute("color") != null)
            {
                string hex = row.Required("color");
                if (hex.Length != 6 || !int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int rgb))
                    throw row.Error(Loc.Text("Runtime.BiomeData.Read.03"));
                color = rgb;
            }
            string glyphs = row.Glyph(terrain: true).ToString();
            if (def.Element("Variants") is { } variants)
                foreach (var mark in DefinitionLists.Entries(variants))
                {
                    var variant = new XElement("Surface");
                    DefinitionFields.Set(variant, "glyph", mark.Value, mark);
                    glyphs += variant.Glyph(terrain: true);
                }
            var layer = row.Choice<TerrainLayer>("layer");
            Terrain? under = null;
            if (row.Attribute("underlyingID") is { } link)
            {
                if (!ids.TryGetValue(link.Value, out var below) || !rows.TryGetValue(below, out var baseDef) ||
                    !Enum.TryParse<TerrainLayer>((string?)baseDef.Element("Layer"), out var baseLayer) || baseLayer >= layer)
                    throw row.Error($"TerrainDef {id}: UnderlyingID {link.Value}");
                under = below;
            }
            bool open = row.Flag("open");
            bool walkable = !open && (row.Attribute("walkable") == null || row.Flag("walkable"));
            if (row.Flag("waterColumn") && layer != TerrainLayer.Liquid ||
                row.Flag("soil") && (layer != TerrainLayer.Ground || !walkable))
                throw row.Error($"TerrainDef {id}: Layer {layer}");
            table[(int)key] = new(id, (string?)row.Attribute("name") ?? id, layer, under,
                glyphs, color, walkable, open, row.Flag("opaque"), row.Flag("bearing"),
                row.Flag("soil"), row.Flag("vegetation"), row.Flag("waterColumn"), row.Flag("natural"));
        }
        foreach (string state in new[] { "Pillar", "DoorOpen", "StairsUp", "StairsDown", "Landing", "Tilled", "Rubble" })
            if (!ids.ContainsKey(state)) throw new InvalidDataException($"TerrainDef {state}");
        surfaces = table;
        index = ids;
        Pillar = Named("Pillar");
    }
}
