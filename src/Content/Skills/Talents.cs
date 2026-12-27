namespace Resanagia;

// Spell names stay separate from action names and weapon base IDs. Reading a
// higher-rank book replaces the formula, never the practice invested in it.
internal enum Talent { Unarmed, Evasion, Negotiation, Taming, Foraging, Mixing, Subdue, Swimming, Breakfall, Cooking, WeaponSmith, ArmorSmith, Alchemy, Toolmaking, Binding, Farming, Felling, Mining, Detection, Reading, Theft }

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

    public static void TrainSpell(Game g, Actor a, string name)
    {
        SkillDefinitions.Spell(a, name).Practice(g, a);
        Stats.Gain(g, a, Stat.Intellect, name == "identify" ? 7 : 3);
        Stats.Gain(g, a, Stat.Magic, 5);
    }

    public static int SpellBonus(Actor a, string name) => SpellBonus(a, SkillDefinitions.Spell(a, name));
    public static int SpellBonus(Actor a, SkillDefinition skill) =>
        (skill.Level(a) - 1) / 2 + Stats.Delta(a, Stat.Magic) / 2 + Society.Bonus(a, "Magic");

    public static int Power(Actor a, string name, int rank) => Math.Max(1, rank + SpellBonus(a, name));

    public static int SpellChance(Actor a, string spell) => SpellChance(a, SkillDefinitions.Spell(a, spell));
    public static int SpellChance(Actor a, SkillDefinition skill) =>
        Math.Clamp(88 + 2 * Stats.Delta(a, Stat.Intellect) + skill.Level(a) - 1 - (a.Confusion > 0 ? 25 : 0), 35, 100) * Sim.PainPercent(a) / 100;

    // Validate the target and compute power before this point. A genuine attempt
    // consumes its action and resource even when the attack misses.
    public static bool AimSpell(Game g, Actor caster, string name, bool witnessed = true)
    {
        int chance = SpellChance(caster, name);
        bool hit = chance == 100 || g.Roll(100) < chance;
        TrainSpell(g, caster, name);
        if (!hit && witnessed) g.Log(Loc.T("Log.Talents.AimSpell.01", Loc.Label(name)));
        return hit;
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
