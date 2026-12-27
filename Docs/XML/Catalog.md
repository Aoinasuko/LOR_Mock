# 本体の定義型と編集先

[全体の構成](README.md)　｜　[子要素の一覧](Fields.md)　｜　[旧ファイル名から探す](Migration.md)

各行は1つの定義型。件数は本体の具体定義だけを数え、継承専用の親は別欄に示す。0件はMOD用に登録された拡張点。

## 生物・身体・成長

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [CreatureDef](Fields.md#creaturedef) | 生物原型と固有個体。役割・能力・攻撃・速度・固有技能・性格 | 133 | 9 | [Animals.xml](../../XML/CreatureDef/Animals.xml)、[Creatures.xml](../../XML/CreatureDef/Creatures.xml)、[Humans.xml](../../XML/CreatureDef/Humans.xml)、[Uniques.xml](../../XML/CreatureDef/Uniques.xml) |
| [WildlifeDef](Fields.md#wildlifedef) | バイオーム別の野生動物の表示色。生息地はCreatureDefのBiomesで指定 | 10 | 0 | [Wildlife.xml](../../XML/WildlifeDef/Wildlife.xml) |
| [JobDef](Fields.md#jobdef) | 住民の職業、能力値・技能・歴史上の魔法と技の習得数 | 5 | 0 | [Jobs.xml](../../XML/JobDef/Jobs.xml) |
| [RoleSpeedDef](Fields.md#rolespeeddef) | 役割別の速度。個別の生物にSpeedがあればそちらを優先 | 12 | 0 | [Roles.xml](../../XML/RoleSpeedDef/Roles.xml) |
| [CreatureMutationDef](Fields.md#creaturemutationdef) | 幻獣などランダム生物の体の生成 | 1 | 0 | [Mutations.xml](../../XML/CreatureMutationDef/Mutations.xml) |
| [WoundDef](Fields.md#wounddef) | 傷の発生、出血、痛みと治癒 | 9 | 0 | [Wounds.xml](../../XML/WoundDef/Wounds.xml) |
| [RaceDef](Fields.md#racedef) | 種族、寿命、遺伝、初期能力、HP・MP倍率、技能適性 | 59 | 0 | [Races.xml](../../XML/RaceDef/Races.xml) |
| [EcologyDef](Fields.md#ecologydef) | 巣・採餌・襲撃・産卵・繁殖 | 12 | 0 | [Ecology.xml](../../XML/EcologyDef/Ecology.xml) |
| [FamilyRuleDef](Fields.md#familyruledef) | 結婚条件、妊娠、成長期間の共通設定 | 1 | 0 | [Races.xml](../../XML/FamilyRuleDef/Races.xml) |
| [DynastyDef](Fields.md#dynastydef) | 王位・跡継ぎと住民の誕生 | 1 | 0 | [Races.xml](../../XML/DynastyDef/Races.xml) |
| [BodyPartDef](Fields.md#bodypartdef) | 部位の致死性、命中重み、摘出 | 34 | 0 | [Anatomy.xml](../../XML/BodyPartDef/Anatomy.xml) |
| [BodyDef](Fields.md#bodydef) | 体型と部位の内外関係、HP比、攻撃セット | 34 | 0 | [Bodies.xml](../../XML/BodyDef/Bodies.xml) |
| [BeastLimbDef](Fields.md#beastlimbdef) | ランダム生物の前肢と後肢 | 10 | 0 | [Bodies.xml](../../XML/BeastLimbDef/Bodies.xml) |
| [ArmorCoverageDef](Fields.md#armorcoveragedef) | 各装備枠が覆う部位 | 12 | 0 | [Anatomy.xml](../../XML/ArmorCoverageDef/Anatomy.xml) |
| [HitDistributionDef](Fields.md#hitdistributiondef) | 頭・胴・その他への命中配分 | 1 | 0 | [Anatomy.xml](../../XML/HitDistributionDef/Anatomy.xml) |
| [MutationDef](Fields.md#mutationdef) | 突然変異の文言と補正 | 112 | 0 | [Mutations.xml](../../XML/MutationDef/Mutations.xml) |
| [PersonalityAxisDef](Fields.md#personalityaxisdef) | 性格軸の両端・相性・行動への補正 | 10 | 0 | [Personality.xml](../../XML/PersonalityAxisDef/Personality.xml) |
| [SkillDef](Fields.md#skilldef) | 行動・武器・呪文・武技の技能 | 59 | 0 | [Skills.xml](../../XML/SkillDef/Skills.xml) |
| [SkillGrowthDef](Fields.md#skillgrowthdef) | 技能の必要経験値の既定値 | 1 | 0 | [Skills.xml](../../XML/SkillGrowthDef/Skills.xml) |

## 攻撃・効能・魔法

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [AbilityDef](Fields.md#abilitydef) | 生物の固有技・威力・範囲・再使用・命中時の追加呪文 | 44 | 5 | [EnemySkills.xml](../../XML/AbilityDef/EnemySkills.xml)、[InnateArts.xml](../../XML/AbilityDef/InnateArts.xml) |
| [AbilityRuleDef](Fields.md#abilityruledef) | 技の既定値と使用の見送り | 1 | 0 | [EnemySkills.xml](../../XML/AbilityRuleDef/EnemySkills.xml) |
| [AttackMethodDef](Fields.md#attackmethoddef) | 攻撃手段、部位と命中時の効果 | 86 | 0 | [AttackMethods.xml](../../XML/AttackMethodDef/AttackMethods.xml) |
| [AttackSetDef](Fields.md#attacksetdef) | 生物や武器から選ぶ攻撃の組 | 90 | 0 | [AttackMethods.xml](../../XML/AttackSetDef/AttackMethods.xml) |
| [EffectDef](Fields.md#effectdef) | 効能、詠唱難度、抽選率、対象媒体、致命性、媒体・形態別の価格 | 245 | 0 | [00_Common.xml](../../XML/EffectDef/00_Common.xml)、[01_Effects.xml](../../XML/EffectDef/01_Effects.xml)、[02_BodyEffects.xml](../../XML/EffectDef/02_BodyEffects.xml)、[03_ExtraEffects.xml](../../XML/EffectDef/03_ExtraEffects.xml)、[05_Blind.xml](../../XML/EffectDef/05_Blind.xml) |
| [ElementDef](Fields.md#elementdef) | 属性と傷 | 9 | 0 | [Elements.xml](../../XML/ElementDef/Elements.xml) |
| [ElementAttackDef](Fields.md#elementattackdef) | 属性別の接触と吸入、残留物 | 25 | 0 | [Elements.xml](../../XML/ElementAttackDef/Elements.xml) |
| [TraitDef](Fields.md#traitdef) | 生来のフィート、能力・耐性の補正と固有の動作 | 78 | 0 | [Traits.xml](../../XML/TraitDef/Traits.xml) |
| [TraitRollDef](Fields.md#traitrolldef) | ランダムな特殊能力の個数 | 1 | 0 | [Traits.xml](../../XML/TraitRollDef/Traits.xml) |
| [EnchantmentDef](Fields.md#enchantmentdef) | 装備別の付与候補と素材固有効果 | 76 | 11 | [Enchantments.xml](../../XML/EnchantmentDef/Enchantments.xml) |
| [RarityDef](Fields.md#raritydef) | 表示色と装備への付与数 | 6 | 0 | [Display.xml](../../XML/RarityDef/Display.xml) |
| [CombatRuleDef](Fields.md#combatruledef) | DLLなどで追加する戦闘補正 | 0 | 0 | [CombatRules.xml](../../XML/CombatRuleDef/CombatRules.xml) |
| [NpcActionDef](Fields.md#npcactiondef) | 標準AIより前に試す行動 | 0 | 0 | [NpcActions.xml](../../XML/NpcActionDef/NpcActions.xml) |
| [SpellShapeDef](Fields.md#spellshapedef) | 呪文と薬の形態、射程、半径、攻撃用の指定 | 15 | 0 | [SpellShapes.xml](../../XML/SpellShapeDef/SpellShapes.xml) |
| [FormulaDef](Fields.md#formuladef) | 固定処方と発動順 | 45 | 1 | [FixedFormulas.xml](../../XML/FormulaDef/FixedFormulas.xml) |
| [ExposurePathDef](Fields.md#exposurepathdef) | 発生手段ごとに使えるトリガー | 9 | 0 | [Reactions.xml](../../XML/ExposurePathDef/Reactions.xml) |
| [ExposureRuleDef](Fields.md#exposureruledef) | 空中・滞留の判定条件 | 1 | 0 | [Reactions.xml](../../XML/ExposureRuleDef/Reactions.xml) |
| [LiquidSourceDef](Fields.md#liquidsourcedef) | 原液、素材と発見される効能 | 8 | 0 | [Alchemy.xml](../../XML/LiquidSourceDef/Alchemy.xml) |
| [AlchemyRuleDef](Fields.md#alchemyruledef) | 新たな魔法と薬の発見間隔、複合確率 | 1 | 0 | [Alchemy.xml](../../XML/AlchemyRuleDef/Alchemy.xml) |
| [TechniqueStyleDef](Fields.md#techniquestyledef) | 武技の装備条件と名前の候補 | 8 | 0 | [MartialArts.xml](../../XML/TechniqueStyleDef/MartialArts.xml) |
| [TechniqueGenerationDef](Fields.md#techniquegenerationdef) | 武技の発見、古代本、流派と追加効能候補 | 1 | 0 | [MartialArts.xml](../../XML/TechniqueGenerationDef/MartialArts.xml) |

## 品物・生産・食料

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [ItemDef](Fields.md#itemdef) | 金貨、巻物、手帳、薬などのベースアイテム | 96 | 3 | [Items.xml](../../XML/ItemDef/Items.xml)、[Spellbooks.xml](../../XML/ItemDef/Spellbooks.xml) |
| [ToolDef](Fields.md#tooldef) | 日用品、機能家具、採掘・伐採の用途と消耗 | 71 | 0 | [Tools.xml](../../XML/ToolDef/Tools.xml) |
| [FoodDef](Fields.md#fooddef) | 食べ物、栄養、鮮度、調理できる材料 | 9 | 0 | [Foods.xml](../../XML/FoodDef/Foods.xml) |
| [ContainerDef](Fields.md#containerdef) | 容器と保存性能 | 5 | 0 | [Containers.xml](../../XML/ContainerDef/Containers.xml) |
| [WeaponDef](Fields.md#weapondef) | [武器](Equipment.md#武器)の技能、ダイス、命中、材質、攻撃の組 | 21 | 5 | [Weapons.xml](../../XML/WeaponDef/Weapons.xml) |
| [ArmorDef](Fields.md#armordef) | [防具](Equipment.md#防具)・装飾品の枠、防御、回避、重さの分類、最低品質 | 37 | 9 | [Armor.xml](../../XML/ArmorDef/Armor.xml) |
| [MaterialDef](Fields.md#materialdef) | [材質](../Materials.md)の倍率、固有効果、性質 | 50 | 7 | [Materials.xml](../../XML/MaterialDef/Materials.xml) |
| [AmmunitionDef](Fields.md#ammunitiondef) | 矢束の本数と軸の材質候補 | 1 | 0 | [Arrows.xml](../../XML/AmmunitionDef/Arrows.xml) |
| [CoatingDef](Fields.md#coatingdef) | 薬の塗布と攻撃時の威力倍率 | 9 | 0 | [Arrows.xml](../../XML/CoatingDef/Arrows.xml) |
| [WandRuleDef](Fields.md#wandruledef) | 魔法杖の使用回数・チャージ費用・宝箱 | 1 | 0 | [Wands.xml](../../XML/WandRuleDef/Wands.xml) |
| [CatalystDef](Fields.md#catalystdef) | 触媒ごとの回数と威力 | 8 | 0 | [Wands.xml](../../XML/CatalystDef/Wands.xml) |
| [WorkbenchDef](Fields.md#workbenchdef) | 作業台と設置・習得条件 | 5 | 0 | [Workshop.xml](../../XML/WorkbenchDef/Workshop.xml) |
| [StockMaterialDef](Fields.md#stockmaterialdef) | 材料の加工品や必要な作業台 | 6 | 0 | [Workshop.xml](../../XML/StockMaterialDef/Workshop.xml) |
| [WorkshopSupplyDef](Fields.md#workshopsupplydef) | 加工用の消耗素材 | 7 | 0 | [Workshop.xml](../../XML/WorkshopSupplyDef/Workshop.xml) |
| [RecipeDef](Fields.md#recipedef) | 制作・製薬・製本の製法 | 21 | 0 | [Workshop.xml](../../XML/RecipeDef/Workshop.xml) |
| [IngredientDef](Fields.md#ingredientdef) | 野生の食材、調味料、調理器具 | 7 | 0 | [Cooking.xml](../../XML/IngredientDef/Cooking.xml) |
| [FoodSourceDef](Fields.md#foodsourcedef) | 世界に生まれる魚種と木の実、食用不可の生物ID | 3 | 0 | [Cooking.xml](../../XML/FoodSourceDef/Cooking.xml) |
| [CookingRecipeDef](Fields.md#cookingrecipedef) | 料理の材料と栄養補正 | 17 | 0 | [Cooking.xml](../../XML/CookingRecipeDef/Cooking.xml) |
| [CorpseValueDef](Fields.md#corpsevaluedef) | 死体の価格とボス補正 | 1 | 0 | [Cooking.xml](../../XML/CorpseValueDef/Cooking.xml) |
| [DecayRuleDef](Fields.md#decayruledef) | 腐敗と消滅の時間 | 1 | 0 | [Cooking.xml](../../XML/DecayRuleDef/Cooking.xml) |
| [PlantDef](Fields.md#plantdef) | 固定種ごとの栽培・繁殖・危険な接触経路 | 29 | 0 | [Plants.xml](../../XML/PlantDef/Plants.xml) |
| [FloraGenerationDef](Fields.md#floragenerationdef) | 世界固有の植物の生成数 | 1 | 0 | [Plants.xml](../../XML/FloraGenerationDef/Plants.xml) |
| [FishingRuleDef](Fields.md#fishingruledef) | 釣り竿・餌・必要な水域と判定 | 1 | 0 | [Fishing.xml](../../XML/FishingRuleDef/Fishing.xml) |
| [CatchTableDef](Fields.md#catchtabledef) | 水域ごとの魚種と重み | 3 | 0 | [Fishing.xml](../../XML/CatchTableDef/Fishing.xml) |
| [PondDef](Fields.md#ponddef) | 池の発生場所と大きさ | 1 | 0 | [Fishing.xml](../../XML/PondDef/Fishing.xml) |

## 世界・建築・地形

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [WorldTerrainDef](Fields.md#worldterraindef) | 島・川・海・地層幅・バイオーム区画幅 | 1 | 0 | [WorldTerrain.xml](../../XML/WorldTerrainDef/WorldTerrain.xml) |
| [BiomeDef](Fields.md#biomedef) | 地形、高度、植生、水辺、記号 | 10 | 0 | [Biomes.xml](../../XML/BiomeDef/Biomes.xml) |
| [StratumDef](Fields.md#stratumdef) | 深度帯の鉱床密度・溶岩 | 6 | 0 | [Geology.xml](../../XML/StratumDef/Geology.xml) |
| [ResourceDepositDef](Fields.md#resourcedepositdef) | 鉱石・宝石・岩石・樹木の分布 | 34 | 0 | [Geology.xml](../../XML/ResourceDepositDef/Geology.xml) |
| [LiquidFlowDef](Fields.md#liquidflowdef) | 液体が流れる間隔と巻き込み確率 | 2 | 0 | [Flow.xml](../../XML/LiquidFlowDef/Flow.xml) |
| [SettlementRuleDef](Fields.md#settlementruledef) | 集落の初期数と歴史終了時の目標数 | 1 | 0 | [WorldTerrain.xml](../../XML/SettlementRuleDef/WorldTerrain.xml) |
| [SettlementDef](Fields.md#settlementdef) | 固有集落と固定図面への参照 | 1 | 0 | [Structures.xml](../../XML/SettlementDef/Structures.xml) |
| [SettlementVariantDef](Fields.md#settlementvariantdef) | 原始集落と柵の設定 | 1 | 0 | [PrimitiveVillage.xml](../../XML/SettlementVariantDef/PrimitiveVillage.xml) |
| [StructureDef](Fields.md#structuredef) | 建物・ダンジョンの型と発生条件 | 58 | 17 | [Structures.xml](../../XML/StructureDef/Structures.xml) |
| [StructureRuleDef](Fields.md#structureruledef) | 構造物の数、扉、地殻変動 | 1 | 0 | [Structures.xml](../../XML/StructureRuleDef/Structures.xml) |
| [StructureVariantDef](Fields.md#structurevariantdef) | 構造物の危険要素と名称の候補 | 10 | 0 | [Structures.xml](../../XML/StructureVariantDef/Structures.xml) |
| [LandmarkDef](Fields.md#landmarkdef) | 歴史上の事業で生まれる構造物 | 4 | 0 | [Structures.xml](../../XML/LandmarkDef/Structures.xml) |
| [DepthBandDef](Fields.md#depthbanddef) | 階層数の抽選 | 12 | 0 | [Structures.xml](../../XML/DepthBandDef/Structures.xml) |
| [FloorGeneratorDef](Fields.md#floorgeneratordef) | 各階に適用する生成命令 | 20 | 0 | [Structures.xml](../../XML/FloorGeneratorDef/Structures.xml) |
| [GeneratorCommandDef](Fields.md#generatorcommanddef) | 生成命令の追加 | 1 | 0 | [Structures.xml](../../XML/GeneratorCommandDef/Structures.xml) |
| [FixBuildDef](Fields.md#fixbuilddef) | 固定図面、階、施設、家具と生物の指定位置 | 1 | 0 | [FixBuild.xml](../../XML/FixBuildDef/FixBuild.xml) |
| [RuinRuleDef](Fields.md#ruinruledef) | 廃墟と遺留品の残存率 | 1 | 0 | [Structures.xml](../../XML/RuinRuleDef/Structures.xml) |
| [SpawnRuleDef](Fields.md#spawnruledef) | 階層ごとの危険度と洞窟の主 | 1 | 0 | [Spawns.xml](../../XML/SpawnRuleDef/Spawns.xml) |
| [EncounterDef](Fields.md#encounterdef) | MODで追加する出現条件 | 0 | 0 | [Spawns.xml](../../XML/EncounterDef/Spawns.xml) |
| [BeastGenerationDef](Fields.md#beastgenerationdef) | 幻獣の新種・群れ・行動圏 | 1 | 0 | [Spawns.xml](../../XML/BeastGenerationDef/Spawns.xml) |
| [ClanDef](Fields.md#clandef) | 群れの記号と種族 | 15 | 0 | [Strongholds.xml](../../XML/ClanDef/Strongholds.xml) |
| [PackDef](Fields.md#packdef) | 群れが支配する洞窟と廃墟 | 10 | 0 | [Strongholds.xml](../../XML/PackDef/Strongholds.xml) |
| [StrongholdRuleDef](Fields.md#strongholdruledef) | 占拠拠点の生成数 | 1 | 0 | [Strongholds.xml](../../XML/StrongholdRuleDef/Strongholds.xml) |
| [TrapDef](Fields.md#trapdef) | 罠の作用・表示・威力 | 15 | 0 | [Traps.xml](../../XML/TrapDef/Traps.xml) |
| [TrapPlacementDef](Fields.md#trapplacementdef) | 床・容器・隠し扉の出現条件 | 1 | 0 | [Traps.xml](../../XML/TrapPlacementDef/Traps.xml) |
| [BuildingPlanDef](Fields.md#buildingplandef) | 建築と家具の材料・機能。祭壇、床と支持距離もここで設定 | 17 | 0 | [Furniture.xml](../../XML/BuildingPlanDef/Furniture.xml) |
| [FurnitureDesignDef](Fields.md#furnituredesigndef) | 創作家具の基本形 | 4 | 0 | [Furniture.xml](../../XML/FurnitureDesignDef/Furniture.xml) |
| [FurniturePlacementDef](Fields.md#furnitureplacementdef) | 通常の部屋やギルド支部に配置する家具 | 13 | 0 | [TownFurniture.xml](../../XML/FurniturePlacementDef/TownFurniture.xml) |

## 社会・歴史・遺物

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [ShopDef](Fields.md#shopdef) | 店種、営業時間、商品と仕入れ方法 | 9 | 4 | [General.xml](../../XML/ShopDef/General.xml)、[Specialty.xml](../../XML/ShopDef/Specialty.xml) |
| [FacilityDef](Fields.md#facilitydef) | 施設の色・記号・出現条件 | 10 | 0 | [Display.xml](../../XML/FacilityDef/Display.xml) |
| [ServiceDef](Fields.md#servicedef) | 施設・ギルドの追加サービス | 0 | 0 | [Services.xml](../../XML/ServiceDef/Services.xml) |
| [GuildDef](Fields.md#guilddef) | ギルドの支部、料金、創設時の選書数と予約上限 | 3 | 0 | [Guilds.xml](../../XML/GuildDef/Guilds.xml) |
| [CaravanDef](Fields.md#caravandef) | 隊商の組数・補充・売買量 | 1 | 0 | [Trade.xml](../../XML/CaravanDef/Trade.xml) |
| [TradeDemandDef](Fields.md#tradedemanddef) | 行商人が取引する商品の需要 | 5 | 0 | [Trade.xml](../../XML/TradeDemandDef/Trade.xml) |
| [RequestDef](Fields.md#requestdef) | 依頼内容・報酬・処理 | 9 | 0 | [Fishing.xml](../../XML/RequestDef/Fishing.xml)、[Requests.xml](../../XML/RequestDef/Requests.xml) |
| [RequestBoardDef](Fields.md#requestboarddef) | 掲示数、更新日、探索距離 | 1 | 0 | [Requests.xml](../../XML/RequestBoardDef/Requests.xml) |
| [DialogueLineDef](Fields.md#dialoguelinedef) | 性格や傾向によって変わる台詞 | 220 | 0 | [SmallTalk.xml](../../XML/DialogueLineDef/SmallTalk.xml) |
| [SecretDef](Fields.md#secretdef) | 世界の秘密と見出し | 50 | 0 | [WorldSecrets.xml](../../XML/SecretDef/WorldSecrets.xml) |
| [InformantDef](Fields.md#informantdef) | 情報屋の各サービスの料金と購入条件 | 1 | 0 | [Services.xml](../../XML/InformantDef/Services.xml) |
| [LawDef](Fields.md#lawdef) | 告発と討伐隊 | 1 | 0 | [Justice.xml](../../XML/LawDef/Justice.xml) |
| [FaithDef](Fields.md#faithdef) | 神名・好物・補正と加護 | 4 | 0 | [Faiths.xml](../../XML/FaithDef/Faiths.xml) |
| [HistoryEventDef](Fields.md#historyeventdef) | MODが追加する歴史イベント | 0 | 0 | [HistoryEvents.xml](../../XML/HistoryEventDef/HistoryEvents.xml) |
| [UniqueToolDef](Fields.md#uniquetooldef) | 固有道具のベース品・発動処理と古代限定指定 | 101 | 0 | [UniqueTools.xml](../../XML/UniqueToolDef/UniqueTools.xml) |
| [WonderDef](Fields.md#wonderdef) | 古代の道具の特殊な挙動と恩恵の候補 | 5 | 0 | [Wonders.xml](../../XML/WonderDef/Wonders.xml) |
| [AncientRelicDef](Fields.md#ancientrelicdef) | 古代の装備候補と由来 | 37 | 0 | [Relics.xml](../../XML/AncientRelicDef/Relics.xml) |
| [RelicRuleDef](Fields.md#relicruledef) | 古代の個数、固有道具・汎用・信仰別の抽選率 | 1 | 0 | [Relics.xml](../../XML/RelicRuleDef/Relics.xml) |
| [RelicIncidentDef](Fields.md#relicincidentdef) | 戦争・技術発展などに由来する来歴 | 4 | 0 | [RelicIncidents.xml](../../XML/RelicIncidentDef/RelicIncidents.xml) |
| [RelicEventDef](Fields.md#reliceventdef) | 事業別の遺物と発生条件 | 7 | 0 | [Relics.xml](../../XML/RelicEventDef/Relics.xml) |
| [RelicWonderDef](Fields.md#relicwonderdef) | 歴史上の道具と由来 | 4 | 0 | [Relics.xml](../../XML/RelicWonderDef/Relics.xml) |
| [RelicOriginDef](Fields.md#relicorigindef) | 古代・通常・信仰に由来する文章 | 630 | 0 | [AncientToolOrigins.xml](../../XML/RelicOriginDef/AncientToolOrigins.xml)、[AncientWonders.xml](../../XML/RelicOriginDef/AncientWonders.xml)、[FaithOrigins.xml](../../XML/RelicOriginDef/FaithOrigins.xml)、[ToolOrigins.xml](../../XML/RelicOriginDef/ToolOrigins.xml) |

## シナリオ・操作・表示

| 定義型と項目 | 編集対象 | 具体 | 親 | ファイル |
| --- | --- | ---: | ---: | --- |
| [GameDefaultsDef](Fields.md#gamedefaultsdef) | 既定シナリオ、難易度、初期装備一式 | 1 | 0 | [Defaults.xml](../../XML/GameDefaultsDef/Defaults.xml) |
| [ScenarioDef](Fields.md#scenariodef) | 物語の目的、達成条件と報酬 | 1 | 0 | [Scenarios.xml](../../XML/ScenarioDef/Scenarios.xml) |
| [DifficultyDef](Fields.md#difficultydef) | 難易度別の行動時間、成長や所持上限 | 1 | 0 | [Difficulty.xml](../../XML/DifficultyDef/Difficulty.xml) |
| [StartingKitDef](Fields.md#startingkitdef) | 開始時の金貨、装備、所持品と技能 | 1 | 0 | [StartingKits.xml](../../XML/StartingKitDef/StartingKits.xml) |
| [ActionDef](Fields.md#actiondef) | プレイヤーに追加する操作 | 0 | 0 | [Actions.xml](../../XML/ActionDef/Actions.xml) |
| [LootTableDef](Fields.md#loottabledef) | 戦利品抽選と危険度 | 1 | 0 | [Loot.xml](../../XML/LootTableDef/Loot.xml) |
| [LootDropDef](Fields.md#lootdropdef) | 個別の戦利品候補 | 5 | 0 | [Loot.xml](../../XML/LootDropDef/Loot.xml) |
| [ItemKindDef](Fields.md#itemkinddef) | 品種別の記号 | 22 | 0 | [Display.xml](../../XML/ItemKindDef/Display.xml) |
| [CombatDisplayDef](Fields.md#combatdisplaydef) | 演出の表示間隔 | 1 | 0 | [CombatVisuals.xml](../../XML/CombatDisplayDef/CombatVisuals.xml) |
| [CombatStyleDef](Fields.md#combatstyledef) | 弾・光線・範囲の描画 | 30 | 0 | [CombatVisuals.xml](../../XML/CombatStyleDef/CombatVisuals.xml) |
| [HUDDef](Fields.md#huddef) | 付近の生物の表示数 | 1 | 0 | [Display.xml](../../XML/HUDDef/Display.xml) |
| [OptionDef](Fields.md#optiondef) | MODの設定項目 | 0 | 0 | [Display.xml](../../XML/OptionDef/Display.xml) |
| [PanelDef](Fields.md#paneldef) | MODの表示欄 | 0 | 0 | [Display.xml](../../XML/PanelDef/Display.xml) |
| [PlaylistDef](Fields.md#playlistdef) | 曲目、場面、時刻、条件と優先度 | 6 | 0 | [Bgm.xml](../../XML/PlaylistDef/Bgm.xml) |
| [AudioRuleDef](Fields.md#audioruledef) | 音楽のフェード時間 | 1 | 0 | [Bgm.xml](../../XML/AudioRuleDef/Bgm.xml) |
