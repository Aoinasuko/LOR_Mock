namespace Resanagia;

public partial class Item
{
    // The material is not a rolled affix. Disenchanting, forging and levelling
    // only change Affixes, so they cannot erase or magnify this trait.
    [System.Text.Json.Serialization.JsonIgnore]
    public IEnumerable<GearEffect> GearEffects =>
        Kind is Kind.Weapon or Kind.Armor && MaterialDefinitions.Of(this)?.Innate is { } innate
            ? Affixes.Prepend(innate) : Affixes;
}

public abstract class Material_Behavior : DefinitionBehavior
{
    public virtual void OnGathered(Game game, Actor worker, Item tool, int x, int y, int z, int count) { }
    public virtual void OnForged(Game game, Actor worker, Item product) { }
    public virtual void OnRefined(Game game, Actor worker, Item ore, Item product) { }
}

public static partial class ModApi
{
    public static IEnumerable<string> MaterialIds => MaterialDefinitions.All.Keys;
    public static bool MaterialMatches(string id, string selector) =>
        MaterialDefinitions.All.TryGetValue(id, out var material) && (id == selector || material.Matches(selector));
}

internal sealed record MaterialDef(string Id, string Name, string Kana, string Group,
    int AttackPercent, int DefensePercent, int AccuracyPercent, int EvasionPercent, string? InnateEnchant, int InnateValue,
    bool Burns, bool Corrodes, bool Brittle, int WeightPercent, bool Conductive, bool WaterWeak)
{
    public GearEffect? Innate { get; internal set; }
    public int ArrowBonus => (AttackPercent - 100) / 10;
    public Material_Behavior? Behavior { get; init; }
    public int CollapseDamage { get; init; } = Group switch { "wood" => 10, "stone" => 16, "metal" => 22, _ => 12 };
    public string[] Tags { get; init; } = [];
    internal bool Matches(string key) => key == Group || key.StartsWith('#') && Tags.Contains(key[1..]);
    public string Properties
    {
        get
        {
            List<string> traits = [];
            if (Burns) traits.Add(Loc.Text("Runtime.MaterialDefinitions.Properties.01"));
            if (Corrodes) traits.Add(Loc.Text("Runtime.MaterialDefinitions.Properties.02"));
            if (Brittle) traits.Add(Loc.Text("Runtime.MaterialDefinitions.Properties.03"));
            if (Conductive) traits.Add(Loc.Text("Runtime.MaterialDefinitions.Properties.04"));
            if (WaterWeak) traits.Add(Loc.Text("Runtime.MaterialDefinitions.Properties.05"));
            return traits.Count == 0 ? Loc.T("Text.MaterialDefinitions.Properties.01") : string.Join("・", traits);
        }
    }
}

internal static class MaterialDefinitions
{
    public static IReadOnlyDictionary<string, MaterialDef> All { get; private set; } = new Dictionary<string, MaterialDef>();

    public static MaterialDef? Of(Item item) => All.GetValueOrDefault(item.MaterialId);
    static bool IsGroup(string value) => value is "wood" or "cloth" or "hide" or "stone" or "gem" or "metal" or "other";

    // Material references are shared by the item definitions loaded before Gear.
    public static void BindEnchantments()
    {
        foreach (var material in All.Values)
            if (material.InnateEnchant is { } id)
                material.Innate = Gear.MaterialEffect(id, material.InnateValue);
    }

    public static void Load()
    {
        var root = XmlData.Root("Materials.xml", "Materials");
        root.Only();
        var materials = new Dictionary<string, MaterialDef>();
        foreach (var e in root.Elements())
        {
            if (e.Name != "Material" || e.HasElements || !string.IsNullOrWhiteSpace(e.Value))
                throw e.Error(Loc.Text("Runtime.MaterialDefinitions.Load.01"));
            e.Only("id", "name", "kana", "group", "attackPercent", "defensePercent", "accuracyPercent",
                "evasionPercent", "innateEnchant", "innateValue", "burns", "corrodes", "brittle",
                "weightPercent", "conductive", "waterWeak", "tags", "class", "collapseDamage");
            string id = e.Required("id"), group = e.Required("group");
            var tags = e.Attribute("tags") == null ? [] : e.Required("tags").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (id.StartsWith('#') || tags.Any(t => t.StartsWith('#')) || tags.Distinct().Count() != tags.Length)
                throw e.Error(Loc.Text("Runtime.MaterialDefinitions.Load.02"));
            if (!IsGroup(group)) throw e.Error(Loc.T("Runtime.MaterialDefinitions.Load.03", group));
            if (IsGroup(id) || id.Any(char.IsWhiteSpace)) throw e.Error(Loc.T("Runtime.MaterialDefinitions.Load.04", id));
            bool enchanted = group != "other" || e.Attribute("innateEnchant") != null || e.Attribute("innateValue") != null;
            var material = new MaterialDef(id, e.Required("name"), e.Required("kana"), group,
                e.Number("attackPercent", 1, 1000), e.Number("defensePercent", 1, 1000),
                e.Number("accuracyPercent", 1, 1000), e.Number("evasionPercent", 1, 1000),
                enchanted ? e.Required("innateEnchant") : null, enchanted ? e.Number("innateValue", 1, 20) : 0,
                e.Flag("burns"), e.Flag("corrodes"), e.Flag("brittle"), e.Number("weightPercent", 1, 1000),
                e.Flag("conductive"), e.Flag("waterWeak")) { Tags = tags, Behavior = ModHooks.Bind<Material_Behavior>(e) };
            if (e.Attribute("collapseDamage") != null) material = material with { CollapseDamage = e.Number("collapseDamage", 1, 200) };
            if (!materials.TryAdd(material.Id, material))
                throw e.Error(Loc.T("Runtime.MaterialDefinitions.Load.05", material.Id));
        }
        if (materials.Count == 0) throw root.Error(Loc.Text("Runtime.MaterialDefinitions.Load.06"));
        All = materials;
    }
}
