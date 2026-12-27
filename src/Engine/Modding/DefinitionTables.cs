using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.DefinitionFields;

namespace Resanagia;

internal static partial class DefinitionTables
{
    internal static readonly string[] Types = DomainRows.Schemas.Keys.ToArray();

    internal static void Build(Dictionary<string, XElement> tables)
    {
        tables.Add("Wounds.xml", new XElement("Wounds"));
        tables.Add("Actions.xml", new XElement("Actions"));
        tables.Add("Alchemy.xml", new XElement("Alchemy"));
        tables.Add("Anatomy.xml", new XElement("Anatomy"));
        tables.Add("AncientToolOrigins.xml", new XElement("AncientToolOrigins"));
        tables.Add("AncientWonders.xml", new XElement("AncientWonders"));
        tables.Add("Armor.xml", new XElement("Armors"));
        tables.Add("Arrows.xml", new XElement("Arrows"));
        tables.Add("AttackMethods.xml", new XElement("AttackMethods"));
        tables.Add("Bgm.xml", new XElement("Bgm"));
        tables.Add("Biomes.xml", new XElement("Biomes"));
        tables.Add("Bodies.xml", new XElement("Bodies"));
        tables.Add("CombatRules.xml", new XElement("CombatRules"));
        tables.Add("CombatVisuals.xml", new XElement("CombatVisuals"));
        tables.Add("Cooking.xml", new XElement("Cooking"));
        tables.Add("Difficulty.xml", new XElement("Difficulty"));
        tables.Add("Display.xml", new XElement("Display"));
        tables.Add("Ecology.xml", new XElement("Ecology"));
        tables.Add("Effects.xml", new XElement("Effects"));
        tables.Add("Elements.xml", new XElement("Elements"));
        tables.Add("Enchantments.xml", new XElement("Enchantments"));
        tables.Add("EnemySkills.xml", new XElement("EnemySkills"));
        tables.Add("FaithOrigins.xml", new XElement("FaithOrigins"));
        tables.Add("Faiths.xml", new XElement("Faiths"));
        tables.Add("Fishing.xml", new XElement("Fishing"));
        tables.Add("FixBuild.xml", new XElement("FixBuild"));
        tables.Add("FixedFormulas.xml", new XElement("FixedFormulas"));
        tables.Add("Flow.xml", new XElement("Flow"));
        tables.Add("Furniture.xml", new XElement("Furniture"));
        tables.Add("Geology.xml", new XElement("Geology"));
        tables.Add("Guilds.xml", new XElement("Guilds"));
        tables.Add("HistoryEvents.xml", new XElement("HistoryEvents"));
        tables.Add("Items.xml", new XElement("Items"));
        tables.Add("Justice.xml", new XElement("Justice"));
        tables.Add("Loot.xml", new XElement("Loot"));
        tables.Add("MartialArts.xml", new XElement("MartialArts"));
        tables.Add("Materials.xml", new XElement("Materials"));
        tables.Add("Mutations.xml", new XElement("Mutations"));
        tables.Add("NpcActions.xml", new XElement("NpcActions"));
        tables.Add("Traits.xml", new XElement("Traits"));
        tables.Add("Personality.xml", new XElement("Personality"));
        tables.Add("Plants.xml", new XElement("Plants"));
        tables.Add("PrimitiveVillage.xml", new XElement("PrimitiveVillage"));
        tables.Add("Races.xml", new XElement("Races"));
        tables.Add("Reactions.xml", new XElement("Reactions"));
        tables.Add("RelicIncidents.xml", new XElement("RelicIncidents"));
        tables.Add("Relics.xml", new XElement("Relics"));
        tables.Add("Requests.xml", new XElement("Requests"));
        tables.Add("Scenarios.xml", new XElement("Scenarios"));
        tables.Add("Services.xml", new XElement("Services"));
        tables.Add("Skills.xml", new XElement("Skills"));
        tables.Add("SmallTalk.xml", new XElement("SmallTalk"));
        tables.Add("Spawns.xml", new XElement("Spawns"));
        tables.Add("SpellShapes.xml", new XElement("SpellShapes"));
        tables.Add("StartingKits.xml", new XElement("StartingKits"));
        tables.Add("Strongholds.xml", new XElement("Strongholds"));
        tables.Add("Structures.xml", new XElement("Structures"));
        tables.Add("ToolOrigins.xml", new XElement("ToolOrigins"));
        tables.Add("ToolUses.xml", new XElement("ToolUses"));
        tables.Add("TownFurniture.xml", new XElement("TownFurniture"));
        tables.Add("Trade.xml", new XElement("Trade"));
        tables.Add("Traps.xml", new XElement("Traps"));
        tables.Add("UniqueTools.xml", new XElement("UniqueTools"));
        tables.Add("Wands.xml", new XElement("Wands"));
        tables.Add("Weapons.xml", new XElement("Weapons"));
        tables.Add("Wonders.xml", new XElement("Wonders"));
        tables.Add("Workshop.xml", new XElement("Workshop"));
        tables.Add("WorldSecrets.xml", new XElement("WorldSecrets"));
        tables.Add("WorldTerrain.xml", new XElement("WorldTerrain"));

        void Add(string type, string file, string tag, bool keepId = true)
        {
            var target = tables[file + ".xml"];
            foreach (var row in DomainRows.For(type)) target.Add(keepId ? Row(row, tag) : Row(row, tag, "ID"));
        }
        void Settings(string type, string file, params string[] extra)
        {
            var target = tables[file + ".xml"];
            var source = Row(One(type), target.Name.LocalName, ["ID", .. extra]);
            foreach (var attr in source.Attributes())
                Set(target, attr.Name.LocalName, attr.Value, attr.Parent!);
            target.Add(source.Elements());
        }

        Settings("AbilityRule", "EnemySkills");
        Settings("AlchemyRule", "Alchemy");
        Settings("Ammunition", "Arrows");
        Settings("AudioRule", "Bgm");
        Settings("BeastGeneration", "Spawns");
        Settings("Caravan", "Trade");
        Settings("CombatDisplay", "CombatVisuals");
        Settings("CorpseValue", "Cooking");
        Settings("DecayRule", "Cooking");
        Settings("ExposureRule", "Reactions");
        Settings("FamilyRule", "Races");
        Settings("FishingRule", "Fishing", "RodID", "BaitID");
        Settings("FloraGeneration", "Plants");
        Settings("HUD", "Display");
        Settings("HitDistribution", "Anatomy");
        Settings("Informant", "Services", "SecretFee");
        Settings("LootTable", "Loot");
        Settings("TraitRoll", "Traits");
        Settings("RequestBoard", "Requests");
        Settings("SettlementVariant", "PrimitiveVillage");
        Settings("SkillGrowth", "Skills");
        Settings("SpawnRule", "Spawns");
        Settings("StrongholdRule", "Strongholds");
        Settings("StructureRule", "Structures");
        Settings("TechniqueGeneration", "MartialArts", "Names", "Effects");
        Settings("TrapPlacement", "Traps");
        Settings("WandRule", "Wands");

        Add("Wound", "Wounds", "Wound");
        Add("Action", "Actions", "Action");
        Add("AncientRelic", "Relics", "Ancient");
        Add("Armor", "Armor", "Armor");
        Add("ArmorCoverage", "Anatomy", "Cover");
        Add("AttackMethod", "AttackMethods", "Method");
        Add("AttackSet", "AttackMethods", "Set");
        Add("Biome", "Biomes", "Biome");
        Add("Body", "Bodies", "Body");
        Add("BodyPart", "Anatomy", "Part");
        Add("Catalyst", "Wands", "Catalyst", false);
        Add("CatchTable", "Fishing", "Water");
        Add("Clan", "Strongholds", "Clan");
        Add("Coating", "Arrows", "Coat", false);
        Add("CombatRule", "CombatRules", "Rule");
        Add("CombatStyle", "CombatVisuals", "Style");
        Add("CookingRecipe", "Cooking", "Recipe");
        Add("DepthBand", "Structures", "Depth");
        Add("DialogueLine", "SmallTalk", "Line");
        Add("Difficulty", "Difficulty", "Preset");
        Add("Dynasty", "Races", "Dynasty");
        Add("Ecology", "Ecology", "Rule");
        Add("Encounter", "Spawns", "Spawn");
        Add("ExposurePath", "Reactions", "Path", false);
        Add("Faith", "Faiths", "God");
        Add("FixBuild", "FixBuild", "Build");
        Add("FloorGenerator", "Structures", "Generator");
        Add("Formula", "FixedFormulas", "Formula");
        Add("FurnitureDesign", "Furniture", "Design");
        Add("FurniturePlacement", "TownFurniture", "Place");
        Add("GeneratorCommand", "Structures", "Command");
        Add("HistoryEvent", "HistoryEvents", "Event");
        Add("Ingredient", "Cooking", "Supply");
        Add("ItemKind", "Display", "Kind");
        Add("Landmark", "Structures", "Landmark", false);
        Add("Law", "Justice", "Law");
        Add("LiquidFlow", "Flow", "Liquid");
        Add("LiquidSource", "Alchemy", "Liquid");
        Add("LootDrop", "Loot", "Drop");
        Add("Material", "Materials", "Material");
        Add("Mutation", "Mutations", "Mutation", false);
        Add("NpcAction", "NpcActions", "Choice");
        Add("Option", "Display", "Option");
        Add("Pack", "Strongholds", "Pack");
        Add("Panel", "Display", "Panel");
        Add("Trait", "Traits", "Trait");
        Add("PersonalityAxis", "Personality", "Axis");
        Add("Playlist", "Bgm", "Playlist");
        Add("Pond", "Fishing", "Ponds", false);
        Add("RelicEvent", "Relics", "Event", false);
        Add("RelicIncident", "RelicIncidents", "Event");
        Add("RelicWonder", "Relics", "Wonder", false);
        Add("RuinRule", "Structures", "Ruin", false);
        Add("Scenario", "Scenarios", "Scenario");
        Add("Secret", "WorldSecrets", "Secret");
        Add("Service", "Services", "Service");
        Add("Settlement", "Structures", "Settlement");
        Add("SpellShape", "SpellShapes", "Shape");
        Add("StartingKit", "StartingKits", "Kit");
        Add("StockMaterial", "Workshop", "Stock", false);
        Add("StructureVariant", "Structures", "Aspect", false);
        Add("TechniqueStyle", "MartialArts", "Style");
        Add("TradeDemand", "Trade", "Demand");
        Add("Trap", "Traps", "Trap");
        Add("UniqueTool", "UniqueTools", "Tool");
        Add("Weapon", "Weapons", "Weapon");
        Add("Workbench", "Workshop", "Bench");
        Add("WorkshopSupply", "Workshop", "Supply");
        Add("Effect", "Effects", "Effect");
        Add("Ability", "EnemySkills", "Skill");
        Join(tables);
    }
}
