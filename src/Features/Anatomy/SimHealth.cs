namespace Resanagia;

public sealed class Wound
{
    public int Slot, Loss;
    public int? InflictedBy;
    public string Id = "Bruise", Source = "";
    public long Turn;
    public bool Permanent, Staunched, Resisted;
    public int Healing, Deterioration, RegenBoost;
    internal WoundRule Rule => WoundDefinitions.Get(Id);
    [System.Text.Json.Serialization.JsonIgnore]
    public string Name { get => Rule.Label; set => Id = WoundDefinitions.Get(value).Id; }
    public bool Bleeding => !Staunched && Loss > 0 && Rule.Bleeding > 0;
    public int Pain => WoundRule.Scale(Loss, Rule.Pain * 100 / Rule.PartDamage);
}

public readonly record struct PoisonDose(int? Source, int Amount);

public partial class Actor
{
    public List<Wound> Wounds = [];
    public Dictionary<string, int> Innate = [];
    public List<string> Mutations = [];
    public int MutationSpeed, Regen, RegenReserve;
    public int Burning, BurnSlot, Dizziness, Confusion, NervePoison, Protection;
    public int Onset, Drowsy;
    public int? IgnitedBy;
    public List<PoisonDose>? Toxins, LatentToxins;
    public int HiddenPoison => LatentToxins?.Sum(d => d.Amount) ?? 0;
    [System.Text.Json.Serialization.JsonIgnore]
    public int Poison
    {
        get => Toxins?.Sum(d => d.Amount) ?? 0;
        set => Toxins = value > 0 ? [new(null, value)] : null;
    }
    // Only directed treatment (a healing spell, scroll or temple) has a selection.
    internal int CareSlot = -1;
    internal Wound? CareWound;
}

public static partial class Sim
{
    public static bool Immobilized(Actor a) => a.Unconscious || a.NervePoison > 0 || StatusDefinitions.BlocksActions(a);
    public static int SpeedModifier(Actor a) => a.MutationSpeed - (a.Dizziness > 0 ? 10 : 0) - (a.Drowsy > 0 ? 20 : 0);

    static Actor? Originator(Game g, int? id) => id == null ? null :
        id == g.Player.Id ? g.Player : g.Actors.Find(a => a.Id == id);

    static void Injury(Game g, Actor a, int slot, int dealt, WoundRule rule, string source, Wound? continuing, Actor? attacker, bool resisted)
    {
        if (continuing != null) { continuing.Loss += dealt; return; }
        var wound = new Wound
        {
            Slot = slot, Loss = dealt, Id = rule.Id, Source = source, Turn = g.Turn, InflictedBy = attacker?.Id,
            Resisted = resisted, Staunched = !a.HasBlood
        };
        a.Wounds.Add(wound);
        if (Ally(a) && wound.Bleeding && CanBleed(a))
            g.Log(Loc.T("Log.SimHealth.Injury.01", Who(g, a), Loc.Label(BodyPart(a, slot))), LogTone.Danger);
    }

    static void Treat(Actor a, int slot, int amount, bool natural, Wound? selected = null)
    {
        if (AnatomyRules.Missing(a, slot)) return;
        int missing = a.MaxHp[slot] - a.Hp[slot];
        if (missing <= 0) return;
        int accounted = 0, restored = 0;
        foreach (var injury in a.Wounds)
        {
            if (injury.Slot != slot) continue;
            accounted += injury.Loss;
            if (natural && injury.Permanent || selected != null && injury != selected) continue;
            int healed = Math.Min(injury.Loss, amount - restored);
            injury.Loss -= healed;
            restored += healed;
            if (restored == amount) break;
        }
        // A maximum HP change or an external HP adjustment can also leave a deficit.
        if (selected == null && accounted < missing) restored += Math.Min(missing - accounted, amount - restored);
        a.Hp[slot] += Math.Min(missing, restored);
        if (restored > 0) a.Wounds.RemoveAll(w => w.Loss == 0);
    }

    // Every injured part gets its own budget. Share it across wounds, including
    // frostbite, redistributing any excess from small wounds to deeper ones.
    static void MendWounds(Actor a, int slot, int amount)
    {
        if (AnatomyRules.Missing(a, slot)) return;
        int restored = Math.Min(amount, a.MaxHp[slot] - a.Hp[slot]);
        if (restored <= 0) return;
        a.Hp[slot] += restored;
        if (a.Wounds.Count == 0) return;
        var wounds = a.Wounds.Where(w => w.Slot == slot && w.Loss > 0).OrderBy(w => w.Loss).ToArray();
        for (int i = 0; i < wounds.Length; i++)
        {
            int share = Math.Min(wounds[i].Loss, restored / (wounds.Length - i));
            wounds[i].Loss -= share;
            restored -= share;
        }
        a.Wounds.RemoveAll(w => w.Loss == 0);
    }

