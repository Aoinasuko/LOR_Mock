using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// References are resolved by (type, ID) only, after all patches and inheritance.
// Some simulation tables use a localized-independent domain key (e.g. a Talent
// enum, a spell name or a species). Only the table boundary needs that key.
internal static class DefinitionReferences
{
    // Runtime keys match the spelling used by the simulation (enums, skills,
    // material keys, etc.). XML references are always resolved before use.
    internal static string Key(string domain, string id)
    {
        if (id.Length == 0) return id;
        if (domain is "RoleSpeed" or "ArmorCoverage" or "ExposurePath" or "RelicEvent" or "Landmark" or "RelicWonder" or "CatchTable" &&
            id.StartsWith(domain, StringComparison.Ordinal) && id.Length > domain.Length)
            id = id[domain.Length..];
        if (domain == "CombatStyle" && id.EndsWith("Visual", StringComparison.Ordinal)) id = id[..^6];
        if (domain == "UniqueTool" && (id.StartsWith("Flask") || id.StartsWith("Satchel"))) return id;
        return (domain,id) switch
        {
            ("Formula", "Identify") => "identify",
            ("Formula", "RemoveCurse") => "purify",
            ("Formula", "RemoveItemCurse") => "removeCurse",
            ("Ability", "Vampirism") => "Vampirism",
            ("Coating", "VenomCoating") => "venom",
            ("Coating", "WaterCoating") => "water",
            ("Creature", "FairyNanasu") => "fairy_nanasu",
            ("Creature", "FairyPoina") => "fairy_poina",
            ("Creature", "FairyRaina") => "fairy_raina",
            ("Food", "GrilledRiverFish") => "fish",
            ("Ingredient", "CulinaryHerb") => "herb",
            ("Ingredient", "RawFish") => "fish",
            ("LiquidSource", "DistilledWater") => "water",
            ("Recipe", "Book") => "Book",
            ("Recipe", "Scroll") => "Scroll",
            ("Request", "FishingDelivery") => "fishingDelivery",
            ("Shop", "Magic") => "Magic",
            ("Shop", "Market") => "Market",
            ("Shop", "Smith") => "Smith",
            ("Shop", "Tavern") => "Tavern",
            ("Tool", "ProstheticArm") => "prosthetic-arm",
            ("Tool", "ProstheticLeg") => "prosthetic-leg",
            ("Trait", "TouchRefParalysis") => "TouchRef_Paralysis",
            ("Wonder", "JournalBoon") => "Journal",
            ("WorkshopSupply", "MedicinalHerb") => "herb",
            ("CombatStyle", "Tremor" or "Vampirism" or "HealingSong" or "Explosion") => id,
            ("Supply","GrilledRiverFish" or "RawFish") => "fish",
            ("Supply","CulinaryHerb" or "MedicinalHerb") => "herb",
            ("Supply","ProstheticArm") => "prosthetic-arm",
            ("Supply","ProstheticLeg") => "prosthetic-leg",
            ("ArmorCoverage" or "Biome" or "BodyPart" or "CatchTable" or "Effect" or "Facility" or "Faith" or "Formula" or "GeneratorCommand" or "ItemKind" or "Job" or "Landmark" or "LiquidFlow" or "Playlist" or "Rarity" or "RelicEvent" or "RelicIncident" or "RelicWonder" or "Request" or "RoleSpeed" or "TechniqueStyle" or "Trait" or "Trap" or "Wildlife" or "Wonder" or "Wound", _) => id,
            _ => char.ToLowerInvariant(id[0]) + id[1..]
        };
    }

