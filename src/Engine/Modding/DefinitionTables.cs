using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.DefinitionFields;

namespace Resanagia;

internal static partial class DefinitionTables
{
    internal static readonly string[] Types =
    [
        "AbilityDef", "AbilityRuleDef", "ActionDef", "AlchemyRuleDef",
        "AmmunitionDef", "AncientRelicDef", "ArmorCoverageDef", "ArmorDef",
        "AttackMethodDef", "AttackSetDef", "AudioRuleDef", "BeastGenerationDef",
        "BeastLimbDef", "BiomeDef", "BodyDef", "BodyPartDef",
        "BuildingPlanDef", "CaravanDef", "CatalystDef", "CatchTableDef",
        "ClanDef", "CoatingDef", "CombatDisplayDef", "CombatRuleDef",
        "CombatStyleDef", "ContainerDef", "CookingRecipeDef", "CorpseValueDef",
        "CreatureDef", "CreatureMutationDef", "DecayRuleDef", "DepthBandDef",
        "DialogueLineDef", "DifficultyDef", "DynastyDef", "EcologyDef",
        "EffectDef", "ElementAttackDef", "ElementDef", "EnchantmentDef",
        "EncounterDef", "ExposurePathDef", "ExposureRuleDef", "FacilityDef",
        "FaithDef", "FamilyRuleDef", "FishingRuleDef", "FixBuildDef",
        "FloorGeneratorDef", "FloraGenerationDef", "FoodDef", "FoodSourceDef",
        "FormulaDef", "FurnitureDesignDef", "FurniturePlacementDef", "GameDefaultsDef",
        "GeneratorCommandDef", "GuildDef", "HUDDef", "HistoryEventDef",
        "HitDistributionDef", "InformantDef", "IngredientDef", "ItemDef",
        "ItemKindDef", "JobDef", "LandmarkDef", "LawDef",
        "LiquidFlowDef", "LiquidSourceDef", "LootDropDef", "LootTableDef",
        "MaterialDef", "MutationDef", "NpcActionDef", "OptionDef",
        "PackDef", "PanelDef", "TraitDef", "TraitRollDef",
        "PersonalityAxisDef", "PlantDef", "PlaylistDef", "PondDef",
        "RaceDef", "RarityDef", "RecipeDef", "RelicEventDef",
        "RelicIncidentDef", "RelicOriginDef", "RelicRuleDef", "RelicWonderDef",
        "RequestBoardDef", "RequestDef", "ResourceDepositDef", "RoleSpeedDef",
        "RuinRuleDef", "ScenarioDef", "SecretDef", "ServiceDef",
        "SettlementDef", "SettlementRuleDef", "SettlementVariantDef", "ShopDef",
        "SkillDef", "SkillGrowthDef", "SpawnRuleDef", "SpellShapeDef",
        "StartingKitDef", "StockMaterialDef", "StratumDef", "StrongholdRuleDef",
        "StructureDef", "StructureRuleDef", "StructureVariantDef", "TechniqueGenerationDef",
        "TechniqueStyleDef", "ToolDef", "TradeDemandDef", "TrapDef",
        "TrapPlacementDef", "UniqueToolDef", "WandRuleDef", "WeaponDef",
        "WildlifeDef", "WonderDef", "WorkbenchDef", "WorkshopSupplyDef",
        "WorldTerrainDef", "WoundDef",
    ];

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
            foreach (var row in Rows(type)) target.Add(keepId ? Row(row, tag) : Row(row, tag, "ID"));
        }
        void Settings(string type, string file, params string[] extra)
        {
            var target = tables[file + ".xml"];
            var source = Row(One(type), target.Name.LocalName, ["ID", .. extra]);
            foreach (var attr in source.Attributes())
                Set(target, attr.Name.LocalName, attr.Value, attr.Parent!);
            target.Add(source.Elements());
        }

        Settings("AbilityRuleDef", "EnemySkills");
        Settings("AlchemyRuleDef", "Alchemy");
        Settings("AmmunitionDef", "Arrows");
        Settings("AudioRuleDef", "Bgm");
        Settings("BeastGenerationDef", "Spawns");
        Settings("CaravanDef", "Trade");
        Settings("CombatDisplayDef", "CombatVisuals");
        Settings("CorpseValueDef", "Cooking");
        Settings("DecayRuleDef", "Cooking");
        Settings("ExposureRuleDef", "Reactions");
        Settings("FamilyRuleDef", "Races");
        Settings("FishingRuleDef", "Fishing", "RodID", "BaitID");
        Settings("FloraGenerationDef", "Plants");
        Settings("HUDDef", "Display");
        Settings("HitDistributionDef", "Anatomy");
        Settings("InformantDef", "Services", "SecretFee");
        Settings("LootTableDef", "Loot");
        Settings("TraitRollDef", "Traits");
        Settings("RequestBoardDef", "Requests");
        Settings("SettlementVariantDef", "PrimitiveVillage");
        Settings("SkillGrowthDef", "Skills");
        Settings("SpawnRuleDef", "Spawns");
        Settings("StrongholdRuleDef", "Strongholds");
        Settings("StructureRuleDef", "Structures");
        Settings("TechniqueGenerationDef", "MartialArts", "Names", "Effects");
        Settings("TrapPlacementDef", "Traps");
        Settings("WandRuleDef", "Wands");

        Add("WoundDef", "Wounds", "Wound");
        Add("ActionDef", "Actions", "Action");
        Add("AncientRelicDef", "Relics", "Ancient");
        Add("ArmorDef", "Armor", "Armor");
        Add("ArmorCoverageDef", "Anatomy", "Cover");
        Add("AttackMethodDef", "AttackMethods", "Method");
        Add("AttackSetDef", "AttackMethods", "Set");
        Add("BiomeDef", "Biomes", "Biome");
        Add("BodyDef", "Bodies", "Body");
        Add("BodyPartDef", "Anatomy", "Part");
        Add("CatalystDef", "Wands", "Catalyst", false);
        Add("CatchTableDef", "Fishing", "Water");
        Add("ClanDef", "Strongholds", "Clan");
        Add("CoatingDef", "Arrows", "Coat", false);
        Add("CombatRuleDef", "CombatRules", "Rule");
        Add("CombatStyleDef", "CombatVisuals", "Style");
        Add("CookingRecipeDef", "Cooking", "Recipe");
        Add("DepthBandDef", "Structures", "Depth");
        Add("DialogueLineDef", "SmallTalk", "Line");
        Add("DifficultyDef", "Difficulty", "Preset");
        Add("DynastyDef", "Races", "Dynasty");
        Add("EcologyDef", "Ecology", "Rule");
        Add("EncounterDef", "Spawns", "Spawn");
        Add("ExposurePathDef", "Reactions", "Path", false);
        Add("FaithDef", "Faiths", "God");
        Add("FixBuildDef", "FixBuild", "Build");
        Add("FloorGeneratorDef", "Structures", "Generator");
        Add("FormulaDef", "FixedFormulas", "Formula");
        Add("FurnitureDesignDef", "Furniture", "Design");
        Add("FurniturePlacementDef", "TownFurniture", "Place");
        Add("GeneratorCommandDef", "Structures", "Command");
        Add("HistoryEventDef", "HistoryEvents", "Event");
        Add("IngredientDef", "Cooking", "Supply");
        Add("ItemKindDef", "Display", "Kind");
        Add("LandmarkDef", "Structures", "Landmark", false);
        Add("LawDef", "Justice", "Law");
        Add("LiquidFlowDef", "Flow", "Liquid");
        Add("LiquidSourceDef", "Alchemy", "Liquid");
        Add("LootDropDef", "Loot", "Drop");
        Add("MaterialDef", "Materials", "Material");
        Add("MutationDef", "Mutations", "Mutation", false);
        Add("NpcActionDef", "NpcActions", "Choice");
        Add("OptionDef", "Display", "Option");
        Add("PackDef", "Strongholds", "Pack");
        Add("PanelDef", "Display", "Panel");
        Add("TraitDef", "Traits", "Trait");
        Add("PersonalityAxisDef", "Personality", "Axis");
        Add("PlaylistDef", "Bgm", "Playlist");
        Add("PondDef", "Fishing", "Ponds", false);
        Add("RelicEventDef", "Relics", "Event", false);
        Add("RelicIncidentDef", "RelicIncidents", "Event");
        Add("RelicWonderDef", "Relics", "Wonder", false);
        Add("RuinRuleDef", "Structures", "Ruin", false);
        Add("ScenarioDef", "Scenarios", "Scenario");
        Add("SecretDef", "WorldSecrets", "Secret");
        Add("ServiceDef", "Services", "Service");
        Add("SettlementDef", "Structures", "Settlement");
        Add("SpellShapeDef", "SpellShapes", "Shape");
        Add("StartingKitDef", "StartingKits", "Kit");
        Add("StockMaterialDef", "Workshop", "Stock", false);
        Add("StructureVariantDef", "Structures", "Aspect", false);
        Add("TechniqueStyleDef", "MartialArts", "Style");
        Add("TradeDemandDef", "Trade", "Demand");
        Add("TrapDef", "Traps", "Trap");
        Add("UniqueToolDef", "UniqueTools", "Tool");
        Add("WeaponDef", "Weapons", "Weapon");
        Add("WorkbenchDef", "Workshop", "Bench");
        Add("WorkshopSupplyDef", "Workshop", "Supply");
        Add("EffectDef", "Effects", "Effect");
        Add("AbilityDef", "EnemySkills", "Skill");
        Join(tables);
    }
}
