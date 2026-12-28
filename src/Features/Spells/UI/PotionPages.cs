namespace Resanagia;

internal sealed partial class Adventure
{
    static bool DirectDose(Dose d) => d.When is not (Trigger.Stay or Trigger.Inhaled);

    // A research page uses the original strength, without a particular player's
    // alchemy bonus. Building a preview must not create an item in the world.
    static string PotionResearch(Formula formula)
    {
        var sample = new Item
        {
            Kind = Kind.Potion, Formula = formula, Effect = formula.Name,
            Power = formula.Effects[0].Power, Identified = true
        };
        return string.Join('\f', ItemEffectPages(PotionEffects(sample, null))
            .Prepend(ArcLines(Discipline.SummaryLine(formula), string.Join('\n', PotionOverview(sample)))));
    }

    static IEnumerable<string> PotionOverview(Item vial)
    {
        if (vial.Formula is not { Spell: false } f)
        {
            if (Society.Shatters(vial))
            {
                yield return ScopeText(StepsText(5), StepsText(0), Society.PuddleTurns(null));
                yield return Loc.T("ItemPage.Thrown");
            }
            yield break;
        }
        yield return Loc.T("ItemPage.Potion");
        if (Effect_Enhance.Targeted(f))
        {
            yield return Arcana.AimHint(f);
            yield break;
        }
        yield return ArcText("Shape." + f.Form);
        yield return ScopeText(StepsText(f.Range), StepsText(f.Radius), Society.PuddleTurns(f));
        if (vial.Rarity != Rarity.Unique)
            yield return Loc.T("ItemPage.Thrown");
    }

    static IEnumerable<string> CoatedEffects(Formula? formula, string effect, int power)
    {
        if (formula is { Effects.Length: > 0 })
        {
            int bonus = power - formula.Effects[0].Power;
            foreach (var d in formula.Effects.Where(DirectDose))
                yield return ReactionText(d, bonus);
            if (!formula.Effects.Any(DirectDose)) yield return Loc.T("Coat.NoContact");
            yield break;
        }
        yield return ArcLines(Potency(power, Arrows.CoatingName(effect)), OnStrike(effect));
    }

    static IEnumerable<(string Heading, string Text)> PotionEffects(Item vial, Actor? user)
    {
        if (vial.Formula is { Spell: false, Effects.Length: > 0 } f)
        {
            int bonus = Discipline.Bonus(vial);
            bool targeted = Effect_Enhance.Targeted(f);
            foreach (var d in f.Effects)
                yield return (targeted ? "Use" : "Drink", targeted ? ReactionText(d, bonus)
                    : ReactionText(d with { Method = Delivery.Direct }, bonus, Encounter.Swallow));
            if (Society.Shatters(vial))
            {
                // A thrown vial reaches everyone nearby. Only a field that
                // persists long enough can apply the delayed exposure.
                foreach (var d in f.Effects.Where(d => d.When != Trigger.Stay))
                    yield return ("Splash", ReactionText(d, bonus));
                int delay = SpellShapes.Delay(f);
                if (Society.PuddleTurns(f) >= delay && f.Effects.Any(d => d.When == Trigger.Stay))
                {
                    string title = "#" + ArcText("Delay", delay);
                    foreach (var d in f.Effects.Where(d => d.When == Trigger.Stay))
                        yield return (title, ReactionText(d, bonus));
                    yield return (title, ArcText("Reenter"));
                }
            }
        }
        else if (PotionMixing.FixedIngredient(vial.Effect) != null)
        {
            foreach (var dose in PotionMixing.FixedDoses(vial))
                yield return ("Drink", ReactionText(dose with { Method = Delivery.Direct }, 0, Encounter.Swallow));
        }
        else yield return ("Drink", vial.Effect == "venom"
            ? Loc.T("ItemPage.Poison", Math.Max(3, vial.EffectivePower)) : Society.Describe(vial));
        if (vial.Formula == null && Society.Shatters(vial))
            foreach (var dose in PotionMixing.FixedDoses(vial))
                yield return ("Splash", ReactionText(dose));
        if (Arrows.HasRecipe(vial))
        {
            var (attack, power) = Arrows.CoatRecipe(vial, user);
            foreach (var text in CoatedEffects(vial.Formula, attack, power))
                yield return ("Coated", text);
        }
    }
}
