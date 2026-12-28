namespace Resanagia;

public abstract class Stock_Behavior : DefinitionBehavior
{
    public virtual int Quantity(Game game, Actor merchant, string itemId, int count) => count;
}
