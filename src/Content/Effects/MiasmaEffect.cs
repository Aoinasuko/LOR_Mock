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
        if (Infected(target, element) || target.HasTrait("IsUndead")) return;
        power = Math.Clamp(power, 1, 35);
        Infect(g, target, new(effect, element, power, 3 + power / 3, -1, source?.Id, magic));
    }

    internal static void Infect(Game g, Actor target, MiasmaCurse curse)
    {
        (target.BodyClock ??= new()).Miasmas.Add(curse);
        if (Sim.Witnessed(g, null, target))
            g.Log(Loc.T("Miasma.Begin", target == g.Player ? Loc.T("Text.SimCombat.Who.01") : target.DisplayName(g),
                Loc.Label(curse.Element) + Loc.Label(Flora.Label(Essence.Miasma))),
                target == g.Player || target.Companion ? LogTone.Danger : LogTone.Normal);
    }

    internal static IEnumerable<Actor> Nearby(Game g, Actor carrier, Essence effect, string element)
    {
        foreach (var a in g.Actors.Append(g.Player))
        {
            if (!a.Alive || a == carrier || a.Distance(carrier) > 2 || a.Z != carrier.Z ||
                Infected(a, element) || a.HasTrait("IsUndead") || Traits.Blocks(a, effect)) continue;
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
            var source = Originator(g, curse.Source);
            var def = SharedEffects.Of(curse.Effect);
            int slot = HitLocation(g, carrier);
            int SpellWard(Actor a, int part) => curse.Magic && curse.Element != "magic" ? Resistance(a, part, "magic") : 0;
            int damage = Scale(1 + curse.Power / 6, SpellWard(carrier, slot));
            WoundHit(g, source, carrier, slot, damage, curse.Element, WoundDefinitions.ForElement(curse.Element, curse.Power), def.Name);
            if (!carrier.Alive) return;
            if (next.Remaining == 0)
            {
                if (Ally(carrier)) g.Log(Loc.T("Miasma.End", Who(g, carrier), Loc.Label(def.Name)), LogTone.Recovery);
                continue;
            }
            if (curse.Power < 2) continue;
            foreach (var recipient in Effect_Miasma.Nearby(g, carrier, curse.Effect, curse.Element).ToArray())
            {
                int power = curse.Power / 2;
                if (!Applies(g, 100, Resistance(recipient, 1, curse.Element), SpellWard(recipient, 1)) ||
                    Auras.Repelled(recipient, power)) continue;
                if (ModHooks.Active) ModHooks.Effect(g, source, recipient, curse.Effect, ref power);
                if (power <= 0 || !recipient.Alive || Effect_Miasma.Infected(recipient, curse.Element)) continue;
                CreatureLore.Engage(g, source, recipient);
                if (source == g.Player && recipient != source && !recipient.Hostile && !recipient.Companion)
                    Provoke(g, recipient);
                Effect_Miasma.Infect(g, recipient, next with { Power = Math.Min(power, 35), SpreadAt = g.Turn });
            }
        }
        if (clock.Empty && carrier.BodyClock == clock) carrier.BodyClock = null;
    }
}
