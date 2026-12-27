namespace Resanagia;

internal enum Stat { Strength, Endurance, Dexterity, Intellect, Magic, Charisma }

public partial class Actor
{
    // Values belong to this individual. An heir keeps their own training.
    public int[] Attributes = [10, 10, 10, 10, 10, 10];
    public int[] AttributeXp = new int[6];
    public int[]? GrowthRemainder;
    public int[]? MutationBonus;
    public int[]? HpAdjustments;
    public int MpAdjustment;
    public int HpRate = 100, MpRate = 100;
}

internal static class Stats
{
    public static readonly Stat[] All = Enum.GetValues<Stat>();
    public const int Threshold = 100;

    internal static string Label(Stat stat) => stat switch
    {
        Stat.Strength => Loc.T("UI.Stat.Strength"),
        Stat.Endurance => Loc.T("UI.Stat.Endurance"),
        Stat.Dexterity => Loc.T("UI.Stat.Dexterity"),
        Stat.Intellect => Loc.T("UI.Stat.Intellect"),
        Stat.Magic => Loc.T("UI.Stat.Magic"),
        Stat.Charisma => Loc.T("UI.Stat.Charisma"),
        _ => stat.ToString()
    };

    public static int Base(Actor a, Stat stat) => a.Attributes[(int)stat];
    public static int Xp(Actor a, Stat stat) => a.AttributeXp[(int)stat];
    public static int Mutation(Actor a, Stat stat) => a.MutationBonus?[(int)stat] ?? 0;
    internal static int Contribution(Item item, Stat stat, string name)
    {
        if (item.Durability <= 0) return 0;
        var bonus = ItemLevels.Attribute(item);
        int sum = stat == bonus.Stat ? bonus.Amount : 0;
        foreach (var effect in item.GearEffects)
            if (effect.Kind == AffixKind.Stat && effect.Target == name) sum += effect.Value;
        return sum;
    }

    public static int Equipment(Actor a, Stat stat)
    {
        if (a.Weapon == null && a.Armor == null && a.OtherGear.Count == 0) return 0;
        int sum = 0;
        string name = stat.ToString();
        foreach (var item in Gear.Equipped(a)) sum += Contribution(item, stat, name);
        return sum;
    }
    static int Raw(Actor a, Stat stat) => Base(a, stat) + Mutation(a, stat) + Equipment(a, stat) + Faiths.Attribute(a, stat) + Auras.Attribute(a, stat) +
        (a.Traits.Count == 0 ? 0 : Traits.Bonus(a, TraitKind.Stat, stat.ToString()));
    public static int Value(Actor a, Stat stat) => Math.Max(1, Raw(a, stat));
    public static int Delta(Actor a, Stat stat) => Value(a, stat) - 10;
    static int CombatBonus(Stat stat, int raw) => stat == Stat.Strength ? Math.Max(1, raw) / 6 : (Math.Max(1, raw) - 10) / 3;
    public static int Defense(Actor a) => CombatBonus(Stat.Endurance, Raw(a, Stat.Endurance));

    // Compare the same character with and without this item's attributes,
    // retaining rounding and stat floors. Never equip an item for a preview.
    internal static int CombatContribution(Actor a, Item item, Stat stat)
    {
        int gain = Contribution(item, stat, stat.ToString());
        if (gain == 0) return 0;
        int before = Raw(a, stat) - (Gear.Equipped(a).Contains(item) ? gain : 0);
        return CombatBonus(stat, before + gain) - CombatBonus(stat, before);
    }

    // Called only after the underlying body HP and MP have been assigned.
    public static void Initialize(Actor a, int[] values)
    {
        a.Attributes = (int[])values.Clone();
        a.MpAdjustment = 0;
        a.HpAdjustments = null;
        Refresh(a, true);
    }

    public static void Wild(Actor a)
    {
        // Preserve the anatomical HP and mana of individually defined wild species.
        a.Attributes[(int)Stat.Strength] = Math.Clamp(10 + (a.Attack - 7) / 2, 7, 16);
        a.Attributes[(int)Stat.Dexterity] = Math.Clamp(10 + (a.Speed - 100) / 15, 7, 13);
        a.Attributes[(int)Stat.Charisma] = a.Role == Role.Animal ? 8 : 6;
    }

