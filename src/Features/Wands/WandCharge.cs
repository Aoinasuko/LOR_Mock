namespace Resanagia;

// Preview and execution share the same quantity and fee. Reading a quote
// never consumes a scroll, checks spell accuracy, or touches the RNG.
internal readonly record struct WandCharge(int Amount, int Gold)
{
    internal static WandCharge Quote(Actor actor, Item wand, Item? scroll, Actor? mage)
    {
        int missing = wand.MaxCharges - wand.Charges;
        if (mage != null) return new(missing, Wands.Price(wand));
        int rank = scroll?.Power ?? actor.SpellRanks.GetValueOrDefault(Wands.ChargeSpell, 1);
        return new(Math.Min(missing, Wands.Recovery(actor, rank, scroll != null)), 0);
    }
}
