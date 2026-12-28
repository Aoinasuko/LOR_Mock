namespace Resanagia;

public sealed class Item_Hoe : Item_Usable
{
    public override UseResult OnUse(Game game, Actor user, Item item) =>
        user == game.Player && Farming.Till(game) ? UseResult.Keep : UseResult.Cancel;
}
