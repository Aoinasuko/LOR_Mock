namespace Resanagia;

// Keep temporary modifiers off the base stats. Level gains and equipment changes
// during a spell therefore survive both expiration and early purification.
public sealed class Aura
{
    public Essence Effect;
    public int Power, Remaining;
}

internal static class Auras
{
    static bool StatEffect(Essence id) => id is Essence.Hero or Essence.Frailty or
        Essence.Lucid or Essence.Dementia or Essence.EagleEye or Essence.Numbness;

    internal static bool Curse(Essence id) => id is Essence.Vulnerable or Essence.ElementScar or
        Essence.Frailty or Essence.Dementia or Essence.Numbness or Essence.Slow or Essence.Death or
        Essence.DeathSentence or Essence.Miasma or Essence.DeathClock or Essence.InstantDeath or
        Essence.Fever or Essence.StillBlood or Essence.Wither or Essence.ShockMiasma or
        Essence.PoisonMiasma or Essence.FireMiasma or Essence.FrostMiasma;

    internal static bool Timed(Essence id) => StatEffect(id) || id is Essence.Shield or Essence.Vulnerable or
        Essence.ElementShield or Essence.ElementScar or Essence.Slow or Essence.HolyVeil or Essence.HolyShield or Essence.Shutter;

    internal static int Power(Actor actor, Essence effect)
    {
        if (actor.BodyClock is { } clock)
            foreach (var entry in clock.Auras)
                if (entry.Effect == effect) return entry.Power;
        return 0;
    }

    internal static bool Has(Actor actor, Essence effect) => Power(actor, effect) > 0;

    internal static int Defense(Actor a) => a.BodyClock == null ? 0 :
        Power(a, Essence.Shield) - Power(a, Essence.Vulnerable) + 3 * Power(a, Essence.HolyShield);

    internal static int Resistance(Actor a) => a.BodyClock == null ? 0 :
        (Has(a, Essence.ElementShield) ? 5 : 0) - (Has(a, Essence.ElementScar) ? 5 : 0) +
        (Has(a, Essence.HolyShield) ? 10 : 0);

    internal static int Speed(Actor a) => Has(a, Essence.Slow) ? -30 : 0;

    internal static int Perception(Actor a) => Shift(a, Essence.EagleEye, Essence.Numbness);

    static int Shift(Actor a, Essence rising, Essence falling) =>
        (Power(a, rising) + 1) / 2 - (Power(a, falling) + 1) / 2;

    internal static int Attribute(Actor a, Stat stat) => a.BodyClock == null ? 0 : stat switch
    {
        Stat.Strength or Stat.Endurance => Shift(a, Essence.Hero, Essence.Frailty),
        Stat.Intellect or Stat.Magic => Shift(a, Essence.Lucid, Essence.Dementia),
        Stat.Dexterity => Perception(a),
        _ => 0
    };

    internal static void Grant(Actor a, Essence effect, int power)
    {
        var entries = (a.BodyClock ??= new()).Auras;
        var entry = entries.Find(e => e.Effect == effect);
        if (entry == null) entries.Add(entry = new() { Effect = effect });
        if (entry.Power > power) return;
        entry.Power = power;
        entry.Remaining = effect switch
        {
            Essence.HolyShield => 3 + Math.Min(3, power / 10),
            Essence.Shutter => 10,
            _ => 5 + 2 * power
        };
        if (StatEffect(effect)) Stats.Refresh(a);
    }

    internal static IEnumerable<Actor> Adjacent(Game g, Actor bearer) =>
        g.Actors.Prepend(g.Player).Where(a => a != bearer && a.Alive && a.Distance(bearer) <= 1 &&
            Sim.Clear(g, bearer.X, bearer.Y, a.X, a.Y, bearer.Z));

    internal static void StrikeAdjacent(Game g, Actor bearer, int power)
    {
        // Snapshot occupied squares before striking: a death can drop loot or spawn actors.
        foreach (var victim in Adjacent(g, bearer).ToArray())
        {
            if (!bearer.Alive) break;
            Flora.Apply(g, victim, Essence.Damage, power, bearer, true, element: "magic", wound: "Bruise",
                contactSlot: Sim.HitLocation(g, victim), reflectable: false);
        }
    }

    internal static void Tick(Actor a, BodyClock clock)
    {
        bool refresh = false;
        for (int i = clock.Auras.Count - 1; i >= 0; i--)
        {
            var entry = clock.Auras[i];
            if (--entry.Remaining > 0) continue;
            refresh |= StatEffect(entry.Effect);
            clock.Auras.RemoveAt(i);
        }
        if (refresh) Stats.Refresh(a);
    }

    internal static bool Repelled(Actor a, int power)
    {
        if (a.HasTrait("IsUndead")) return true;
        int ward = Power(a, Essence.HolyVeil);
        if (ward <= 0) return false;
        if (power > ward) a.BodyClock!.Auras.RemoveAll(x => x.Effect == Essence.HolyVeil);
        return true;
    }

    // Always lift at least one curse. Spare power can lift additional weaker curses.
    internal static void Purify(Actor a, int power)
    {
        if (a.BodyClock is not { } b) return;
        while (b.CurseCount > 0 && power > 0)
        {
            if (b.Doom > 0)
            {
                power -= Math.Max(1, b.DoomPower);
                b.Doom = b.DoomPower = 0;
                b.DoomSource = null;
            }
            else if (b.Miasmas.Count > 0)
            {
                var curse = b.Miasmas.MinBy(m => m.Power)!;
                power -= curse.Power;
                b.Miasmas.Remove(curse);
            }
            else if (b.Auras.Where(x => Curse(x.Effect)).MinBy(x => x.Power) is { } harm)
            {
                power -= harm.Power;
                b.Auras.Remove(harm);
                if (StatEffect(harm.Effect)) Stats.Refresh(a);
            }
            else if (b.Wither > 0)
            {
                power -= b.Wither;
                b.Wither = 0;
                Stats.Mutate(a, Stat.Strength, 5);
            }
            else if (b.Still > 0) { power -= b.Still; b.Still = 0; }
            else if (b.Fever > 0) { power -= b.Fever; b.Fever = 0; b.FeverSource = null; }
            else break;
        }
        if (b.Empty) a.BodyClock = null;
    }
}
