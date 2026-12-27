namespace Resanagia;

public partial class Actor
{
    public int PainOffset, BleedReserve;
    public ulong OpenStumps;
    public int? StumpSource;

    internal bool HasBlood => HasVitality && !HasTrait("Bloodless") && !HasTrait("IsUndead");

    public int PainLimit => Math.Max(1, Stats.Value(this, Stat.Endurance) * 3);

    public int Pain
    {
        get
        {
            if (HasTrait("Painless")) return 0;
            int total = PainOffset;
            foreach (var wound in Wounds) total += wound.Pain;
            return Math.Max(0, total);
        }
    }
}

public static partial class Sim
{
    internal static int PainPercent(Actor a)
    {
        int pain = a.Pain;
        return pain == 0 ? 100 : 100 - Math.Min(50, (50 * pain + a.PainLimit - 1) / a.PainLimit);
    }

    internal static void ChangePain(Actor a, int signedAmount)
    {
        int limit = a.PainLimit;
        a.PainOffset = a.HasTrait("Painless") ? 0 : Math.Clamp(a.PainOffset + signedAmount, -limit, limit);
    }

    internal static void Regenerate(Actor a, int slot, int power)
    {
        if (!a.Alive || slot < 0 || slot >= a.Hp.Length || power <= 0) return;
        a.OpenStumps &= ~(1UL << slot);
        if (a.OpenStumps == 0) a.StumpSource = null;
        if (a.Hp[slot] <= 0) return;
        foreach (var w in a.Wounds)
        {
            if (w.Slot != slot || w.Permanent) continue;
            w.Staunched = true;
            int amount = Math.Min(w.Loss, power);
            w.Loss -= amount;
            a.Hp[slot] = Math.Min(a.MaxHp[slot], a.Hp[slot] + amount);
            w.RegenBoost = Math.Max(w.RegenBoost, power * 20);
        }
        a.Wounds.RemoveAll(w => w.Loss <= 0);
    }

    internal static void RegenerateTrait(Game g, Actor a)
    {
        if (g.Turn % 3 != 0 || !a.Alive) return;
        RestoreVitality(a, 1);
        foreach (var w in a.Wounds)
        {
            if (w.Loss <= 0 || a.Hp[w.Slot] <= 0) continue;
            w.Loss--;
            a.Hp[w.Slot] = Math.Min(a.MaxHp[w.Slot], a.Hp[w.Slot] + 1);
        }
        a.Wounds.RemoveAll(w => w.Loss <= 0);
    }

    internal static int HealRate(Actor a, Wound w)
    {
        int rate = w.Rule.HealingRate(w.Loss, a.MaxHp[w.Slot]);
        if (a.HasTrait(w.Rule.Trait)) rate = Math.Max(100, rate * 2);
        bool resisted = w.Resisted || w.Id == "Frost" && Traits.Blocks(a, Essence.Frostbite);
        return (resisted ? Math.Max(10, rate) : rate) + w.RegenBoost;
    }

    static void HealNaturally(Actor a, int amount)
    {
        // Preserve unrecorded deficits from prayers or a change of maximum HP.
        Span<int> accounted = stackalloc int[a.Hp.Length];
        accounted.Clear();
        foreach (var w in a.Wounds)
        {
            int i = w.Slot;
            accounted[i] += w.Loss;
            if (w.Permanent || a.Hp[i] <= 0) continue;
            w.Healing += Math.Max(0, HealRate(a, w)) * amount;
            int recovered = Math.Min(w.Loss, w.Healing / 100);
            w.Healing %= 100;
            a.Hp[i] = Math.Min(a.MaxHp[i], a.Hp[i] + recovered);
            w.Loss -= recovered;
            accounted[i] -= recovered;
        }
        a.Wounds.RemoveAll(w => w.Loss <= 0);
        for (int i = 0; i < a.Hp.Length; i++)
            if (a.Hp[i] > 0)
                a.Hp[i] += Math.Clamp(a.MaxHp[i] - a.Hp[i] - accounted[i], 0, amount);
    }

    static bool CanBleed(Actor a) => a.HasBlood && a.Stone <= 0;

    internal static void StopBleeding(Actor a)
    {
        foreach (var wound in a.Wounds) wound.Staunched = true;
        a.OpenStumps = 0;
        a.StumpSource = null;
        a.BleedReserve = 0;
    }

    static void WoundTick(Game g, Actor a)
    {
        if (a.PainOffset != 0 && g.Turn % 3 == 0)
            ChangePain(a, -Math.Sign(a.PainOffset));
        if (a.Wounds.Count == 0 && a.OpenStumps == 0) { a.BleedReserve = 0; return; }

        int bleeding = System.Numerics.BitOperations.PopCount(a.OpenStumps) * 50;
        int? culprit = a.StumpSource;
        for (int i = a.Wounds.Count - 1; i >= 0; i--)
        {
            if (i >= a.Wounds.Count) continue;
            var w = a.Wounds[i];
            long age = g.Turn - w.Turn;
            if (age <= 0) continue;
            if (w.Bleeding)
            {
                bleeding += w.Rule.Bleeding * w.Loss;
                culprit ??= w.InflictedBy;
            }
            if (w.Permanent) continue;
            if (w.RegenBoost > 0 && age % 10 == 0) w.RegenBoost = Math.Max(0, w.RegenBoost - 5);
            if (age % Game.TurnsPerHour != 0) continue;
            // Only an unattended injury can set into a scar. A worsening wound
            // reuses its own record rather than creating another injury.
            if (w.Rule.ScarChance > 0 && Applies(g, w.Rule.ScarChance + (int)Math.Min(90, age / Game.TurnsPerHour - 1), 0))
            {
                w.Permanent = true;
                w.Staunched = true;
                if (Ally(a)) g.Log(Loc.T("Log.SimHealth.Injury.02", Who(g, a), Loc.Label(BodyPart(a, w.Slot))));
                continue;
            }
            w.Deterioration += Math.Max(0, -HealRate(a, w));
            if (w.Deterioration < 100) continue;
            int worsening = w.Deterioration / 100;
            w.Deterioration %= 100;
            Harm(g, Originator(g, w.InflictedBy), a, w.Slot, worsening, w.Source, continuing: w, impact: false);
            if (!a.Alive) return;
        }
        if (bleeding <= 0 || !CanBleed(a)) return;
        // Accumulate fractional blood loss. The percentage is per wound point per hour.
        a.BleedReserve += bleeding;
        int unit = 100 * Game.TurnsPerHour;
        if (a.BleedReserve < unit) return;
        a.VitalLoss += g.IncomingDamage(a, a.BleedReserve / unit);
        a.BleedReserve %= unit;
        SyncVitality(a);
        OrganDeath(g, a, Originator(g, culprit));
    }

    internal static void PoisonAction(Game g, Actor a)
    {
        if (!a.Alive || a.Toxins is not { Count: > 0 } doses) return;
        var source = Originator(g, doses[0].Source);
        int strength = 1 + (a.Poison - 1) / 4;
        RemovePoison(ref a.Toxins, 1);
        int slot = g.Roll(a.Hp.Length);
        if (a.Hp[slot] <= 0) slot = HitLocation(g, a);
        Harm(g, source, a, slot, strength, "poison", "poison", impact: false);
    }
}
