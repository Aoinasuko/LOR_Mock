using System.Xml.Linq;

namespace Resanagia;

internal enum SexRule { Random, Male, Female, Unknown }

internal sealed record CreatureDefinition(string Name, char Glyph, BodyDefinition Body,
    CreatureDefinitions.Offsets SkillOffsets, Role Role, int Color)
{
    public string Id = "";
    public bool IsUnique, IsRandomNPC;
    internal CreatureDefinitions.Limb[] FrontChoices = [];
    public int[] InitialStats = [], NpcStats = [];
    public string? EcologyId;
    public bool Juvenile, PureOnly;
    public EcologyRule? Ecology;
    public int? HalfChance;
    public Dictionary<string,int> SpawnHalf = [];
    public int BaseLevel = 1, HistoryMagic, HistorySkill, WeaponRate, EquipRate;
    public string? WeaponId;
    public HashSet<Biome>? Biomes;
    public bool FlasiaOnly, Bandit;
    internal bool Inhabits(Biome biome, bool flasia) =>
        (!FlasiaOnly || flasia) && (Biomes == null || Biomes.Contains(biome));
    public string[] Abilities = [];
    public string[] Traits = [];
    public string Lineage = Name;
    public int Tier = 1;
    public SexRule SexRule;
    public Sex? FixedSex => SexRule switch
    {
        SexRule.Male => Sex.Male,
        SexRule.Female => Sex.Female,
        SexRule.Unknown => Sex.Unknown,
        _ => null
    };
    public int PartsDefenceValue, DefenceValue, DodgeValue, AccuracyValue, AttackDiceBonus, MaxAttackDiceBonus, AttackDamageBonus;

    // Bind the race once. Spawn levels never multiply these combat offsets.
    internal void SetBaseCombat(int ppv, int pv, int dv, int accuracy, int dice, int damage)
    {
        PartsDefenceValue = ppv + SkillOffsets.PartsDefenceValue;
        DefenceValue = pv + SkillOffsets.DefenceValue;
        DodgeValue = dv + SkillOffsets.DodgeValue;
        AccuracyValue = accuracy + SkillOffsets.AccuracyValue;
        AttackDiceBonus = dice + SkillOffsets.AttackDiceBonus;
        MaxAttackDiceBonus = dice + SkillOffsets.MaxAttackDiceBonus;
        AttackDamageBonus = damage + SkillOffsets.AttackDamageBonus;
    }

    public bool Territorial, Flies, ColdBlooded, Archer;
    // A missing cycle on a procedurally built beast or giant is rolled per individual.
    public ActivityCycle? Cycle;
    public string ArrowAttack = "";
    public string Attacks = Body.Attacks;
    public bool HasVitality = true;
    public Intellect Wits;
    public Diet Diet;
    public string Title = Name, Description = "", Background = "", Skill = "", Resist = "";
    public bool Boss, Named;
    public string BossName = "";
    public Dictionary<string, int> Affinities = [];

    public void Apply(Actor a)
    {
        a.Species = Name;
        a.RaceId = Lineage;
        Family.SetRates(a);
        a.PainOffset = a.BleedReserve = a.WetTurns = 0;
        a.OpenStumps = 0;
        a.StumpSource = null;
        a.AttackSet = Attacks;
        a.NaturalAttacks = null;
        a.Traits = new(Traits);
        if (FixedSex is { } sex) a.Sex = sex;
        a.Wits = Wits;
        a.HasVitality = HasVitality;
        a.VitalLoss = 0;
        a.Unconscious = false;
        a.Glyph = a.Role == Role.Player ? '@' : Glyph;
        Body.Build(a, Flies);
        Stats.Initialize(a, InitialStats);
        a.PartsDefenceValue = PartsDefenceValue;
        a.DefenceValue = DefenceValue;
        a.DodgeValue = DodgeValue;
        a.AccuracyValue = AccuracyValue;
        a.AttackDiceBonus = AttackDiceBonus;
        a.AttackDamageBonus = AttackDamageBonus;
        a.Diet = a.HasTrait("NoNeedFood") ? Diet.None : Diet;
        a.Territorial = Territorial;
        if (Cycle is { } cycle) a.Cycle = cycle;
        a.Flies = Flies;
        a.ColdBlooded = ColdBlooded;
        a.Resist = Resist;
        a.Innate = new(Affinities);
        a.Wounds.Clear();
        if (Skill.Length > 0) a.Skills.Add(Skill);
        a.Skills.AddRange(Abilities);
    }
}

