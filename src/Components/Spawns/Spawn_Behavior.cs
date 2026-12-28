namespace Resanagia;

public abstract class Spawn_Behavior : DefinitionBehavior
{
    public virtual int Weight(Game game, SpawnContext context, int weight) => weight;
    public virtual void Placed(Game game, SpawnContext context, IReadOnlyList<Actor> group) { }
}
