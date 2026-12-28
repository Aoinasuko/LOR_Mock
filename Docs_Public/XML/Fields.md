# 本体XMLの項目

[型とファイル](Catalog.md)　｜　[コンポーネント](Components.md)　｜　[継承](Inheritance.md)

各ファイルで実際に指定している項目を掲載する。部品の項目はクラス別に示す。複数の行に現れる任意項目も含む。

## BGMDef

場面、優先順位、再生条件、曲目、フェード。[Bgm.xml](../../XML/BGMDef/Bgm.xml)

- 直下　`Combat`、`EndHour`、`ID`、`Priority`、`Scenes`、`StartHour`、`Tracks`
- 直下/Scenes　`li`
- 直下/Tracks　`li`
- 直下/Tracks/li　`File`、`ID`
- 部品 AudioRule　`Class`、`FadeMs`、`ID`

## ScenarioDef

目標・報酬と開始条件。[Difficulty.xml](../../XML/ScenarioDef/Difficulty.xml)、[Scenarios.xml](../../XML/ScenarioDef/Scenarios.xml)、[StartingKits.xml](../../XML/ScenarioDef/StartingKits.xml)

- 直下　`Background`、`Ending`、`Event`、`Glyph`、`Goal`、`History`、`ID`、`Label`、`Log`、`Reward`、`Speech`、`Title`
- 部品 Difficulty　`ActionTime`、`Class`、`FreeGrams`、`ID`、`Penalty`、`SkillRate`、`Slots`、`StatRate`
- 部品 StartingKit　`Class`、`EquipmentItems`、`Gold`、`ID`、`Supplies`
- 部品 StartingKit/EquipmentItems　`li`
- 部品 StartingKit/EquipmentItems/li　`Slot`
- 部品 StartingKit/Supplies　`li`
- 部品 StartingKit/Supplies/li　`Count`、`Effect`、`ItemID`、`Kind`

## CommandDef

プレイヤーの操作・キー・対象選択。[Bindings.xml](../../XML/CommandDef/Bindings.xml)、[Fishing.xml](../../XML/CommandDef/Fishing.xml)

- 直下　`Builtin`、`ID`、`Key`、`LabelKey`
- 部品 FishingRule　`BaitID`、`Class`、`ID`、`MaxChance`、`MinChance`、`MinTiles`、`PerDexterity`、`PerLevel`、`RodID`、`Skill`

## HistoryEventDef

王位継承、建設、遺物誕生の条件、結果、来歴の選択。[AncientToolOrigins.xml](../../XML/HistoryEventDef/AncientToolOrigins.xml)、[AncientWonders.xml](../../XML/HistoryEventDef/AncientWonders.xml)、[FaithOrigins.xml](../../XML/HistoryEventDef/FaithOrigins.xml)、[Races.xml](../../XML/HistoryEventDef/Races.xml)、[RelicIncidents.xml](../../XML/HistoryEventDef/RelicIncidents.xml)、[Relics.xml](../../XML/HistoryEventDef/Relics.xml)、[Structures.xml](../../XML/HistoryEventDef/Structures.xml)、[ToolOrigins.xml](../../XML/HistoryEventDef/ToolOrigins.xml)

- 直下　`ID`
- 部品 Dynasty　`BirthOneIn`、`Class`、`HeirAge`、`HeirChance`、`ID`、`MaxChildren`、`MaxResidents`
- 部品 Landmark　`Aspect`、`Class`、`Depth`、`Form`、`ID`、`MaxLevel`、`MinLevel`、`Project`
- 部品 RelicEvent　`Chance`、`Class`、`ID`、`LaterChance`、`Project`、`Relics`、`WonderChance`
- 部品 RelicEvent/Relics　`li`
- 部品 RelicEvent/Relics/li　`Base`、`Origin`
- 部品 RelicIncident　`Chance`、`Class`、`ID`、`Origins`、`StageBonus`
- 部品 RelicIncident/Origins　`li`
- 部品 RelicIncident/Origins/li　`ID`、`Origin`
- 部品 RelicOrigin　`Category`、`Class`、`Faith`、`ID`、`Kind`、`Origin`、`Tool`

## FactionDef

国、集落、盗賊団などが採用する治安・通報・対人関係の規則。[Justice.xml](../../XML/FactionDef/Justice.xml)

- 直下　`Alert`、`Broadcast`、`Dispatch`、`DistancePerTurn`、`Expedition`、`ID`、`InitialDelay`

## DialogueDef

性格・状況別の台詞や情報屋の話題。[SmallTalk.xml](../../XML/DialogueDef/SmallTalk.xml)、[WorldSecrets.xml](../../XML/DialogueDef/WorldSecrets.xml)

- 直下　`Axis`、`ID`、`Side`、`Text`
- 部品 Secret　`Class`、`ID`、`Text`、`Title`

## WorldGenDef

地図の尺度、海岸線、河川・湖沼、地層、生成数、歴史終了時の集落目標、廃墟化と地殻変動。[Fishing.xml](../../XML/WorldGenDef/Fishing.xml)、[Geology.xml](../../XML/WorldGenDef/Geology.xml)、[Strongholds.xml](../../XML/WorldGenDef/Strongholds.xml)、[Structures.xml](../../XML/WorldGenDef/Structures.xml)、[WorldTerrain.xml](../../XML/WorldGenDef/WorldTerrain.xml)

