namespace Resanagia;

public abstract class Material_Behavior : DefinitionBehavior
{
    public virtual void OnGathered(Game game, Actor worker, Item tool, int x, int y, int z, int count) { }
    public virtual void OnForged(Game game, Actor worker, Item product) { }
    public virtual void OnRefined(Game game, Actor worker, Item ore, Item product) { }
}
