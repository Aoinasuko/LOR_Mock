namespace Resanagia;

// Placement checks can run many times. Supply a snapshot, never the live RNG.
public readonly record struct StructureContext(int Seed, int X, int Y, string Biome, bool Steep, int Height, Terrain Terrain);

public abstract class Structure_Behavior : DefinitionBehavior
{
    public virtual bool CanPlace(StructureContext site) => true;
    public virtual void CarveFloor(CarvingContext floor, FloorBrush brush) { }

    internal bool Accepts(Game g, int x, int y, Tile ground)
    {
        var biome = BiomeData.Of(ground.Biome);
        return WorldMod.Try(g, this, true, () => CanPlace(
            new(g.Seed, x, y, biome.Id, biome.Steep, ground.Height, ground.Terrain)));
    }

    internal IReadOnlyList<Carving> Edits(Game g, Site s, int level, int z) =>
        WorldMod.Try<IReadOnlyList<Carving>>(g, this, [], () =>
        {
            var brush = new FloorBrush();
            CarveFloor(new(g.Seed, s.Id, level, z, s.DesignId), brush);
            return brush.Steps;
        });
}
