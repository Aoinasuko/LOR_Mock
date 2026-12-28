namespace Resanagia;

public sealed class Item_Torch : Item_Usable
{
    public override UseResult OnUse(Game game, Actor user, Item item) =>
        user == game.Player && Society.Equip(game, item) ? UseResult.Keep : UseResult.Cancel;
}
