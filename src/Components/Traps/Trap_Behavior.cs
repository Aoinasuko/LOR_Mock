namespace Resanagia;

public abstract class Trap_Behavior : DefinitionBehavior
{
    public virtual void Trigger(Game game, Actor victim, Trap trap) { }
    public virtual void Disarmed(Game game, Actor user, Trap trap) { }
}