    static string? Reference(string domain, string field) => (domain, field) switch
    {
            ("Ability", "Attack") => "ElementAttack",
            ("Creature", "Species" or "Guards[]") => "Race",
            ("CreatureMutation", "FormMethods[]") => "AttackMethod",
            ("CreatureMutation", "Wards[]") => "Element",
            ("Structure", "Guards[]") => "Creature",
            ("Structure", "DepthBandID") => "DepthBand",
            ("Structure", "GeneratorID") => "FloorGenerator",
            ("Structure", "Pack") => "Pack",
            ("BeastLimb", "Method") => "AttackMethod",
            ("FoodSource", "Names[]") => "Creature",
            ("Pack", "Clans[]") => "Clan",
            ("Plant", "Method") => "ExposurePath",
            ("FixBuild", "Species") => "Race",
            ("Ecology", "EggItem") => "Item",
            ("Ecology", "Partners[]") => "Race",
            ("Job", "Races[]") => "Race",
            ("Race", "Ecology") => "Ecology",
            ("Race", "Skill") => "Skill",
            ("Material", "InnateEnchant") => "Enchantment",
            ("DialogueLine", "Axis") => "PersonalityAxis",
            ("Landmark", "Form") => "Structure",
            ("Landmark", "Depth") => "DepthBand",
            ("Landmark", "Generator") => "FloorGenerator",
            ("Recipe", "Spell") => "ElementAttack",
            ("Skill", "ParentsSkill") => "Skill",
            ("FishingRule", "Skill") => "Skill",
            ("Faith", "Items[]") => "Supply",
            ("Effect", "Shape") => "SpellShape",
            ("Formula", "Shape") => "SpellShape",
            ("Scenario", "Reward") => "Item",
            ("GameDefaults", "ScenarioID") => "Scenario",
            ("GameDefaults", "DifficultyID") => "Difficulty",
            ("GameDefaults", "StartingKitID") => "StartingKit",
            ("Settlement" or "Structure", "FixBuildID") => "FixBuild",
            ("Settlement", "Residents") => "Creature",
            ("Service", "Guild") => "Guild",
            ("Service" or "Action", "Skill") => "Skill",
            ("StartingKit", "Scenario") => "Scenario",
            ("StartingKit","Skills.ID") => "Skill",
            ("Request", "Reward" or "Items[]") => "Supply",
            ("FurniturePlacement", "Items[]") => "Tool",
            ("RelicOrigin", "Tool") => "UniqueTool",
            ("Encounter", "Monster") or ("NpcAction" or "LootDrop" or "CombatRule", "Species") => "Creature",
            ("LootDrop", "ItemID") => null,
            ("LootTable", "Chest" or "Provision") => "Supply",
            ("Shop", "PartID") => "WorkshopSupply",
            ("Coating", "Attack") => "ElementAttack",
            ("Coating", "Effect") => "Skill",
            ("Trap", "Attack") => "ElementAttack",
            ("TechniqueStyle", "EquipmentItems[]") => "Weapon",
            ("CookingRecipe", "Spice") => "Ingredient",
            ("Effect", "Elements[]") => "Element",
            ("Wound", "Elements[]") => "Element",
            ("AncientRelic", "Base") => "Supply",
            ("RelicEvent", "Base") => "Supply",
            ("UniqueTool", "Base") => "Supply",
            ("Wonder", "Base") => "Supply",
            ("Weapon", "Group") => "Group",
            ("Armor", "Group") => "Group",
            ("Item", "Group") => "Group",
            ("Tool", "Group") => "Group",
            ("Material", "Group") => "Group",
            ("StockMaterial", "Group") => "Group",
            ("Shop", "MaterialGroup") => "Group",
            ("BuildingPlan", "Groups[]") => "Group",
            ("AlchemyRule", "Spells[]" or "Potions[]") => "Supply",
            ("StartingKit", "Effect") => "Supply",
            ("RelicIncident", "Items.ID") => "Supply",
            ("Ability", "ManualEquipment") => "Weapon",
            (_, "Material" or "MaterialID" or "NaturalMaterial") => "Material",
            (_, "Element" or "ElementID" or "OnHitElement" or "ArrowElement") => "Element",
            (_, "SkillID" or "WeaponSkill") => "Skill",
            (_, "RaceID" or "Lineage") => "Race",
            (_, "BodyID") => "Body",
            (_, "CreatureID" or "ResidentID") => "Creature",
            (_, "AbilityID") => "Ability",
            (_, "AttackID" or "ArrowAttack") => "ElementAttack",
            (_, "MethodID") => "AttackMethod",
            (_, "AttackSetID") => "AttackSet",
            (_, "AxisID") => "PersonalityAxis",
            (_, "ShopID") => "Shop",
            ("FixBuild", "GuildID") => "Guild",
            (_, "WeaponID") => "Weapon",
            (_, "OnHitShape") => "SpellShape",
            (_, "ItemID" or "RodID" or "BaitID") => "Supply",
            (_, "BenchID" or "Bench") => "Workbench",
            (_, "Traits[]") => "Trait",
            _ => null
    };

