# 46種類の定義と編集先

[編集ガイド](README.md)　｜　[項目一覧](Fields.md)　｜　[ID一覧](ReferenceIDs.md)　｜　[移行先](Migration.md)

具体定義にはXMLから直接参照できるものを数えた。抽象親は継承に使う。レアリティ・HUD・初期設定は [Settings/Game.xml](../../XML/Settings/Game.xml) に置く。

## システムと歴史

| 型 | 用途 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [BGMDef](Fields.md#bgmdef) | 場面、優先順位、再生条件、曲目、フェード | [7](ReferenceIDs.md#bgmdef) | 0 | [Bgm.xml](../../XML/BGMDef/Bgm.xml) |
| [ScenarioDef](Fields.md#scenariodef) | 目標・報酬と開始条件 | [3](ReferenceIDs.md#scenariodef) | 0 | [Difficulty.xml](../../XML/ScenarioDef/Difficulty.xml)、[Scenarios.xml](../../XML/ScenarioDef/Scenarios.xml)、[StartingKits.xml](../../XML/ScenarioDef/StartingKits.xml) |
| [CommandDef](Fields.md#commanddef) | プレイヤーの操作・キー・対象選択 | [47](ReferenceIDs.md#commanddef) | 0 | [Bindings.xml](../../XML/CommandDef/Bindings.xml)、[Fishing.xml](../../XML/CommandDef/Fishing.xml) |
| [HistoryEventDef](Fields.md#historyeventdef) | 王位継承、建設、遺物誕生の条件、結果、来歴の選択 | [646](ReferenceIDs.md#historyeventdef) | 42 | [AncientToolOrigins.xml](../../XML/HistoryEventDef/AncientToolOrigins.xml)、[AncientWonders.xml](../../XML/HistoryEventDef/AncientWonders.xml)、[FaithOrigins.xml](../../XML/HistoryEventDef/FaithOrigins.xml)、[Races.xml](../../XML/HistoryEventDef/Races.xml)、[RelicIncidents.xml](../../XML/HistoryEventDef/RelicIncidents.xml)、[Relics.xml](../../XML/HistoryEventDef/Relics.xml)、[Structures.xml](../../XML/HistoryEventDef/Structures.xml)、[ToolOrigins.xml](../../XML/HistoryEventDef/ToolOrigins.xml) |
| [FactionDef](Fields.md#factiondef) | 国、集落、盗賊団などが採用する治安・通報・対人関係の規則 | [1](ReferenceIDs.md#factiondef) | 0 | [Justice.xml](../../XML/FactionDef/Justice.xml) |
| [DialogueDef](Fields.md#dialoguedef) | 性格・状況別の台詞や情報屋の話題 | [270](ReferenceIDs.md#dialoguedef) | 0 | [SmallTalk.xml](../../XML/DialogueDef/SmallTalk.xml)、[WorldSecrets.xml](../../XML/DialogueDef/WorldSecrets.xml) |
## 世界・地形・構造物

| 型 | 用途 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [WorldGenDef](Fields.md#worldgendef) | 地図の尺度、海岸線、河川・湖沼、地層、生成数、歴史終了時の集落目標、廃墟化と地殻変動 | [12](ReferenceIDs.md#worldgendef) | 0 | [Fishing.xml](../../XML/WorldGenDef/Fishing.xml)、[Geology.xml](../../XML/WorldGenDef/Geology.xml)、[Strongholds.xml](../../XML/WorldGenDef/Strongholds.xml)、[Structures.xml](../../XML/WorldGenDef/Structures.xml)、[WorldTerrain.xml](../../XML/WorldGenDef/WorldTerrain.xml) |
| [BiomeDef](Fields.md#biomedef) | 選択重み、気候、地表候補、環境ごとの表示色 | [10](ReferenceIDs.md#biomedef) | 0 | [Biomes.xml](../../XML/BiomeDef/Biomes.xml) |
| [TerrainDef](Fields.md#terraindef) | 地面・床・上物の性質と資源 | [76](ReferenceIDs.md#terraindef) | 0 | [Geology.xml](../../XML/TerrainDef/Geology.xml)、[Surfaces.xml](../../XML/TerrainDef/Surfaces.xml)、[Traps.xml](../../XML/TerrainDef/Traps.xml) |
| [LiquidDef](Fields.md#liquiddef) | 液体の流動・蒸発・接触と原液の性質 | [10](ReferenceIDs.md#liquiddef) | 0 | [Alchemy.xml](../../XML/LiquidDef/Alchemy.xml)、[Flow.xml](../../XML/LiquidDef/Flow.xml) |
| [PlantDef](Fields.md#plantdef) | 固定種・作物・世界固有種の原型 | [30](ReferenceIDs.md#plantdef) | 0 | [Plants.xml](../../XML/PlantDef/Plants.xml) |
| [StructureDef](Fields.md#structuredef) | 街・村・塔・洞窟などの全体構成 | [88](ReferenceIDs.md#structuredef) | 17 | [PrimitiveVillage.xml](../../XML/StructureDef/PrimitiveVillage.xml)、[Strongholds.xml](../../XML/StructureDef/Strongholds.xml)、[Structures.xml](../../XML/StructureDef/Structures.xml)、[Traps.xml](../../XML/StructureDef/Traps.xml) |
| [StructurePartsDef](Fields.md#structurepartsdef) | 階・部屋・畑・露店などの配置単位 | [46](ReferenceIDs.md#structurepartsdef) | 0 | [Display.xml](../../XML/StructurePartsDef/Display.xml)、[FixBuild.xml](../../XML/StructurePartsDef/FixBuild.xml)、[Structures.xml](../../XML/StructurePartsDef/Structures.xml)、[TownFurniture.xml](../../XML/StructurePartsDef/TownFurniture.xml) |
| [ShopDef](Fields.md#shopdef) | 売買、仕入れ、営業時間、品揃えと需要 | [14](ReferenceIDs.md#shopdef) | 4 | [General.xml](../../XML/ShopDef/General.xml)、[Specialty.xml](../../XML/ShopDef/Specialty.xml)、[Trade.xml](../../XML/ShopDef/Trade.xml) |
| [ServiceDef](Fields.md#servicedef) | 鑑定・情報・訓練などの対象、料金と処理 | [1](ReferenceIDs.md#servicedef) | 0 | [Services.xml](../../XML/ServiceDef/Services.xml) |
| [GuildDef](Fields.md#guilddef) | 支部の提供サービスと料金 | [3](ReferenceIDs.md#guilddef) | 0 | [Guilds.xml](../../XML/GuildDef/Guilds.xml) |
| [QuestDef](Fields.md#questdef) | 依頼内容、目的地条件、報酬、達成・失効条件 | [10](ReferenceIDs.md#questdef) | 0 | [Fishing.xml](../../XML/QuestDef/Fishing.xml)、[Requests.xml](../../XML/QuestDef/Requests.xml) |
| [FaithDef](Fields.md#faithdef) | 神名、好物、恩恵、祈りと改宗 | [4](ReferenceIDs.md#faithdef) | 0 | [Faiths.xml](../../XML/FaithDef/Faiths.xml) |
## 生物・身体・行動

| 型 | 用途 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [RaceDef](Fields.md#racedef) | 種族の成長、寿命、遺伝、基礎値、適性、フィート | [60](ReferenceIDs.md#racedef) | 1 | [Races.xml](../../XML/RaceDef/Races.xml) |
| [NPCDef](Fields.md#npcdef) | 生物・固有住民、初期技能と能力補正、攻撃セット | [145](ReferenceIDs.md#npcdef) | 9 | [Animals.xml](../../XML/NPCDef/Animals.xml)、[Creatures.xml](../../XML/NPCDef/Creatures.xml)、[Humans.xml](../../XML/NPCDef/Humans.xml)、[Roles.xml](../../XML/NPCDef/Roles.xml)、[Uniques.xml](../../XML/NPCDef/Uniques.xml) |
| [NPCGenDef](Fields.md#npcgendef) | 出現・群れ・隊商の編成と補充 | [29](ReferenceIDs.md#npcgendef) | 0 | [Bodies.xml](../../XML/NPCGenDef/Bodies.xml)、[Mutations.xml](../../XML/NPCGenDef/Mutations.xml)、[Spawns.xml](../../XML/NPCGenDef/Spawns.xml)、[Strongholds.xml](../../XML/NPCGenDef/Strongholds.xml)、[Trade.xml](../../XML/NPCGenDef/Trade.xml) |
| [EcologyDef](Fields.md#ecologydef) | 採餌・産卵・繁殖・生息数や巣の規則 | [12](ReferenceIDs.md#ecologydef) | 0 | [Ecology.xml](../../XML/EcologyDef/Ecology.xml) |
| [ProfessionDef](Fields.md#professiondef) | 衛兵・住民などの職業、初期能力・技能と装備 | [5](ReferenceIDs.md#professiondef) | 0 | [Jobs.xml](../../XML/ProfessionDef/Jobs.xml) |
| [PersonalityAxisDef](Fields.md#personalityaxisdef) | 性格の両端と相性、行動・対話への補正 | [10](ReferenceIDs.md#personalityaxisdef) | 0 | [Personality.xml](../../XML/PersonalityAxisDef/Personality.xml) |
| [NPCAITreeDef](Fields.md#npcaitreedef) | 優先順位、条件分岐、中断条件 | [7](ReferenceIDs.md#npcaitreedef) | 0 | [Trees.xml](../../XML/NPCAITreeDef/Trees.xml) |
| [NPCAIJobDef](Fields.md#npcaijobdef) | 接客、巡回、採餌、行動判断と割り込み | [30](ReferenceIDs.md#npcaijobdef) | 0 | [Jobs.xml](../../XML/NPCAIJobDef/Jobs.xml) |
| [BodyDef](Fields.md#bodydef) | 部位構成、部位倍率、被弾分布・防具の範囲 | [47](ReferenceIDs.md#bodydef) | 0 | [Anatomy.xml](../../XML/BodyDef/Anatomy.xml)、[Bodies.xml](../../XML/BodyDef/Bodies.xml) |
| [BodyPartDef](Fields.md#bodypartdef) | 目・脳・翼などの機能、欠損による不利益、摘出できる物 | [34](ReferenceIDs.md#bodypartdef) | 0 | [Anatomy.xml](../../XML/BodyPartDef/Anatomy.xml) |
| [WoundDef](Fields.md#wounddef) | 出血、痛み、自然治癒の可否 | [9](ReferenceIDs.md#wounddef) | 0 | [Wounds.xml](../../XML/WoundDef/Wounds.xml) |
| [TraitDef](Fields.md#traitdef) | 生来の能力とランダム付与の可否・重み | [79](ReferenceIDs.md#traitdef) | 0 | [Traits.xml](../../XML/TraitDef/Traits.xml) |
| [SkillDef](Fields.md#skilldef) | 能力と技能、経験値の配分、成長と訓練 | [42](ReferenceIDs.md#skilldef) | 2 | [Skills.xml](../../XML/SkillDef/Skills.xml)、[Statuses.xml](../../XML/SkillDef/Statuses.xml) |
| [MutationDef](Fields.md#mutationdef) | 変異の内容・説明・反対の変異 | [112](ReferenceIDs.md#mutationdef) | 0 | [Mutations.xml](../../XML/MutationDef/Mutations.xml) |
## 攻撃・魔法・効能

| 型 | 用途 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [AttackMethodDef](Fields.md#attackmethoddef) | 斬る、柄で殴る、噛むなどの手段 | [86](ReferenceIDs.md#attackmethoddef) | 0 | [AttackMethods.xml](../../XML/AttackMethodDef/AttackMethods.xml) |
| [AttackSetDef](Fields.md#attacksetdef) | 手段を重み付きで束ね、武器・身体・生物から参照 | [136](ReferenceIDs.md#attacksetdef) | 0 | [AttackMethods.xml](../../XML/AttackSetDef/AttackMethods.xml)、[AttackMethods_NPC.xml](../../XML/AttackSetDef/AttackMethods_NPC.xml) |
| [ElementDef](Fields.md#elementdef) | 属性、耐性、標準の傷 | [25](ReferenceIDs.md#elementdef) | 0 | [Elements.xml](../../XML/ElementDef/Elements.xml) |
| [EffectDef](Fields.md#effectdef) | 単一の効能、強度、判定、対象媒体、価格、致命性 | [246](ReferenceIDs.md#effectdef) | 0 | [00_Common.xml](../../XML/EffectDef/00_Common.xml)、[01_Effects.xml](../../XML/EffectDef/01_Effects.xml)、[02_BodyEffects.xml](../../XML/EffectDef/02_BodyEffects.xml)、[03_ExtraEffects.xml](../../XML/EffectDef/03_ExtraEffects.xml)、[05_Blind.xml](../../XML/EffectDef/05_Blind.xml)、[Reactions.xml](../../XML/EffectDef/Reactions.xml) |
| [StatusDef](Fields.md#statusdef) | 継続中の状態、重ね掛け、経過と終了の処理 | [8](ReferenceIDs.md#statusdef) | 0 | [Conditions.xml](../../XML/StatusDef/Conditions.xml) |
| [ActionDef](Fields.md#actiondef) | NPC・魔法書が共有する術、固有技能、薬の効果列と演出 | [108](ReferenceIDs.md#actiondef) | 6 | [CombatVisuals.xml](../../XML/ActionDef/CombatVisuals.xml)、[EnemySkills.xml](../../XML/ActionDef/EnemySkills.xml)、[FixedFormulas.xml](../../XML/ActionDef/FixedFormulas.xml)、[InnateArts.xml](../../XML/ActionDef/InnateArts.xml) |
| [ActionShapeDef](Fields.md#actionshapedef) | 自発・矢・光線・吐息・霧などの到達範囲と、可能な発動契機 | [24](ReferenceIDs.md#actionshapedef) | 0 | [Reactions.xml](../../XML/ActionShapeDef/Reactions.xml)、[SpellShapes.xml](../../XML/ActionShapeDef/SpellShapes.xml) |
| [ActionGenDef](Fields.md#actiongendef) | 歴史上の魔法・薬・武技の発見条件、強度や効果数、組み合わせと媒体制限 | [10](ReferenceIDs.md#actiongendef) | 0 | [Alchemy.xml](../../XML/ActionGenDef/Alchemy.xml)、[MartialArts.xml](../../XML/ActionGenDef/MartialArts.xml) |
## アイテム・製作

| 型 | 用途 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [ItemCategoryDef](Fields.md#itemcategorydef) | 品種の親子関係と共通記号 | [39](ReferenceIDs.md#itemcategorydef) | 0 | [Categories.xml](../../XML/ItemCategoryDef/Categories.xml)、[Display.xml](../../XML/ItemCategoryDef/Display.xml) |
| [ItemDef](Fields.md#itemdef) | 所持・使用・設置する品物 | [402](ReferenceIDs.md#itemdef) | 17 | [Armor.xml](../../XML/ItemDef/Armor.xml)、[Arrows.xml](../../XML/ItemDef/Arrows.xml)、[Containers.xml](../../XML/ItemDef/Containers.xml)、[Cooking.xml](../../XML/ItemDef/Cooking.xml)、[Foods.xml](../../XML/ItemDef/Foods.xml)、[Furniture.xml](../../XML/ItemDef/Furniture.xml)、[Items.xml](../../XML/ItemDef/Items.xml)、[Spellbooks.xml](../../XML/ItemDef/Spellbooks.xml)、[Tools.xml](../../XML/ItemDef/Tools.xml)、[UniqueTools.xml](../../XML/ItemDef/UniqueTools.xml)、[Wands.xml](../../XML/ItemDef/Wands.xml)、[Weapons.xml](../../XML/ItemDef/Weapons.xml)、[Wonders.xml](../../XML/ItemDef/Wonders.xml)、[Workshop.xml](../../XML/ItemDef/Workshop.xml) |
| [MaterialDef](Fields.md#materialdef) | 材質の物性、重量・性能倍率、固有の付与効果 | [50](ReferenceIDs.md#materialdef) | 7 | [Materials.xml](../../XML/MaterialDef/Materials.xml) |
| [EnchantmentDef](Fields.md#enchantmentdef) | 対象の装備枠・条件、補正、追加効能、排他・重複規則 | [77](ReferenceIDs.md#enchantmentdef) | 12 | [Enchantments.xml](../../XML/EnchantmentDef/Enchantments.xml) |
| [ItemGenDef](Fields.md#itemgendef) | 戦利品の品目・カテゴリ指定、矢束、魔法杖、釣果、古代遺物 | [56](ReferenceIDs.md#itemgendef) | 0 | [Arrows.xml](../../XML/ItemGenDef/Arrows.xml)、[Cooking.xml](../../XML/ItemGenDef/Cooking.xml)、[Fishing.xml](../../XML/ItemGenDef/Fishing.xml)、[Loot.xml](../../XML/ItemGenDef/Loot.xml)、[Relics.xml](../../XML/ItemGenDef/Relics.xml)、[Wands.xml](../../XML/ItemGenDef/Wands.xml) |
| [RecipeDef](Fields.md#recipedef) | 料理、鍛冶、製薬、製本、建築 | [38](ReferenceIDs.md#recipedef) | 0 | [Cooking.xml](../../XML/RecipeDef/Cooking.xml)、[Workshop.xml](../../XML/RecipeDef/Workshop.xml) |

合計 114 ファイル、具体定義 3204 件、抽象親 117 件。
