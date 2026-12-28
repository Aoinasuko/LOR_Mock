namespace Resanagia;

public abstract class Difficulty_Behavior : DefinitionBehavior
{
    public virtual int Experience(Game game, Actor actor, string key, int amount) => amount;
    public virtual int TimePercent(Game game, Actor player, int percent) => percent;
}
