using System.Buffers.Binary;

namespace Resanagia;

// Only fixed features belong to the map. A mark never holds a reference to a live tile.
public readonly record struct TerrainMark(char Glyph, int Color, int Background, int SiteId,
    bool Mine, bool Built, bool Up, bool Down, bool Lift, bool RopeUp, bool RopeDown)
{
    internal static TerrainMark Create(Tile t, int z, char glyph, int color, int background) =>
        new(glyph, color, background, t.SiteId, t.Mine,
            t.BuiltLevel || t.Open && t.SiteId == 0 || t.BridgeMaterial != null, t.Up, t.Down, t.Lift,
            t.Rope?.Connects(z + 1) == true, t.Rope?.Connects(z - 1) == true);
}

public partial class Game
{
    // A sparse set of 32x32 blocks. Zero is unexplored. Repeated marks share
    // one entry, even across floors. Byte arrays are serialized as base64.
    public Dictionary<long, byte[]> Explored = [];
    public List<TerrainMark> MapLegend = [];
    readonly Dictionary<TerrainMark, int> markIds = [];
    static long Block(int x, int y, int z) => Index(x >> 5, y >> 5, z);
    static int Offset(int x, int y) => ((y & 31) * 32 + (x & 31)) * sizeof(int);

    internal TerrainMark? Recalled(int x, int y, int z)
    {
        if (!Explored.TryGetValue(Block(x, y, z), out var block)) return null;
        int id = BinaryPrimitives.ReadInt32LittleEndian(block.AsSpan(Offset(x, y)));
        return id == 0 ? null : MapLegend[id - 1];
    }

    internal void ForgetMissing(int x, int y, int z)
    {
        if (Explored.TryGetValue(Block(x, y, z), out var block))
            BinaryPrimitives.WriteInt32LittleEndian(block.AsSpan(Offset(x, y)), 0);
    }

    internal void Remember(int x, int y, int z, Tile tile, TerrainMark mark)
    {
        // Rebuild the reverse index lazily after loading the world.
        if (markIds.Count == 0 && MapLegend.Count > 0)
            for (int i = 0; i < MapLegend.Count; i++) markIds[MapLegend[i]] = i + 1;
        if (!markIds.TryGetValue(mark, out int id))
        {
            MapLegend.Add(mark);
            markIds[mark] = id = MapLegend.Count;
        }
        long key = Block(x, y, z);
        if (!Explored.TryGetValue(key, out var block)) Explored[key] = block = new byte[32 * 32 * sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(block.AsSpan(Offset(x, y)), id);
        tile.Seen = true;
    }

    // Explicit surveying and secret-door detection reveal terrain once, without occupants.
    public void Remember(int x, int y, int z, Tile tile)
    {
        if (!Inside(x, y, z)) return;
        var (glyph, color) = TerrainSymbols.MapTile(this, Site(tile.SiteId), tile, x, y, z, TerrainSymbols.TileHash(x, y));
        Remember(x, y, z, tile, TerrainMark.Create(tile, z, glyph, color, Ink.Void));
    }
}
