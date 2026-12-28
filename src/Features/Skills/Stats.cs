namespace Resanagia;

internal enum Stat { Strength, Endurance, Dexterity, Intelligence, Magical, Charisma }

public partial class Actor
{
    // Values belong to this individual. An heir keeps their own training.
    public int[] Attributes = [10, 10, 10, 10, 10, 10];
    public int[]? MutationBonus;
    public int[]? HpAdjustments;
    public int MutationMana;
    public int HpRate = 100, MpRate = 100;
}

internal static class Stats
{
    public static readonly Stat[] All = Enum.GetValues<Stat>();
    public static readonly string[] Keys = All.Select(stat => $"Status:{stat}").ToArray();
    internal const int BaseHealth = 95, BaseMana = 20;

    internal static string Label(Stat stat) => stat switch
    {
        Stat.Strength => Loc.T("UI.Stat.Strength"),
        Stat.Endurance => Loc.T("UI.Stat.Endurance"),
        Stat.Dexterity => Loc.T("UI.Stat.Dexterity"),
        Stat.Intelligence => Loc.T("UI.Stat.Intellect"),
        Stat.Magical => Loc.T("UI.Stat.Magic"),
        Stat.Charisma => Loc.T("UI.Stat.Charisma"),
        _ => stat.ToString()
    };

    public static int Base(Actor a, Stat stat) => a.Attributes[(int)stat] + (a.SkillExperience?.GetValueOrDefault(Keys[(int)stat]) ?? 0) / SkillDefinition.Threshold;
    public static int Xp(Actor a, Stat stat) => SkillDefinitions.Status(stat).ProgressPoints(a);
    public static int Mutation(Actor a, Stat stat) => a.MutationBonus?[(int)stat] ?? 0;
    internal static int Contribution(Item item, Stat stat)
    {
        if (item.Durability <= 0) return 0;
        var bonus = ItemLevels.Attribute(item);
        return (stat == bonus.Stat ? bonus.Amount : 0) + Gear.SkillBonus(item, Keys[(int)stat]);
    }

    public static int Equipment(Actor a, Stat stat)
    {
        if (a.Weapon == null && a.Armor == null && a.OtherGear.Count == 0) return 0;
        int sum = 0;
        foreach (var item in Gear.Equipped(a)) sum += Contribution(item, stat);
        return sum;
    }
    static int Raw(Actor a, Stat stat) => Base(a, stat) + Mutation(a, stat) + Equipment(a, stat) + Faiths.Skill(a, Keys[(int)stat]) + Auras.Attribute(a, stat) +
        (a.Traits.Count == 0 ? 0 : Traits.Bonus(a, TraitKind.Stat, stat.ToString()));
    public static int Value(Actor a, Stat stat) => Math.Max(1, Raw(a, stat));
    public static int Delta(Actor a, Stat stat) => Value(a, stat) - 10;
    static int EnduranceDefense(int raw) => (Math.Max(1, raw) - 10) / 3;
    public static int Defense(Actor a) => EnduranceDefense(Raw(a, Stat.Endurance));

    // Compare the same character with and without this item's attributes,
    // retaining rounding and stat floors. Never equip an item for a preview.
    internal static int DefenseContribution(Actor a, Item item)
    {
        const Stat stat = Stat.Endurance;
        int gain = Contribution(item, stat);
        if (gain == 0) return 0;
        int before = Raw(a, stat) - (Gear.Equipped(a).Contains(item) ? gain : 0);
        return EnduranceDefense(before + gain) - EnduranceDefense(before);
    }

    // The body supplies part proportions, never a separate HP or MP budget.
    public static void Initialize(Actor a, int[] values)
    {
        a.Attributes = (int[])values.Clone();
        Refresh(a, true);
    }

    public static void Gain(Game g, Actor a, Stat stat, int xp) => SkillDefinitions.Status(stat).Gain(g, a, xp);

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
        if (a.PartHpRates != null)
        {
            int baseline = BaseHealth + 3 * endurance;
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
                int mutation = anatomy - BodyDefinition.ScaleHp(BaseHealth, rates[i]);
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
        int mana = BaseMana + 2 * Delta(a, Stat.Magical) + Delta(a, Stat.Intelligence);
        int racialMana = (int)Math.Round(mana * (double)a.MpRate / 100, MidpointRounding.AwayFromZero);
        a.MaxMp = Math.Max(0, racialMana + a.MutationMana + Society.Bonus(a, "Mana"));
        a.Mp = starting ? a.MaxMp : Math.Min(a.MaxMp, a.Mp);
    }
}