- 直下　`CentralWidth`、`CrossRiver`、`Depth`、`FallPeriod`、`ID`、`Islands`、`LakeSpacing`、`MaxLakeRadius`、`MaxRadius`、`MaxSeaWidth`、`MinLakeRadius`、`MinRadius`、`MinSeaWidth`、`OuterWidth`、`PatchSize`、`RiverPairs`、`SeaSlope`、`Spacing`、`StratumSpan`
- 部品 Pond　`Biomes`、`Chance`、`Class`、`ID`、`Radius`
- 部品 Pond/Biomes　`li`
- 部品 RuinRule　`Class`、`Difficulty`、`ID`、`MaxLevel`、`MaxRemnants`、`MinLevel`、`MinRemnants`、`WallSurvival`
- 部品 SettlementRule　`Class`、`ID`、`MaxSurvivingTowns`、`MaxTowns`、`MinSurvivingTowns`、`MinTowns`
- 部品 Stratum　`Class`、`Density`、`ID`、`Magma`、`MaxZ`、`MinZ`
- 部品 StrongholdRule　`Class`、`ID`、`MaxCaves`、`MaxRuins`、`MinCaves`、`MinRuins`
- 部品 StructureRule　`Class`、`DungeonDoorChance`、`DungeonMax`、`DungeonMin`、`FlasiaChance`、`FlasiaRolls`、`ID`、`LockedDoorChance`、`Quota`

## BiomeDef

選択重み、気候、地表候補、環境ごとの表示色。[Biomes.xml](../../XML/BiomeDef/Biomes.xml)

- 直下　`Climate`、`Color`、`Covers`、`Elevation`、`Glyph`、`ID`、`Label`、`Magma`、`Oasis`、`Steep`、`Weight`、`Wet`、`Zone`
- 直下/Covers　`li`
- 直下/Covers/li　`Chance`、`Terrain`
- 部品 Wildlife　`Class`、`Color`、`ID`

## TerrainDef

地面・床・上物の性質と資源。[Geology.xml](../../XML/TerrainDef/Geology.xml)、[Surfaces.xml](../../XML/TerrainDef/Surfaces.xml)、[Traps.xml](../../XML/TerrainDef/Traps.xml)

- 直下　`Bearing`、`Color`、`Glyph`、`ID`、`Label`、`Layer`、`Natural`、`Opaque`、`Open`、`Soil`、`UnderlyingID`、`Variants`、`Vegetation`、`Walkable`、`WaterColumn`
- 直下/Variants　`li`
- 部品 ResourceDeposit　`Biomes`、`Class`、`Color`、`ID`、`Kind`、`Material`、`MaxHeight`、`MaxZ`、`MinHeight`、`MinZ`、`Weight`
- 部品 ResourceDeposit/Biomes　`li`
- 部品 Trap　`Attack`、`Bonus`、`Class`、`Effect`、`ID`、`Info`、`Kind`、`Magic`、`Message`、`Placement`、`Weight`

## LiquidDef

液体の流動・蒸発・接触と原液の性質。[Alchemy.xml](../../XML/LiquidDef/Alchemy.xml)、[Flow.xml](../../XML/LiquidDef/Flow.xml)

- 直下　`EvaporationTurns`、`ID`、`Interval`、`Label`、`Sweep`
- 部品 LiquidSource　`Class`、`Effects`、`ID`、`Max`、`Min`、`Source`
- 部品 LiquidSource/Effects　`li`

## PlantDef

固定種・作物・世界固有種の原型。[Plants.xml](../../XML/PlantDef/Plants.xml)

- 直下　`Biomes`、`Days`、`Detox`、`Effect`、`Element`、`Exposure`、`ID`、`IsBase`、`IsCrop`、`Label`、`OnEat`、`OnUse`、`Power`、`Range`、`Spores`、`Spread`、`Touch`、`Type`、`Vigor`、`Yield`
- 直下/Biomes　`li`
- 直下/Exposure　`Effect`、`Method`、`Trigger`
- 部品 FloraGeneration　`Class`、`Generated`、`ID`

## StructureDef

街・村・塔・洞窟などの全体構成。[PrimitiveVillage.xml](../../XML/StructureDef/PrimitiveVillage.xml)、[Strongholds.xml](../../XML/StructureDef/Strongholds.xml)、[Structures.xml](../../XML/StructureDef/Structures.xml)、[Traps.xml](../../XML/StructureDef/Traps.xml)

- 直下　`Biomes`、`DepthBandID`、`Flasia`、`GeneratorID`、`Guards`、`ID`、`Kind`、`Label`、`Layout`、`MaxCount`、`MaxLevel`、`Memorial`、`MinCount`、`MinLevel`、`Motif`、`Mountainside`、`Pack`、`Priority`、`Small`、`StructureClass`、`Wizard`
- 直下/Biomes　`li`
- 直下/Guards　`li`
- 部品 DepthBand　`Bands`、`Class`、`ID`
- 部品 DepthBand/Bands　`li`
- 部品 DepthBand/Bands/li　`Max`、`Min`、`Weight`
- 部品 Pack　`Clans`、`Class`、`ID`、`Kind`、`Label`、`Max`、`Min`、`Story`
- 部品 Pack/Clans　`li`
- 部品 Settlement　`Biome`、`Class`、`Description`、`FixBuildID`、`ID`、`Residents`
- 部品 SettlementVariant　`Chance`、`Class`、`Glyph`、`ID`
- 部品 StructureVariant　`Class`、`Hazard`、`Hint`、`ID`、`Names`
- 部品 StructureVariant/Names　`li`
- 部品 TrapPlacement　`BoxChance`、`Class`、`DoorChance`、`DoorDifficulty`、`FirstFloor`、`FloorChance`、`ID`、`Radius`

## StructurePartsDef

階・部屋・畑・露店などの配置単位。[Display.xml](../../XML/StructurePartsDef/Display.xml)、[FixBuild.xml](../../XML/StructurePartsDef/FixBuild.xml)、[Structures.xml](../../XML/StructurePartsDef/Structures.xml)、[TownFurniture.xml](../../XML/StructurePartsDef/TownFurniture.xml)

