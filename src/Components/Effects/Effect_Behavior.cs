namespace Resanagia;

public abstract class Effect_Behavior : DefinitionBehavior
{
    public abstract void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed);
}
