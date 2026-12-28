namespace Resanagia;

public abstract class Justice_Behavior : DefinitionBehavior
{
    public virtual bool Dispatch(Game game, Site court, Nation nation, Testimony news) => true;
    public virtual int Delay(Game game, Site from, Site to, int turns) => turns;
    public virtual bool Contraband(Game game, Site town, Actor buyer, Item item, bool prohibited) => prohibited;
}