- 直下　`Floors`、`ID`
- 直下/Floors　`li`
- 直下/Floors/li　`Commands`
- 直下/Floors/li/Commands　`li`
- 直下/Floors/li/Commands/li　`Args`、`Command`
- 直下/Floors/li/Commands/li/Args　`li`
- 部品 Facility　`Availability`、`Class`、`Color`、`Glyph`、`ID`
- 部品 Facility/Availability　`Compact`、`Slum`、`Town`
- 部品 FixBuild　`Class`、`Decorations`、`Fields`、`Fixtures`、`Floors`、`Houses`、`ID`、`Lifts`、`RadiusX`、`RadiusY`、`Spawns`、`Stairs`、`Stalls`
- 部品 FixBuild/Decorations　`li`
- 部品 FixBuild/Decorations/li　`ID`、`Kind`、`X`、`Y`、`Z`
- 部品 FixBuild/Fields　`li`
- 部品 FixBuild/Fields/li　`Height`、`ID`、`Width`、`X`、`Y`、`Z`
- 部品 FixBuild/Fixtures　`li`
- 部品 FixBuild/Fixtures/li　`ID`、`ItemID`、`X`、`Y`、`Z`
- 部品 FixBuild/Floors　`li`
- 部品 FixBuild/Floors/li　`Map`、`Z`
- 部品 FixBuild/Houses　`li`
- 部品 FixBuild/Houses/li　`Door`、`Height`、`ID`、`Kind`、`Open`、`Wall`、`Width`、`X`、`Y`、`Z`
- 部品 FixBuild/Lifts　`li`
- 部品 FixBuild/Lifts/li　`ID`、`To`、`X`、`Y`、`Z`
- 部品 FixBuild/Spawns　`li`
- 部品 FixBuild/Spawns/li　`ID`、`ResidentID`、`Species`、`X`、`Y`、`Z`
- 部品 FixBuild/Stairs　`li`
- 部品 FixBuild/Stairs/li　`ID`、`X`、`Y`、`Z`
- 部品 FixBuild/Stalls　`li`
- 部品 FixBuild/Stalls/li　`Door`、`Height`、`ID`、`ShopID`、`Width`、`X`、`Y`、`Z`
- 部品 FurniturePlacement　`Chance`、`Class`、`ID`、`Items`、`Rooms`、`Service`
- 部品 FurniturePlacement/Items　`li`
- 部品 FurniturePlacement/Rooms　`li`
- 部品 GeneratorCommand　`Class`、`Commands`、`ID`
- 部品 GeneratorCommand/Commands　`li`
- 部品 GeneratorCommand/Commands/li　`Args`、`Command`
- 部品 GeneratorCommand/Commands/li/Args　`li`

## ShopDef

売買、仕入れ、営業時間、品揃えと需要。[General.xml](../../XML/ShopDef/General.xml)、[Specialty.xml](../../XML/ShopDef/Specialty.xml)、[Trade.xml](../../XML/ShopDef/Trade.xml)

- 直下　`CloseMinute`、`Default`、`Extras`、`FacilityID`、`Generators`、`ID`、`KeepKinds`、`Label`、`MaxDays`、`MinDays`、`OpenMinute`、`OpeningBook`、`Rotations`、`StockEntries`、`TreeFurniture`、`UnidentifiedPercent`、`WizardTower`、`WorkshopEntries`
- 直下/Extras　`li`
- 直下/Extras/li　`Count`、`ID`、`ItemID`
- 直下/Generators　`li`
- 直下/Generators/li　`Chance`、`Count`、`ID`
- 直下/KeepKinds　`li`
- 直下/Rotations　`li`
- 直下/Rotations/li　`Count`、`ID`、`MaterialGroup`
- 直下/StockEntries　`li`
- 直下/StockEntries/li　`Chance`、`Count`、`ID`、`ItemID`、`Rarity`
- 直下/WorkshopEntries　`li`
- 直下/WorkshopEntries/li　`BenchID`、`Count`、`ID`、`PartID`
- 部品 TradeDemand　`Class`、`ID`、`Kind`、`Shop`

## ServiceDef

鑑定・情報・訓練などの対象、料金と処理。[Services.xml](../../XML/ServiceDef/Services.xml)

- 直下　`ID`
- 部品 Informant　`Appraisal`、`Certainty`、`Class`、`ExtraLevels`、`Flasia`、`Hearsay`、`ID`、`Investigation`、`Lesson`、`PerLevel`、`SecretFee`

## GuildDef

支部の提供サービスと料金。[Guilds.xml](../../XML/GuildDef/Guilds.xml)

- 直下　`Chance`、`Fee`、`ID`、`Label`、`ReservationLimit`、`Service`、`Stock`

## QuestDef

依頼内容、目的地条件、報酬、達成・失効条件。[Fishing.xml](../../XML/QuestDef/Fishing.xml)、[Requests.xml](../../XML/QuestDef/Requests.xml)

- 直下　`Brief`、`BuiltIn`、`Chance`、`Class`、`FishingDelivery`、`Goal`、`Gold`、`GoldPerFish`、`Goodwill`、`ID`、`MaxCount`、`MaxGold`、`MinCount`、`MinGold`、`ModSettings`
- 直下/ModSettings　`Items`、`Kind`
- 直下/ModSettings/Items　`li`
- 部品 RequestBoard　`BountyBaseGold`、`BountyGoldPerLevel`、`BountySlots`、`Class`、`Distances`、`ID`、`Period`、`Slots`、`Step`
- 部品 RequestBoard/Distances　`li`

`Default` の `RequestBoard` で兵舎の賞金首も設定する。`BountySlots` は1～5体、`BountyBaseGold` は0～100,000 G、`BountyGoldPerLevel` は1～100,000 G。賞金は基礎額＋掲載時のレベル×加算額。掲示板と同じ `Period` で更新し、住民依頼の `Slots` は使わない。`Distances` の最大値が最初の探索範囲で、対象がいなければ `Step` 刻みで最寄りの距離帯を探す。

