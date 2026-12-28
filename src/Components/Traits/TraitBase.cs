namespace Resanagia;

public abstract class TraitBase : DefinitionBehavior
{
    public virtual string? EquipRestriction(Actor owner, Item item) => null;
    public virtual void OnTick(Game game, Actor owner) { }
    public virtual void OnTrigger(Game game, Actor owner, TraitKind trigger, Actor recipient) { }
}
