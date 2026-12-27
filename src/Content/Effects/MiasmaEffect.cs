namespace Resanagia;

// Each element has its own infection. Descendants inherit the remaining actions of the
// first host and retain its attacker for experience, crime and kill credit.
public sealed record MiasmaCurse(Essence Effect, string Element, int Power, int Remaining, long SpreadAt, int? Source, bool Magic);

public sealed class Effect_Miasma : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        if (SharedEffects.TryResolve(Id, out var effect))
            Seed(game, target, effect, SharedEffects.Of(effect).Element, power, source, magic);
    }

    internal static bool Infected(Actor target, string element) =>
        target.BodyClock?.Miasmas.Exists(m => m.Element == element) == true;

    internal static void Seed(Game g, Actor target, Essence effect, string element, int power, Actor? source, bool magic)
    {
        if (Infected(target, element) || Traits.Blocks(target, effect)) return;
        power = Math.Max(1, power);
        Infect(g, target, new(effect, element, power, StatusDefinitions.Miasma.Duration(power), -1, source?.Id, magic));
    }

    internal static void Infect(Game g, Actor target, MiasmaCurse curse)
    {
        (target.BodyClock ??= new()).Miasmas.Add(curse);
        StatusDefinitions.Miasma.Begin(g, target, new("Miasma", curse.Remaining, curse));
        if (Sim.Witnessed(g, null, target))
            g.Log(Loc.T("Miasma.Begin", target == g.Player ? Loc.T("Text.SimCombat.Who.01") : target.DisplayName(g),
                Loc.Label(curse.Element) + Loc.Label(Flora.Label(Essence.Miasma))),
                target == g.Player || target.Companion ? LogTone.Danger : LogTone.Normal);
    }

    internal static IEnumerable<Actor> Nearby(Game g, Actor carrier, Essence effect, string element)
    {
        int radius = StatusDefinitions.Miasma.SpreadRadius;
        if (radius <= 0) yield break;
        foreach (var a in g.Actors.Append(g.Player))
        {
            if (!a.Alive || a == carrier || a.Distance(carrier) > radius || a.Z != carrier.Z ||
                Infected(a, element) || Traits.Blocks(a, effect)) continue;
            if (Sim.Clear(g, carrier.X, carrier.Y, a.X, a.Y, carrier.Z)) yield return a;
        }
    }
}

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
        foreach (var recipient in Effect_Miasma.Nearby(g, carrier, curse.Effect, curse.Element).ToArray())
        {
            int power = curse.Power / divisor;
            if (!Applies(g, 100, Resistance(recipient, 1, curse.Element), SpellWard(recipient, 1, curse)) ||
                Auras.Repelled(recipient, power)) continue;
            if (ModHooks.Active) ModHooks.Effect(g, source, recipient, curse.Effect, ref power);
            if (power <= 0 || !recipient.Alive || Effect_Miasma.Infected(recipient, curse.Element)) continue;
            CreatureLore.Engage(g, source, recipient);
            if (source == g.Player && recipient != source && !recipient.Hostile && !recipient.Companion)
                Provoke(g, recipient);
            Effect_Miasma.Infect(g, recipient, curse with { Power = power, SpreadAt = g.Turn });
        }
    }
}

internal sealed class MiasmaDamage(int divisor) : StatusComponent
{
    public override void OnTimeElapsed(Game g, Actor carrier, StatusContext state) =>
        Sim.HarmCarrier(g, carrier, state.Infection!, divisor);
}

internal sealed class MiasmaSpread(int divisor) : StatusComponent
{
    public override void OnTimeElapsed(Game g, Actor carrier, StatusContext state) =>
        Sim.SpreadMiasma(g, carrier, state.Infection!, divisor);
}
