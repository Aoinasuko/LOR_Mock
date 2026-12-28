namespace Resanagia;

public abstract class Terrain_Behavior : DefinitionBehavior
{
    // Shared by map sampling and live cells. A query may run zero or many times.
    public abstract TerrainProfile Sample(TerrainContext context, TerrainProfile original);
}
