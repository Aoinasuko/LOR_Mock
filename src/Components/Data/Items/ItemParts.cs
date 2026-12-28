namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterItems()
    {
        Add("ItemCategoryDef", "ItemKind");
        Add("ItemDef", "Item",
            "Tool", "Food", "Ingredient", "Container", "Weapon",
            "Armor", "Workbench", "BuildingPlan", "FurnitureDesign", "StockMaterial",
            "WorkshopSupply", "UniqueTool", "Wonder", "Coating", "Catalyst",
            "CorpseValue", "DecayRule");
        Require<KeepFresh>("ItemDef", "Container", "Preserve");
        Add("MaterialDef", "Material");
        Add("EnchantmentDef", "Enchantment");
    }
}
