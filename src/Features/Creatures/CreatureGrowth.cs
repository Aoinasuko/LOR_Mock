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
        Family.ApplyCombatAncestry(a);
        var job = ItemLevels.JobOf(a);
        var profile = a.UniqueNpcId is { } id ? UniqueNPC.Find(id) : null;
        int extra = Math.Max(0, a.Level - ItemLevels.BaseLevel(a, type));
        for (int i = 0; i < a.Attributes.Length; i++)
        {
            int initial = Math.Max(1, type.NpcStats[i] + Family.AncestryBonus(a, i));
            initial = Math.Max(1, initial + (profile?.SkillOffsets.Attributes[i] ?? 0) + (job?.SkillOffsets.Attributes[i] ?? 0));
            var skill = SkillDefinitions.Get(Stats.Keys[i]);
            a.Attributes[i] = skill.NoGrowth ? initial : initial + ((initial + 10) * extra + 50) / 100;
        }
        a.EliteHealth = ItemLevels.IsElite(a);
        Stats.Refresh(a, true);

        void SetRank(string key, int value)
        {
            var skill = SkillDefinitions.Get(key);
            if (skill.Kind == SkillKind.Status) return;
            var ranks = a.StartingSkills ??= [];
            // Only the first entry sees the inherited rank. Later entries compete with it after scaling.
            if (!ranks.ContainsKey(key)) value = Math.Max(value, skill.For(a).Start);
            int level = skill.NoGrowth ? value : SkillStart(value, extra);
            ranks[key] = Math.Max(ranks.GetValueOrDefault(key), level);
        }
        foreach (var (key, rank) in type.SkillOffsets.Levels) SetRank(key, rank);
        if (job != null)
            foreach (var (key, rank) in job.SkillOffsets.Levels) SetRank(key, rank);
        if (profile != null)
            foreach (var (key, rank) in profile.SkillOffsets.Levels) SetRank(key, rank);

        a.HistoryMagic = type.HistoryMagic + (job?.HistoryMagic ?? 0);
        a.HistorySkill = type.HistorySkill + (job?.HistorySkill ?? 0);
        if (a.Role == Role.Merchant && a.Facility == Facility.Magic) a.HistoryMagic = Math.Max(a.HistoryMagic, 3);
        if (a.UniqueNpcId != null && a.Role == Role.Resident) a.HistoryMagic = a.HistorySkill = 0;
        EnemySkills.LearnHistory(g, a, a.HistoryMagic, a.HistorySkill);

        // Gear groups and casting share the same spawn-level scaling.
        if (extra == 0) return;
        void TrainDefault(SkillDefinition skill)
        {
            if (a.StartingSkills?.ContainsKey(skill.Key) != true) SetRank(skill.Key, skill.For(a).Start);
        }
        foreach (var item in Gear.Equipped(a))
            if (item.Kind == Kind.Weapon && SkillDefinitions.Weapon(item.BaseId) is { } weapon) TrainDefault(weapon);
            else if (item.Kind == Kind.Armor) TrainDefault(SkillDefinitions.Action(Society.ArmorSkill(item)));
        if (a.Skills.Count > 0 || a.HistoryMagic > 0) TrainDefault(SkillDefinitions.Action(Talent.Casting));
    }
}