住民依頼では掲示時にポーション・魔法杖・巻物・装備から合計1～3個を抽選する。追加依頼の `Reward` に品物のIDを指定すると、その品1個に固定できる。[RiverFairの例](../../SampleMods/RiverFair/XML/QuestDef/Request.xml)では `Rations` を渡す。DLLからは `Posted` 以降に `Errand.Rewards` で各報酬の `BaseId`、`CatalogId`、`Seed` を参照できる。

## FaithDef

神名、好物、恩恵、祈りと改宗。[Faiths.xml](../../XML/FaithDef/Faiths.xml)

- 直下　`Class`、`Description`、`ID`、`Label`、`Likes`、`Names`、`Skills`
- 直下/Likes　`li`
- 直下/Names　`li`
- 直下/Skills　`li`
- 直下/Skills/li　`Every`、`SkillID`

## RaceDef

種族の成長、寿命、遺伝、基礎値、適性、フィート。[Races.xml](../../XML/RaceDef/Races.xml)

- 直下　`AdultAge`、`AdultDays`、`Aptitudes`、`Dominance`、`Ecology`、`HPRate`、`HalfChance`、`Heritage`、`ID`、`Label`、`Life`、`MPRate`、`MaxAge`、`MinAge`、`Playable`、`SkillBaseValues`、`Spread`、`Traits`
- 直下/Aptitudes　`li`
- 直下/Aptitudes/li　`Rate`、`Skill`
- 直下/SkillBaseValues　`Charisma`、`Dexterity`、`DodgeValue`、`Endurance`、`Intelligence`、`Magical`、`Strength`
- 直下/Traits　`li`
- 部品 FamilyRule　`Class`、`Gestation`、`ID`、`Infancy`、`Marriage`、`Youth`

## NPCDef

生物・固有住民、初期技能と能力補正、攻撃セット。[Animals.xml](../../XML/NPCDef/Animals.xml)、[Creatures.xml](../../XML/NPCDef/Creatures.xml)、[Humans.xml](../../XML/NPCDef/Humans.xml)、[Roles.xml](../../XML/NPCDef/Roles.xml)、[Uniques.xml](../../XML/NPCDef/Uniques.xml)

- 直下　`AITreeID`、`Abilities`、`Age`、`Archer`、`ArrowAttack`、`AttackSetID`、`Background`、`Bandit`、`BaseLevel`、`Biomes`、`BodyID`、`Boss`、`ColdBlooded`、`Color`、`CreatureID`、`Cycle`、`Description`、`Diet`、`ElementDef`、`EquipRate`、`FlasiaOnly`、`Flies`、`Gift`、`Glyph`、`Greeting`、`HistoryMagic`、`HistorySkill`、`ID`、`IsRandomNPC`、`IsUnique`、`Label`、`Lineage`、`LongEars`、`MixedRaces`、`Named`、`PersonalityValues`、`PureOnly`、`Role`、`Sex`、`Skill`、`SkillOffsets`、`Species`、`Speed`、`Territorial`、`Tier`、`Traits`、`Vitality`、`WeaponID`、`WeaponRate`、`Weight`、`Wits`
- 直下/Abilities　`li`
- 直下/Abilities/li　`ActionID`
- 直下/Biomes　`li`
- 直下/ElementDef　`Chaos`、`Cold`、`Fire`、`Holy`、`Lightning`、`Mental`、`Poison`
- 直下/MixedRaces　`li`
- 直下/MixedRaces/li　`Chance`、`RaceID`
- 直下/PersonalityValues　`li`
- 直下/PersonalityValues/li　`AxisID`、`Value`
- 直下/Skill　`ActionID`
- 直下/SkillOffsets　`li`
- 直下/SkillOffsets/li　`Level`、`MaxLevel`、`SkillID`
- 直下/Speed　`Max`、`Min`
- 直下/Traits　`li`
- 部品 RoleSpeed　`Class`、`ID`、`Max`、`Min`

## NPCGenDef

出現・群れ・隊商の編成と補充。[Bodies.xml](../../XML/NPCGenDef/Bodies.xml)、[Mutations.xml](../../XML/NPCGenDef/Mutations.xml)、[Spawns.xml](../../XML/NPCGenDef/Spawns.xml)、[Strongholds.xml](../../XML/NPCGenDef/Strongholds.xml)、[Trade.xml](../../XML/NPCGenDef/Trade.xml)

- 直下　`ID`、`Label`
- 部品 BeastGeneration　`Class`、`FlasiaBeastChance`、`HerdMax`、`HerdMin`、`HerdWeight`、`ID`、`NestWeight`、`NomadWeight`、`RaiderWeight`
- 部品 BeastLimb　`AttackDiceBonus`、`Class`、`Defense`、`ID`、`Method`、`Side`、`Wings`
- 部品 Caravan　`Caravans`、`Class`、`DiscoveryBonus`、`ID`、`MinCaravans`、`PerShop`、`Purchases`、`Sales`
- 部品 Clan　`Class`、`Glyph`、`ID`
- 部品 CreatureMutation　`Class`、`FormMethods`、`Forms`、`Hides`、`ID`、`MaxPercent`、`MaxSkills`、`MinPercent`、`MinSkills`、`NoVitalityChance`、`NoVitalityFormChance`、`Skills`、`Wards`
- 部品 CreatureMutation/FormMethods　`li`
- 部品 CreatureMutation/Forms　`li`
- 部品 CreatureMutation/Hides　`li`
- 部品 CreatureMutation/Skills　`li`
- 部品 CreatureMutation/Skills/li　`ActionID`、`AttackID`、`Builtin`
- 部品 CreatureMutation/Wards　`li`
- 部品 SpawnRule　`CaveGuardians`、`Class`、`DefaultWeight`、`FloorsPerTier`、`ID`

