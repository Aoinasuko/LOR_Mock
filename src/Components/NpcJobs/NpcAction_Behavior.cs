namespace Resanagia;

public abstract class NpcAction_Behavior : DefinitionBehavior
{
    public virtual Actor? Target(Game game, Actor actor, Actor opponent) => opponent;
    public virtual int Score(Game game, Actor actor, Actor? target, int score) => score;
    public virtual bool Act(Game game, Actor actor, Actor? target) => false;
}
