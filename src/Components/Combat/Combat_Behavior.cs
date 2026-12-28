namespace Resanagia;

public abstract class Combat_Behavior : DefinitionBehavior
{
    public virtual int Modify(Game game, StrikeContext strike, CombatStat stat, int current) => current;
}
