namespace Resanagia;

public abstract class Item_Behavior : DefinitionBehavior
{
    public virtual void OnCreated(Game game, Item item) { }
    public virtual void OnCopied(Game game, Item item, int originalId) { }
    public virtual void OnEquipped(Game game, Actor wearer, Item item, WearSlot slot) { }
    public virtual void OnUnequipped(Game game, Actor wearer, Item item, WearSlot slot) { }
}

public enum UseResult { Cancel, Keep, Consume }

public abstract class Item_Usable : Item_Behavior
{
    public abstract UseResult OnUse(Game game, Actor user, Item item);
    public virtual int NpcScore(Game game, Actor user, Actor? foe, Item item) => 0;
    public virtual UseResult OnNpcUse(Game game, Actor user, Actor? foe, Item item) => OnUse(game, user, item);
}