    public static void Gain(Game g, Actor a, Stat stat, int xp)
    {
        if (!a.Alive || xp <= 0) return;
        if (a == g.Player)
        {
            xp = Difficulty.Experience(g, a, "Stat:" + stat, xp, true);
            if (xp <= 0) return;
        }
        int i = (int)stat;
        int rate = Traits.Bonus(a, TraitKind.Growth, stat.ToString());
        if (rate > 0)
        {
            // Keep fractional XP, so two single-point gains at 150% yield three.
            var rest = a.GrowthRemainder ??= new int[All.Length];
            long scaled = (long)xp * rate + rest[i];
            xp = (int)(scaled / 100);
            rest[i] = (int)(scaled % 100);
        }
        int sum = a.AttributeXp[i] + xp;
        a.AttributeXp[i] = sum % Threshold;
        if (sum < Threshold) return;
        a.Attributes[i] += sum / Threshold;
        if (stat is Stat.Endurance or Stat.Magic or Stat.Intellect) Refresh(a);
        if (a == g.Player || a.Companion)
            g.Log(Loc.T("Battle.Gain", a == g.Player ? Loc.T("Log.Stats.Gain.01") : a.DisplayName(g),
                Loc.Label(stat.ToString())), LogTone.Notice);
    }

    public static void Mutate(Actor a, Stat stat, int delta)
    {
        a.MutationBonus ??= new int[6];
        a.MutationBonus[(int)stat] += delta;
        Refresh(a);
    }

    // Subtract only the adjustment previously applied. This preserves body mutations,
    // including in cases where the minimum maximum-HP clamp was reached.
    public static void Refresh(Actor a, bool starting = false)
    {
        int endurance = Delta(a, Stat.Endurance);
        int hpRate = Math.Max(1, a.HpRate + a.TraitHpRate);
        if (a.VitalBase > 0)
        {
            int baseline = Math.Max(1, a.VitalBase + 3 * endurance);
            a.VitalMaximum = BodyDefinition.ScaleHp(baseline, hpRate);
            if (a.EliteHealth) a.VitalMaximum = BodyDefinition.ScaleHp(a.VitalMaximum, 150);
        }
        var prior = a.HpAdjustments ??= new int[a.Hp.Length];
        for (int i = 0; i < a.Hp.Length; i++)
        {
            int anatomy = a.MaxHp[i] - prior[i];
            int max;
            if (a.PartHpRates is { } rates)
            {
                // Use the final body budget once, even for a creature with no
                // consciousness gauge. Keep permanent local changes separate.
                int mutation = anatomy - BodyDefinition.ScaleHp(a.VitalBase, rates[i]);
                max = Math.Max(1, BodyDefinition.ScaleHp(a.VitalMaximum, rates[i]) + mutation);
            }
            else
            {
                // Actors created directly by a DLL can supply absolute HP
                // values without a BodyDef.
                int health = i == 1 ? endurance * 2 : i == 0 ? endurance : endurance / 2;
                max = BodyDefinition.ScaleHp(Math.Max(1, anatomy + health), hpRate);
                if (a.EliteHealth) max = BodyDefinition.ScaleHp(max, 150);
            }
            int missing = a.MaxHp[i] - a.Hp[i];
            // Wounds can exceed the reduced maximum. Keep their full severity
            // so swapping equipment at 1 HP cannot heal the wearer.
            int injured = 0;
            foreach (var wound in a.Wounds)
                if (wound.Slot == i) injured += wound.Loss;
            int floor = a.Hp[i] > 0 ? 1 : 0;
            a.Hp[i] = floor == 0 ? 0 : starting ? max : Math.Clamp(max - Math.Max(missing, injured), floor, max);
            prior[i] = max - anatomy;
            a.MaxHp[i] = max;
        }
        Sim.SyncVitality(a);
        int baseMana = a.MaxMp - a.MpAdjustment;
        a.MaxMp = Math.Max(0, ((baseMana + 2 * Delta(a, Stat.Magic) + Delta(a, Stat.Intellect)) * a.MpRate + 50) / 100
            + Society.Bonus(a, "Mana"));
        a.MpAdjustment = a.MaxMp - baseMana;
        a.Mp = starting ? a.MaxMp : Math.Min(a.MaxMp, a.Mp);
    }
}
