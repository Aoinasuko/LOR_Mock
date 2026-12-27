using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// References are resolved by (type, ID) only, after all patches and inheritance.
// Some simulation tables use a localized-independent domain key (e.g. a Talent
// enum, a spell name or a species). Only the table boundary needs that key.
internal static class DefinitionReferences
{
    static readonly Dictionary<(string,string), XElement> index = [];

    internal static void Index()
    {
        index.Clear();
        foreach (var type in DomainRows.Domains)
            foreach (var row in DomainRows.For(type))
                index.Add((type, Value(row, "ID")), row);
        foreach (var wound in DomainRows.For("Wound"))
        {
            string id = WoundDefinitions.TraitId(Value(wound, "ID"));
            if (!index.TryAdd(("Trait", id), new XElement("Trait", new XElement("ID", id))))
                throw wound.Error(Loc.T("Runtime.DefinitionReferences.Index.01", id));
        }
        foreach (var source in DomainRows.For("FoodSource").Where(r => (string?)r.Element("Type") == "Fish"))
        {
            if (source.Element("Names") is not { } names) throw source.Error(Loc.Text("Runtime.DefinitionReferences.Index.02"));
            foreach (var fish in DefinitionLists.Entries(names))
            {
                UniqueFields(fish);
                string id = Value(fish, "ID");
                if (fish.Elements().Count() != 2 || !index.TryAdd(("Fish", id), fish))
                    throw fish.Error(Loc.T("Runtime.DefinitionReferences.Index.03", id));
            }
        }
    }

    internal static XElement Find(XElement source, string type, string id)
    {
        if (index.TryGetValue((type, id), out var row)) return row;
        throw source.Error(Loc.T("Runtime.DefinitionReferences.Find.01", source.Name, type, id));
    }

    internal static string Resolve(XElement source, string type, string? id = null)
    {
        var row = Find(source, type, id ?? Text(source));
        return type switch
        {
            "SpellShape" => Value(row, "Form"),
            "ExposurePath" => Value(row, "Method"),
            "Coating" => Value(row, "Effect"),
            "Skill" => Skill(row),
            "Effect" or "Trait" or "Biome" or "AttackMethod" or "Ability" or "Element" or "ElementAttack" => Value(row, "ID"),
            _ => Value(row, "Label")
        };
    }

    internal static string Text(XElement source)
    {
        if (source.HasElements || source.Value.Trim() is not { Length: > 0 } text)
            throw source.Error(Loc.T("Runtime.DefinitionReferences.Text.01", source.Name));
        return text;
    }

    static string Skill(XElement row)
    {
        if (row.Element("Talent") is { } action) return Text(action);
        if (row.Element("AttackID") is { } attack) return Resolve(attack, "ElementAttack");
        return Value(row, "ID");
    }

    internal static string Formula(XElement row) => row.Element("SkillID") is { } skill ? Resolve(skill, "Skill") :
        Value(row, "ID");

    static string QualifiedSkill(XElement field)
    {
        var row = Find(field, "Skill", Text(field));
        return Value(row, "Kind") + ":" + Skill(row);
    }

    // Different sources can have the same display name. Only the specified
    // definition type participates in the lookup.
    internal static string Technique(XElement source, params string[] otherFields)
    {
        var keys = source.Elements().Where(x => !otherFields.Contains(x.Name.LocalName)).ToArray();
        if (keys.Length != 1 || !string.IsNullOrWhiteSpace(source.Nodes().OfType<XText>().FirstOrDefault()?.Value))
            throw source.Error(Loc.Text("Runtime.DefinitionReferences.Technique.01"));
        var key = keys[0];
        return key.Name.LocalName switch
        {
            "AbilityID" => Resolve(key, "Ability"),
            "FormulaID" => Formula(Find(key, "Formula", Text(key))),
            "AttackID" => Resolve(key, "ElementAttack"),
            "EffectID" => "Effect:" + Resolve(key, "Effect"),
            "SkillID" => Resolve(key, "Skill"),
            "Builtin" => Text(key) switch
            {
                "Tremor" => "Tremor", "HealingSong" => "HealingSong",
                "Explosion" => "Explosion", _ => throw key.Error(Loc.Text("Runtime.DefinitionReferences.Technique.02"))
            },
            _ => throw key.Error(Loc.T("Runtime.DefinitionReferences.Technique.03", key.Name))
        };
    }

