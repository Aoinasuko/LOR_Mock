namespace Resanagia;

public abstract class Formula_Behavior : DefinitionBehavior
{
    public virtual void Applied(Game game, Actor target, Actor? source, Formula formula, int bonus) { }
}
