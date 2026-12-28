namespace Resanagia;

public sealed class Item_TreeCoal : Item_Usable
{
    public override UseResult OnUse(Game game, Actor user, Item item) =>
        user == game.Player && item.Rarity != Rarity.Unique && !Sim.Immobilized(user) &&
        Cooking.Light(game, item.EffectivePower) ? UseResult.Consume : UseResult.Cancel;
}
