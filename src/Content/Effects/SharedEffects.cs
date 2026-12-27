namespace Resanagia;

[Flags]
public enum EffectSource
{
    Potion = 1, Spell = 2, Wand = 4, Scroll = 8, Plant = 16, Skill = 32,
    Other = 64,
    All = Potion | Spell | Wand | Scroll | Plant | Skill | Other
}

internal sealed record EffectDefinition(Essence Id, string Name, string Element, bool Harmful, int Risk, int Pool, string Description)
{
    public string ItemName { get; init; } = Name;
    public EffectSource Sources { get; init; } = EffectSource.All;
    public Dictionary<(EffectSource, Shape?), EffectPrices.Range> Prices { get; init; } = [];
    public bool Fatal { get; init; }
    public int CastDifficulty { get; init; }
    public string[] Elements { get; init; } = [Element];
    public bool IgnoresResistance => Id is Essence.SoulBurn or Essence.Vulnerable;
}

internal static class SharedEffects
{
    static readonly Essence[] core = Enum.GetValues<Essence>();
    public static Essence[] All { get; private set; } = core;
    public static Essence[] Pool { get; private set; } = core;
    public static Essence[] RawPlants { get; private set; } = [];
    internal static Essence[] Refined { get; private set; } = [];
    internal static Essence[] ScrollOnly { get; private set; } = [];
    internal static Essence[] WandOnly { get; private set; } = [];
    static readonly Dictionary<Essence, EffectDefinition> definitions = [];
    static readonly Dictionary<string, Essence> names = new(StringComparer.Ordinal);
    static readonly Dictionary<Essence, string> keys = [];
    static readonly Dictionary<Essence, Effect_Behavior> behaviors = [];
    public static string Key(Essence id) => keys[id];
    public static bool TryResolve(string key, out Essence id) => names.TryGetValue(key, out id);
    public static Effect_Behavior? Behavior(Essence id) => behaviors.GetValueOrDefault(id);
    public static EffectDefinition Of(Essence id) => definitions[id];

    // Saves contain numeric Essence values. Reserve a high range and reject
    // collisions so adding or reordering mods never renumbers existing effects.
    internal static Essence CustomId(string key)
    {
        uint h = 2166136261u;
        foreach (var c in key) h = unchecked((h ^ c) * 16777619u);
        return (Essence)((h & 0x3fffffff) | 0x40000000);
    }

