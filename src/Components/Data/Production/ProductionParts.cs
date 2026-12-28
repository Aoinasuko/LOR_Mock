namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterProduction()
    {
        Add("ItemGenDef", null,
            "LootTable", "LootDrop", "Ammunition", "WandRule", "FoodSource",
            "CatchTable", "AncientRelic", "RelicRule", "RelicWonder");
        Add("RecipeDef", "Recipe", "CookingRecipe");
    }
}