## EcologyDef

採餌・産卵・繁殖・生息数や巣の規則。[Ecology.xml](../../XML/EcologyDef/Ecology.xml)

- 直下　`BreedChance`、`Courtship`、`EggInterval`、`EggItem`、`Household`、`Hunt`、`ID`、`Incubation`、`NestEggs`、`NestRadius`、`Partners`、`PatrolChance`、`PopulationLimit`、`PregnancyMax`、`PregnancyMin`、`RaidChance`、`RaidMax`、`RaidMin`、`RaidRadius`、`Range`、`SeedPairs`
- 直下/Partners　`li`

## ProfessionDef

衛兵・住民などの職業、初期能力・技能と装備。[Jobs.xml](../../XML/ProfessionDef/Jobs.xml)

- 直下　`AITreeID`、`BaseLevel`、`Colors`、`HistoryMagic`、`HistorySkill`、`ID`、`Races`、`SkillOffsets`
- 直下/Colors　`li`
- 直下/Races　`li`
- 直下/SkillOffsets　`li`
- 直下/SkillOffsets/li　`Level`、`MaxLevel`、`SkillID`

## PersonalityAxisDef

性格の両端と相性、行動・対話への補正。[Personality.xml](../../XML/PersonalityAxisDef/Personality.xml)

- 直下　`Amount`、`Complementary`、`Effect`、`ID`、`Left`、`Right`、`Weight`

## NPCAITreeDef

優先順位、条件分岐、中断条件。[Trees.xml](../../XML/NPCAITreeDef/Trees.xml)

- 直下　`Combat`、`CombatTreeID`、`ID`、`Nodes`
- 直下/Nodes　`li`
- 直下/Nodes/li　`Condition`、`ID`、`JobID`、`Role`、`TreeID`

`Occupation` では `Intercept`、`VisitStorage`、`Serve`、`Patrol` の順に衛兵の行動を判定する。兵舎に旅人がいる間、勤務中の1人が `Serve` で窓口に戻る。`Patrol` を先に実行すると、衛兵が巡回を優先して窓口に戻れなくなる。

## NPCAIJobDef

接客、巡回、採餌、行動判断と割り込み。[Jobs.xml](../../XML/NPCAIJobDef/Jobs.xml)

- 直下　`ID`、`JobClass`

## BodyDef

部位構成、部位倍率、被弾分布・防具の範囲。[Anatomy.xml](../../XML/BodyDef/Anatomy.xml)、[Bodies.xml](../../XML/BodyDef/Bodies.xml)

- 直下　`Armed`、`AttackSetID`、`ID`、`OptionalWings`、`Parts`
- 直下/Parts　`li`
- 直下/Parts/li　`Chance`、`HPRate`、`Inside`、`Label`、`Slot`
- 部品 ArmorCoverage　`Class`、`ID`、`Regions`
- 部品 ArmorCoverage/Regions　`li`
- 部品 HitDistribution　`Additional`、`Class`、`Core`、`Head`、`ID`

## BodyPartDef

目・脳・翼などの機能、欠損による不利益、摘出できる物。[Anatomy.xml](../../XML/BodyPartDef/Anatomy.xml)

- 直下　`Harvest`、`ID`、`Lethal`、`Region`、`Weight`

## WoundDef

出血、痛み、自然治癒の可否。[Wounds.xml](../../XML/WoundDef/Wounds.xml)

- 直下　`Bleeding`、`Elements`、`ID`、`InternalDamage`、`Label`、`MaxHealing`、`MinHealing`、`Pain`、`PartDamage`、`Penetration`、`ScarChance`、`VitalDamage`
- 直下/Elements　`li`

## TraitDef

生来の能力とランダム付与の可否・重み。[Traits.xml](../../XML/TraitDef/Traits.xml)

- 直下　`Amount`、`Chance`、`Desc`、`EffectDesc`、`ElementDefFix`、`ID`、`Label`、`RandomApply`、`Target`、`TargetID`、`TraitClass`、`Type`
- 直下/ElementDefFix　`Chaos`、`Cold`、`Fire`、`Magic`、`Mental`
- 部品 TraitRoll　`Class`、`ID`、`MaxRandom`

## SkillDef