    // A splash or a touch spell has no weapon hit roll. Prefer an exposed
    // injury. An actual strike supplies its own slot, even if it severed a limb.
    internal static int HealingContact(Game g, Actor a)
    {
        int slot = AnatomyRules.Urgent(a).FirstOrDefault(i =>
            !AnatomyRules.Missing(a, i) && AnatomyRules.Surface(a, i) == i, -1);
        return slot >= 0 ? slot : HitLocation(g, a);
    }

    public static void Heal(Game g, Actor a, int amount, Actor? source = null) =>
        Heal(g, a, amount, source, null);

    internal static void Heal(Game g, Actor a, int amount, Actor? source, int? contactSlot)
    {
        if (!a.Alive || amount <= 0) return;
        if (contactSlot is int slot)
        {
            RestoreVitality(a, amount * 2);
            MendWounds(a, slot, amount);
        }
        else Heal(a, amount);
    }

    internal static void Heal(Actor a, int amount)
    {
        if (!a.Alive || amount <= 0) return;
        RestoreVitality(a, amount * 2);
        var selected = a.CareWound;
        int slot = a.CareSlot;
        a.CareWound = null;
        a.CareSlot = -1;
        if (selected != null) Treat(a, selected.Slot, amount * 3, false, selected);
        else if (slot >= 0) Treat(a, slot, amount * 2, false);
        else for (int i = 0; i < a.Hp.Length; i++) MendWounds(a, i, amount);
    }

    internal static void NaturalHeal(Actor a)
    {
        if (!a.Alive || a.BodyClock?.Still > 0) return;
        a.RegenReserve += Math.Clamp(100 + a.Regen + Society.Bonus(a, "Regeneration") * 10, 0, 500);
        int amount = a.RegenReserve / 100;
        a.RegenReserve %= 100;
        RestoreVitality(a, amount * 2);
        if (amount > 0) HealNaturally(a, amount);
    }

    // Resolve doses in order. Curing one poison must not transfer its source to another dose.
    internal static bool AddPoison(Game g, Actor a, int amount, Actor? source = null, bool delayed = false)
    {
        if (amount <= 0 || !a.Alive) return false;
        var poison = StatusDefinitions.Poison;
        if (!delayed) return poison.Apply(g, a, amount, source?.Id);
        if (poison.Blocked(a)) return false;
        if (a.Onset == 0) a.Onset = poison.OnsetTurns;
        QueueDose(ref a.LatentToxins, Math.Min(poison.Duration(amount), int.MaxValue - a.HiddenPoison), source?.Id);
        return true;
    }

    internal static void QueueDose(ref List<PoisonDose>? queue, int amount, int? sourceID)
    {
        if (amount <= 0) return;
        var doses = queue ??= [];
        if (doses.Count > 0 && doses[^1].Source == sourceID)
            doses[^1] = new(sourceID, doses[^1].Amount + amount);
        else doses.Add(new(sourceID, amount));
    }

    internal static void ActivatePoison(Game g, Actor a)
    {
        var doses = a.LatentToxins;
        a.LatentToxins = null;
        a.Onset = 0;
        if (doses != null)
            foreach (var dose in doses)
                StatusDefinitions.Poison.ApplyDuration(g, a, dose.Amount, dose.Source);
    }

    internal static int RemovePoison(ref List<PoisonDose>? doses, int power)
    {
        while (power > 0 && doses is { Count: > 0 })
        {
            var dose = doses[0];
            int removed = Math.Min(dose.Amount, power);
            power -= removed;
            if (removed == dose.Amount) doses.RemoveAt(0);
            else doses[0] = new(dose.Source, dose.Amount - removed);
        }
        if (doses is { Count: 0 }) doses = null;
        return power;
    }

    public static void Detox(Game g, Actor a, int power)
    {
        if (power <= 0) return;
        int active = Math.Min(a.Poison, power);
        StatusDefinitions.Poison.Shorten(g, a, active);
        power -= active;
        int nerve = Math.Min(a.NervePoison, power);
        a.NervePoison -= nerve;
        RemovePoison(ref a.LatentToxins, power - nerve);
        if (a.HiddenPoison == 0) a.Onset = 0;
    }

    public static void Ward(Actor a, int turns) => a.Protection = Math.Max(a.Protection, turns);

    public static void Drink(Game g, Item item, Actor? drinker = null)
    {
        var p = drinker ?? g.Player;
        if (!p.Alive) return;
        if (item.Formula is { Spell: false } potion)
        {
            Discipline.Apply(g, p, potion, Discipline.Bonus(item));
            return;
        }
        switch (item.Effect)
        {
            case "water": Extinguish(g, p); break;
            case "venom":
                if (Applies(g, 100, Resistance(p, 1, "poison"))) AddPoison(g, p, Math.Max(3, item.EffectivePower));
                break;
            default:
            {
                if (PotionMixing.FixedIngredient(item.Effect) == null) return;
                using var impact = new ItemGuard.Impact(g);
                int slot = CommonEffects.InternalPart(g, p);
                foreach (var dose in PotionMixing.FixedDoses(item))
                    if (p.Alive) PotionMixing.Apply(g, p, dose, p, slot);
                break;
            }
        }
    }

