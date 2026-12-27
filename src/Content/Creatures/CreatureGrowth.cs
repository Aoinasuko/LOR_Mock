namespace Resanagia;

public partial class Actor
{
    // Spawn ranks never count as earned experience or change an inherited training rate.
    public Dictionary<string, int>? StartingSkills;
    public bool EliteHealth;
    public int HistoryMagic, HistorySkill;
}

internal static class CreatureGrowth
{
    internal static int SkillStart(int rank, int extra) =>
        Math.Min(Society.MaxWeaponLevel, rank + ((rank + 6) * extra + 39) / 40);

    // Called once, after the individual's level, anatomy, job and gear have been chosen.
    internal static void Initialize(Game g, Actor a, CreatureDefinition type)
    {
        var job = ItemLevels.JobOf(a);
        int extra = Math.Max(0, a.Level - ItemLevels.BaseLevel(a, type));
        var species = type.NpcStats.Length == 0 ? type.InitialStats : type.NpcStats;
        for (int i = 0; i < a.Attributes.Length; i++)
        {
            int initial = species.Length == 0 ? a.Attributes[i] : species[i];
            initial = Math.Max(1, initial + Family.AncestryBonus(a, i));
            if (job?.Stats.Length > 0) initial = Math.Max(1, initial + job.Stats[i] - 10);
            a.Attributes[i] = initial + ((initial + 10) * extra + 50) / 100;
        }
        a.EliteHealth = ItemLevels.IsElite(a);
        Stats.Refresh(a, true);

        void SetRank(string key, int value)
        {
            var ranks = a.StartingSkills ??= [];
            ranks[key] = Math.Max(ranks.GetValueOrDefault(key), SkillStart(value, extra));
        }
        foreach (var (key, rank) in type.Proficiencies) SetRank(key, rank);
        if (job != null)
            foreach (var (key, rank) in job.Proficiencies) SetRank(key, rank);

        a.HistoryMagic = type.HistoryMagic + (job?.HistoryMagic ?? 0);
        a.HistorySkill = type.HistorySkill + (job?.HistorySkill ?? 0);
        if (a.Role == Role.Merchant && a.Facility == Facility.Magic) a.HistoryMagic = Math.Max(a.HistoryMagic, 3);
        if (a.UniqueNpcId != null && a.Role == Role.Resident) a.HistoryMagic = a.HistorySkill = 0;
        EnemySkills.LearnHistory(g, a, a.HistoryMagic, a.HistorySkill);

        // Random weapons and spells need training even when their ID was unknown in the XML.
        if (extra == 0) return;
        void TrainDefault(SkillDefinition skill)
        {
            if (a.StartingSkills?.ContainsKey(skill.Key) != true) SetRank(skill.Key, skill.For(a).Start);
        }
        foreach (var item in Gear.Equipped(a))
            if (item.Kind == Kind.Weapon && SkillDefinitions.Weapon(item.BaseId) is { } weapon) TrainDefault(weapon);
            else if (item.Kind == Kind.Armor) TrainDefault(SkillDefinitions.Action(Society.ArmorSkill(item)));
        if (a.Skills.Count > 0 || a.HistoryMagic > 0) TrainDefault(SkillDefinitions.Action(Talent.Casting));
        foreach (string name in a.Skills)
        {
            string basis = a.Schools?.GetValueOrDefault(name)?.Basis ?? name;
            if (SkillDefinitions.HasSpell(basis)) TrainDefault(SkillDefinitions.Spell(basis));
        }
    }
}