    internal static EffectSource ReadSources(System.Xml.Linq.XElement row)
    {
        if (row.Attribute("sources") == null) return EffectSource.All;
        EffectSource mask = 0;
        foreach (var token in row.Required("sources").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Enum.TryParse<EffectSource>(token, out var source) || !Enum.IsDefined(source) ||
                source is EffectSource.All or EffectSource.Other || source.ToString() != token || (mask & source) != 0)
                throw row.Error(Loc.T("Runtime.SharedEffects.ReadSources.01", token), "sources");
            mask |= source;
        }
        if (mask == 0) throw row.Error(Loc.Text("Runtime.SharedEffects.ReadSources.02"), "sources");
        return mask;
    }

    internal static bool Allows(Essence id, EffectSource source) => (Of(id).Sources & source) == source;
    internal static bool SkillAllowed(string key) => !Skill(key, out var id) || Allows(id, EffectSource.Skill);
    internal static bool Allows(Formula f, EffectSource source) =>
        f.Effects.All(d => Allows(d.Effect, source) && (d.OnHit == null || Allows(d.OnHit.Effect, source)) && (d.Content == null || Allows(d.Content.Value, source)));

    public static void Load()
    {
        definitions.Clear();
        names.Clear();
        keys.Clear();
        behaviors.Clear();
        foreach (var id in core)
        {
            names.Add(id.ToString(), id);
            keys.Add(id, id.ToString());
        }
        {
            var root = XmlData.Root("Effects.xml", "Effects");
            const string table = "Effects";
            root.Only();
            foreach (var e in root.Elements())
            {
                if (e.Name != "Effect") throw e.Error(Loc.Text("Runtime.SharedEffects.Load.01"));
                e.Only("id", "name", "itemName", "element", "elements", "harmful", "risk", "pool", "description", "class", "sources", "fatal", "castDifficulty");
                string key = e.Required("id");
                var handler = ModHooks.Bind<Effect_Behavior>(e);
                if (!TryResolve(key, out var id))
                {
                    if (handler == null || key.Any(char.IsWhiteSpace) || !key.Any(char.IsAsciiLetter))
                        throw e.Error(Loc.T("Runtime.SharedEffects.Load.02", key));
                    id = CustomId(key);
                    if (!keys.TryAdd(id, key)) throw e.Error(Loc.T("Runtime.SharedEffects.Load.03", key, keys[id]));
                    names.Add(key, id);
                }
                if (id == Essence.RestoreParts) handler ??= new Effect_RestoreParts { Id = key };
                if (id == Essence.Enhance) handler ??= new Effect_Enhance { Id = key };
                if (id == Essence.Charm) handler ??= new Effect_Charm { Id = key };
                if (id == Essence.Hallucination) handler ??= new Effect_Hallucination { Id = key };
                if (handler != null && !behaviors.TryAdd(id, handler)) throw e.Error(Loc.T("Runtime.SharedEffects.Load.04", key));
                if ((e.Attribute("element") == null) == (e.Attribute("elements") == null))
                    throw e.Error(Loc.Text("Runtime.SharedEffects.Load.05"));
                var elements = (e.IfPresent("elements") ?? e.Required("element")).Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int pool = e.Number("pool", 0, 100);
                if (pool is not (0 or 30 or 60 or 100)) throw e.Error(Loc.Text("Runtime.SharedEffects.Load.06"));
                if (elements.Length == 0 || elements.Any(x => !ElementData.Names.Contains(x)) || elements.Distinct().Count() != elements.Length)
                    throw e.Error(Loc.Text("Runtime.SharedEffects.Load.07"));
                string name = e.Required("name");
                string itemName = e.IfPresent("itemName") ?? Loc.Xml(table, key, "name", name);
                var definition = new EffectDefinition(id, name, elements[0], e.Flag("harmful"),
                    e.Number("risk", 1, 5), pool, e.Required("description"))
                {
                    CastDifficulty = e.IntOr("castDifficulty", 0, 0, 30),
                    Elements = elements, Fatal = e.Flag("fatal"), Sources = ReadSources(e), Prices = EffectPrices.Read(e), ItemName = Loc.Xml(table, key, "itemName", itemName)
                };
                if (!definitions.TryAdd(id, definition)) throw e.Error(Loc.T("Runtime.SharedEffects.Load.04", id));
            }
        }
        foreach (var id in core) if (!definitions.ContainsKey(id)) throw new InvalidDataException(Loc.T("Runtime.SharedEffects.Load.08", id));
        All = names.Values.ToArray();
        Pool = All.Where(id => Of(id).Pool > 0).ToArray();
        RawPlants = Pool.Where(id => Allows(id, EffectSource.Plant)).ToArray();
        Refined = Pool.Where(id => Allows(id, EffectSource.Potion) && !Allows(id, EffectSource.Plant) &&
            id != Essence.Enhance).ToArray();
        ScrollOnly = Pool.Where(id => Allows(id, EffectSource.Scroll) && !Allows(id, EffectSource.Spell)).ToArray();
        WandOnly = Pool.Where(id => Allows(id, EffectSource.Wand) && !Allows(id, EffectSource.Spell)).ToArray();
        if (RawPlants.Length == 0) throw new InvalidDataException(Loc.Text("Runtime.SharedEffects.Load.09"));
    }

    // One independent admission roll per candidate. Selection is uniform over
    // survivors. A catalog change cannot shift the main world-history stream.
    internal static bool Admitted(Essence id, int roll) => roll < Of(id).Pool;
    public static Essence? Draw(Random rng, IEnumerable<Essence> choices, EffectSource source = EffectSource.Other)
    {
        var table = new Random(rng.Next());
        Essence? chosen = null;
        int count = 0;
        foreach (var id in choices)
            if (Allows(id, source) && Admitted(id, table.Next(100)) && table.Next(++count) == 0) chosen = id;
        return chosen;
    }

    public static Essence Pick(Random rng, Essence[] choices, EffectSource source = EffectSource.Other)
    {
        if (!choices.Any(id => Allows(id, source) && Of(id).Pool > 0)) throw new InvalidDataException(Loc.T("Runtime.SharedEffects.Pick.01", source));
        while (true)
            if (Draw(rng, choices, source) is { } id) return id;
    }

    // A dose carries its own immutable birth seed. No string.GetHashCode
    // (whose randomized salt changes on restart) and no mutable combat RNG.
    public static int Seed(Game g, string id, int index = 0)
    {
        uint h = unchecked((uint)g.Seed ^ 2166136261u);
        foreach (var ch in id) h = unchecked((h ^ ch) * 16777619u);
        return (int)(WorldGen.Sample((int)h, index, g.Seed) & 0x7fffffff) | 1;
    }

    // An entire formula has one element, chosen once from the union of its effects.
    public static Dose[] Stamp(Game g, string key, Dose[] doses)
    {
        if (doses.Length == 0) return [];
        var elements = doses.SelectMany(d => Of(d.Effect).Elements).Distinct().ToArray();
        var element = doses.Select(d => d.Element).FirstOrDefault(x => !string.IsNullOrEmpty(x))
            ?? elements[Seed(g, key, -1) % elements.Length];
        return doses.Select((d, i) =>
        {
            int seed = d.Seed != 0 ? d.Seed : Seed(g, key, i);
            var wound = d.Wound.Length != 0 ? d.Wound : d.Effect == Essence.Damage
                ? WoundDefinitions.ForElement(element, seed) : "";
            var hit = d.Effect == Essence.Tick ? HitSpells.Delay(d.Power, seed, d.OnHit) : d.OnHit;
            return d with { Element = element, Wound = wound, Seed = seed, Content = Sim.Payload(g, d.Effect, seed), OnHit = hit };
        }).ToArray();
    }

    public static bool Skill(string name, out Essence effect)
    {
        effect = default;
        return name.StartsWith("Effect:", StringComparison.Ordinal) &&
            names.GetAlternateLookup<ReadOnlySpan<char>>().TryGetValue(name.AsSpan("Effect:".Length), out effect);
    }

    // Attribute attacks (e.g. a guild spell) describe contact and inhalation
    // separately. Use the same effect IDs for their labels and prices.
    internal static IEnumerable<Essence> AttackEffects(string skill)
    {
        if (!ElementData.Attacks.TryGetValue(skill, out var attack)) yield break;
        foreach (var rule in attack.Touch.Concat(attack.Inhale))
        {
            if (rule.Chance <= 0) continue;
            Essence? effect = rule.Op switch
            {
                EffectOp.Shared => rule.Effect,
                EffectOp.Venom => Essence.Poison,
                EffectOp.Nerve => Essence.Paralysis,
                EffectOp.Mutate => Essence.Mutation,
                _ => TryResolve(rule.Op.ToString(), out var id) ? id : null
            };
            if (effect.HasValue) yield return effect.Value;
        }
    }

    // Built-in supplies without a Formula use their original XML keys.
    internal static Essence? Traditional(string name) => name switch
    {
        "heal" => Essence.Heal, "mana" => Essence.ManaHeal, "antidote" => Essence.Antidote,
        "mutation" => Essence.Mutation, "nerveOil" => Essence.Paralysis, "light" => Essence.Light,
        "ward" => Essence.Ward, "identify" => Essence.Identify, Wands.ChargeSpell => Essence.Charge,
        "fireArrow" or "fireOil" => Essence.Fire, "stormOil" => Essence.Shock,
        _ => Skill(name, out var id) || TryResolve(name, out id) ? id : null
    };

    public static string SkillName(string skill) => Skill(skill, out var effect) ? Of(effect).Name : skill;

    public static string PickSkill(Random rng, string[] skills, IReadOnlyCollection<string> learned)
    {
        var choices = skills.Where(s => SkillAllowed(s) && (!Skill(s, out var id) || Of(id).Pool > 0) && !learned.Contains(s)).ToArray();
        if (choices.Length == 0) throw new ArgumentException(Loc.Text("Runtime.SharedEffects.PickSkill.01"), nameof(skills));
        while (true)
        {
            var table = choices.Where(s => !Skill(s, out var id) || Admitted(id, rng.Next(100))).ToArray();
            if (table.Length > 0) return table[rng.Next(table.Length)];
        }
    }
}
