namespace Resanagia;

public abstract class HistoryEvent_Behavior : DefinitionBehavior
{
    public virtual bool Eligible(Game game, Site candidate, bool initial) => true;
    public virtual void Occurred(Game game, Site site, Chronicle record, Item? relic, bool initial) { }
    public virtual bool CanBless(Game game, Actor owner, Item relic) => true;
    public virtual void Bless(Game game, Actor owner, Item relic) { }
}
