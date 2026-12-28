using static Resanagia.Ink;

namespace Resanagia;

internal static class TerrainSymbols
{
    internal static readonly int[] Tints = BiomeData.All.Select(b => b.Color).ToArray();
    internal const int RopeColor = Moss;
    static TerrainSurface StairSurface(Tile t) => t.Up && t.Down ? t.Surface :
        SurfaceData.Named(t.Up ? "StairsUp" : t.Down ? "StairsDown" : "Landing");
    internal static char StairGlyph(Tile t) => StairSurface(t).Glyph;

    internal static (char Ch, int Ink) TileStyle(Tile t, int hash)
    {
        if (t.FaithAltar != null) return (Altars.Glyph, Altars.Color);
        if (t.Rope != null && t.Terrain == Terrain.Stairs) return (StairGlyph(t), RopeColor);
        if (t.Pillar != null) return (SurfaceData.Pillar.Glyph,
            MaterialDefinitions.All[t.Pillar].Group == "wood" ? 0xe3ae70 : SurfaceData.Pillar.Color ?? Paper);
        if (t.WoodFence && t.Terrain == Terrain.Wall) return (PrimitiveVillage.FenceGlyph, PrimitiveVillage.WoodColor);
        if (t.Lift && t.Terrain == Terrain.Stairs) return (Construction.Plans["lift"].Glyph, Construction.Plans["lift"].Color);
        if (t.FloorMaterial != null && t.Terrain == Terrain.Floor &&
            Construction.Plans.TryGetValue(t.Sturdy ? "sturdyFloor" : "floor", out var floor)) return (floor.Glyph, floor.Color);

        var surface = t.Terrain switch
        {
            Terrain.Ground when t.Tilled => SurfaceData.Named("Tilled"),
            Terrain.Ground when t.TowerRubble => SurfaceData.Named("Rubble"),
            Terrain.Door when t.DoorOpen => SurfaceData.Named("DoorOpen"),
            Terrain.Stairs => StairSurface(t),
            _ => t.Surface
        };
        int color = surface.Color ?? Tints[(int)t.Biome];
        return (surface.At(hash), t.Terrain switch
        {
            Terrain.Ground when surface.Color == null => Mix(color, Base, .24),
            Terrain.Water when t.Depth > 2 => Mix(color, 0x184680, .5),
            Terrain.Sea => Mix(color, 0x336aaf, t.Depth / 36.0),
            Terrain.Wall when t.Facility != Facility.None => Mix(color, 0xcdbfab, .5),
            Terrain.Bridge when t.BridgeMaterial != null => Bridges.Color(t.BridgeMaterial),
            Terrain.Floor when t.SiteId > 0 => Mix(color, 0xa9723b, .5),
            _ => color
        });
    }
    // Sky above the forest remains open for falls and construction. Outline
    // only the edge of a walkable platform on both the field and floor chart.
    internal static (char Ch, int Ink) MapTile(Game game, Site? site, Tile tile, int x, int y, int z, int hash)
    {
        if (!tile.Open || z <= 0 || site?.FixedPlanId == null) return TileStyle(tile, hash);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (game.At(x + i, y + j, z).Walkable) return (tile.Surface.Glyph, 0x7779A0);
        return (' ', Ink.Void);
    }

    internal static int TileHash(int x, int y) => (int)(Util_Seed.Cell(x, y) % 277);
}
