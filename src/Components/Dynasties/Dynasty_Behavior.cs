namespace Resanagia;

public abstract class Dynasty_Behavior : DefinitionBehavior
{
    public virtual bool CanInherit(Game game, Nation nation, Ruler heir, int year) => true;
    public virtual int Friendship(Game game, Actor first, Actor second, int previous, int proposed) => proposed;
}
