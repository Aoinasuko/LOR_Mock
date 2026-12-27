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
        foreach (var type in DefinitionTables.Types)
            foreach (var row in Rows(type))
                index.Add((type, Value(row, "ID")), row);
        foreach (var wound in Rows("WoundDef"))
        {
            string id = WoundDefinitions.TraitId(Value(wound, "ID"));
            if (!index.TryAdd(("TraitDef", id), new XElement("TraitDef", new XElement("ID", id))))
                throw wound.Error(Loc.T("Runtime.DefinitionReferences.Index.01", id));
        }
        foreach (var source in Rows("FoodSourceDef").Where(r => (string?)r.Element("Type") == "Fish"))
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
            "SpellShapeDef" => Value(row, "Form"),
            "ExposurePathDef" => Value(row, "Method"),
            "CoatingDef" => Value(row, "Effect"),
            "SkillDef" => Skill(row),
            "EffectDef" or "TraitDef" or "BiomeDef" or "AttackMethodDef" or "AbilityDef" or "ElementDef" or "ElementAttackDef" => Value(row, "ID"),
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
        if (row.Element("AttackID") is { } attack) return Resolve(attack, "ElementAttackDef");
        return Value(row, "ID");
    }

    internal static string Formula(XElement row) => row.Element("SkillID") is { } skill ? Resolve(skill, "SkillDef") :
        Value(row, "ID");

    static string QualifiedSkill(XElement field)
    {
        var row = Find(field, "SkillDef", Text(field));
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
            "AbilityID" => Resolve(key, "AbilityDef"),
            "FormulaID" => Formula(Find(key, "FormulaDef", Text(key))),
            "AttackID" => Resolve(key, "ElementAttackDef"),
            "EffectID" => "Effect:" + Resolve(key, "EffectDef"),
            "SkillID" => Resolve(key, "SkillDef"),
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
        "SkillDef" => field is "Talent" or "AttackID",
        "FormulaDef" => field is "SkillID" or "Label",
        "AbilityDef" => field == "Label",
        "CombatStyleDef" => field is "AbilityID" or "AttackID" or "SkillID" or "Builtin",
        _ => false
    };

    internal static string Scalar(XElement row, XElement field)
    {
        string type = row.Name == "li" ? row.Parent!.Name.LocalName : row.Name.LocalName;
        string name = field.Name.LocalName;
        if (field.HasElements && (type,name) is not ("CreatureDef","Skill") and not ("AttackMethodDef","Effect"))
            throw field.Error(Loc.T("Runtime.DefinitionReferences.Scalar.01", name));
        return (type, name) switch
        {
            ("CreatureDef", "Lineage" or "Species") => Resolve(field, "RaceDef"),
            ("CreatureDef", "Skill") => Technique(field),
            ("AttackMethodDef","Effect") when field.HasElements => Technique(field),
            ("FishList","FishID") => Resolve(field,"Fish"),
            ("CoatingDef","Attack") when index.ContainsKey(("EffectDef",field.Value)) => "Effect:" + Resolve(field,"EffectDef"),
            ("AbilityDef" or "TrapDef" or "CoatingDef", "Attack") or ("CreatureDef","ArrowAttack")
                => Resolve(field, "ElementAttackDef"),
            ("ElementDef" or "ElementAttackDef","Label") => Value(row, "ID"),
            ("SkillDef","ID") => Skill(row),
            ("SkillDef","Source") or ("Aptitudes","Skill") => QualifiedSkill(field),
            ("Skills","ID") when row.Parent!.Parent!.Name == "FaithDef" => QualifiedSkill(field),
            ("RecipeDef","Spell") => Resolve(field,"SkillDef"),
            ("FormulaDef","ID") => Formula(row),
            ("EncounterDef","Monster") or ("NpcActionDef" or "LootDropDef" or "CombatRuleDef","Species") => Resolve(field,"CreatureDef"),
            ("CombatRuleDef" or "Doses" or "PlantDef" or "AbilityDef" or "AttackMethodDef","Element") => Resolve(field,"ElementDef"),
            ("Doses" or "AbilityDef" or "AttackMethodDef", "OnHitElement") => Resolve(field,"ElementDef"),
            ("Doses" or "AbilityDef" or "AttackMethodDef", "OnHitEffect") => Resolve(field,"EffectDef"),
            ("Doses" or "AbilityDef" or "AttackMethodDef", "Wound" or "OnHitWound") => Find(field,"WoundDef", Text(field)).Element("ID")!.Value,
            ("SpellShapeDef","School") => Resolve(field,"SkillDef"),
            ("EnchantmentDef","Target") when (string?)row.Element("Kind") == "Skill" => QualifiedSkill(field),
            ("CombatStyleDef","ID") when row.Elements().Any(x => Skip(row, x.Name.LocalName))
                => Technique(row, "ID", "Mode", "Color"),
            ("Prices","Shape") => Resolve(field,"SpellShapeDef"),
            ("Exposure" or "Doses","Method") => Resolve(field, "ExposurePathDef"),
            ("MutationDef" or "EffectDef" or "Strikes","Element") => Resolve(field, "ElementDef"),
            ("EnchantmentDef","Target") when (string?)row.Element("Kind") == "Burst" && index.ContainsKey(("EffectDef",field.Value)) => "Effect:" + Resolve(field,"EffectDef"),
            ("EnchantmentDef","Target") when (string?)row.Element("Kind") is "Resist" or "Burst" or "Elemental" => Resolve(field, "ElementDef"),
            ("EnchantmentDef","Target") when (string?)row.Element("Kind") == "Slayer" && !Gear.SlayerFlag(field.Value) => Resolve(field, index.ContainsKey(("RaceDef",field.Value)) ? "RaceDef" : "CreatureDef"),
            ("TraitDef","Target") when index.ContainsKey(("ElementDef", field.Value)) => Resolve(field, "ElementDef"),
            ("ItemDef" or "Supplies","Effect") when (string?)row.Element("Kind") is "Book" or "Scroll"
                && field.Value != "Blank" && !index.ContainsKey(("FormulaDef",field.Value)) => Resolve(field,"SkillDef"),
            ("ItemDef" or "Supplies","Effect") when index.TryGetValue(("FormulaDef",field.Value),out var formula)
                => Formula(formula),
            ("ItemDef" or "Supplies","Effect") when (string?)row.Element("Kind") == "Potion"
                && index.ContainsKey(("CoatingDef", field.Value)) => Resolve(field,"CoatingDef"),
            _ => field.Value
        };
    }
}
