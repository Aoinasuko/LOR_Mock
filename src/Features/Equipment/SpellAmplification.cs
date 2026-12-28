namespace Resanagia;

// Apply trait and equipment percentages once after additive bonuses.
// The caster's equipment at the time of casting determines lingering effects.
internal static class SpellAmplification
{
    public const string Target = "SpellAmplification";

    public static int Rate(Actor caster) => Society.Bonus(caster, Target) + Traits.Bonus(caster, TraitKind.SpellPower, "");

    static int Scale(int amount, int percent) => amount <= 0 ? amount :
        Math.Max(1, amount + (int)Math.Ceiling(amount * (double)percent / 100));

    public static int Apply(Actor caster, int amount) => Scale(amount, Rate(caster));

    public static int Strength(Actor caster, string spell, int power, bool fromItem)
    {
        int amount = spell switch
        {
            "fireArrow" => 9 + power,
            "heal" => 8 + 2 * power,
            "ward" => 30 + 5 * power,
            "light" => 120 + 15 * power,
            Wands.ChargeSpell => 1 + power,
            _ => 7 + 2 * power
        };
        return fromItem ? amount : Apply(caster, amount);
    }

    public static Formula ForCast(Actor caster, Formula formula, int bonus, Item? source)
    {
        if (!formula.Spell || source != null) return formula;
        int percent = Rate(caster);
        if (percent == 0 && !formula.Effects.Any(d => d.OnHit != null)) return formula;
        // Exposure adds bonus when each dose actually lands. Store only the
        // difference on a cast-local copy so fields and aim previews agree.
        return formula with
        {
            Effects = formula.Effects.Select(d => d with
            {
                Power = Scale(d.Power + bonus, percent) - bonus,
                OnHit = d.OnHit is { } hit ? hit with { Power = Scale(Math.Max(1, hit.Power + bonus), percent) } : null
            }).ToArray()
        };
    }
}
