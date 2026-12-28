using System.Xml.Linq;

namespace Resanagia;

internal enum SkillKind { Action, Weapon, Status }
internal readonly record struct Aptitude(int Start, int Rate);

// The counters hold earned points only. Starting levels and training speed
// come from the same definition for a new character, an NPC or an heir.
internal sealed class SkillDefinition(SkillKind kind, string id, string name, int points, Aptitude normal)
{
    public SkillKind Kind => kind;
    public string Id => id;
    public string Name => name;
    public string Key { get; } = $"{kind}:{id}";
    public const int Threshold = 1000;
    public bool IsStatus { get; init; }
    public bool NoGrowth { get; init; }
    public SkillDefinition? Parent { get; set; }
    public Skill_Behavior? Behavior { get; init; }
    public Dictionary<string, Aptitude> Races { get; } = [];
    public Stat? Attribute { get; init; }

    public bool CanLearn(Game g, Actor actor)
    {
        if (NoGrowth) return false;
        if (Behavior is not { } h) return true;
        if (ModHooks.Enabled(h))
            try { return h.CanLearn(g, actor); }
            catch (Exception ex) { ModHooks.Failed(g, h, ex); }
        return false;
    }

    public int Chance(Game g, Actor a, int chance)
    {
        if (Behavior is { } h && ModHooks.Enabled(h))
            try { return Math.Clamp(h.Chance(g, a, chance), 0, 100); }
            catch (Exception ex) { ModHooks.Failed(g, h, ex); }
        return Math.Clamp(chance, 0, 100);
    }
    public Aptitude For(string species) => Races.TryGetValue(species, out var training)
        ? training : Races.GetValueOrDefault(CreatureDefinitions.RaceOf(species), normal);

    public Aptitude For(Actor a)
    {
        var inherited = Inherited(a);
        return a.StartingSkills?.TryGetValue(Key, out int start) == true
            ? inherited with { Start = start } : inherited;
    }

    Aptitude Inherited(Actor a)
    {
        if (Races.Count == 0) return normal;
        if (Family.BloodOf(a) is not { Count: > 0 } blood) return For(a.Species);
        double start = 0, rate = 0;
        foreach (var (race, share) in blood)
        {
            var inherited = For(race);
            start += inherited.Start * share;
            rate += inherited.Rate * share;
        }
        return new((int)Math.Round(start, MidpointRounding.AwayFromZero),
            (int)Math.Round(rate, MidpointRounding.AwayFromZero));
    }

    public int Points(Actor a) => a.SkillExperience?.GetValueOrDefault(Key) ?? 0;
    internal int ProgressPoints(Actor a) => Points(a) % Threshold;
    public bool Practiced(Actor a) => Points(a) > 0;
    public int Level(Actor a)
    {
        if (Attribute is { } stat) return Stats.Value(a, stat);
        if (Kind == SkillKind.Status && NoGrowth) return CombatValues.Value(a, Id);
        return Math.Clamp(For(a).Start + Points(a) / Threshold + Faiths.Skill(a, Key) +
            Gear.SkillBonus(a, Key), 1, Society.MaxWeaponLevel);
    }

    internal int Training(Actor a) => a.SkillTraining?.GetValueOrDefault(Key) ?? 0;
    internal int GrowthRate(Actor a)
    {
        if (NoGrowth) return 0;
        int rate = For(a).Rate;
        if (Attribute is { } stat && Traits.Bonus(a, TraitKind.Growth, stat.ToString()) is > 0 and var trait)
            rate = Util_Ratio.RoundPercent(rate, trait);
        return rate + Training(a);
    }