[行動技能の指定](Skills.md#行動技能を指定する)で、IDが本体の技能名と一致する場合は `Talent` を省略できる。

能力と技能、経験値の配分、成長と訓練。[Skills.xml](../../XML/SkillDef/Skills.xml)、[Statuses.xml](../../XML/SkillDef/Statuses.xml)

- 直下　`ID`、`IsStatus`、`Kind`、`Label`、`NoGrouth`、`ParentsSkill`、`Points`、`Start`
- 部品 SkillGrowth　`Class`、`ID`、`Points`

## MutationDef

変異の内容・説明・反対の変異。[Mutations.xml](../../XML/MutationDef/Mutations.xml)

- 直下　`Amount`、`Element`、`ID`、`Label`、`Slot`、`Stat`、`Target`

## AttackMethodDef

斬る、柄で殴る、噛むなどの手段。[AttackMethods.xml](../../XML/AttackMethodDef/AttackMethods.xml)

- 直下　`Active`、`Chance`、`Effect`、`Element`、`Form`、`ID`、`Label`、`OnHitEffect`、`OnHitElement`、`OnHitPower`、`OnHitShape`、`Part`、`Passive`、`Percent`、`Power`
- 直下/Effect　`AttackID`、`EffectID`

## AttackSetDef

手段を重み付きで束ね、武器・身体から参照。[AttackMethods.xml](../../XML/AttackSetDef/AttackMethods.xml)、[AttackMethods_NPC.xml](../../XML/AttackSetDef/AttackMethods_NPC.xml)

- 直下　`ID`、`Methods`
- 直下/Methods　`li`
- 直下/Methods/li　`AttackDiceBonus`、`MethodID`、`PartID`、`Weight`

## ElementDef

属性、耐性、標準の傷。[Elements.xml](../../XML/ElementDef/Elements.xml)

- 直下　`ID`、`Label`、`Wound`
- 部品 ElementAttack　`Class`、`Cloud`、`ElementID`、`Gaze`、`ID`、`Inhales`、`Label`、`Magic`、`Radius`、`Touches`、`TraditionalSpell`、`Turns`
- 部品 ElementAttack/Inhales　`li`
- 部品 ElementAttack/Inhales/li　`Amount`、`Chance`、`Effect`、`Op`
- 部品 ElementAttack/Touches　`li`
- 部品 ElementAttack/Touches/li　`Amount`、`Chance`、`Effect`、`Op`、`Threshold`、`Unguarded`

## EffectDef

`ItemName` は品名に付ける効能の短縮名。省略時は `Label` を使う。英訳では `itemName` を個別に指定できる。

単一の効能、強度、判定、対象媒体、価格、致命性。[00_Common.xml](../../XML/EffectDef/00_Common.xml)、[01_Effects.xml](../../XML/EffectDef/01_Effects.xml)、[02_BodyEffects.xml](../../XML/EffectDef/02_BodyEffects.xml)、[03_ExtraEffects.xml](../../XML/EffectDef/03_ExtraEffects.xml)、[05_Blind.xml](../../XML/EffectDef/05_Blind.xml)、[Reactions.xml](../../XML/EffectDef/Reactions.xml)

- 直下　`CastDifficulty`、`Class`、`Description`、`Element`、`Elements`、`Fatal`、`Harmful`、`ID`、`ItemName`、`Label`、`Pool`、`Prices`、`Risk`、`Sources`
- 直下/Elements　`li`
- 直下/Prices　`li`
- 直下/Prices/li　`Max`、`Min`、`Shape`、`Source`
- 直下/Sources　`li`
- 部品 ExposureRule　`Airborne`、`Class`、`ID`、`Linger`、`ZoneLinger`

## StatusDef

継続中の状態、重ね掛け、経過と終了の処理。[Conditions.xml](../../XML/StatusDef/Conditions.xml)

- 直下　`BaseTurns`、`BlocksActions`、`Clock`、`ID`、`ImmunityEffect`、`Label`、`MaxTurns`、`OnsetTurns`、`PowerDivisor`、`PowerRate`、`Stacking`
- 部品 ElementScale　`Class`、`ElementID`、`ID`、`Percent`
- 部品 Messages　`BeginKey`、`Class`、`EndKey`、`ID`
- 部品 MiasmaDamage　`Class`、`ID`、`PowerDivisor`、`Priority`
- 部品 MiasmaSpread　`Class`、`ID`、`PowerDivisor`、`Priority`、`Radius`
- 部品 PoisonDamage　`Class`、`ID`、`PowerDivisor`

## ActionDef

NPC・魔法書が共有する術、固有技能、薬の効果列と演出。[CombatVisuals.xml](../../XML/ActionDef/CombatVisuals.xml)、[EnemySkills.xml](../../XML/ActionDef/EnemySkills.xml)、[FixedFormulas.xml](../../XML/ActionDef/FixedFormulas.xml)、[InnateArts.xml](../../XML/ActionDef/InnateArts.xml)

- 直下　`Cost`、`Doses`、`ID`、`Label`、`Shape`、`Spell`、`Workshop`
- 直下/Doses　`li`
- 直下/Doses/li　`Effect`、`Element`、`Power`、`Wound`
- 部品 Ability　`Attack`、`Breath`、`Class`、`CooldownMax`、`CooldownMin`、`Cost`、`Effect`、`EffectPower`、`Element`、`Handler`、`ID`、`Magic`、`ManualEquipment`、`OnHitEffect`、`OnHitElement`、`OnHitPower`、`OnHitShape`、`Power`、`PowerMax`、`Radius`、`Range`、`Score`、`Self`、`Shape`、`WeaponHits`、`Wound`
- 部品 AbilityRule　`Class`、`CooldownMax`、`CooldownMin`、`Cost`、`ID`、`Range`、`SkipChanceDenominator`
- 部品 CombatStyle　`ActionID`、`AttackID`、`Builtin`、`Class`、`Color`、`ID`、`Mode`

## ActionShapeDef

自発・矢・光線・吐息・霧などの到達範囲と、可能な発動契機。[Reactions.xml](../../XML/ActionShapeDef/Reactions.xml)、[SpellShapes.xml](../../XML/ActionShapeDef/SpellShapes.xml)

- 直下　`Form`、`ID`、`MaxRadius`、`MaxRange`、`MinRadius`、`MinRange`、`Offensive`、`PotionRange`
- 部品 ExposurePath　`Class`、`ID`、`Method`、`Triggers`
- 部品 ExposurePath/Triggers　`li`

## ActionGenDef

歴史上の魔法・薬・武技の発見条件、強度や効果数、組み合わせと媒体制限。[Alchemy.xml](../../XML/ActionGenDef/Alchemy.xml)、[MartialArts.xml](../../XML/ActionGenDef/MartialArts.xml)

- 直下　`ID`
- 部品 AlchemyRule　`Class`、`DoubleSpell`、`ID`、`Interval`、`OnHitChance`、`Potions`、`Spells`、`TripleSpell`
- 部品 AlchemyRule/Potions　`li`
- 部品 AlchemyRule/Spells　`li`
- 部品 TechniqueGeneration　`AncientMax`、`AncientMin`、`Annual`、`Class`、`Effects`、`ID`、`Names`、`War`
- 部品 TechniqueGeneration/Effects　`BreathEffects`、`HitEffects`、`ID`、`UseEffects`
- 部品 TechniqueGeneration/Effects/BreathEffects　`li`
- 部品 TechniqueGeneration/Effects/BreathEffects/li　`AttackID`
- 部品 TechniqueGeneration/Effects/HitEffects　`li`
- 部品 TechniqueGeneration/Effects/HitEffects/li　`AttackID`、`EffectID`
- 部品 TechniqueGeneration/Effects/UseEffects　`li`
- 部品 TechniqueGeneration/Effects/UseEffects/li　`EffectID`
- 部品 TechniqueGeneration/Names　`ID`、`Prefixes`
- 部品 TechniqueGeneration/Names/Prefixes　`li`
- 部品 TechniqueStyle　`Class`、`Debut`、`Endings`、`EquipmentItems`、`ID`、`Max`、`Min`
- 部品 TechniqueStyle/Endings　`li`
- 部品 TechniqueStyle/EquipmentItems　`li`

## ItemCategoryDef

品種の親子関係と共通記号。[Categories.xml](../../XML/ItemCategoryDef/Categories.xml)、[Display.xml](../../XML/ItemCategoryDef/Display.xml)

- 直下　`Glyph`、`ID`、`Label`、`ParentCategoryID`

## ItemDef

[光源の設定](Equipment.md#光源)　｜　[アイテムの効能参照](Lists.md#アイテムの効能)

所持・使用・設置する品物。[Armor.xml](../../XML/ItemDef/Armor.xml)、[Arrows.xml](../../XML/ItemDef/Arrows.xml)、[Containers.xml](../../XML/ItemDef/Containers.xml)、[Cooking.xml](../../XML/ItemDef/Cooking.xml)、[Foods.xml](../../XML/ItemDef/Foods.xml)、[Furniture.xml](../../XML/ItemDef/Furniture.xml)、[Items.xml](../../XML/ItemDef/Items.xml)、[Spellbooks.xml](../../XML/ItemDef/Spellbooks.xml)、[Tools.xml](../../XML/ItemDef/Tools.xml)、[UniqueTools.xml](../../XML/ItemDef/UniqueTools.xml)、[Wands.xml](../../XML/ItemDef/Wands.xml)、[Weapons.xml](../../XML/ItemDef/Weapons.xml)、[Wonders.xml](../../XML/ItemDef/Wonders.xml)、[Workshop.xml](../../XML/ItemDef/Workshop.xml)

- 直下　`ActionID`、`Appearance`、`Builtin`、`CategoryID`、`Class`、`Effect`、`EffectID`、`ID`、`IsBase`、`Kind`、`Label`、`Material`、`Materials`、`MixtureID`、`Power`、`Price`、`Weight`
- 直下/Materials　`li`
- 直下/Materials/li　`Group`、`MaterialID`
- 部品 Armor　`Class`、`DefenceValue`、`DodgeValue`、`Heavy`、`ID`、`Kana`、`Materials`、`PartsDefenceValue`、`Price`、`Rare`、`Slot`、`Weight`
- 部品 Armor/Materials　`li`
- 部品 Armor/Materials/li　`Group`、`MaterialID`
- 部品 BuildingPlan　`Class`、`Color`、`DungeonChance`、`Glyph`、`Groups`、`ID`、`Interval`、`Kind`、`NaturalMaterial`、`Parts`、`Power`、`RuinChance`、`SturdySpan`、`SupportRadius`、`Teachers`、`Units`
- 部品 BuildingPlan/Groups　`li`
- 部品 BuildingPlan/Parts　`li`
- 部品 BuildingPlan/Parts/li　`Count`、`ID`
- 部品 BuildingPlan/Teachers　`li`
- 部品 Catalyst　`Charges`、`Class`、`ID`、`Material`、`Power`
- 部品 Coating　`Attack`、`Class`、`Effect`、`ID`、`PowerPercent`
- 部品 Container　`Class`、`ID`、`Material`、`Power`、`Price`、`Waterproof`、`Weight`
- 部品 CorpseValue　`BossCorpseMultiplier`、`BossCorpsePerLevel`、`Class`、`CorpsePrice`、`ID`
- 部品 DecayRule　`Class`、`CorpseHours`、`DecayHours`、`FleshHours`、`HarvestHours`、`ID`、`MaterialHours`
- 部品 Food　`Class`、`Cooking`、`FreshHours`、`ID`、`Material`、`Nutrients`、`Power`、`Price`、`Weight`、`WildOnly`
- 部品 Food/Cooking　`Raw`、`Type`
- 部品 Food/Nutrients　`li`
- 部品 Food/Nutrients/li　`SkillID`、`Value`
- 部品 FurnitureDesign　`Class`、`Color`、`Glyph`、`ID`、`Kind`、`Light`
- 部品 Ingredient　`Class`、`ID`、`Material`、`Nutrients`、`Power`、`Price`、`Raw`、`Type`、`Weight`
- 部品 Ingredient/Nutrients　`li`
- 部品 Ingredient/Nutrients/li　`SkillID`、`Value`
- 部品 KeepFresh　`Class`、`ID`
- 部品 StockMaterial　`Bench`、`Class`、`Group`、`ID`、`Price`、`Weight`
- 部品 Tool　`Appearance`、`Class`、`Description`、`FreshHours`、`Handler`、`ID`、`Material`、`ModSettings`、`Power`、`Price`、`UseRule`、`Weight`
- 部品 Tool/ModSettings　`Color`、`Glyph`、`Light`、`Turns`、`Use`
- 部品 Tool/UseRule　`Efficiency`、`Uses`、`Wear`
- 部品 Tool/UseRule/Uses　`li`
- 部品 UniqueTool　`AncientOnly`、`AncientOrigin`、`Base`、`Class`、`FallOrigin`、`ID`、`Interval`、`Power`、`PowerSources`、`SiteOrigin`
- 部品 UniqueTool/PowerSources　`li`
- 部品 UniqueTool/PowerSources/li　`Boon`、`Condition`、`ElementID`、`ItemID`、`Kind`、`Mode`、`WonderID`
- 部品 Weapon　`AccuracyValue`、`AttackSetID`、`Class`、`DiceBonus`、`DiceCount`、`DiceSides`、`ID`、`Kana`、`Materials`、`Price`、`Range`、`Style`、`WeaponSkill`、`Weight`
- 部品 Weapon/Materials　`li`
- 部品 Weapon/Materials/li　`Group`、`MaterialID`
- 部品 Wonder　`Base`、`Boons`、`Capacity`、`CargoItems`、`Class`、`Conditions`、`FavoredPercent`、`ID`、`Interval`、`NormalPercent`、`Power`、`Products`、`Range`、`Stock`、`Strikes`
- 部品 Wonder/Boons　`li`
- 部品 Wonder/Boons/li　`Effect`、`Label`、`Power`
- 部品 Wonder/CargoItems　`li`
- 部品 Wonder/CargoItems/li　`Kind`、`Label`
- 部品 Wonder/Conditions　`li`
- 部品 Wonder/Conditions/li　`Condition`、`Label`
- 部品 Wonder/Products　`li`
- 部品 Wonder/Products/li　`Base`
- 部品 Wonder/Strikes　`li`
- 部品 Wonder/Strikes/li　`Element`、`Label`
- 部品 Workbench　`Class`、`Color`、`Glyph`、`ID`、`Material`、`Parts`、`Price`、`Shops`、`Units`、`Weight`
- 部品 Workbench/Parts　`li`
- 部品 Workbench/Parts/li　`Count`、`ID`
- 部品 Workbench/Shops　`li`
- 部品 WorkshopSupply　`Class`、`ID`、`Material`、`Price`、`Weight`

## MaterialDef

材質の物性、重量・性能倍率、固有の付与効果。[Materials.xml](../../XML/MaterialDef/Materials.xml)

- 直下　`AccuracyPercent`、`AttackPercent`、`Brittle`、`Burns`、`Conductive`、`Corrodes`、`DefensePercent`、`EvasionPercent`、`Group`、`ID`、`InnateEnchant`、`InnateValue`、`Kana`、`Label`、`Tags`、`WaterWeak`、`WeightPercent`
- 直下/Tags　`li`

## EnchantmentDef

対象の装備枠・条件、補正、追加効能、排他・重複規則。[Enchantments.xml](../../XML/EnchantmentDef/Enchantments.xml)

- 直下　`Admission`、`ID`、`ItemName`、`Kind`、`Max`、`Min`、`NegativeChance`、`Slot`、`Target`、`TargetID`、`UniqueMax`、`UniqueMin`、`WholeChance`

## ItemGenDef

戦利品の品目・カテゴリ指定、矢束、魔法杖、釣果、古代遺物。[Arrows.xml](../../XML/ItemGenDef/Arrows.xml)、[Cooking.xml](../../XML/ItemGenDef/Cooking.xml)、[Fishing.xml](../../XML/ItemGenDef/Fishing.xml)、[Loot.xml](../../XML/ItemGenDef/Loot.xml)、[Relics.xml](../../XML/ItemGenDef/Relics.xml)、[Wands.xml](../../XML/ItemGenDef/Wands.xml)

- 直下　`ID`
- 部品 Ammunition　`Class`、`ID`、`Shafts`、`Size`
- 部品 Ammunition/Shafts　`li`
- 部品 Ammunition/Shafts/li　`Material`
- 部品 AncientRelic　`Base`、`Class`、`ID`、`Origin`
- 部品 CatchTable　`Chance`、`Class`、`DefaultWeight`、`FishEntries`、`ID`
- 部品 CatchTable/FishEntries　`li`
- 部品 CatchTable/FishEntries/li　`FishID`、`Weight`
- 部品 FoodSource　`Class`、`ID`、`Kind`、`Names`、`Type`
- 部品 FoodSource/Names　`li`
- 部品 FoodSource/Names/li　`ID`、`Label`
- 部品 LootDrop　`CategoryID`、`Class`、`ID`、`Weight`
- 部品 LootTable　`Chest`、`ChestEvery`、`Class`、`DangerBonus`、`EnemyTradeEvery`、`ID`、`KnownEvery`、`MaxDanger`、`MonsterEvery`、`Provision`、`Thresholds`、`TradeEvery`
- 部品 LootTable/Thresholds　`li`
- 部品 RelicRule　`AncientExclusiveChance`、`AncientMax`、`AncientMin`、`AncientWonderChance`、`Class`、`FaithRelicChance`、`FaithSharedChance`、`FaithWorkshopChance`、`GenericToolChance`、`ID`
- 部品 RelicWonder　`Class`、`ID`、`Kind`、`Origin`
- 部品 WandRule　`BaseMax`、`BaseMin`、`ChestChance`、`Class`、`Fee`、`GemWeight`、`ID`

## RecipeDef

料理、鍛冶、製薬、製本、建築。[Cooking.xml](../../XML/RecipeDef/Cooking.xml)、[Workshop.xml](../../XML/RecipeDef/Workshop.xml)

- 直下　`Bench`、`Binding`、`ID`、`ItemID`、`Kind`、`Label`、`Parts`、`Power`、`Spell`、`Teachers`
- 直下/Parts　`li`
- 直下/Parts/li　`Count`、`ID`
- 直下/Teachers　`li`
- 部品 CookingRecipe　`Bonus`、`Class`、`ID`、`Spice`、`Types`
- 部品 CookingRecipe/Types　`li`
