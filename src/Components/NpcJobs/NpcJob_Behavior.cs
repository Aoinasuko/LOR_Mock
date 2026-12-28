namespace Resanagia;

// The definition is shared. CurrentAIJob and actor.ModData belong to one NPC.
public abstract class NpcJob_Behavior : DefinitionBehavior
{
    public virtual bool Eligible(Game game, Actor actor, Actor? target) => true;
    public virtual void OnStart(Game game, Actor actor, Actor? target) { }
    // One action per call. Return true when the job has finished.
    public abstract bool Perform(Game game, Actor actor, Actor? target);
    public virtual void OnEnd(Game game, Actor actor, Actor? target, bool interrupted) { }
}