    // Points is the number of ordinary uses per level at a 100% aptitude.
    static int Units(decimal value) => (int)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), 1m, 10000000m);
    public void Practice(Game g, Actor a, int multiplier = 1)
    {
        if (multiplier > 0) Gain(g, a, Threshold * (decimal)multiplier / points);
    }

    internal void Seed(Actor a, int uses)
    {
        if (!NoGrowth && uses > 0)
            (a.SkillExperience ??= [])[Key] = Math.Min(Cap(a), Units(Threshold * (decimal)uses / points));
    }

    int Cap(Actor a) => Attribute != null ? int.MaxValue : Math.Max(0, Society.MaxWeaponLevel - For(a).Start) * Threshold;

    internal void Gain(Game g, Actor a, decimal amount, bool fromChild = false)
    {
        if (amount <= 0 || !a.Alive || !CanLearn(g, a)) return;
        int before = Points(a), room = Cap(a) - before;
        if (room <= 0) return;
        int xp = Units(amount * GrowthRate(a) / 100);
        // Parent credit already includes the difficulty adjustment of the action.
        if (!fromChild) xp = Difficulty.Experience(g, a, Key, xp, IsStatus);
        if (Behavior is { } b && ModHooks.Enabled(b))
            try { xp = Math.Clamp(b.Training(g, a, xp), 0, 10000000); }
            catch (Exception ex) { ModHooks.Failed(g, b, ex); return; }
        if (xp <= 0) return;
        xp = Math.Min(room, xp);
        int previous = Attribute is { } stat ? Stats.Base(a, stat) : For(a).Start + before / Threshold;
        (a.SkillExperience ??= [])[Key] = before + xp;
        int gained = (before + xp) / Threshold - before / Threshold;
        if (gained > 0)
        {
            if (Training(a) is > 0 and var training)
            {
                if (training <= 10 * gained) a.SkillTraining!.Remove(Key);
                else a.SkillTraining![Key] = training - 10 * gained;
            }
            if (Attribute is Stat.Endurance or Stat.Intelligence or Stat.Magical) Stats.Refresh(a);
            if (Attribute is { } attribute && (a == g.Player || a.Companion))
                g.Log(Loc.T("Battle.Gain", a == g.Player ? Loc.T("Log.Stats.Gain.01") : a.DisplayName(g),
                    Stats.Label(attribute)), LogTone.Notice);
            else if (a == g.Player)
                g.Log(Loc.T("Log.SkillDefinitions.Practice.01", Loc.Label(Name), Level(a)), LogTone.Notice);
            if (Behavior is { } handler && ModHooks.Enabled(handler))
                try { handler.OnLevel(g, a, previous, previous + gained); }
                catch (Exception ex) { ModHooks.Failed(g, handler, ex); }
        }
        Parent?.Gain(g, a, xp / 2m, fromChild: true);
    }

    public string Progress(Actor a) => NoGrowth ? "" : Loc.T("Skill.Progress",
        Points(a) >= Cap(a) ? 100 : ProgressPoints(a) / 10, GrowthRate(a));

    public string Describe(Actor a)
    {
        string text = Loc.T("Skill.Initial", For(a).Start);
        if (Parent != null) text += "\n" + Loc.T("Skill.Parent", Loc.Label(Parent.Name));
        if (Training(a) > 0) text += "\n" + Loc.T("Skill.Training", Training(a));
        return text;
    }

}

internal static class SkillDefinitions
{
    static readonly Dictionary<string, SkillDefinition> ByKey = [];
    static readonly Dictionary<string, SkillDefinition> Weapons = [];
    internal static SkillDefinition Get(string key) => ByKey[key];
    internal static SkillDefinition Status(string id) => Get("Status:" + id);
    internal static SkillDefinition Status(Stat stat) => Get(Stats.Keys[(int)stat]);
    internal static IEnumerable<SkillDefinition> Visible => All.Where(s => !s.IsStatus);
    static readonly SkillDefinition[] Actions = new SkillDefinition[Enum.GetValues<Talent>().Length];
    public static int DefaultPoints { get; private set; }
    public static IEnumerable<SkillDefinition> All => ByKey.Values;
    internal static bool Has(string key) => ByKey.ContainsKey(key);
    internal static string Label(string key) => Loc.Label(ByKey.GetValueOrDefault(key)?.Name ?? key);
    public static SkillDefinition Action(Talent talent) => Actions[(int)talent];
    public static SkillDefinition Action(string id) => ByKey["Action:" + id];
    public static IEnumerable<SkillDefinition> AdditionalActions =>
        Visible.Where(s => s.Kind == SkillKind.Action && !Actions.Contains(s));
    internal static string WeaponKey(string id) =>
        ItemDefinitions.All.GetValueOrDefault(id)?.WeaponSkill is { Length: > 0 } skill ? skill : id;
    internal static IEnumerable<ItemDef> WeaponGroups =>
        ItemDefinitions.All.Values.Where(d => d.Kind == Kind.Weapon && WeaponKey(d.Id) == d.Id);
    public static SkillDefinition? Weapon(string id) => Weapons.GetValueOrDefault(WeaponKey(id));
    public static void Load() => Load(XmlData.Root("Skills.xml", "Skills"));

    static Aptitude Read(XElement e, Aptitude fallback, bool signed = false) => new(
        e.Attribute("start") == null ? fallback.Start : signed ? e.Number("start", -999, 999) : e.Number("start", 1, 99),
        e.Attribute("rate") == null ? fallback.Rate : e.Number("rate", 1, 500));

