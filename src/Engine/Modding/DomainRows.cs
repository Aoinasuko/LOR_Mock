using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// The public address is always (type, ID). Domain readers operate on the
// resolved capabilities of a definition; no second catalog of XML types is loaded.
internal static class DomainRows
{
    internal sealed record Source(XElement Definition);
    internal sealed record Schema(string? Main, params string[] Components);
    internal static readonly Dictionary<string, Schema> Schemas = new(StringComparer.Ordinal)
    {
        ["BGMDef"] = new("Playlist", "AudioRule"),
        ["ScenarioDef"] = new("Scenario", "Difficulty", "StartingKit"),
        ["CommandDef"] = new("Action", "FishingRule"),
        ["HistoryEventDef"] = new("HistoryEvent", "Dynasty", "RelicIncident", "RelicEvent", "Landmark", "RelicOrigin"),
        ["FactionDef"] = new("Law"),
        ["DialogueDef"] = new("DialogueLine", "Secret"),
        ["WorldGenDef"] = new("WorldTerrain", "Pond", "Stratum", "SettlementRule", "StructureRule", "StrongholdRule", "RuinRule"),
        ["BiomeDef"] = new("Biome", "Wildlife"),
        ["TerrainDef"] = new(null, "Trap", "ResourceDeposit"),
        ["LiquidDef"] = new("LiquidFlow", "LiquidSource"),
        ["PlantDef"] = new("Plant", "FloraGeneration"),
        ["StructureDef"] = new("Structure", "Settlement", "SettlementVariant", "StructureVariant", "DepthBand", "Pack", "TrapPlacement"),
        ["StructurePartsDef"] = new("FloorGenerator", "GeneratorCommand", "FixBuild", "Facility", "FurniturePlacement"),
        ["ShopDef"] = new("Shop", "TradeDemand"),
        ["ServiceDef"] = new("Service", "Informant"),
        ["GuildDef"] = new("Guild"),
        ["QuestDef"] = new("Request", "RequestBoard"),
        ["FaithDef"] = new("Faith"),
        ["RaceDef"] = new("Race", "FamilyRule"),
        ["NPCDef"] = new("Creature", "RoleSpeed"),
        ["NPCGenDef"] = new(null, "SpawnRule", "BeastGeneration", "CreatureMutation", "BeastLimb", "Clan", "Encounter", "Caravan"),
        ["EcologyDef"] = new("Ecology"),
        ["ProfessionDef"] = new("Job"),
        ["PersonalityAxisDef"] = new("PersonalityAxis"),
        ["NPCAITreeDef"] = new(null),
        ["NPCAIJobDef"] = new(null, "NpcAction"),
        ["BodyDef"] = new("Body", "HitDistribution", "ArmorCoverage"),
        ["BodyPartDef"] = new("BodyPart"),
        ["WoundDef"] = new("Wound"),
        ["TraitDef"] = new("Trait", "TraitRoll"),
        ["SkillDef"] = new("Skill", "SkillGrowth"),
        ["MutationDef"] = new("Mutation"),
        ["AttackMethodDef"] = new("AttackMethod"),
        ["AttackSetDef"] = new("AttackSet"),
        ["ElementDef"] = new("Element", "ElementAttack"),
        ["EffectDef"] = new("Effect", "ExposureRule"),
        ["StatusDef"] = new(null),
        ["ActionDef"] = new("Formula", "Ability", "AbilityRule", "CombatStyle"),
        ["ActionShapeDef"] = new("SpellShape", "ExposurePath"),
        ["ActionGenDef"] = new(null, "AlchemyRule", "TechniqueStyle", "TechniqueGeneration"),
        ["ItemCategoryDef"] = new("ItemKind"),
        ["ItemDef"] = new("Item", "Tool", "Food", "Ingredient", "Container", "Weapon", "Armor", "Workbench", "BuildingPlan", "FurnitureDesign", "StockMaterial", "WorkshopSupply", "UniqueTool", "Wonder", "Coating", "Catalyst", "CorpseValue", "DecayRule"),
        ["MaterialDef"] = new("Material"),
        ["EnchantmentDef"] = new("Enchantment"),
        ["ItemGenDef"] = new(null, "LootTable", "LootDrop", "Ammunition", "WandRule", "FoodSource", "CatchTable", "AncientRelic", "RelicRule", "RelicWonder"),
        ["RecipeDef"] = new("Recipe", "CookingRecipe"),
    };

