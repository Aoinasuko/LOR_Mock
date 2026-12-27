namespace Resanagia;

// The recipient is the future caster. Save the payload, not a reference to the original book or attacker.
public sealed record DelayedSpell(HitSpell Spell, int Seed, int Remaining);

internal static partial class HitSpells
{
    internal static HitSpell Delay(int power, int seed, HitSpell? assigned)
    {
        if (assigned is { Effect: not Essence.Tick }) return assigned with { Profile = "self" };

        // Each seed fixes the payload independently of the normal on-hit roll.
        var rng = new Random(seed);
        var choices = SharedEffects.Pool.Where(e => e != Essence.Tick && Discipline.Harmful(e) &&
            SharedEffects.Allows(e, EffectSource.Spell)).ToArray();
        var effect = SharedEffects.Pick(rng, choices, EffectSource.Spell);
        var elements = SharedEffects.Of(effect).Elements;
        string element = elements[rng.Next(elements.Length)];
        string wound = effect == Essence.Damage ? WoundDefinitions.ForElement(element, seed) : "";
        return new("self", effect, Math.Clamp(power, 1, 35), element, wound);
    }

    internal static void Schedule(Game g, Actor target, int power, int seed, HitSpell? assigned)
    {
        var spell = Delay(power, seed, assigned) with { Power = Math.Clamp(power, 1, 35) };
        var clock = target.BodyClock ??= new();
        (clock.Delayed ??= []).Add(new(spell, seed, g.Roll(5, 11)));
    }

    internal static void Advance(Game g, Actor target, BodyClock clock)
    {
        if (clock.Delayed is not { } delayed) return;
        for (int i = delayed.Count - 1; i >= 0; --i)
        {
            var next = delayed[i];
            if (next.Remaining > 1)
            {
                delayed[i] = next with { Remaining = next.Remaining - 1 };
                continue;
            }
            delayed.RemoveAt(i);
            Fire(g, target, target, next.Spell, next.Seed);
            if (!target.Alive || clock != target.BodyClock || clock.Delayed != delayed) return;
        }
        if (delayed.Count == 0) clock.Delayed = null;
    }
}
