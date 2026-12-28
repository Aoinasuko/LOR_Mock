using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    static string Signed(int value) => value.ToString("+0;-0;±0");
    static string AttributesOf(Func<Stat, int> value) =>
        string.Join("\n", Stats.All.Chunk(3).Select(group =>
            string.Join("   ", group.Select(stat => $"{Stats.Label(stat)} {value(stat),2}"))));

    Row AttributeRow(Stat stat)
    {
        int natural = Stats.Base(P, stat);
        var skill = SkillDefinitions.Status(stat);
        int gear = Stats.Equipment(P, stat), mutation = Stats.Mutation(P, stat);
        int actual = Stats.Value(P, stat);
        string label = $"{Column(Stats.Label(stat), 10)}{actual,3}  {Signed(actual - natural),4}    {skill.Progress(P)}";
        string effect = stat switch
        {
            Stat.Strength => Loc.T("UI.Progression.AttributeRow.02", Signed(actual / 3), Signed(actual / 6)),
            Stat.Endurance => Loc.T("Skill.Endurance", P.MaxVitalHp, Signed(Stats.Defense(P))),
            Stat.Dexterity => Loc.T("UI.Progression.AttributeRow.06", Signed(actual / 3), Signed(actual / 6)),
            Stat.Intelligence => Loc.T("UI.Progression.AttributeRow.08", Signed(actual - 10), Signed(actual * 2)),
            Stat.Magical => Loc.T("UI.Progression.AttributeRow.10", Signed(2 * (actual - 10)), Signed(actual / 3)),
            _ => Loc.T("UI.Progression.AttributeRow.12", Talents.Discount(P), Signed(Talents.Taming(P)))
        };
        var foods = ItemDefinitions.All.Values.Where(d => d.Kind == Kind.Food)
            .SelectMany(d => d.Nutrients.Where(n => n.Skill == skill.Key).Select(n => $"{Loc.Label(d.Name)}  +{n.Xp}"));
        string practice = string.Join("、", SkillDefinitions.Visible.Where(s => s.Parent == skill).Select(s => Loc.Label(s.Name)));
        string text = Loc.T("UI.Progression.AttributeRow.14", natural, Signed(gear), Signed(mutation)) +
            (Faiths.Skill(P, skill.Key) is > 0 and var blessing ? Loc.T("Faith.Bonus", blessing) : "") +
            "\n" + skill.Progress(P) + "\n" + Loc.T("UI.Progression.AttributeRow.16", effect, practice) + string.Join("\n", foods);
        return new(label, text, null, actual > natural ? Moss : actual < natural ? Coral : Paper);
    }

    Row TalentRow(Talent talent)
    {
        var skill = SkillDefinitions.Action(talent);
        int level = skill.Level(P);
        var (action, result) = talent switch
        {
            Talent.Unarmed => (Loc.T("UI.Progression.TalentRow.01"), Loc.T("UI.Progression.TalentRow.02", Society.SkillDamage(level), Society.SkillAccuracy(level))),
            Talent.Evasion => (Loc.T("UI.Progression.TalentRow.03"), Loc.T("UI.Progression.TalentRow.04", 2 * level, Sim.Evasion(P))),
            Talent.LightArmor or Talent.HeavyArmor => (Loc.T("Combat.ArmorUse", Loc.Label(skill.Name)),
                Loc.T("Combat.ArmorTraining", Math.Min(5, level / 12), level / 3)),
            Talent.Casting => (Loc.T("Combat.Casting"), Loc.T("Combat.CastTraining", level + 2 * Stats.Value(P, Stat.Intelligence), Talents.SpellBonus(P))),
            Talent.Negotiation => (Loc.T("UI.Progression.TalentRow.05"), Loc.T("UI.Progression.TalentRow.06", 2 + Talents.Rapport(P), 12 + Talents.Rapport(P), Talents.Discount(P))),
            Talent.Taming => (Loc.T("UI.Progression.TalentRow.07"), Loc.T("UI.Progression.TalentRow.08", Signed(Talents.Taming(P)), 15 + Talents.Taming(P), 30 + Talents.Taming(P))),
            Talent.Foraging => (Loc.T("UI.Progression.TalentRow.09"), Loc.T("UI.Progression.TalentRow.10", Signed(Talents.Harvest(P)))),
            Talent.Mixing => (Loc.T("UI.Progression.TalentRow.11"), Loc.T("UI.Progression.TalentRow.12", Signed(Talents.Coating(P)))),
            Talent.Subdue => (Loc.T("UI.Progression.TalentRow.13"), Loc.T("UI.Progression.TalentRow.14", Talents.InitialUnrest(P))),
            Talent.Swimming => (Loc.T("UI.Progression.TalentRow.15"), Loc.T("UI.Progression.TalentRow.16", Talents.Breath(P))),
            Talent.Farming => (Loc.T("UI.Progression.TalentRow.19"), Loc.T("UI.Progression.TalentRow.20", (level - 1) / 2, (level - 1) / 25)),
            Talent.Felling => (Loc.T("UI.Progression.TalentRow.21"), Loc.T("UI.Progression.TalentRow.22", (level - 1) / 15)),
            Talent.Mining => (Loc.T("UI.Progression.TalentRow.23"), Loc.T("UI.Progression.TalentRow.24", (level - 1) / 20)),
            Talent.Detection => (Loc.T("UI.Progression.TalentRow.25"), Loc.T("UI.Progression.TalentRow.26", Stats.Value(P, Stat.Dexterity))),
            Talent.Cooking => (Loc.T("UI.Progression.TalentRow.27"), Loc.T("UI.Progression.TalentRow.28", level - 1, 100 + Cooking.Bonus(P, null))),
            Talent.WeaponSmith or Talent.ArmorSmith => (Loc.T("UI.Progression.TalentRow.31", (talent == Talent.WeaponSmith ? Loc.T("UI.Progression.TalentRow.29") : Loc.T("UI.Progression.TalentRow.30"))), ForgeEffect(level)),
            Talent.Alchemy => (Loc.T("UI.Progression.TalentRow.32"), Loc.T("UI.Progression.TalentRow.33", (level - 1) / 6)),
            Talent.Toolmaking => (Loc.T("UI.Progression.TalentRow.34"), Loc.T("UI.Progression.TalentRow.35", (level - 1) / 10)),
            Talent.Binding => (Loc.T("UI.Progression.TalentRow.36"), Loc.T("UI.Progression.TalentRow.37", 1 + (level - 1) / 12)),
            Talent.Reading => (Loc.T("UI.Progression.TalentRow.38"), Loc.T("UI.Progression.TalentRow.39", Stats.Value(P, Stat.Intelligence), Stats.Value(P, Stat.Magical))),
            Talent.Theft => (Loc.T("Theft.Help"), Loc.T("Theft.Limit", Inventory.Kg(Society.TheftLimit(P)))),
            _ => throw new ArgumentOutOfRangeException(nameof(talent))
        };
        return new($"{Column(Loc.Label(skill.Name), 12)}Lv {level,2}    {skill.Progress(P)}",
            Loc.T("UI.Progression.TalentRow.40", result, action, skill.Describe(P)), null, level > 1 ? Gold : Paper);
    }

    static string ForgeEffect(int level)
    {
        var (min, max) = Smithing.Range(level);
        return Loc.T("UI.Progression.ForgeEffect.01", min, max);
    }

    Row AptitudeRow(SkillDefinition skill)
    {
        int rate = skill.GrowthRate(P);
        string label = Loc.T("UI.Progression.AptitudeRow.09",
            Loc.T(skill.Kind == SkillKind.Weapon ? "UI.Progression.AptitudeRow.02" : "UI.Progression.AptitudeRow.04"),
            Column(Loc.Label(skill.Name), 16), skill.For(P).Start, rate);
        string text = skill.Describe(P) + "\n" + skill.Progress(P);
        if (P.Parents?.Blood is { Count: > 1 } blood)
            text += Loc.T("UI.Progression.AptitudeRow.07") + string.Join("\n", blood.Select(b =>
                Loc.T("UI.Progression.AptitudeRow.08", b.Key, b.Value, skill.For(b.Key).Start, skill.For(b.Key).Rate)));
        return new(label, text, null, rate > 100 ? Moss : rate < 100 ? Coral : Paper);
    }

    decimal TameChance(Actor animal)
    {
        int need = Talents.TameThreshold(animal) - animal.Affinity - Talents.Taming(P);
        return Math.Clamp(31 - need, 0, 16) * 100m / 16;
    }

    bool KnowsSpell(string name) => P.Skills.Contains(name) && !SpellKnowledge.Unknown(P, name);

    void Abilities(int tab = 0, Action? cancel = null)
    {
        string[] pages = [Loc.T("UI.Progression.Abilities.01"), Loc.T("UI.Progression.Abilities.02"), Loc.T("UI.Progression.Abilities.03"), Loc.T("UI.Progression.Abilities.04")];
        var entries = tab switch
        {
            0 => Stats.All.Select(AttributeRow).Concat(FaithInfo()),
            1 => Enum.GetValues<Talent>().Where(t => !SkillDefinitions.Action(t).IsStatus).Select(TalentRow)
                .Concat(SkillDefinitions.AdditionalActions.Select(s =>
                    new Row($"{Column(Loc.Label(s.Name), 12)}Lv {s.Level(P),2}    {s.Progress(P)}",
                        s.Describe(P), null, Gold))),
            2 => P.Skills.Distinct().Select(name =>
                new Row($"{SpellKnowledge.Label(P, name)}    {StockLabel(name)}",
                    SpellSummary(name), null, SpellStock.Remaining(P, name) == 0 ? Dim : Sky,
                    PageNames: SpellPageNames(), DetailName: SpellKnowledge.Label(P, name))),
            _ => SkillDefinitions.Visible.OrderByDescending(s => s.GrowthRate(P))
                .ThenByDescending(s => s.For(P).Start).Select(AptitudeRow)
        };
        int next = (tab + 1) % pages.Length;
        Open(Loc.T("UI.Progression.Abilities.06", pages[tab], P.Name), entries, cancel, 0,
            Loc.T("UI.Progression.Abilities.07", pages[next]), () => Abilities(Cycle(tab + TabStep, pages.Length), cancel));
    }
}
