namespace Resanagia;

public abstract class Loot_Behavior : DefinitionBehavior
{
    public virtual int Weight(Game game, LootContext context, int weight) => weight;
    public virtual void OnGenerated(Game game, LootContext context, Item item) { }
}
