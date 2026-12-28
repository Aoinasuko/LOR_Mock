namespace Resanagia;

public abstract class Element_Behavior : DefinitionBehavior
{
    public abstract void OnImpact(Game game, Actor? source, Actor target, int part, string attack, int power, bool magic);
}