internal static class CreatureDefinitions
{
    internal sealed record People(CreatureDefinition Type, int Weight, int GoldBonus, bool LongEars, string Gift);
    internal sealed class Offsets(Dictionary<string, int> levels, int? diceCap)
    {
        public IReadOnlyDictionary<string, int> Levels { get; } = levels;
        public int[] Attributes { get; } = Stats.Keys.Select(key => levels.GetValueOrDefault(key)).ToArray();
        public int PartsDefenceValue => Levels.GetValueOrDefault("Status:PartsDefenceValue");
        public int DefenceValue => Levels.GetValueOrDefault("Status:DefenceValue");
        public int DodgeValue => Levels.GetValueOrDefault("Status:DodgeValue");
        public int AccuracyValue => Levels.GetValueOrDefault("Status:AccuracyValue");
        public int AttackDiceBonus => Levels.GetValueOrDefault("Status:AttackDiceBonus");
        public int MaxAttackDiceBonus => diceCap ?? AttackDiceBonus;
        public int AttackDamageBonus => Levels.GetValueOrDefault("Status:AttackDamageBonus");

        public void ApplyCombat(Actor a, Func<int, int, int>? roll = null)
        {
            a.PartsDefenceValue += PartsDefenceValue;
            a.DefenceValue += DefenceValue;
            a.DodgeValue += DodgeValue;
            a.AccuracyValue += AccuracyValue;
            a.AttackDiceBonus += diceCap is int max && max > AttackDiceBonus && roll != null
                ? roll(AttackDiceBonus, max + 1) : AttackDiceBonus;
            a.AttackDamageBonus += AttackDamageBonus;
        }
    }

    internal sealed record Job(Offsets SkillOffsets, int[] Colors,
        int BaseLevel, int HistoryMagic, int HistorySkill, Dictionary<string,int> SpawnHalf, int? HalfChance, bool PureOnly, string[] Races)
    {
        public People[] Candidates { get; set; } = [];

        public void ApplyCombat(Actor a, Func<int, int, int> roll) => SkillOffsets.ApplyCombat(a, roll);
    }
    internal sealed record Limb(string Name, int Bonus, string Method, bool Wings = false);
    internal sealed record Mutation(int MinPercent, int MaxPercent, int MinSkills, int MaxSkills,
        string[] Forms, string[] Hides, string[] Wards, string[] Skills, int NoVitalityChance, int NoVitalityFormChance,
        string[] FormMethods);

    public static People[] Playable { get; internal set; } = [];
    public static People[] TownRaces { get; private set; } = [];
    internal static IEnumerable<CreatureDefinition> All => TownRaces.Select(p => p.Type)
        .Concat(Monsters).Concat(Bandits).Concat(Wildlife.SelectMany(row => row)).Concat(fixedCreatures).Concat(Special.Values).Distinct();
    public static People[] Residents { get; private set; } = [];
    public static Dictionary<Role, Job> Jobs { get; private set; } = [];
    public static CreatureDefinition[][] Wildlife { get; private set; } = [];
    public static CreatureDefinition[] Monsters { get; private set; } = [];
    public static CreatureDefinition[] Bandits { get; private set; } = [];
    static CreatureDefinition[] fixedCreatures = [];
    static Dictionary<string, CreatureDefinition> entries = [], byId = [];
    internal static CreatureDefinition? Reference(string id) => byId.GetValueOrDefault(id) ?? Find(id);
    internal static CreatureDefinition? Find(string name) => entries.GetValueOrDefault(name);
    // A unique individual may have the same species label as an ordinary form.
    // Residents borrow a town race, so their own ID has no separate anatomy.
    internal static CreatureDefinition? ForActor(Actor actor) =>
        actor.UniqueNpcId is { } id && byId.TryGetValue(id, out var type) ? type : Find(actor.Species);
    internal static string RaceOf(string name) => Find(name)?.Lineage ?? name;
    public static CreatureDefinition[] Enemies { get; private set; } = [];
    public static Dictionary<Role, CreatureDefinition> Special { get; private set; } = [];
    public static Limb[] Front { get; private set; } = [];
    public static Limb[] Rear { get; private set; } = [];
    public static Mutation Mutations { get; private set; } = null!;

