namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterStructures()
    {
        Add("StructureDef", "Structure",
            "Settlement", "SettlementVariant", "StructureVariant", "DepthBand", "Pack",
            "TrapPlacement");
        Add("StructurePartsDef", "FloorGenerator",
            "GeneratorCommand", "FixBuild", "Facility", "FurniturePlacement");
    }
}