    public static void Extinguish(Game g, Actor a)
    {
        if (a.Burning == 0) return;
        a.Burning = 0;
        a.IgnitedBy = null;
        if (Ally(a)) g.Log(Loc.T("Log.SimHealth.Extinguish.01", Who(g, a)));
    }

    public static void Mutate(Game g, Actor a)
    {
        if (Traits.Blocks(a, Essence.Mutation)) return;
        if (!a.Alive) return;
        var options = ElementData.Mutations.Values.Where(m => !a.Mutations.Contains(m.Name)).ToArray();
        if (options.Length == 0) return;
        var m = g.Pick(options);
        int change = m.Amount;
        switch (m.Kind)
        {
            case Change.HP:
                for (int i = 0; i < a.Hp.Length; i++)
                {
                    if (m.Slot >= 0 && m.Slot != i) continue;
                    // Keep existing wound sizes and never kill the subject by reducing a maximum.
                    int delta = Math.Max(change, Math.Min(0, 1 - a.Hp[i]));
                    a.MaxHp[i] += delta;
                    if (a.Hp[i] > 0) a.Hp[i] += delta;
                }
                break;
            case Change.MP:
                int before = a.MaxMp, current = a.Mp;
                a.MutationMana += change;
                Stats.Refresh(a);
                a.Mp = Math.Clamp(current + a.MaxMp - before, 0, a.MaxMp);
                break;
            case Change.AttackDiceBonus: a.AttackDiceBonus += change; break;
            case Change.AttackDamageBonus: a.AttackDamageBonus += change; break;
            case Change.PartsDefenceValue: a.PartsDefenceValue += change; break;
            case Change.DefenceValue: a.DefenceValue += change; break;
            case Change.Speed: a.MutationSpeed += change; break;
            case Change.AccuracyValue: a.AccuracyValue += change; break;
            case Change.DodgeValue: a.DodgeValue += change; break;
            case Change.Regen: a.Regen += change; break;
            case Change.Resist: a.Innate[m.Element] = a.Innate.GetValueOrDefault(m.Element) + change; break;
            case Change.Ability: Stats.Mutate(a, m.Target, change); break;
        }
        SyncVitality(a);
        a.Mutations.Add(m.Name);
        if (Ally(a)) g.Log(Loc.T("Log.SimHealth.Mutate.01", Who(g, a), m.Name) + (CreatureLore.Certain(g, a) ? m.Effect(a) : ""));
    }

    static void Ailments(Game g, Actor a)
    {
        if (OrganDeath(g, a)) return;
        if (a.WetTurns > 0) StatusDefinitions.Wet.Tick(g, a);
        StatusDefinitions.Tick(g, a);
        if (!a.Alive) return;
        if (a.MindLimb > 0) a.MindLimb--;
        if (AnatomyRules.LossPerTurn(a) is > 0 and var loss)
        {
            if (a.HasVitality)
            {
                // The alternative path uses Harm, which applies this itself.
                loss = g.IncomingDamage(a, loss);
                a.VitalLoss += loss;
                SyncVitality(a);
                if (OrganDeath(g, a)) return;
            }
            else Harm(g, Originator(g, a.OrganSource), a, 1, loss, Loc.Text("Runtime.SimHealth.Ailments.01"), impact: false);
            if (!a.Alive) return;
        }
        BodyEffects.Tick(g, a);
        if (!a.Alive) return;
        ExtraEffects.Tick(g, a);
        if (a.Alive && ComponentSystem.Has(ComponentEvent.ActorTick))
            ComponentSystem.Fire(new(g, ComponentEvent.ActorTick, a));
        Traits.Tick(g, a);
        if (!a.Alive) return;
        if (a.Silenced > 0) a.Silenced--;
        if (a.Protection > 0 && --a.Protection == 0 && Ally(a)) g.Log(Loc.T("Log.SimHealth.Ailments.02", Who(g, a)));
        WoundTick(g, a);
        if (!a.Alive) return;
        RecoverConsciousness(g, a);
        if (a.Dizziness > 0) a.Dizziness--;
        if (a.Confusion > 0) a.Confusion--;
        if (a.Blind > 0) StatusDefinitions.Blind.Tick(g, a);
        if (a.Drowsy > 0) a.Drowsy--;
        TickCharm(g, a);
        if (a.NervePoison > 0) a.NervePoison--;
        if (a.Onset > 0 && --a.Onset == 0)
        {
            if (Ally(a)) g.Log(Loc.T("Log.SimHealth.Ailments.03", Who(g, a)));
            ActivatePoison(g, a);
        }
        if (a.Burning > 0)
        {
            var t = g.At(a.X, a.Y, a.Z);
            if (t.Aquatic || t.Terrain is Terrain.Oasis or Terrain.Water or Terrain.Sea)
                Extinguish(g, a);
            else
            {
                var (x, y, z) = (a.X, a.Y, a.Z);
                a.Burning--;
                Harm(g, Originator(g, a.IgnitedBy), a, a.BurnSlot, 2, Loc.Text("Runtime.SimHealth.Ailments.02"), "fire", impact: false);
                if (a.Burning == 0) a.IgnitedBy = null;
                if (t.Rope != null) FlameContact(g, x, y, z);
            }
        }
        if (!a.Alive) return;
        if (g.Clouds.Count > 0) BreatheClouds(g, a);
    }