    static string[] Words(XElement e, string name)
    {
        var words = e.Required(name).Split(name is "forms" or "hides" ? ['|'] : (char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Distinct().Count() != words.Length) throw e.Error(Loc.T("Runtime.CreatureDefinitions.Words.01", name));
        return words;
    }

    internal static Offsets ReadOffsets(XElement e, bool allowRange)
    {
        Dictionary<string, int> levels = [];
        int? diceCap = null;
        foreach (var row in e.Elements("SkillOffset"))
        {
            row.Only("skillID", "level", "maxLevel");
            string key = row.Required("skillID");
            var (min, max) = Stats.Keys.Contains(key) ? (-98, 98) :
                key.StartsWith("Status:", StringComparison.Ordinal) ? (-999, 999) : (1, Society.MaxWeaponLevel);
            int value = row.Number("level", min, max);
            if (!levels.TryAdd(key, value))
                throw row.Error(Loc.T("Runtime.CreatureDefinitions.ReadOffsets.Duplicate", key));
            if (row.Attribute("maxLevel") == null) continue;
            if (!allowRange || key != "Status:AttackDiceBonus")
                throw row.Error(Loc.Text("Runtime.CreatureDefinitions.DamageRange"));
            diceCap = row.Number("maxLevel", value, max);
        }
        return new(levels, diceCap);
    }

    static int Color(XElement e, string rgb) =>
        Util_Color.TryParseRgb(rgb, out int n)
            ? n : throw e.Error(Loc.T("Runtime.CreatureDefinitions.Color.01", rgb));

    static string VerifySkill(XElement e, string skill) => skill switch
    {
        "HealingSong" or "Tremor" => skill,
        _ when FixedFormulas.Is(Kind.Book, skill) => skill,
        _ when EnemySkills.Custom(skill) || SharedEffects.Skill(skill, out _) => skill,
        _ when ElementData.Attacks.ContainsKey(skill) => skill,
        _ => throw e.Error(Loc.T("Runtime.CreatureDefinitions.VerifySkill.01", skill))
    };

    static string VerifyResist(XElement e, string value) => value switch
    {
        _ when ElementData.Names.Contains(value) => value,
        _ => throw e.Error(Loc.T("Runtime.CreatureDefinitions.VerifyResist.01", value))
    };

    static Mutation ReadMutation(XElement e)
    {
        e.Only("minPercent", "maxPercent", "minSkills", "maxSkills", "forms", "hides", "wards", "skills", "noVitalityChance", "noVitalityFormChance", "formMethods");
        var forms = Words(e, "forms");
        var methods = e.Attribute("formMethods") == null ? [] :
            e.Required("formMethods").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (methods.Length > 0 && methods.Length != forms.Length)
            throw e.Error(Loc.Text("Runtime.CreatureDefinitions.ReadMutation.01"));
        foreach (string id in methods) AttackMethods.CheckMethod(e, id);
        var skills = Words(e, "skills").Select(s => VerifySkill(e, s)).Where(SharedEffects.SkillAllowed)
            .Where(s => !SharedEffects.Skill(s, out var id) || SharedEffects.Of(id).Pool > 0).Distinct().ToArray();
        if (skills.Length == 0) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.ReadMutation.02"));
        var wards = Words(e, "wards").Select(s => VerifyResist(e, s)).ToArray();
        int min = e.Number("minPercent", 1, 500), minSkills = e.Number("minSkills", 1, skills.Length);
        return new(min, e.Number("maxPercent", min, 500), minSkills, e.Number("maxSkills", minSkills, skills.Length),
            forms, Words(e, "hides"), wards, skills,
            e.Number("noVitalityChance", 0, 100), e.Number("noVitalityFormChance", 0, 100), methods);
    }

    static Dictionary<string, BodyDefinition> LoadBodies(XElement root)
    {
        root.Only();
        Dictionary<string, BodyDefinition> bodies = [];
        List<Limb> front = [], rear = [];
        foreach (var e in root.Elements())
        {
            if (e.Name == "Body")
            {
                var id = e.Required("id");
                if (!bodies.TryAdd(id, BodyDefinition.Read(e))) throw e.Error(Loc.T("Runtime.CreatureDefinitions.LoadBodies.01", id));
            }
            else if (e.Name == "Front" && !e.HasElements)
            {
                e.Only("name", "attackDiceBonus", "wings", "method");
                bool wings = e.Flag("wings");
                front.Add(new(e.Required("name"), e.Number("attackDiceBonus", 0, 99), AttackMethods.LimbMethod(e, wings), wings));
            }
            else if (e.Name == "Rear" && !e.HasElements)
            {
                e.Only("name", "defense", "method");
                rear.Add(new(e.Required("name"), e.Number("defense", 0, 99), AttackMethods.LimbMethod(e)));
            }
            else throw e.Error(Loc.Text("Runtime.CreatureDefinitions.LoadBodies.02"));
        }
        if (front.Count == 0 || rear.Count == 0) throw root.Error(Loc.Text("Runtime.CreatureDefinitions.LoadBodies.03"));
        Front = front.ToArray();
        Rear = rear.ToArray();
        return bodies;
    }

    public static void Load()
    {
        PartRules.Load();
        WoundDefinitions.Load();
        var bodies = LoadBodies(XmlData.Root("Bodies.xml", "Bodies"));
        var root = XmlData.Root("Creatures.xml", "Creatures");
        root.Only();
        HashSet<(Role, string)> names = [];
        List<CreatureDefinition> fixedTypes = [];
        Dictionary<string, CreatureDefinition> animalsById = [];
        CreatureDefinition ReadAnimal(XElement e, int color)
        {
            string id = e.Required("id");
            if (!animalsById.TryGetValue(id, out var type)) animalsById.Add(id, type = Read(e, Role.Animal, color));
            return type;
        }
        CreatureDefinition Read(XElement e, Role role, int color = 0)
        {
            bool random = e.Flag("isRandomNPC");
            string[] extra = role switch
            {
                Role.Player => ["diet", "weight", "longEars", "gift"],
                Role.Animal => ["color", "diet", "territorial", "title", "boss", "bossName"],
                Role.Monster => ["color", "skill", "resist", "tier", "archer", "arrowAttack", "title", "boss", "bossName"],
                Role.Boss => ["color", "skill", "resist", "title", "description", "background"],
                _ => ["color", "role", "named", "title"]
            };
            if (random && role is Role.Monster or Role.Animal) extra = [..extra, "named"];
            e.Only(["id", "isUnique", "isRandomNPC", "name", "glyph", "body", "weaponRate", "equipRate", "weaponID", "biomes", "flasiaOnly", "bandit", "flies", "affinity", "vitality", "wits", "sex", "cycle", "traits", "coldBlooded", "attacks", "baseLevel", "historyMagic", "historySkill",
                "lineage", "halfChance", "spawnHalf", "ecology", "juvenile", "pureOnly", .. extra]);
            string name = e.Required("name"), id = e.Required("body");
            if (!names.Add((role, name))) throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.01", role, name));
            if (!bodies.TryGetValue(id, out var body)) throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.02", id));
            if (e.Attribute("color") != null) color = Color(e, e.Required("color"));
            else if (role is not (Role.Player or Role.Animal)) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.03"));
            var offsets = ReadOffsets(e, random || role is Role.Beast or Role.Demon or Role.Giant);
            var type = new CreatureDefinition(name, e.Glyph(), body, offsets, role, color)
            {
                Id = e.Required("id"),
                IsUnique = e.Flag("isUnique"),
                IsRandomNPC = random,
                EcologyId = e.Attribute("ecology") == null ? null : e.Required("ecology"),
                Juvenile = e.Flag("juvenile"),
                PureOnly = e.Flag("pureOnly"),
                WeaponRate = e.IntOr("weaponRate", role is Role.Player or Role.Demon or Role.Giant ? 100 : 0, 0, 100),
                EquipRate = e.IntOr("equipRate", role is Role.Player or Role.Demon or Role.Giant ? 100 : 0, 0, 100),
                WeaponId = (string?)e.Attribute("weaponID"),
                Biomes = e.Attribute("biomes") != null ? Words(e, "biomes").Select(BiomeData.Parse).ToHashSet() : null,
                FlasiaOnly = e.Flag("flasiaOnly"),
                Bandit = e.Flag("bandit"),
                SpawnHalf = Family.ReadHybrids(e),
                HalfChance = Family.Chance(e),
                BaseLevel = e.IntOr("baseLevel", 1, 1, 200),
                HistoryMagic = e.IntOr("historyMagic", 0, 0, 100),
                HistorySkill = e.IntOr("historySkill", 0, 0, 100),
                Wits = e.Attribute("wits") != null ? e.Choice<Intellect>("wits") :
                    role == Role.Animal ? Intellect.None : Intellect.Human,
                HasVitality = e.Attribute("vitality") == null || e.Flag("vitality"),
                Attacks = AttackMethods.SetId(e, body.Attacks),
                Flies = e.Flag("flies"),
                ColdBlooded = e.Flag("coldBlooded"),
                Archer = e.Flag("archer"),
                Named = e.Flag("named"),
                Boss = e.Flag("boss"),
                Cycle = e.Attribute("cycle") != null ? e.Choice<ActivityCycle>("cycle") : role switch
                {
                    Role.Demon => ActivityCycle.Tireless,
                    _ when random => null,
                    _ => ActivityCycle.Diurnal
                },
                Territorial = e.Flag("territorial")
            };
            if (type.IsUnique && (type.Named || type.Boss || type.Juvenile))
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.04"));
            if (type.FlasiaOnly && (role != Role.Monster || type.Boss || type.Bandit))
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.05"));
            if (type.Bandit && (role != Role.Monster || type.Boss))
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.06"));
            if (role == Role.Demon && type.Cycle != ActivityCycle.Tireless)
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.07"), "cycle");
            if (type.Archer && !body.Armed) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.08"));
            if (e.Attribute("arrowAttack") != null)
            {
                type.ArrowAttack = e.Required("arrowAttack");
                if (!type.Archer || !ElementData.Attacks.ContainsKey(type.ArrowAttack) &&
                    !SharedEffects.Skill(type.ArrowAttack, out _))
                    throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.09"));
            }
            if (e.Attribute("sex") != null) type.SexRule = e.Choice<SexRule>("sex");
            if (e.Attribute("traits") != null) type.Traits = Traits.Read(e);
            if (e.Attribute("tier") != null) type.Tier = e.Number("tier", 1, 5);
            if (e.Attribute("lineage") != null) type.Lineage = e.Required("lineage");
            if (type.WeaponId is { } weapon && (!ItemDefinitions.All.TryGetValue(weapon, out var item) || item.Kind != Kind.Weapon))
                throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.11", weapon));
            if (role is Role.Player or Role.Animal) type.Diet = e.Choice<Diet>("diet");
            if (role == Role.Animal && type.Diet is not (Diet.Herbivore or Diet.Carnivore))
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.12"));
            if (e.Attribute("skill") != null) type.Skill = VerifySkill(e, e.Required("skill"));
            List<string> abilities = [];
            foreach (var child in e.Elements())
            {
                if (child.HasElements) throw child.Error(Loc.Text("Runtime.CreatureDefinitions.Load.13"));
                if (child.Name == "SkillOffset") continue;
                if (child.Name == "Ability")
                {
                    child.Only("id");
                    string skill = VerifySkill(child, child.Required("id"));
                    if (skill == type.Skill || abilities.Contains(skill)) throw child.Error(Loc.T("Runtime.CreatureDefinitions.Load.15", skill));
                    abilities.Add(skill);
                }
                else throw child.Error(Loc.Text("Runtime.CreatureDefinitions.Load.16"));
            }
            type.Abilities = abilities.ToArray();
            if (e.Attribute("resist") != null)
            {
                type.Resist = e.Required("resist");
                type.Affinities[VerifyResist(e, type.Resist)] = 13;
            }
            if (e.Attribute("affinity") != null)
                foreach (string value in Words(e, "affinity"))
                {
                    string[] fields = value.Split(':');
                    if (fields.Length != 2 || !int.TryParse(fields[1], out int rank) || rank is < -20 or > 20 ||
                        !type.Affinities.TryAdd(VerifyResist(e, fields[0]), rank))
                        throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.17", value));
                }
            if (role == Role.Boss || e.Attribute("title") != null) type.Title = e.Required("title");
            if (type.Named && e.Attribute("title") != null)
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.18"));
            if (e.Attribute("bossName") != null)
            {
                if (!type.Boss) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.19"));
                type.BossName = e.Required("bossName");
                if (type.BossName == type.Title || type.BossName == name)
                    throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.20"));
            }
            if (role == Role.Boss)
            {
                type.Description = Loc.Xml("UniqueNPC", type.Id, "description", e.Required("description"));
                if (e.Attribute("background") != null)
                    type.Background = Loc.Xml("UniqueNPC", type.Id, "background", e.Required("background"));
            }
            if (random)
            {
                // Wings may replace free forelimbs. Never duplicate a wing pair or orphan the hands.
                bool wingAnchors = body.Slots[2] == BodySlot.LeftWing;
                bool keepArms = body.Armed || body.Slots.Contains(BodySlot.LeftHand) ||
                    body.Slots.Contains(BodySlot.LeftWing) && (!body.OptionalWings || type.Flies);
                type.FrontChoices = wingAnchors ? Front.Where(f => f.Wings).ToArray()
                    : keepArms ? Front.Where(f => !f.Wings).ToArray() : Front;
                if (type.FrontChoices.Length == 0) throw e.Error($"NPCDef / {type.Id} / BeastLimb");
            }
            return type;
        }

        List<People> people = [];
        List<CreatureDefinition> monsters = [];
        Dictionary<Role, CreatureDefinition> special = [];
        Dictionary<Role, Job> jobs = [];
        Role[] townsfolk = [Role.Resident, Role.Merchant, Role.Recruit, Role.Captive, Role.Guard];
        CreatureDefinition[][] wildlife = new CreatureDefinition[BiomeData.All.Length][];
        Mutation? mutation = null;
        foreach (var e in root.Elements())
        {
            if (e.Name == "Mutation" && e.HasElements || e.Name == "Job" && e.Elements().Any(x => x.Name != "SkillOffset" || x.HasElements))
                throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.13"));
            switch (e.Name.ToString())
            {
                case "Boss":
                case "Resident":
                    // Read the boss below. The profiles also need races and skills.
                    break;
                case "People":
                    var raceType = Read(e, Role.Player);
                    people.Add(new(raceType, e.Number("weight", 1, 100),
                        raceType.Traits.Sum(id => Traits.Of(id).StartGold), e.Flag("longEars"), e.Required("gift")));
                    break;
                case "Job":
                    e.Only("role", "races", "colors", "baseLevel",
                        "historyMagic", "historySkill", "spawnHalf", "halfChance", "pureOnly");
                    var role = e.Choice<Role>("role");
                    if (!townsfolk.Contains(role) || !jobs.TryAdd(role, new(ReadOffsets(e, true),
                        Words(e, "colors").Select(rgb => Color(e, rgb)).ToArray(),
                        e.IntOr("baseLevel", 1, 1, 200),
                        e.IntOr("historyMagic", 0, 0, 100), e.IntOr("historySkill", 0, 0, 100), Family.ReadHybrids(e), Family.Chance(e), e.Flag("pureOnly"),
                        e.Attribute("races") == null ? [] : Words(e,"races").Distinct().ToArray())))
                        throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.21", role));
                    break;
                case "Wildlife":
                    e.Only("biome", "color");
                    int biome = (int)BiomeData.Parse(e.Required("biome")), color = Color(e, e.Required("color"));
                    if (wildlife[biome] != null || !e.HasElements && biome != (int)Biome.Ocean) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.22"));
                    var animals = e.Elements().Select(animal => animal.Name == "Animal"
                        ? ReadAnimal(animal, color) : throw animal.Error(Loc.Text("Runtime.CreatureDefinitions.Load.23"))).ToArray();
                    fixedTypes.AddRange(animals.Where(a => a.IsUnique));
                    wildlife[biome] = animals.Where(a => !a.IsUnique).ToArray();
                    if (wildlife[biome].Length == 0 && biome != (int)Biome.Ocean) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.24"));
                    break;
                case "Monster":
                    var monster = Read(e, Role.Monster);
                    (monster.IsUnique ? fixedTypes : monsters).Add(monster);
                    break;
                case "Unique":
                    Role kind = e.Choice<Role>("role");
                    if (kind is not (Role.Beast or Role.Demon or Role.Giant) ||
                        !special.TryAdd(kind, Read(e, kind))) throw e.Error(Loc.T("Runtime.CreatureDefinitions.Load.25", kind));
                    break;
                case "Mutation":
                    if (mutation != null) throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.26"));
                    mutation = ReadMutation(e);
                    break;
                default: throw e.Error(Loc.Text("Runtime.CreatureDefinitions.Load.27"));
            }
        }
        special.Add(Role.Boss, Read(UniqueNPC.ReadBoss(root), Role.Boss));
        fixedCreatures = fixedTypes.ToArray();
        if (people.Count < 2 || jobs.Count != townsfolk.Length) throw root.Error(Loc.Text("Runtime.CreatureDefinitions.Load.28"));
        foreach (var def in BiomeData.All)
            if (def.Wildlife != null && wildlife[(int)def.Key] == null)
                wildlife[(int)def.Key] = wildlife[(int)BiomeData.Parse(def.Wildlife)] ??
                    throw root.Error(Loc.T("Runtime.CreatureDefinitions.Load.29", def.Wildlife));
        if (wildlife.Any(row => row == null)) throw root.Error(Loc.Text("Runtime.CreatureDefinitions.Load.30"));
        if (monsters.Count == 0 || special.Count != 4 || mutation == null)
            throw root.Error(Loc.Text("Runtime.CreatureDefinitions.Load.31"));
        TownRaces = Playable = people.ToArray();
        Residents = people.SelectMany(r => Enumerable.Repeat(r, r.Weight)).ToArray();
        foreach (var (role, job) in jobs)
        {
            job.Candidates = job.Races.Length == 0 ? Residents : Residents.Where(c => job.Races.Contains(c.Type.Lineage)).ToArray();
            if (job.Candidates.Length == 0) throw root.Error(Loc.T("Runtime.CreatureDefinitions.Load.32", role));
        }
        Jobs = jobs;
        Wildlife = wildlife;
        Bandits = monsters.Where(m => m.Bandit).ToArray();
        Monsters = monsters.Where(m => !m.Bandit).ToArray();
        var fixedNames = new HashSet<string> { special[Role.Boss].Title };
        foreach (var def in monsters.Concat(wildlife.SelectMany(row => row)).Distinct())
            if (def.BossName.Length > 0 && !fixedNames.Add(def.BossName))
                throw root.Error(Loc.T("Runtime.CreatureDefinitions.Load.33", def.BossName));
        Enemies = [.. Monsters, .. special.Values.Where(t => t.Role != Role.Boss)];
        Special = special;
        entries = All.DistinctBy(c => c.Name).ToDictionary(c => c.Name);
        byId = All.ToDictionary(c => c.Id);
        Mutations = mutation;
    }
}
