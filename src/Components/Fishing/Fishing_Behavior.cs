namespace Resanagia;

/// <summary>Optional class on a CatchTableDef. Weight is called once per local species on a real cast.</summary>
public abstract class Fishing_Behavior : DefinitionBehavior
{
    public virtual int Weight(FishingContext context, WildFood fish, int weight) => weight;
    public virtual void OnCaught(Game game, Actor angler, Item fish, FishingContext context) { }
}