    public static string Statuses(Actor a, bool includeVitals = true) => Statuses(null, a, includeVitals);

    internal static string Statuses(Game? g, Actor a, bool includeVitals = true)
    {
        List<string> text = [];
        if (MartialArts.Guarding(a)) text.Add(Loc.T("ArtsUI.Guarding", a.GuardTurns));
        if (a.DivineWrath > 0) text.Add(Loc.T("Faith.Wrath", a.DivineWrath));
        if (a.Poison > 0) text.Add($"{StatusDefinitions.Poison.Label} {a.Poison}");
        if (a.Blind > 0) text.Add(Loc.T("Blind.Status", a.Blind));
        if (a.TimedStatuses != null)
            foreach (var (id, turns) in a.TimedStatuses) text.Add($"{StatusDefinitions.Of(id).Label} {turns}");
        if (includeVitals && AnatomyRules.Failing(a)) text.Add(Loc.T("Text.SimHealth.Statuses.01", AnatomyRules.LossPerTurn(g, a)));
        if (a.MindLimb > 0) text.Add(Loc.T("Text.SimHealth.Statuses.02", a.MindLimb));
        if (AnatomyRules.Sight(a) == 1) text.Add(Loc.T("Text.SimHealth.Statuses.03"));
        Perception.Status(a, text);
        if (ExtraEffects.Status(a) is { Length: > 0 } extra) text.Add(extra);
        if (a.Silenced > 0) text.Add(Loc.T("Text.SimHealth.Statuses.04", a.Silenced));
        if (BodyEffects.Status(a) is { Length: > 0 } state) text.Add(state);
        if (a.Burning > 0) text.Add(Loc.T("Text.SimHealth.Statuses.05") + a.Burning);
        if (a.WetTurns > 0) text.Add(Loc.T("Wound.Wet", a.WetTurns));
        if (a.Pain > 0) text.Add(Loc.T("Wound.Pain", a.Pain, a.PainLimit));
        if ((a.OpenStumps != 0 || a.Wounds.Any(w => w.Bleeding)) && CanBleed(a)) text.Add(Loc.T("Text.SimHealth.Statuses.06"));
        if (a.Wounds.Any(w => w.Permanent)) text.Add(Loc.T("Text.SimHealth.Statuses.07"));
        if (a.Dizziness > 0) text.Add(Loc.T("Text.SimHealth.Statuses.08") + a.Dizziness);
        if (a.Confusion > 0) text.Add(Loc.T("Text.SimHealth.Statuses.09") + a.Confusion);
        if (a.Drowsy > 0) text.Add(Loc.T("Text.SimHealth.Statuses.10") + a.Drowsy);
        if (a.CharmTurns > 0) text.Add(Loc.T("Charm.Status", a.CharmTurns));
        if (a.NervePoison > 0) text.Add(Loc.T("Text.SimHealth.Statuses.12") + a.NervePoison);
        if (includeVitals && a.Unconscious) text.Insert(0, Loc.T("Text.SimHealth.Statuses.13"));
        if (a.Protection > 0) text.Add(Loc.T("Text.SimHealth.Statuses.15") + a.Protection);
        return string.Join(" ", text);
    }

    public static string HealthSummary(Actor a)
    {
        var wards = ElementData.Names.Select(e => (Name: e, Value: Resistance(a, -1, e)))
            .Where(p => p.Value != 0).Select(p => $"{Loc.Label(p.Name)}{p.Value:+0;-0;0}").ToArray();
        return Loc.T("Text.SimHealth.HealthSummary.01") + (wards.Length == 0 ? Loc.T("Text.SimHealth.HealthSummary.02") : string.Join("  ", wards))
            + Loc.T("Text.SimHealth.HealthSummary.03", a.Wounds.Count, a.Mutations.Count);
    }
}
