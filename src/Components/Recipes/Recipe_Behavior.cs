namespace Resanagia;

public abstract class Recipe_Behavior : DefinitionBehavior
{
    public virtual void OnProduced(Game game, Actor worker, IReadOnlyList<Item> inputs, IReadOnlyList<Item> products) { }
}
