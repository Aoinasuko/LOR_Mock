using System.Numerics;

namespace Resanagia;

public enum Sex { Unknown, Male, Female }

// Save both parents' contributions at conception. A child's father can die and
// leave the player slot before the baby is born.
public sealed record Parentage(int Mother, string MotherName, int Father, string FatherName,
    Dictionary<string, double> Blood, string Looks)
{
    public string Primary { get; init; } = "";
}

public partial class Actor
{
    public string RaceId = "";
    public Dictionary<string, double>? Ancestry;
    public Sex Sex;
    public Parentage? Parents, Expected;
    public int BornOn = -1, AgedOn, Lifespan, DeliveryDay, PregnantDays;
    public int SpouseId, MarriageYear, ChildCount;
    public string SpouseName = "";
    public Dictionary<int, int>? Bonds;
}

public partial class Game
{
    public int FamilyDay;
}

internal static partial class Family
{
    internal readonly record struct CombatBases(int PartsDefenceValue, int DefenceValue, int DodgeValue, int AccuracyValue, int AttackDiceBonus, int AttackDamageBonus);
    internal sealed record Race(CreatureDefinition Body, int Min, int Max, int Life, int Spread, string Heritage, Growth Timing,
        int[] Stats, CombatBases Combat, int HalfChance, int Dominance, EcologyRule Ecology, int HpRate, int MpRate);
    internal sealed record Growth(int Gestation, int Infancy, int Youth, int AdultAge = 13);
    static Growth timing = new(45, 15, 60);
    internal static Growth Stages(Actor who) => Races.GetValueOrDefault(RaceId(who))?.Timing ?? timing;
    internal static int Phase(Actor a) => Math.Min(2, a.PregnantDays * 3 / Stages(a).Gestation);
    static readonly Dictionary<string, Race> Races = [];
    static readonly HashSet<string> Sexless = [];
    internal static int Marriage { get; private set; }

