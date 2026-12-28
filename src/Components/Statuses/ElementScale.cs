namespace Resanagia;

internal sealed class ElementScale(string elementID, int percent) : StatusComponent
{
    public override int ModifyDamage(Game g, Actor target, string element, int amount) =>
        element == elementID ? (int)Math.Min(int.MaxValue, ((long)amount * percent + 50) / 100) : amount;
}