    // All owners and components are known at this point. Keep public IDs for
    // recipe materials until their intended domain has been established.
    internal static void Bind()
    {
        Dictionary<string, string> actions = new(StringComparer.Ordinal);
        foreach (string kind in new[] { "Formula", "Ability" })
            foreach (var row in DomainRows.For(kind))
                actions.Add(Value(DomainRows.Definition(row), "ID"), kind);
        foreach (var domain in DomainRows.Domains)
            foreach (var row in DomainRows.For(domain))
                BindFields(row, actions);
    }

    static void BindFields(XElement row, Dictionary<string, string> actions)
    {
        string domain = row.Name.LocalName;
        foreach (var e in row.Descendants().Where(e => !e.HasElements).ToArray())
        {
            if (e.Parent == row && e.Name == "ID" || domain != "Request" && e.Ancestors("ModSettings").Any()) continue;
            string key = e.Name == "li" ? e.Parent!.Name + "[]" :
                e.Name == "ID" && e.Parent!.Name == "li" ? e.Parent.Parent!.Name + ".ID" : e.Name.LocalName;
            string value = e.Value.Trim();
            if (value.Length == 0) continue;
            if (domain is "Recipe" or "Workbench" or "BuildingPlan" && e.Ancestors("Parts").Any()) continue;
            if (domain == "Item" && e.Parent == row && IsItemReference(key)) continue;
            if (key == "ActionID")
            {
                if (!actions.TryGetValue(value, out var kind)) throw e.Error("ActionDef / " + value);
                e.Name = kind + "ID";
                e.Value = Key(kind, value);
                continue;
            }
            if (domain == "Coating" && key == "EffectID") { e.Name = "Attack"; continue; }
            if (key == "TargetID") { e.Name = "Target"; e.Value = Key("Target", value); continue; }
            if (key == "StructureClass") { e.Name = "Class"; continue; }
            if (e.Parent!.Name.LocalName is "ElementDef" or "ElementDefFix")
            { e.Name = Key("Element", key); continue; }
            if (domain == "FoodSource" && key == "Names[]" && (string?)row.Element("Kind") != "Inedible") continue;
            if (domain == "Scenario" && key == "Target" && (string?)row.Element("Goal") == "Skill") { e.Value = Key("Skill", value); continue; }
            if (Reference(domain, key) is { } target) e.Value = Key(target, value);
        }
    }

    internal static bool IsItemReference(string field) =>
        field is "ActionID" or "Builtin" or "EffectID" or "MixtureID" or "Effect";

    // Convert only after the kind of reference is known. An action, a
    // coating and an effect may legitimately share the same public ID.
    internal static string ItemEffect(XElement item, XElement field)
    {
        string id = Text(field);
        string kind = Value(item, "Kind");
        switch (field.Name.LocalName)
        {
            case "ActionID":
                return Formula(PublicRow(field, "Formula", id));
            case "EffectID" when kind == "Potion":
                return Value(PublicRow(field, "Effect", id), "ID");
            case "MixtureID" when kind == "Potion":
                return Value(PublicRow(field, "Coating", id), "Effect");
            case "Builtin":
                return Key("Builtin", id);
            case "Effect":
                return id;
            default:
                throw field.Error(Loc.T("Runtime.ItemDefinitions.Load.03", id, kind));
        }
    }

    static XElement PublicRow(XElement field, string domain, string id)
    {
        if (LookupPublic(domain, id) is { } row) return row;
        throw field.Error(Loc.T("Runtime.DefinitionReferences.Find.01", field.Name, domain, id));
    }

