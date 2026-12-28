# 旧版の XML から移行する

[読み込み](Loader.md)　｜　[現行の一覧](Catalog.md)　｜　[組み合わせ例](Components.md)

## Core 60

- [依頼の定義](Fields.md#questdef)から `BonusOneIn` を削除する。`Reward` を指定した追加依頼ではその品1個、省略した依頼では掲示時に抽選した1～3個を渡す。
- `RequestBoard` を置き換える場合は `BountySlots`、`BountyBaseGold`、`BountyGoldPerLevel` を追加する。[本体の例](../../XML/QuestDef/Requests.xml)では順に5、100、20。
- `Errand.Rewards` を使うDLLは `Mod.xml` の `Requires` に `<li id="Core" minVersion="60"/>` を指定する。
- 兵舎で衛兵が応対できるよう、[行動ツリー](Fields.md#npcaitreedef)の `Occupation` では `Serve` を `Patrol` より前に置く。

## Core 59

- [松明とランタン](Equipment.md#光源)は光源枠に装備する。松明の `Power` を燃焼ターン数、ランタンの `Power` を灯油瓶1本分のターン数にする。`WearSlot.LightSource` を使うDLLでは `Mod.xml` の `Requires` に `<li id="Core" minVersion="59"/>` を指定する。
- [製法の材料](Lists.md#材料と指導者)は用途に合う公開IDを使う。材料候補と主材の重複や、[アイテムの効能](Lists.md#アイテムの効能)の同時指定は読み込み時に検査する。
- [来歴・種族・能力](Inheritance.md#本体の親を使う)は親から値を受け継げる。効果の `ItemName` は `Label` と同じとき、内蔵の行動技能の `Talent` は技能IDと同じときに省略できる。既存の明示指定も使える。
- DLLの公開型は `Resanagia` 名前空間にある。[実装の参照先](Components.md#部品の選び方)を種別ごとに探せる。

## 能力・技能と通常攻撃を Core 58 に移す

1. [種族](Races.md) の初期能力を `SkillBaseValues` に書く。知力は `Intelligence`、魔力は `Magical`、魅力は `Charisma`。適性には [SkillDef](Skills.md) のIDを使う。
2. `NPCDef` と `ProfessionDef` の `StatOffsets` と旧 `Proficiencies` を [SkillOffsets](Lists.md#1件が複数の値を持つ場合) にまとめる。能力補正と初期技能にそれぞれ `SkillID` と `Level` を書く。技や魔法の習得は `Abilities` などの `ActionID` で指定する。
3. 食材の `Nutrients/li` と信仰の `Skills/li` も `SkillID` を使う。栄養は `Value`、信仰度の間隔は `Every` を併記する。
4. 書道、受け身、個別呪文の技能参照を削除する。詠唱は `Casting` を参照する。製本や魔法商人の候補になる属性攻撃には `ElementAttack` 内で `TraditionalSpell` を true にする。
5. DLLの `Skill_Behavior.Training` は1レベル分を1000とする。[訓練の例](Skills.md)に合わせて再ビルドする。

6. 武器・防具の `ItemDef` には命中力を `AccuracyValue`、回避力を `DodgeValue` として書く。防具が守る部位の防御力は `PartsDefenceValue`、盾などによる全身の防御力は `DefenceValue` を使う。
7. 毒・麻痺・睡眠・石化・幻覚の定義は [StatusDef](StatusesAndActions.md) の `Poison`、`Paralysis`、`Sleep`、`Petrification`、`Hallucination` を参照する。

### HP・MP と物理補正

`NPCDef` の `HP`・`MaxHP`・`MP` と `BodyDef` の `VitalRate` を削除する。全体HPとMPは共通式に種族の `HPRate`・`MPRate` と効果の補正を適用する。部位の `HPRate` は残す。

| 旧項目 | Core 58 の指定先 |
| --- | --- |
| 生物と職業の `Defense`、`Evasion` | `DefenceValue`、`DodgeValue` |
| 生物と職業の `DamageBonus`、`MaxDamageBonus` | `AttackDiceBonus` の `Level`、`MaxLevel` |
| 技ごとの `DamageBonus` | `AttackSetDef/Methods/li/AttackDiceBonus` |
| 物理ダメージの固定値補正 | `AttackDamageBonus` |
| 装備の `Stat` | `Kind` を `Skill` にして `TargetID` に能力IDを指定 |

v0.13 の `BaseAttack` と `MaxAttack` はそれぞれ7を引いて生物の共通補正にする。個々の攻撃は `Power` から旧 `BaseAttack` を引く。通常攻撃を [AttackSetDef](../../XML/AttackSetDef/AttackMethods_NPC.xml) にまとめて `NPCDef/AttackSetID` で参照する。戦闘中の `CombatStat.Damage` は防御適用前のダメージを指す。

## v0.12 の XML から v0.13 に移す

型・ID・参照先をまとめて変更する。たとえば `CreatureDef` を `NPCDef` に、`FormulaDef` と `AbilityDef` を `ActionDef` に移す。魔法書と NPC の両方で `ActionID` を使う。旧型をそのまま置くと起動時にエラーになる。

型が同じでも構造や ID が変わっている。移行先の[項目](Fields.md)と[ID](ReferenceIDs.md)を確認する。元のファイルが空だったコマンド・歴史拡張はフォルダを示す。

| v0.12 | 移行先 |
| --- | --- |
| `AbilityDef/EnemySkills.xml` | [ActionDef/EnemySkills.xml](../../XML/ActionDef/EnemySkills.xml) |
| `AbilityDef/InnateArts.xml` | [ActionDef/InnateArts.xml](../../XML/ActionDef/InnateArts.xml) |
| `AbilityRuleDef/EnemySkills.xml` | [ActionDef/EnemySkills.xml](../../XML/ActionDef/EnemySkills.xml) |
| `ActionDef/Actions.xml` | [CommandDef](../../XML/CommandDef) |
| `AlchemyRuleDef/Alchemy.xml` | [ActionGenDef/Alchemy.xml](../../XML/ActionGenDef/Alchemy.xml) |
| `AmmunitionDef/Arrows.xml` | [ItemGenDef/Arrows.xml](../../XML/ItemGenDef/Arrows.xml) |
| `AncientRelicDef/Relics.xml` | [ItemGenDef/Relics.xml](../../XML/ItemGenDef/Relics.xml) |
| `ArmorCoverageDef/Anatomy.xml` | [BodyDef/Anatomy.xml](../../XML/BodyDef/Anatomy.xml) |
| `ArmorDef/Armor.xml` | [ItemDef/Armor.xml](../../XML/ItemDef/Armor.xml) |
| `AttackMethodDef/AttackMethods.xml` | [AttackMethodDef/AttackMethods.xml](../../XML/AttackMethodDef/AttackMethods.xml) |
| `AttackSetDef/AttackMethods.xml` | [AttackSetDef/AttackMethods.xml](../../XML/AttackSetDef/AttackMethods.xml) |
| `AudioRuleDef/Bgm.xml` | [BGMDef/Bgm.xml](../../XML/BGMDef/Bgm.xml) |
| `BeastGenerationDef/Spawns.xml` | [NPCGenDef/Spawns.xml](../../XML/NPCGenDef/Spawns.xml) |
| `BeastLimbDef/Bodies.xml` | [NPCGenDef/Bodies.xml](../../XML/NPCGenDef/Bodies.xml) |
| `BiomeDef/Biomes.xml` | [BiomeDef/Biomes.xml](../../XML/BiomeDef/Biomes.xml) |
| `BodyDef/Bodies.xml` | [BodyDef/Bodies.xml](../../XML/BodyDef/Bodies.xml) |
| `BodyPartDef/Anatomy.xml` | [BodyPartDef/Anatomy.xml](../../XML/BodyPartDef/Anatomy.xml) |
| `BuildingPlanDef/Furniture.xml` | [ItemDef/Furniture.xml](../../XML/ItemDef/Furniture.xml) |
| `CaravanDef/Trade.xml` | [NPCGenDef/Trade.xml](../../XML/NPCGenDef/Trade.xml) |
| `CatalystDef/Wands.xml` | [ItemDef/Wands.xml](../../XML/ItemDef/Wands.xml) |
| `CatchTableDef/Fishing.xml` | [ItemGenDef/Fishing.xml](../../XML/ItemGenDef/Fishing.xml) |
| `ClanDef/Strongholds.xml` | [NPCGenDef/Strongholds.xml](../../XML/NPCGenDef/Strongholds.xml) |
| `CoatingDef/Arrows.xml` | [ItemDef/Arrows.xml](../../XML/ItemDef/Arrows.xml) |
| `CombatDisplayDef/CombatVisuals.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `CombatRuleDef/CombatRules.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `CombatStyleDef/CombatVisuals.xml` | [ActionDef/CombatVisuals.xml](../../XML/ActionDef/CombatVisuals.xml) |
| `ContainerDef/Containers.xml` | [ItemDef/Containers.xml](../../XML/ItemDef/Containers.xml) |
| `CookingRecipeDef/Cooking.xml` | [RecipeDef/Cooking.xml](../../XML/RecipeDef/Cooking.xml) |
| `CorpseValueDef/Cooking.xml` | [ItemDef/Cooking.xml](../../XML/ItemDef/Cooking.xml) |
| `CreatureDef/Animals.xml` | [NPCDef/Animals.xml](../../XML/NPCDef/Animals.xml) |
| `CreatureDef/Creatures.xml` | [NPCDef/Creatures.xml](../../XML/NPCDef/Creatures.xml) |
| `CreatureDef/Humans.xml` | [NPCDef/Humans.xml](../../XML/NPCDef/Humans.xml) |
| `CreatureDef/Uniques.xml` | [NPCDef/Uniques.xml](../../XML/NPCDef/Uniques.xml) |
| `CreatureMutationDef/Mutations.xml` | [NPCGenDef/Mutations.xml](../../XML/NPCGenDef/Mutations.xml) |
| `DecayRuleDef/Cooking.xml` | [ItemDef/Cooking.xml](../../XML/ItemDef/Cooking.xml) |
| `DepthBandDef/Structures.xml` | [StructureDef/Structures.xml](../../XML/StructureDef/Structures.xml) |
| `DialogueLineDef/SmallTalk.xml` | [DialogueDef/SmallTalk.xml](../../XML/DialogueDef/SmallTalk.xml) |
| `DifficultyDef/Difficulty.xml` | [ScenarioDef/Difficulty.xml](../../XML/ScenarioDef/Difficulty.xml) |
| `DynastyDef/Races.xml` | [HistoryEventDef/Races.xml](../../XML/HistoryEventDef/Races.xml) |
| `EcologyDef/Ecology.xml` | [EcologyDef/Ecology.xml](../../XML/EcologyDef/Ecology.xml) |
| `EffectDef/00_Common.xml` | [EffectDef/00_Common.xml](../../XML/EffectDef/00_Common.xml) |
| `EffectDef/01_Effects.xml` | [EffectDef/01_Effects.xml](../../XML/EffectDef/01_Effects.xml) |
| `EffectDef/02_BodyEffects.xml` | [EffectDef/02_BodyEffects.xml](../../XML/EffectDef/02_BodyEffects.xml) |
| `EffectDef/03_ExtraEffects.xml` | [EffectDef/03_ExtraEffects.xml](../../XML/EffectDef/03_ExtraEffects.xml) |
| `EffectDef/05_Blind.xml` | [EffectDef/05_Blind.xml](../../XML/EffectDef/05_Blind.xml) |
| `ElementAttackDef/Elements.xml` | [ElementDef/Elements.xml](../../XML/ElementDef/Elements.xml) |
| `ElementDef/Elements.xml` | [ElementDef/Elements.xml](../../XML/ElementDef/Elements.xml) |
| `EnchantmentDef/Enchantments.xml` | [EnchantmentDef/Enchantments.xml](../../XML/EnchantmentDef/Enchantments.xml) |
| `EncounterDef/Spawns.xml` | [NPCGenDef/Spawns.xml](../../XML/NPCGenDef/Spawns.xml) |
| `ExposurePathDef/Reactions.xml` | [ActionShapeDef/Reactions.xml](../../XML/ActionShapeDef/Reactions.xml) |
| `ExposureRuleDef/Reactions.xml` | [EffectDef/Reactions.xml](../../XML/EffectDef/Reactions.xml) |
| `FacilityDef/Display.xml` | [StructurePartsDef/Display.xml](../../XML/StructurePartsDef/Display.xml) |
| `FaithDef/Faiths.xml` | [FaithDef/Faiths.xml](../../XML/FaithDef/Faiths.xml) |
| `FamilyRuleDef/Races.xml` | [RaceDef/Races.xml](../../XML/RaceDef/Races.xml) |
| `FishingRuleDef/Fishing.xml` | [CommandDef/Fishing.xml](../../XML/CommandDef/Fishing.xml) |
| `FixBuildDef/FixBuild.xml` | [StructurePartsDef/FixBuild.xml](../../XML/StructurePartsDef/FixBuild.xml) |
| `FloorGeneratorDef/Structures.xml` | [StructurePartsDef/Structures.xml](../../XML/StructurePartsDef/Structures.xml) |
| `FloraGenerationDef/Plants.xml` | [PlantDef/Plants.xml](../../XML/PlantDef/Plants.xml) |
| `FoodDef/Foods.xml` | [ItemDef/Foods.xml](../../XML/ItemDef/Foods.xml) |
| `FoodSourceDef/Cooking.xml` | [ItemGenDef/Cooking.xml](../../XML/ItemGenDef/Cooking.xml) |
| `FormulaDef/FixedFormulas.xml` | [ActionDef/FixedFormulas.xml](../../XML/ActionDef/FixedFormulas.xml) |
| `FurnitureDesignDef/Furniture.xml` | [ItemDef/Furniture.xml](../../XML/ItemDef/Furniture.xml) |
| `FurniturePlacementDef/TownFurniture.xml` | [StructurePartsDef/TownFurniture.xml](../../XML/StructurePartsDef/TownFurniture.xml) |
| `GameDefaultsDef/Defaults.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `GeneratorCommandDef/Structures.xml` | [StructurePartsDef/Structures.xml](../../XML/StructurePartsDef/Structures.xml) |
| `GuildDef/Guilds.xml` | [GuildDef/Guilds.xml](../../XML/GuildDef/Guilds.xml) |
| `HUDDef/Display.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `HistoryEventDef/HistoryEvents.xml` | [HistoryEventDef](../../XML/HistoryEventDef) |
| `HitDistributionDef/Anatomy.xml` | [BodyDef/Anatomy.xml](../../XML/BodyDef/Anatomy.xml) |
| `InformantDef/Services.xml` | [ServiceDef/Services.xml](../../XML/ServiceDef/Services.xml) |
| `IngredientDef/Cooking.xml` | [ItemDef/Cooking.xml](../../XML/ItemDef/Cooking.xml) |
| `ItemDef/Items.xml` | [ItemDef/Items.xml](../../XML/ItemDef/Items.xml) |
| `ItemDef/Spellbooks.xml` | [ItemDef/Spellbooks.xml](../../XML/ItemDef/Spellbooks.xml) |
| `ItemKindDef/Display.xml` | [ItemCategoryDef/Display.xml](../../XML/ItemCategoryDef/Display.xml) |
| `JobDef/Jobs.xml` | [ProfessionDef/Jobs.xml](../../XML/ProfessionDef/Jobs.xml) |
| `LandmarkDef/Structures.xml` | [HistoryEventDef/Structures.xml](../../XML/HistoryEventDef/Structures.xml) |
| `LawDef/Justice.xml` | [FactionDef/Justice.xml](../../XML/FactionDef/Justice.xml) |
| `LiquidFlowDef/Flow.xml` | [LiquidDef/Flow.xml](../../XML/LiquidDef/Flow.xml) |
| `LiquidSourceDef/Alchemy.xml` | [LiquidDef/Alchemy.xml](../../XML/LiquidDef/Alchemy.xml) |
| `LootDropDef/Loot.xml` | [ItemGenDef/Loot.xml](../../XML/ItemGenDef/Loot.xml) |
| `LootTableDef/Loot.xml` | [ItemGenDef/Loot.xml](../../XML/ItemGenDef/Loot.xml) |
| `MaterialDef/Materials.xml` | [MaterialDef/Materials.xml](../../XML/MaterialDef/Materials.xml) |
| `MutationDef/Mutations.xml` | [MutationDef/Mutations.xml](../../XML/MutationDef/Mutations.xml) |
| `NpcActionDef/NpcActions.xml` | [NPCAIJobDef/Jobs.xml](../../XML/NPCAIJobDef/Jobs.xml) |
| `OptionDef/Display.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `PackDef/Strongholds.xml` | [StructureDef/Strongholds.xml](../../XML/StructureDef/Strongholds.xml) |
| `PanelDef/Display.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `PersonalityAxisDef/Personality.xml` | [PersonalityAxisDef/Personality.xml](../../XML/PersonalityAxisDef/Personality.xml) |
| `PlantDef/Plants.xml` | [PlantDef/Plants.xml](../../XML/PlantDef/Plants.xml) |
| `PlaylistDef/Bgm.xml` | [BGMDef/Bgm.xml](../../XML/BGMDef/Bgm.xml) |
| `PondDef/Fishing.xml` | [WorldGenDef/Fishing.xml](../../XML/WorldGenDef/Fishing.xml) |
| `RaceDef/Races.xml` | [RaceDef/Races.xml](../../XML/RaceDef/Races.xml) |
| `RarityDef/Display.xml` | [Settings/Game.xml](../../XML/Settings/Game.xml) |
| `RecipeDef/Workshop.xml` | [RecipeDef/Workshop.xml](../../XML/RecipeDef/Workshop.xml) |
| `RelicEventDef/Relics.xml` | [HistoryEventDef/Relics.xml](../../XML/HistoryEventDef/Relics.xml) |
| `RelicIncidentDef/RelicIncidents.xml` | [HistoryEventDef/RelicIncidents.xml](../../XML/HistoryEventDef/RelicIncidents.xml) |
| `RelicOriginDef/AncientToolOrigins.xml` | [HistoryEventDef/AncientToolOrigins.xml](../../XML/HistoryEventDef/AncientToolOrigins.xml) |
| `RelicOriginDef/AncientWonders.xml` | [HistoryEventDef/AncientWonders.xml](../../XML/HistoryEventDef/AncientWonders.xml) |
| `RelicOriginDef/FaithOrigins.xml` | [HistoryEventDef/FaithOrigins.xml](../../XML/HistoryEventDef/FaithOrigins.xml) |
| `RelicOriginDef/ToolOrigins.xml` | [HistoryEventDef/ToolOrigins.xml](../../XML/HistoryEventDef/ToolOrigins.xml) |
| `RelicRuleDef/Relics.xml` | [ItemGenDef/Relics.xml](../../XML/ItemGenDef/Relics.xml) |
| `RelicWonderDef/Relics.xml` | [ItemGenDef/Relics.xml](../../XML/ItemGenDef/Relics.xml) |
| `RequestBoardDef/Requests.xml` | [QuestDef/Requests.xml](../../XML/QuestDef/Requests.xml) |
| `RequestDef/Fishing.xml` | [QuestDef/Fishing.xml](../../XML/QuestDef/Fishing.xml) |
| `RequestDef/Requests.xml` | [QuestDef/Requests.xml](../../XML/QuestDef/Requests.xml) |
| `ResourceDepositDef/Geology.xml` | [TerrainDef/Geology.xml](../../XML/TerrainDef/Geology.xml) |
| `RoleSpeedDef/Roles.xml` | [NPCDef/Roles.xml](../../XML/NPCDef/Roles.xml) |
| `RuinRuleDef/Structures.xml` | [WorldGenDef/Structures.xml](../../XML/WorldGenDef/Structures.xml) |
| `ScenarioDef/Scenarios.xml` | [ScenarioDef/Scenarios.xml](../../XML/ScenarioDef/Scenarios.xml) |
| `SecretDef/WorldSecrets.xml` | [DialogueDef/WorldSecrets.xml](../../XML/DialogueDef/WorldSecrets.xml) |
| `ServiceDef/Services.xml` | [ServiceDef/Services.xml](../../XML/ServiceDef/Services.xml) |
| `SettlementDef/Structures.xml` | [StructureDef/Structures.xml](../../XML/StructureDef/Structures.xml) |
| `SettlementRuleDef/WorldTerrain.xml` | [WorldGenDef/WorldTerrain.xml](../../XML/WorldGenDef/WorldTerrain.xml) |
| `SettlementVariantDef/PrimitiveVillage.xml` | [StructureDef/PrimitiveVillage.xml](../../XML/StructureDef/PrimitiveVillage.xml) |
| `ShopDef/General.xml` | [ShopDef/General.xml](../../XML/ShopDef/General.xml) |
| `ShopDef/Specialty.xml` | [ShopDef/Specialty.xml](../../XML/ShopDef/Specialty.xml) |
| `SkillDef/Skills.xml` | [SkillDef/Skills.xml](../../XML/SkillDef/Skills.xml) |
| `SkillGrowthDef/Skills.xml` | [SkillDef/Skills.xml](../../XML/SkillDef/Skills.xml) |
| `SpawnRuleDef/Spawns.xml` | [NPCGenDef/Spawns.xml](../../XML/NPCGenDef/Spawns.xml) |
| `SpellShapeDef/SpellShapes.xml` | [ActionShapeDef/SpellShapes.xml](../../XML/ActionShapeDef/SpellShapes.xml) |
| `StartingKitDef/StartingKits.xml` | [ScenarioDef/StartingKits.xml](../../XML/ScenarioDef/StartingKits.xml) |
| `StockMaterialDef/Workshop.xml` | [ItemDef/Workshop.xml](../../XML/ItemDef/Workshop.xml) |
| `StratumDef/Geology.xml` | [WorldGenDef/Geology.xml](../../XML/WorldGenDef/Geology.xml) |
| `StrongholdRuleDef/Strongholds.xml` | [WorldGenDef/Strongholds.xml](../../XML/WorldGenDef/Strongholds.xml) |
| `StructureDef/Structures.xml` | [StructureDef/Structures.xml](../../XML/StructureDef/Structures.xml) |
| `StructureRuleDef/Structures.xml` | [WorldGenDef/Structures.xml](../../XML/WorldGenDef/Structures.xml) |
| `StructureVariantDef/Structures.xml` | [StructureDef/Structures.xml](../../XML/StructureDef/Structures.xml) |
| `TechniqueGenerationDef/MartialArts.xml` | [ActionGenDef/MartialArts.xml](../../XML/ActionGenDef/MartialArts.xml) |
| `TechniqueStyleDef/MartialArts.xml` | [ActionGenDef/MartialArts.xml](../../XML/ActionGenDef/MartialArts.xml) |
| `ToolDef/Tools.xml` | [ItemDef/Tools.xml](../../XML/ItemDef/Tools.xml) |
| `TradeDemandDef/Trade.xml` | [ShopDef/Trade.xml](../../XML/ShopDef/Trade.xml) |
| `TraitDef/Traits.xml` | [TraitDef/Traits.xml](../../XML/TraitDef/Traits.xml) |
| `TraitRollDef/Traits.xml` | [TraitDef/Traits.xml](../../XML/TraitDef/Traits.xml) |
| `TrapDef/Traps.xml` | [TerrainDef/Traps.xml](../../XML/TerrainDef/Traps.xml) |
| `TrapPlacementDef/Traps.xml` | [StructureDef/Traps.xml](../../XML/StructureDef/Traps.xml) |
| `UniqueToolDef/UniqueTools.xml` | [ItemDef/UniqueTools.xml](../../XML/ItemDef/UniqueTools.xml) |
| `WandRuleDef/Wands.xml` | [ItemGenDef/Wands.xml](../../XML/ItemGenDef/Wands.xml) |
| `WeaponDef/Weapons.xml` | [ItemDef/Weapons.xml](../../XML/ItemDef/Weapons.xml) |
| `WildlifeDef/Wildlife.xml` | [BiomeDef/Biomes.xml](../../XML/BiomeDef/Biomes.xml) |
| `WonderDef/Wonders.xml` | [ItemDef/Wonders.xml](../../XML/ItemDef/Wonders.xml) |
| `WorkbenchDef/Workshop.xml` | [ItemDef/Workshop.xml](../../XML/ItemDef/Workshop.xml) |
| `WorkshopSupplyDef/Workshop.xml` | [ItemDef/Workshop.xml](../../XML/ItemDef/Workshop.xml) |
| `WorldTerrainDef/WorldTerrain.xml` | [WorldGenDef/WorldTerrain.xml](../../XML/WorldGenDef/WorldTerrain.xml) |
| `WoundDef/Wounds.xml` | [WoundDef/Wounds.xml](../../XML/WoundDef/Wounds.xml) |
