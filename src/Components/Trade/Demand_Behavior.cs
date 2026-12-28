namespace Resanagia;

public abstract class Demand_Behavior : DefinitionBehavior
{
    public virtual int Adjust(Game game, Site town, Actor trader, Actor shop, Item item, int score) => score;
}