    static XElement? LookupPublic(string domain, string id)
    {
        if (index.TryGetValue((domain, Key(domain, id)), out var row) &&
            Value(DomainRows.Definition(row), "ID") == id) return row;
        return null;
    }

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

    // A culinary ingredient may have the same internal name as a workshop
    // resource. Require a public ID from one of the two material domains.
    internal static string MaterialKey(XElement source)
    {
        string id = Text(source);
        var row = LookupPublic("WorkshopSupply", id) ?? LookupPublic("Material", id);
        if (row == null) throw source.Error(Loc.T("Runtime.Workshop.Costs.02", id));
        return Value(row, "ID");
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
        string id = Value(DomainRows.Definition(row), "ID");
        if ((string?)row.Element("Kind") == "Status" ||
            (string?)row.Element("Kind") == "Action" && Enum.TryParse<Talent>(id, out var talent) && talent.ToString() == id && Enum.IsDefined(talent))
            return id;
        return Value(row, "ID");
    }

    internal static string Formula(XElement row) => Value(row, "ID");

    internal static string QualifiedSkill(XElement field, string? id = null)
    {
        var row = Find(field, "Skill", id ?? Text(field));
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
                "FireArrow" or "Heal" or "Ward" or "Light" => Key("Builtin", Text(key)),
                "Tremor" => "Tremor", "HealingSong" => "HealingSong",
                "Explosion" => "Explosion", _ => throw key.Error(Loc.Text("Runtime.DefinitionReferences.Technique.02"))
            },
            _ => throw key.Error(Loc.T("Runtime.DefinitionReferences.Technique.03", key.Name))
        };
    }

    internal static bool Skip(XElement row, string field) => row.Name.LocalName switch
    {
        "Skill" => field == "Talent",
        "Formula" => field == "Label",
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
            ("SkillOffsets", "SkillID") => QualifiedSkill(field),
            ("Houses", "GuildID") => Value(Find(field, "Guild", Text(field)), "ID"),
            ("AttackMethod","Effect") when field.HasElements => Technique(field),
            ("FishEntries","FishID") => Resolve(field,"Fish"),
            ("Coating","Attack") when index.ContainsKey(("Effect",field.Value)) => "Effect:" + Resolve(field,"Effect"),
            ("Ability" or "Trap" or "Coating", "Attack") or ("Creature","ArrowAttack")
                => Resolve(field, "ElementAttack"),
            ("Element" or "ElementAttack","Label") => Value(row, "ID"),
            ("Skill","ID") => Skill(row),
            ("Skill","ParentsSkill") or ("Aptitudes","Skill") => QualifiedSkill(field),
            ("Skills","SkillID") when row.Parent!.Parent!.Name == "Faith" => QualifiedSkill(field),
            ("Recipe","Spell") => Text(field) is "heal" or "ward" or "fireArrow" or "light" or "identify" ? Text(field) : Resolve(field,"ElementAttack"),
            ("Formula","ID") => Formula(row),
            ("Encounter","Monster") or ("NpcAction" or "LootDrop" or "CombatRule","Species") => Resolve(field,"Creature"),
            ("CombatRule" or "Doses" or "Plant" or "Ability" or "AttackMethod","Element") => Resolve(field,"Element"),
            ("Doses" or "Ability" or "AttackMethod", "OnHitElement") => Resolve(field,"Element"),
            ("Doses" or "Ability" or "AttackMethod", "OnHitEffect") => Resolve(field,"Effect"),
            ("Doses" or "Ability" or "AttackMethod", "Wound" or "OnHitWound") => Find(field,"Wound", Text(field)).Element("ID")!.Value,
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
            ("Supplies","Effect") when index.TryGetValue(("Formula",field.Value),out var formula)
                => Formula(formula),
            ("Supplies","Effect") when (string?)row.Element("Kind") == "Potion"
                && index.ContainsKey(("Coating", field.Value)) => Resolve(field,"Coating"),
            _ => field.Value
        };
    }
}
