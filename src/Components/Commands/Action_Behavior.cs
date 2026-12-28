namespace Resanagia;

public abstract class Action_Behavior : DefinitionBehavior
{
    public virtual string Unavailable(Game game) => "";
    public virtual bool Candidate(Game game, Actor target) => true;
    public virtual bool Execute(Game game, Actor target) => Execute(game);
    public virtual bool Execute(Game game) => false;
}