    static readonly Dictionary<string,List<XElement>> data = new(StringComparer.Ordinal);
    internal static IEnumerable<string> Domains => data.Keys;
    internal static IReadOnlyList<XElement> For(string domain) => data[domain];
    internal static XElement Definition(XElement row) => row.Annotation<Source>()?.Definition ?? row;
    internal static readonly HashSet<string> Settings = ["GameDefaults","HUD","CombatDisplay","Rarity","Option","Panel","CombatRule"];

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
            ("Recipe", "Spell") => "Skill",
            ("Skill", "Source") => "Skill",
            ("FishingRule", "Skill") => "Skill",
            ("Faith", "Skills.ID") => "Skill",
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
            ("Recipe", "Parts.ID" or "Choices[]") => "Supply",
            ("BuildingPlan", "Parts.ID" or "Choices[]") => "Supply",
            ("Workbench", "Parts.ID" or "Choices[]") => "Supply",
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
            (_, "WeaponID") => "Weapon",
            (_, "OnHitShape") => "SpellShape",
            (_, "ItemID" or "RodID" or "BaitID") => "Supply",
            (_, "BenchID" or "Bench") => "Workbench",
            (_, "Traits[]") => "Trait",
            _ => null
    };

    static void BindFields(XElement row)
    {
        string domain = row.Name.LocalName;
        foreach(var e in row.Descendants().Where(e=>!e.HasElements).ToArray())
        {
            if (e.Parent == row && e.Name == "ID" || domain!="Request" && e.Ancestors("ModSettings").Any()) continue;
            string key = e.Name == "li" ? e.Parent!.Name + "[]" :
                e.Name == "ID" && e.Parent!.Name == "li" ? e.Parent.Parent!.Name + ".ID" : e.Name.LocalName;
            string value = e.Value.Trim();
            if (value.Length == 0) continue;
            if (key == "ActionID")
            {
                if (!actions.TryGetValue(value, out var kind)) throw e.Error("ActionDef / " + value);
                if (domain=="Item") e.Name="Effect";
                else e.Name = kind + "ID";
                e.Value = Key(kind,value);
                continue;
            }
            if (domain == "Item" && key is "SkillID" or "EffectID" or "MixtureID")
            {
                e.Name="Effect";
                e.Value = key=="EffectID" ? value : Key("Skill", value);
                continue;
            }
            if (domain == "Coating" && key=="EffectID") {e.Name="Attack";continue;}
            if (key == "TargetID") { e.Name="Target"; e.Value=Key("Target",value); continue; }
            if (key == "StructureClass") { e.Name="Class"; continue; }
            if (e.Parent!.Name.LocalName is "ElementDef" or "ElementDefFix")
            { e.Name=Key("Element", key); continue; }
            if (domain=="FoodSource" && key=="Names[]" && (string?)row.Element("Kind")!="Inedible") continue;
            if (domain=="Scenario" && key=="Target" && (string?)row.Element("Goal")=="Skill") {e.Value=Key("Skill",value);continue;}
            if (Reference(domain,key) is { } target) e.Value=Key(target,value);
        }
    }

    static readonly Dictionary<string,string> actions=new(StringComparer.Ordinal);
    static void Emit(string domain, XElement owner, XElement source, bool label)
    {
        string id = Value(owner,"ID");
        var row=new XElement(domain,new XElement("ID",Key(domain,id)));
        CopyOrigin(owner,row);
        row.AddAnnotation(new Source(owner));
        if (label && owner.Element("Label") is {} name && source.Element("Label")==null) row.Add(Clone(name));
        foreach(var field in source.Elements())
        {
            string key=field.Name.LocalName;
            if(key is "ID" or "Components" || source!=owner && key=="Class") continue;
            if(key is "CategoryID" or "ParentCategoryID" or "IsBase" or "Layer" or "AITreeID" or "IsRandomNPC" or "IsCrop" && source==owner && domain!="LootDrop") continue;
            var value=Clone(field);
            if(source!=owner && key=="Handler") value.Name="Class";
            row.Add(value);
        }
        if(domain=="Plant" && (bool?)owner.Element("IsCrop")==true)
            row.SetElementValue("Type","Crop");
        if(domain=="Container" && Components(owner).Any(c=>Value(c,"Class")=="KeepFresh"))
            row.SetElementValue("Preserve","true");
        if(domain is "Formula" or "Ability") actions.Add(id, domain);
        data[domain].Add(row);
    }

    internal static IEnumerable<XElement> Components(XElement def) =>
        def.Element("Components") is {} list ? DefinitionLists.Entries(list) : [];
    internal static void Build()
    {
        data.Clear();
        actions.Clear();
        foreach (var kind in Settings) data.Add(kind,[]);
        foreach (var e in DefinitionCatalog.Configuration) data[e.Name.LocalName].Add(e);
        foreach(var schema in Schemas.Values)
        {
            if(schema.Main!=null) data.Add(schema.Main,[]);
            foreach(string component in schema.Components) data.Add(component,[]);
        }
        foreach(var (type,schema) in Schemas)
        foreach(var def in Rows(type))
        {
            if (type is "StatusDef" or "NPCAITreeDef" || type=="NPCAIJobDef" && def.Element("JobClass")!=null) continue;
            var parts=Components(def).ToArray();
            bool main = schema.Main!=null && (parts.Length==0 || def.Elements().Any(f=>
                f.Name.LocalName is not ("Components" or "ID" or "Label" or "CategoryID" or "IsBase" or "Layer" or "AITreeID")));
            if (type=="ItemCategoryDef" && def.Element("Glyph")==null) main=false;
            if (main) Emit(schema.Main!,def,def,false);
            foreach(var part in parts)
            {
                string cls=Value(part,"Class");
                if (schema.Components.Contains(cls)) Emit(cls,def,part,!main && cls!="CombatStyle");
                else ComponentSystem.Bind(def,part);
            }
        }
        foreach(var row in data.Values.SelectMany(v=>v)) BindFields(row);
    }
}