    public static void Load()
    {
        var root = XmlData.Root("Races.xml", "Races");
        root.Only("marriage", "gestation", "infancy", "youth");
        int infancy = root.Number("infancy", 1, 118);
        timing = new(root.Number("gestation", 3, 365), infancy, root.Number("youth", infancy + 1, 119));
        DynastyRules.Load(root);
        Marriage = root.Number("marriage", 1, 100);
        Races.Clear();
        Sexless.Clear();
        var definitions = CreatureDefinitions.All.ToArray();
        var byRace = definitions.ToLookup(c => c.Lineage);
        List<string> playable = [];
        foreach (var e in root.Elements())
        {
            if (e.Elements().Any(child => e.Name != "Race" || child.Name != "SkillBaseValues"))
                throw e.Error(Loc.Text("Runtime.Family.Load.01"));
            if (e.Name == "Dynasty") continue;
            if (e.Name == "Sexless")
            {
                e.Only("species");
                foreach (var name in e.Required("species").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    if (!Sexless.Add(name)) throw e.Error(Loc.Text("Runtime.Family.Load.02"));
                continue;
            }
            if (e.Name != "Race") throw e.Error(Loc.Text("Runtime.Family.Load.03"));
            e.Only("name", "minAge", "maxAge", "life", "spread", "heritage",
                "gestation", "infancy", "youth", "adultDays", "adultAge", "playable", "dominance", "halfChance", "ecology", "hpRate", "mpRate");
            string key = e.Required("name");
            var people = CreatureDefinitions.TownRaces.FirstOrDefault(p => p.Type.Name == key);
            var body = people?.Type ?? byRace[key].FirstOrDefault(c => !c.Juvenile && !c.Boss) ?? byRace[key].FirstOrDefault()
                ?? throw e.Error(Loc.T("Runtime.Family.Load.04", key));
            var bases = e.Element("SkillBaseValues") ?? throw e.Error("RaceDef / SkillBaseValues");
            int[] stats = Stats.All.Select(stat => bases.Number(stat.ToString(), 1, 99)).ToArray();
            int Fixed(string id) => bases.IntOr(id, 0, -999, 999);
            var combat = new CombatBases(Fixed("PartsDefenceValue"), Fixed("DefenceValue"), Fixed("DodgeValue"),
                Fixed("AccuracyValue"), Fixed("AttackDiceBonus"), Fixed("AttackDamageBonus"));
            int life = e.Number("life", 1, 99999);
            int min = e.Number("minAge", 0, life);
            int days = e.IntOr("adultDays", e.IntOr("youth", timing.Youth, 1, 1200), 1, 1200);
            int age = e.IntOr("adultAge", 13, 1, 9999);
            int infancyDays = e.IntOr("infancy", Math.Min(timing.Infancy, Math.Max(1, days / 4)), 1, days);
            var stages = new Growth(e.IntOr("gestation", timing.Gestation, 1, 1200), infancyDays, days, age);
            var ecology = Ecology.Rule(e, e.Required("ecology"));
            if (!Races.TryAdd(key, new(body, min, e.Number("maxAge", min, life), life,
                e.Number("spread", 0, life), e.Required("heritage"), stages, stats, combat, Chance(e) ?? 10000,
                e.IntOr("dominance", 10, 1, 10000), ecology, e.IntOr("hpRate", 100, 1, 1000), e.IntOr("mpRate", 100, 0, 1000))))
                throw e.Error(Loc.T("Runtime.Family.Load.05", key));
            if (e.Flag("playable")) playable.Add(key);
        }
        if (playable.Count == 0) throw root.Error(Loc.Text("Runtime.Family.Load.06"));
        foreach (var type in definitions)
        {
            if (!Races.TryGetValue(type.Lineage, out var race))
                throw root.Error(Loc.T("Runtime.Family.Load.07", type.Name, type.Lineage));
            type.Ecology = type.EcologyId == null ? race.Ecology : Ecology.Rule(root, type.EcologyId);
            type.NpcStats = race.Stats.Zip(type.SkillOffsets.Attributes, (v, d) => Math.Max(1, v + d)).ToArray();
            type.InitialStats = type.Role == Role.Player ? race.Stats : type.NpcStats;
            var c = race.Combat;
            type.SetBaseCombat(c.PartsDefenceValue, c.DefenceValue, c.DodgeValue, c.AccuracyValue, c.AttackDiceBonus, c.AttackDamageBonus);
            CheckHybrids(root, type.SpawnHalf, type.Lineage);
            foreach (string partner in type.Ecology.Partners)
                if (!Races.ContainsKey(partner)) throw root.Error(Loc.T("Runtime.Family.Load.08", partner));
        }
        CreatureDefinitions.Playable = playable.Select(key =>
        {
            var race = Races[key];
            // Only copy the representative once its combat bases are available.
            return CreatureDefinitions.TownRaces.FirstOrDefault(p => p.Type.Name == key) ??
                new CreatureDefinitions.People(race.Body with { Name = key, InitialStats = race.Stats }, 0, 0, false, race.Heritage);
        }).ToArray();
        foreach (var job in CreatureDefinitions.Jobs.Values) CheckHybrids(root, job.SpawnHalf, "");
    }

    static int Today(Game g) => g.Year * 120 + g.Day;
    static Random RandomFor(Game g, int key, int date = 0) =>
        new(unchecked((g.Seed * 39989) ^ (key * 91771) ^ (date * 719)));
    internal static void SetRates(Actor a)
    {
        if (!Races.TryGetValue(RaceId(a), out var race)) return;
        if (BloodOf(a) is not { Count: > 1 } blood)
        {
            (a.HpRate, a.MpRate) = (race.HpRate, race.MpRate);
            return;
        }
        int Blend(Func<Race, int> select) => (int)Math.Round(
            blood.Sum(p => p.Value * select(Races[p.Key])), MidpointRounding.AwayFromZero);
        (a.HpRate, a.MpRate) = (Blend(r => r.HpRate), Blend(r => r.MpRate));
    }

    public static int Life(string race) => Races[race].Life;
    public static string Age(Game g, string race) => g.Roll(Races[race].Min, Races[race].Max + 1).ToString();
    static int Years(Actor a) => a.Age.Length == 0 ? -1 : int.TryParse(a.Age, out var age) ? age :
        BigInteger.TryParse(a.Age, out var large) && large > 0 ? int.MaxValue : -1;
    public static bool Child(Actor a) => Years(a) >= 0 && !Adult(a);
    public static bool Adult(Actor a) => a.BornOn >= 0 ? a.AgedOn - a.BornOn >= Stages(a).Youth : Years(a) >= Stages(a).AdultAge;
    internal static bool OfAge(Actor a) => Adult(a) && Years(a) >= 18;
    public static string SexName(Sex sex) => sex switch { Sex.Male => Loc.T("Text.Family.SexName.01"), Sex.Female => Loc.T("Text.Family.SexName.02"), _ => Loc.T("Text.Family.SexName.03") };
    public static int Speed(Actor a) => a.DeliveryDay == 0 ? 0 : -5 - Phase(a) * 5;
    public static int Evasion(Actor a) => a.DeliveryDay == 0 ? 0 : -Phase(a) * 5;

    public static void Wild(Game g, Actor a, CreatureDefinition? kind = null)
    {
        Personality.Assign(g, a);
        kind ??= Definition(a);
        a.Sex = kind?.FixedSex ?? (Sexless.Contains(a.Species) ? Sex.Unknown :
            RandomFor(g, a.Id).Next(2) == 0 ? Sex.Female : Sex.Male);
        if (kind == null || !Races.TryGetValue(kind.Lineage, out var race)) return;
        a.RaceId = kind.Lineage;
        if (a.Age.Length == 0) a.Age = RandomFor(g, a.Id, 3).Next(race.Min, race.Max + 1).ToString();
        if (a.Parents == null)
        {
            SpawnAncestry(g, a, kind);
            SetRates(a);
            if (kind.Juvenile)
            {
                a.BornOn = a.AgedOn = Today(g);
                a.Age = "0";
            }
        }
        if (kind.Ecology?.Hunt == true && a.Diet == Diet.None) a.Diet = Diet.Omnivore;
    }

    public static void Person(Game g, Actor a)
    {
        Wild(g, a);
        SetLifespan(g, a);
    }

    static void SetLifespan(Game g, Actor a)
    {
        if (!Races.TryGetValue(RaceId(a), out var race)) return;
        var rng = RandomFor(g, a.Id, Today(g));
        a.Lifespan = Math.Max(Math.Min(Years(a), int.MaxValue - 1) + 1, race.Life + rng.Next(-race.Spread, race.Spread + 1));
        a.AgedOn = Today(g);
    }

    public static void Player(Game g, Actor a, Sex sex)
    {
        a.Sex = Definition(a)?.FixedSex ?? sex;
        a.AgedOn = Today(g);
    }

    static string RaceLabel(string key) => Loc.Xml("Races", key, "name", Loc.Label(key));
    static string Bloodline(Dictionary<string, double> blood) => string.Join(" / ", blood.Select(p => $"{RaceLabel(p.Key)} {p.Value:P0}"));

    public static string Profile(Actor a, Game? world = null)
    {
        string Name(int id, string recorded) => world != null && id > 0 && Perception.Hidden(world, id) ? Loc.Text("Runtime.Family.Profile.01") : Loc.Label(recorded);
        string phase = a.BornOn < 0 ? "" : (a.AgedOn - a.BornOn) switch
        {
            int day when day < Stages(a).Infancy => Loc.T("Text.Family.Profile.01"),
            int day when day < Stages(a).Youth => Loc.T("Text.Family.Profile.02"),
            _ => ""
        };
        string text = Loc.T("Text.Family.Profile.04", SexName(a.Sex), phase);
        if (a.Ancestry != null && a.Parents == null) text += Loc.T("Race.Mixed", Bloodline(a.Ancestry));
        else if (RaceId(a) != a.Species && Races.ContainsKey(RaceId(a))) text += Loc.T("Race.Kind", RaceLabel(RaceId(a)));
        if (a.Parents is { } p)
            text += Loc.T("Text.Family.Profile.05", Name(p.Mother, p.MotherName), Name(p.Father, p.FatherName), Bloodline(p.Blood)) +
                string.Join("・", p.Blood.Keys.Select(r => Loc.Xml("Races", r, "heritage", Races[r].Heritage)));
        if (a.SpouseId != 0) text += Loc.T("Text.Family.Profile.06", Name(a.SpouseId, a.SpouseName), a.MarriageYear);
        if (a.ChildCount > 0) text += Loc.T("Text.Family.Profile.07", a.ChildCount);
        if (a.Expected != null)
            text += Loc.T("Text.Family.Profile.11", Phase(a) switch { 0 => Loc.T("Text.Family.Profile.08"), 1 => Loc.T("Text.Family.Profile.09"), _ => Loc.T("Text.Family.Profile.10") }, Math.Max(0, Stages(a).Gestation - a.PregnantDays)) +
                Loc.T("Text.Family.Profile.12", Speed(a), Evasion(a));
        return text;
    }

    static string[] Features(Actor a) => a.Description.Split(['、', '。', ',', '.'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    internal static Parentage Combine(Actor mother, Actor father, Random rng)
    {
        var (blood, primary) = Mix(mother, father, rng);
        var left = Features(mother);
        var right = Features(father);
        bool eyes = rng.Next(2) == 0;
        string looks = string.Join(Loc.T("Gen.Heritage"), Enumerable.Range(0, 3)
            .Select(i => (i == 2 ? rng.Next(2) == 0 : i == 0 == eyes) ? left.ElementAtOrDefault(i) : right.ElementAtOrDefault(i))
            .Where(s => !string.IsNullOrEmpty(s)));
        return new(mother.Id, mother.Name, father.Id, father.Name, blood, looks.Length == 0 ? "" : looks + Loc.T("Gen.Stop")) { Primary = primary };
    }

    // Average unmodified race traits, never the parents' gear, injuries or profession.
    static void Inherit(Game g, Actor baby, Parentage parents)
    {
        Personality.Assign(g, baby);
        var main = parents.Primary.Length > 0 ? parents.Primary : parents.Blood.MaxBy(p => p.Value).Key;
        baby.Ancestry = null;
        Races[main].Body.Apply(baby);
        baby.Parents = parents;
        SetRates(baby);
        int Blend(Func<Race, int> select) => (int)Math.Round(
            parents.Blood.Sum(p => p.Value * select(Races[p.Key])), MidpointRounding.AwayFromZero);
        // A mixed lineage can inherit flight even if the primary parent has no wings.
        baby.Flies = Blend(r => r.Body.Flies ? 1 : 0) > 0;
        var anatomy = Races[main].Body;
        if (baby.Flies != anatomy.Flies)
        {
            anatomy = parents.Blood.Keys.Select(key => Races[key].Body).First(r => r.Flies == baby.Flies);
            anatomy.Body.Build(baby, baby.Flies);
        }
        for (int i = 0; i < baby.Hp.Length; i++)
        {
            var part = AnatomyRules.Kind(baby, i);
            baby.PartHpRates![i] = parents.Blood.Sum(p =>
            {
                var body = Races[p.Key].Body.Body;
                int slot = Array.IndexOf(body.Slots, part);
                return p.Value * (slot < 0 ? baby.PartHpRates[i] : body.HPRates[slot]);
            });
        }
        BodyDefinition.ResetHealth(baby);
        Stats.Initialize(baby, Stats.All.Select(s => Blend(r => r.Stats[(int)s])).ToArray());
        baby.PartsDefenceValue = Blend(r => r.Body.PartsDefenceValue);
        baby.DefenceValue = Blend(r => r.Body.DefenceValue);
        baby.DodgeValue = Blend(r => r.Body.DodgeValue);
        baby.AccuracyValue = Blend(r => r.Body.AccuracyValue);
        baby.AttackDiceBonus = Blend(r => r.Body.AttackDiceBonus);
        baby.AttackDamageBonus = Blend(r => r.Body.AttackDamageBonus);
        baby.Innate.Clear();
        foreach (string element in ElementData.Names)
        {
            // Subtract the primary race's active trait once when blending bloodlines.
            int points = Blend(r => Traits.NativeWard(r.Body, element)) - Traits.Bonus(baby, TraitKind.Ward, element);
            if (points != 0) baby.Innate.Add(element, points);
        }
        baby.Description = parents.Looks;
        int deviation = Blend(r => r.Spread);
        baby.Lifespan = Math.Max(Years(baby) + 1, Blend(r => r.Life) + RandomFor(g, baby.Id).Next(-deviation, deviation + 1));
        Speeds.Assign(g, baby);
    }
}
