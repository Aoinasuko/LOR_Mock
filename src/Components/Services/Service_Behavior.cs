namespace Resanagia;

public abstract class Service_Behavior : DefinitionBehavior
{
    public virtual bool Available(Game game, Actor? speaker, Branch? branch) => true;
    public abstract bool Execute(Game game, Actor? speaker, Branch? branch);
}
