namespace Resanagia;

// The carrier keeps the original attacker for deaths, crime and quest credit.
public sealed record MiasmaCurse(Essence Effect, int Power, int Remaining, long LastTick, int? Source, bool Magic);

public sealed class Effect_Miasma : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        if (target.BodyClock?.Miasma != null || !SharedEffects.TryResolve(Id, out var effect)) return;
        power = Math.Clamp(power, 1, 35);
        Infect(game, target, new(effect, power, Math.Min(9, 3 + power / 3), game.Turn, source?.Id, magic));
    }

    internal static void Infect(Game g, Actor target, MiasmaCurse curse)
    {
        (target.BodyClock ??= new()).Miasma = curse;
        if (Sim.Witnessed(g, null, target))
            g.Log(Loc.T("Miasma.Begin", target == g.Player ? Loc.T("Text.SimCombat.Who.01") : target.DisplayName(g),
                Loc.Label(Flora.Label(curse.Effect))), target == g.Player || target.Companion ? LogTone.Danger : LogTone.Normal);
    }

    internal static IEnumerable<Actor> NearbyAllies(Game g, Actor carrier, Essence effect)
    {
        bool party = carrier == g.Player || carrier.Companion;
        foreach (var a in g.Actors.Append(g.Player))
        {
            if (!a.Alive || a == carrier || a.Z != carrier.Z || a.Distance(carrier) > 2 ||
                a.BodyClock?.Miasma != null || party != (a == g.Player || a.Companion) ||
                !party && a.Hostile != carrier.Hostile || Passives.Blocks(a, effect)) continue;
            if (Sim.Clear(g, carrier.X, carrier.Y, a.X, a.Y, carrier.Z)) yield return a;
        }
    }
}

public static partial class Sim
{
    internal static void TickMiasma(Game g, Actor carrier, BodyClock clock)
    {
        // The player and all NPCs metabolize in sequence. A newly infected actor
        // must not spread the same wave again until the next world turn.
        if (clock.Miasma is not { } curse || curse.LastTick >= g.Turn) return;
        var next = curse with { LastTick = g.Turn, Remaining = curse.Remaining - 1 };
        clock.Miasma = next.Remaining > 0 ? next : null;
        var source = Originator(g, curse.Source);
        var def = SharedEffects.Of(curse.Effect);
        int SpellWard(Actor a) => curse.Magic && def.Element != "魔法" ? Resistance(a, 1, "魔法") : 0;
        int hp = carrier.Hp[1];
        int damage = Scale(1 + curse.Power / 6, SpellWard(carrier));
        Harm(g, source, carrier, 1, damage, def.Name, def.Element, impact: false);
        if (!carrier.Alive) return;
        if (next.Remaining == 0)
        {
            if (Ally(carrier)) g.Log(Loc.T("Miasma.End", Who(g, carrier), Loc.Label(def.Name)), LogTone.Recovery);
            return;
        }
        if (carrier.Hp[1] >= hp || curse.Power < 2) return;

        // Draw one nearby ally without building a second list or touching the
        // movement RNG. The original deadline is shared by the whole outbreak.
        Actor? recipient = null;
        int count = 0;
        foreach (var ally in Effect_Miasma.NearbyAllies(g, carrier, curse.Effect))
            if (EffectRoll(g, ++count) == 0) recipient = ally;
        if (recipient == null || !Applies(g, 100, Resistance(recipient, 1, def.Element), SpellWard(recipient))) return;
        int power = curse.Power / 2;
        if (ModHooks.Active) ModHooks.Effect(g, source, recipient, curse.Effect, ref power);
        if (power <= 0 || !recipient.Alive || recipient.BodyClock?.Miasma != null) return;
        CreatureLore.Engage(g, source, recipient);
        if (source == g.Player && recipient != source && !recipient.Hostile && !recipient.Companion)
            Provoke(g, recipient);
        Effect_Miasma.Infect(g, recipient, next with { Power = Math.Min(power, 35) });
    }
}
