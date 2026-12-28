namespace Resanagia;

public abstract class Scenario_Behavior : DefinitionBehavior
{
    public virtual bool Achieved(Game game, Actor? victim, Actor? killer, bool achieved) => achieved;
    public virtual void OnCompleted(Game game) { }
}
