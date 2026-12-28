namespace Resanagia;

public abstract class Faith_Behavior : DefinitionBehavior
{
    public virtual FaithBlessing Blessing => default;
    public virtual int OfferingValue(Game game, Actor believer, Item gift, int points) => points;
    public virtual void OnOffered(Game game, Actor believer, Item gift, int gained) { }
}