    internal static bool Skip(XElement row, string field) => row.Name.LocalName switch
    {
        "Skill" => field is "Talent" or "AttackID",
        "Formula" => field is "SkillID" or "Label",
        "Ability" => field == "Label",
        "CombatStyle" => field is "AbilityID" or "AttackID" or "SkillID" or "Builtin",
        _ => false
    };

    internal static string Scalar(XElement row, XElement field)
    {
        string type = row.Name == "li" ? row.Parent!.Name.LocalName : row.Name.LocalName;
        string name = field.Name.LocalName;
        if (field.HasElements && (type,name) is not ("Creature","Skill") and not ("AttackMethod","Effect"))
            throw field.Error(Loc.T("Runtime.DefinitionReferences.Scalar.01", name));
        return (type, name) switch
        {
            ("Creature", "Lineage" or "Species") => Resolve(field, "Race"),
            ("Creature", "Skill") => Technique(field),
            ("AttackMethod","Effect") when field.HasElements => Technique(field),
            ("FishEntries","FishID") => Resolve(field,"Fish"),
            ("Coating","Attack") when index.ContainsKey(("Effect",field.Value)) => "Effect:" + Resolve(field,"Effect"),
            ("Ability" or "Trap" or "Coating", "Attack") or ("Creature","ArrowAttack")
                => Resolve(field, "ElementAttack"),
            ("Element" or "ElementAttack","Label") => Value(row, "ID"),
            ("Skill","ID") => Skill(row),
            ("Skill","Source") or ("Aptitudes","Skill") => QualifiedSkill(field),
            ("Skills","ID") when row.Parent!.Parent!.Name == "Faith" => QualifiedSkill(field),
            ("Recipe","Spell") => Resolve(field,"Skill"),
            ("Formula","ID") => Formula(row),
            ("Encounter","Monster") or ("NpcAction" or "LootDrop" or "CombatRule","Species") => Resolve(field,"Creature"),
            ("CombatRule" or "Doses" or "Plant" or "Ability" or "AttackMethod","Element") => Resolve(field,"Element"),
            ("Doses" or "Ability" or "AttackMethod", "OnHitElement") => Resolve(field,"Element"),
            ("Doses" or "Ability" or "AttackMethod", "OnHitEffect") => Resolve(field,"Effect"),
            ("Doses" or "Ability" or "AttackMethod", "Wound" or "OnHitWound") => Find(field,"Wound", Text(field)).Element("ID")!.Value,
            ("SpellShape","School") => Resolve(field,"Skill"),
            ("Enchantment","Target") when (string?)row.Element("Kind") == "Skill" => QualifiedSkill(field),
            ("CombatStyle","ID") when row.Elements().Any(x => Skip(row, x.Name.LocalName))
                => Technique(row, "ID", "Mode", "Color"),
            ("Prices","Shape") => Resolve(field,"SpellShape"),
            ("Exposure" or "Doses","Method") => Resolve(field, "ExposurePath"),
            ("Mutation" or "Effect" or "Strikes","Element") => Resolve(field, "Element"),
            ("Enchantment","Target") when (string?)row.Element("Kind") == "Burst" && index.ContainsKey(("Effect",field.Value)) => "Effect:" + Resolve(field,"Effect"),
            ("Enchantment","Target") when (string?)row.Element("Kind") is "Resist" or "Burst" or "Elemental" => Resolve(field, "Element"),
            ("Enchantment","Target") when (string?)row.Element("Kind") == "Slayer" && !Gear.SlayerFlag(field.Value) => Resolve(field, index.ContainsKey(("Race",field.Value)) ? "Race" : "Creature"),
            ("Trait","Target") when index.ContainsKey(("Element", field.Value)) => Resolve(field, "Element"),
            ("Item" or "Supplies","Effect") when (string?)row.Element("Kind") is "Book" or "Scroll"
                && field.Value != "Blank" && !index.ContainsKey(("Formula",field.Value)) => Resolve(field,"Skill"),
            ("Item" or "Supplies","Effect") when index.TryGetValue(("Formula",field.Value),out var formula)
                => Formula(formula),
            ("Item" or "Supplies","Effect") when (string?)row.Element("Kind") == "Potion"
                && index.ContainsKey(("Coating", field.Value)) => Resolve(field,"Coating"),
            _ => field.Value
        };
    }
}
