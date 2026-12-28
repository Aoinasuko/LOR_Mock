namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterWorld()
    {
        Add("WorldGenDef", "WorldTerrain",
            "Pond", "Stratum", "SettlementRule", "StructureRule", "StrongholdRule",
            "RuinRule");
        Add("BiomeDef", "Biome", "Wildlife");
        Add("TerrainDef", null, "Trap", "ResourceDeposit");
        Add("LiquidDef", "LiquidFlow", "LiquidSource");
        Add("PlantDef", "Plant", "FloraGeneration");
    }
}