    internal static void Load(XElement root)
    {
        root.Only("points");
        DefaultPoints = root.Number("points", 1, 999);
        ByKey.Clear();
        Weapons.Clear();
        Array.Clear(Actions);
        List<(XElement Source, SkillDefinition Child, string Parent)> links = [];
        foreach (var e in root.Elements().Where(e => e.Name != "Race"))
        {
            e.Only("id", "name", "points", "start", "rate", "isStatus", "noGrouth", "parentsSkill", "class");
            if (e.HasElements) throw e.Error(Loc.Text("Runtime.SkillDefinitions.Load.01"));
            string id = e.Required("id");
            var kind = e.Name.LocalName switch
            {
                "Action" => SkillKind.Action,
                "Weapon" when ItemDefinitions.All.TryGetValue(id, out var w) && w.Kind == Kind.Weapon => SkillKind.Weapon,
                "Status" when e.Flag("isStatus") => SkillKind.Status,
                _ => throw e.Error(Loc.T("Runtime.SkillDefinitions.Load.02", id))
            };
            string name = e.Attribute("name") != null ? e.Required("name") :
                kind == SkillKind.Weapon ? ItemDefinitions.All[id].Label : id;
            name = Loc.Xml("Skills", id, "name", name);
            bool status = e.Flag("isStatus");
            int index = kind == SkillKind.Status ? Array.IndexOf(Stats.Keys, "Status:" + id) : -1;
            bool fixedStat = kind == SkillKind.Status && index < 0;
            var skill = new SkillDefinition(kind, id, name, Cost(e), Read(e, new(index >= 0 ? 10 : fixedStat ? 0 : 1, 100), fixedStat))
            {
                IsStatus = status,
                NoGrowth = e.Flag("noGrouth"),
                Attribute = index >= 0 ? (Stat)index : null,
                Behavior = ModHooks.Bind<Skill_Behavior>(e)
            };
            if (e.Attribute("parentsSkill") != null) links.Add((e, skill, e.Required("parentsSkill")));
            if (!ByKey.TryAdd(skill.Key, skill)) throw e.Error(Loc.T("Runtime.SkillDefinitions.Load.04", skill.Key));
            if (kind == SkillKind.Action)
            {
                if (Enum.TryParse<Talent>(id, out var talent) && Enum.IsDefined(talent) && talent.ToString() == id)
                    Actions[(int)talent] = skill;
                else if (e.Attribute("name") == null || !char.IsAsciiLetter(id[0]) ||
                    id.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_' or '.')))
                    throw e.Error(Loc.T("Runtime.SkillDefinitions.Load.05", id));
            }
            else if (kind == SkillKind.Weapon) Weapons.Add(id, skill);

        }
        foreach (var talent in Enum.GetValues<Talent>())
            if (Action(talent) == null) throw root.Error(Loc.T("Runtime.SkillDefinitions.Load.06", talent));

        foreach (string key in Stats.Keys.Concat(["Status:PartsDefenceValue", "Status:DefenceValue", "Status:DodgeValue",
            "Status:AccuracyValue", "Status:AttackDiceBonus", "Status:AttackDamageBonus"]))
            if (!ByKey.TryGetValue(key, out var required) || !required.IsStatus || required.Attribute == null && !required.NoGrowth)
                throw root.Error(Loc.T("Runtime.SkillDefinitions.Load.02", key));
        foreach (var (source, child, key) in links)
        {
            if (!ByKey.TryGetValue(key, out var parent) || child.IsStatus || !parent.IsStatus || parent.NoGrowth)
                throw source.Error(Loc.T("Runtime.SkillDefinitions.Load.08", key));
            child.Parent = parent;
        }
        foreach (var w in WeaponGroups) Default(Weapons, SkillKind.Weapon, w.Id, w.Label);
        foreach (var w in ItemDefinitions.All.Values.Where(w => w.Kind == Kind.Weapon))
            if (Weapon(w.Id) == null) throw root.Error(Loc.T("Runtime.SkillDefinitions.Load.02", w.WeaponSkill));
        var available = CreatureDefinitions.All.SelectMany(c => new[] { c.Name, c.Lineage })
            .Concat(DomainRows.For("Race").Select(x => DefinitionCatalog.Value(x,"Label"))).ToHashSet();
        HashSet<string> races = [];
        foreach (var race in root.Elements("Race"))
        {
            race.Only("name");
            string species = race.Required("name");
            if (!available.Contains(species) || !races.Add(species))
                throw race.Error(Loc.T("Runtime.SkillDefinitions.Load.09", species));
            foreach (var e in race.Elements())
            {
                e.Only("skill", "start", "rate");
                if (e.Name != "Aptitude" || e.HasElements || e.Attribute("start") == null && e.Attribute("rate") == null)
                    throw e.Error(Loc.Text("Runtime.SkillDefinitions.Load.10"));
                if (!ByKey.TryGetValue(e.Required("skill"), out var skill))
                    throw e.Error(Loc.T("Runtime.SkillDefinitions.Load.11", e.Required("skill")));
                if (!skill.Races.TryAdd(species, Read(e, skill.For(species), skill.IsStatus && skill.Attribute == null)))
                    throw e.Error(Loc.T("Runtime.SkillDefinitions.Load.12", species, skill.Key));
            }
        }

        int Cost(XElement e) => e.Attribute("points") == null ? DefaultPoints : e.Number("points", 1, 999);
        void Default(Dictionary<string, SkillDefinition> table, SkillKind kind, string id, string name)
        {
            if (table.ContainsKey(id)) return;
            var skill = new SkillDefinition(kind, id, name, DefaultPoints, new(1, 100)) { Parent = Status(Stat.Strength) };
            table.Add(id, skill);
            ByKey.Add(skill.Key, skill);
        }
    }
}
