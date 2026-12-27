namespace Resanagia;

// Spell names stay separate from action names and weapon base IDs. Reading a
// higher-rank book replaces the formula, never the practice invested in it.
internal enum Talent { Unarmed, Evasion, Negotiation, Taming, Foraging, Mixing, Subdue, Swimming, Breakfall, Cooking, WeaponSmith, ArmorSmith, Alchemy, Toolmaking, Binding, Farming, Felling, Mining, Detection, Reading, Theft, LightArmor, HeavyArmor, Casting }

public partial class Actor
{
    public Dictionary<string, int> ActionUses = [];
    public Dictionary<string, int> SpellUses = [];
    public Dictionary<string, int>? TechniqueUses, SkillFractions;
}

internal static class Talents
{
    public static int Level(Actor a, Talent talent) => SkillDefinitions.Action(talent).Level(a);
    public static int SpellLevel(Actor a, string name) => SkillDefinitions.Spell(a, name).Level(a);
    public static void Train(Game g, Actor a, Talent talent) => SkillDefinitions.Action(talent).Practice(g, a);

    internal static void TrainSpell(Game g, Actor a, string name, bool fromItem = false)
    {
        if (!fromItem) Train(g, a, Talent.Casting);
        if (SkillDefinitions.HasSpell(name) || a.Schools?.ContainsKey(name) == true)
            SkillDefinitions.Spell(a, name).Practice(g, a);
        Stats.Gain(g, a, Stat.Intellect, name == "identify" ? 7 : 3);
        Stats.Gain(g, a, Stat.Magic, 5);
    }

    public static int SpellBonus(Actor a) =>
        2 * Level(a, Talent.Casting) + Stats.Value(a, Stat.Magic) / 3 + Society.Bonus(a, "Magic");

    public static int Power(Actor a, int basis) => Math.Max(1, basis + SpellBonus(a));

    // Use the hardest component of the original formula once for the whole cast.
    // Neither bonus power nor shape attenuation can change this threshold.
    internal static int Difficulty(Formula f) => f.Effects.Max(d => Difficulty(d.Power, d.Effect, d.OnHit));

    internal static int Difficulty(int power, Essence? effect, HitSpell? follow = null)
    {
        int value = power + (effect is { } id ? SharedEffects.Of(id).CastDifficulty : 0);
        return follow == null ? value : Math.Max(value, follow.Power + SharedEffects.Of(follow.Effect).CastDifficulty);
    }

    public static int SpellChance(Actor a, string spell) =>
        SpellChance(a, a.SpellRanks.GetValueOrDefault(spell, 1));

    internal static int SpellChance(Actor a, int difficulty)
    {
        int deficit = difficulty - Level(a, Talent.Casting) - 2 * Stats.Value(a, Stat.Intellect);
        int chance = deficit <= 0 ? 100 : deficit <= 30 ? 100 - (50 * deficit + 15) / 30 :
            deficit < 60 ? 50 - (45 * (deficit - 30) + 15) / 30 : 5;
        if (a.Confusion > 0) chance -= 25;
        return Math.Max(5, chance * Sim.PainPercent(a) / 100);
    }

    // Validate the target and snapshot strength before rolling or gaining experience.
    internal static bool AimSpell(Game g, Actor caster, string name, bool witnessed = true, int? difficulty = null)
    {
        int chance = difficulty is int value ? SpellChance(caster, value) : SpellChance(caster, name);
        bool success = chance == 100 || g.Roll(100) < chance;
        TrainSpell(g, caster, name);
        if (!success && witnessed) g.Log(Loc.T("Magic.Fizzle"));
        return success;
    }

    public static int Cost(Actor a, string name) => Faiths.Cost(a, name switch
    {
        "identify" => FixedFormulas.Template(name)?.Cost ?? 4,
        "light" => 2,
        Recall.Spell => 6,
        _ => a.Schools?.GetValueOrDefault(name)?.Cost ?? 4
    });

    public static int Rapport(Actor a) => Math.Max(-1, (Level(a, Talent.Negotiation) - 1 + Stats.Delta(a, Stat.Charisma)) / 3);
    public static int Discount(Actor a) => Math.Clamp(Level(a, Talent.Negotiation) - 1 + Stats.Delta(a, Stat.Charisma), 0, 20);
    public static int TameThreshold(Actor a) => a.Diet == Diet.Carnivore ? 35 : 18;
    public static int Taming(Actor a) => Level(a, Talent.Taming) - 1 + Stats.Delta(a, Stat.Charisma);
    public static int Harvest(Actor a) => Math.Max(-3, Level(a, Talent.Foraging) - 1 + Stats.Delta(a, Stat.Intellect) / 2);
    public static int Coating(Actor a) => (Level(a, Talent.Mixing) - 1 + Stats.Delta(a, Stat.Dexterity)) / 2;
    public static int Breath(Actor a) => Math.Max(5, Sim.MaxAir + (Level(a, Talent.Swimming) - 1) / 2 + Stats.Delta(a, Stat.Endurance) / 2);
    public static int Cushion(Actor a) => Math.Clamp((Level(a, Talent.Breakfall) - 1) * 3 + Stats.Delta(a, Stat.Dexterity) * 2, 0, 70);
    public static int InitialUnrest(Actor a) =>
        Math.Clamp(10 - (Level(a, Talent.Subdue) - 1 + 2 * Stats.Delta(a, Stat.Strength)) / 9, 0, 10);
}
