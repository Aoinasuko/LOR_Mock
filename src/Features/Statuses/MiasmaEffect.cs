namespace Resanagia;

// Each element has its own infection. Descendants inherit the remaining actions of the
// first host and retain its attacker for experience, crime and kill credit.
public sealed record MiasmaCurse(Essence Effect, string Element, int Power, int Remaining, long SpreadAt, int? Source, bool Magic);

public static partial class Sim
{
    internal static void TickMiasma(Game g, Actor carrier, BodyClock clock)
    {
        foreach (var curse in clock.Miasmas.ToArray())
        {
            // A fresh infection cannot continue spreading in the same world tick.
            if (curse.SpreadAt >= g.Turn || !clock.Miasmas.Remove(curse)) continue;
            var next = curse with { Remaining = curse.Remaining - 1 };
            if (next.Remaining > 0) clock.Miasmas.Add(next);
            StatusDefinitions.Miasma.Elapse(g, carrier, new("Miasma", next.Remaining, next));
            if (!carrier.Alive) return;
            if (next.Remaining == 0 && Ally(carrier))
                g.Log(Loc.T("Miasma.End", Who(g, carrier), Loc.Label(SharedEffects.Of(curse.Effect).Name)), LogTone.Recovery);
        }
        if (clock.Empty && carrier.BodyClock == clock) carrier.BodyClock = null;
    }

    static int SpellWard(Actor target, int slot, MiasmaCurse curse) =>
        curse.Magic && curse.Element != "magic" ? Resistance(target, slot, "magic") : 0;

    internal static void HarmCarrier(Game g, Actor carrier, MiasmaCurse curse, int divisor)
    {
        int slot = HitLocation(g, carrier);
        int damage = Scale(1 + curse.Power / divisor, SpellWard(carrier, slot, curse));
        WoundHit(g, Originator(g, curse.Source), carrier, slot, damage, curse.Element,
            WoundDefinitions.ForElement(curse.Element, curse.Power), SharedEffects.Of(curse.Effect).Name);
    }

    internal static void SpreadMiasma(Game g, Actor carrier, MiasmaCurse curse, int divisor)
    {
        if (curse.Remaining == 0 || curse.Power < divisor) return;
        var source = Originator(g, curse.Source);
        foreach (var recipient in MiasmaInfection.Nearby(g, carrier, curse.Effect, curse.Element).ToArray())
        {
            int power = curse.Power / divisor;
            if (!Applies(g, 100, Resistance(recipient, 1, curse.Element), SpellWard(recipient, 1, curse)) ||
                Auras.Repelled(recipient, power)) continue;
            if (ModHooks.Active) ModHooks.Effect(g, source, recipient, curse.Effect, ref power);
            if (power <= 0 || !recipient.Alive || MiasmaInfection.Infected(recipient, curse.Element)) continue;
            CreatureLore.Engage(g, source, recipient);
            if (source == g.Player && recipient != source && !recipient.Hostile && !recipient.Companion)
                Provoke(g, recipient);
            MiasmaInfection.Infect(g, recipient, curse with { Power = power, SpreadAt = g.Turn });
        }
    }
}
