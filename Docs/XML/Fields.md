# 本体で使用する要素

[定義型の一覧](Catalog.md)　｜　[継承と差分](Loader.md)

現在の本体XMLに記載された要素のパスを定義型ごとに列挙する。抽象親の項目も含む。MODでのみ使える任意項目は[拡張例](../Modding.md)を参照。

## CreatureDef

生物原型と固有個体。役割・能力・攻撃・速度・固有技能・性格。[Animals.xml](../../XML/CreatureDef/Animals.xml)、[Creatures.xml](../../XML/CreatureDef/Creatures.xml)、[Humans.xml](../../XML/CreatureDef/Humans.xml)、[Uniques.xml](../../XML/CreatureDef/Uniques.xml)

- 直下　`Abilities`、`Age`、`Archer`、`ArrowAttack`、`Attacks`、`Background`、`Bandit`、`BaseAttack`、`BaseLevel`、`Biomes`、`BodyID`、`Boss`、`ColdBlooded`、`Color`、`CreatureID`、`Cycle`、`Defense`、`Description`、`Diet`、`ElementDef`、`EquipRate`、`FlasiaOnly`、`Flies`、`Gift`、`Glyph`、`Greeting`、`HP`、`HistoryMagic`、`HistorySkill`、`ID`、`IsUnique`、`Label`、`Lineage`、`LongEars`、`MP`、`MaxAttack`、`MaxHP`、`Named`、`PersonalityValues`、`Proficiencies`、`PureOnly`、`Role`、`Sex`、`Skill`、`SpawnHalf`、`Species`、`Speed`、`StatOffsets`、`Territorial`、`Tier`、`Traits`、`Vitality`、`WeaponID`、`WeaponRate`、`Weight`、`Wits`
- `Biomes` の中　`li`
- `StatOffsets` の中　`li`
- `Proficiencies` の中　`li`
- `Proficiencies/li` の中　`AbilityID`、`Level`、`SkillID`
- `Speed` の中　`Max`、`Min`
- `Attacks` の中　`li`
- `Attacks/li` の中　`MethodID`、`PartID`、`Power`、`Weight`
- `SpawnHalf` の中　`li`
- `SpawnHalf/li` の中　`Chance`、`RaceID`
- `Traits` の中　`li`
- `Abilities` の中　`li`
- `Abilities/li` の中　`AbilityID`、`FormulaID`
- `ElementDef` の中　`chaos`、`cold`、`fire`、`holy`、`lightning`、`mental`、`poison`
- `Skill` の中　`AbilityID`
- `PersonalityValues` の中　`li`
- `PersonalityValues/li` の中　`AxisID`、`Value`

[悪魔4種](ReferenceIDs.md#creaturedef)は `devilBase` から記号 `U` と種族 `demon` を継承する。`IsDevil` はこの種族が持つ。サキュバスとインキュバスの親は `charmingDevil`、レッサーデーモンとグレーターデーモンの親は `volcanicDevil`。

## WildlifeDef

バイオーム別の野生動物の表示色。生息地はCreatureDefのBiomesで指定。[Wildlife.xml](../../XML/WildlifeDef/Wildlife.xml)

- 直下　`Color`、`ID`

## JobDef

住民の職業、能力値・技能・歴史上の魔法と技の習得数。[Jobs.xml](../../XML/JobDef/Jobs.xml)

- 直下　`BaseAttack`、`BaseLevel`、`Colors`、`Defense`、`HistoryMagic`、`HistorySkill`、`ID`、`MaxAttack`、`Proficiencies`、`Races`、`Stats`
- `Colors` の中　`li`
- `Stats` の中　`li`
- `Proficiencies` の中　`li`
- `Proficiencies/li` の中　`Level`、`SkillID`
- `Races` の中　`li`

## RoleSpeedDef

役割別の速度。個別の生物にSpeedがあればそちらを優先。[Roles.xml](../../XML/RoleSpeedDef/Roles.xml)

- 直下　`ID`、`Max`、`Min`

## CreatureMutationDef

幻獣などランダム生物の体の生成。[Mutations.xml](../../XML/CreatureMutationDef/Mutations.xml)

- 直下　`FormMethods`、`Forms`、`Hides`、`ID`、`MaxPercent`、`MaxSkills`、`MinPercent`、`MinSkills`、`NoVitalityChance`、`NoVitalityFormChance`、`Skills`、`Wards`
- `Forms` の中　`li`
- `FormMethods` の中　`li`
- `Hides` の中　`li`
- `Wards` の中　`li`
- `Skills` の中　`li`
- `Skills/li` の中　`AbilityID`、`AttackID`、`Builtin`

## RaceDef

種族、寿命、遺伝、初期能力、HP・MP倍率、技能適性。[Races.xml](../../XML/RaceDef/Races.xml)

- 直下　`AdultAge`、`AdultDays`、`Aptitudes`、`Charisma`、`Dexterity`、`Dominance`、`Ecology`、`Endurance`、`HPRate`、`HalfChance`、`Heritage`、`ID`、`Intelligence`、`Label`、`Life`、`MPRate`、`Magic`、`MaxAge`、`MinAge`、`Playable`、`Spread`、`Strength`、`Traits`
- `Traits` の中　`li`
- `Aptitudes` の中　`li`
- `Aptitudes/li` の中　`Rate`、`Skill`、`Start`

## EcologyDef

巣・採餌・襲撃・産卵・繁殖。[Ecology.xml](../../XML/EcologyDef/Ecology.xml)

- 直下　`BreedChance`、`Courtship`、`EggInterval`、`EggItem`、`Household`、`Hunt`、`ID`、`Incubation`、`NestEggs`、`NestRadius`、`Partners`、`PatrolChance`、`PopulationLimit`、`PregnancyMax`、`PregnancyMin`、`RaidChance`、`RaidMax`、`RaidMin`、`RaidRadius`、`Range`、`SeedPairs`
- `Partners` の中　`li`

## FamilyRuleDef

結婚条件、妊娠、成長期間の共通設定。[Races.xml](../../XML/FamilyRuleDef/Races.xml)

- 直下　`Gestation`、`ID`、`Infancy`、`Marriage`、`Youth`

## DynastyDef

王位・跡継ぎと住民の誕生。[Races.xml](../../XML/DynastyDef/Races.xml)

- 直下　`BirthOneIn`、`HeirAge`、`HeirChance`、`ID`、`MaxChildren`、`MaxResidents`

## BodyPartDef

部位の致死性、命中重み、摘出。[Anatomy.xml](../../XML/BodyPartDef/Anatomy.xml)

- 直下　`Harvest`、`ID`、`Lethal`、`Region`、`Weight`

## BodyDef

体型と部位の内外関係、HP比、攻撃セット。[Bodies.xml](../../XML/BodyDef/Bodies.xml)

- 直下　`Armed`、`AttackSetID`、`ID`、`OptionalWings`、`Parts`
- `Parts` の中　`li`
- `Parts/li` の中　`Chance`、`Inside`、`Label`、`Percent`、`Slot`

## BeastLimbDef

ランダム生物の前肢と後肢。[Bodies.xml](../../XML/BeastLimbDef/Bodies.xml)

- 直下　`Attack`、`Defense`、`ID`、`Label`、`Method`、`Side`、`Wings`

## ArmorCoverageDef

各装備枠が覆う部位。[Anatomy.xml](../../XML/ArmorCoverageDef/Anatomy.xml)

- 直下　`ID`、`Regions`
- `Regions` の中　`li`

## HitDistributionDef

頭・胴・その他への命中配分。[Anatomy.xml](../../XML/HitDistributionDef/Anatomy.xml)

- 直下　`Additional`、`Core`、`Head`、`ID`

## MutationDef

突然変異の文言と補正。[Mutations.xml](../../XML/MutationDef/Mutations.xml)

- 直下　`Amount`、`Element`、`ID`、`Label`、`Slot`、`Stat`、`Target`

## PersonalityAxisDef

性格軸の両端・相性・行動への補正。[Personality.xml](../../XML/PersonalityAxisDef/Personality.xml)

- 直下　`Amount`、`Complementary`、`Effect`、`ID`、`Left`、`Right`、`Weight`

## SkillDef

行動・武器・呪文・武技の技能。[Skills.xml](../../XML/SkillDef/Skills.xml)

- 直下　`AttackID`、`ID`、`Kind`、`Label`、`Points`、`Reward`、`Source`、`Start`、`Stat`、`Talent`

## SkillGrowthDef

技能の必要経験値の既定値。[Skills.xml](../../XML/SkillGrowthDef/Skills.xml)

- 直下　`ID`、`Points`

## AbilityDef

生物の固有技・威力・範囲・再使用・命中時の追加呪文。[EnemySkills.xml](../../XML/AbilityDef/EnemySkills.xml)、[InnateArts.xml](../../XML/AbilityDef/InnateArts.xml)

- 直下　`Attack`、`Breath`、`Class`、`CooldownMax`、`CooldownMin`、`Cost`、`Effect`、`EffectPower`、`Element`、`ID`、`Label`、`Magic`、`ManualEquipment`、`OnHitEffect`、`OnHitElement`、`OnHitPower`、`OnHitShape`、`Power`、`PowerMax`、`Radius`、`Range`、`Score`、`Self`、`Shape`、`WeaponHits`、`WeaponSkill`、`Wound`
- [命中時の追加呪文](../EnemySkills.md#吸血と命中時の追加呪文)は `OnHitEffect`、`OnHitShape`、`OnHitPower` で指定する。`OnHitElement` と、負傷の `OnHitWound` は省略できる。

## AbilityRuleDef

技の既定値と使用の見送り。[EnemySkills.xml](../../XML/AbilityRuleDef/EnemySkills.xml)

- 直下　`CooldownMax`、`CooldownMin`、`Cost`、`ID`、`Range`、`SkipChanceDenominator`

## AttackMethodDef

攻撃手段、部位と命中時の効果。[AttackMethods.xml](../../XML/AttackMethodDef/AttackMethods.xml)

- 直下　`Active`、`Chance`、`Effect`、`Element`、`Form`、`ID`、`Label`、`OnHitEffect`、`OnHitElement`、`OnHitPower`、`OnHitShape`、`Part`、`Passive`、`Percent`、`Power`
- `Effect` の中　`AttackID`、`EffectID`

## AttackSetDef

生物や武器から選ぶ攻撃の組。[AttackMethods.xml](../../XML/AttackSetDef/AttackMethods.xml)

- 直下　`ID`、`Methods`
- `Methods` の中　`li`
- `Methods/li` の中　`MethodID`、`Weight`

## WoundDef

傷の発生、出血、痛みと治癒。[Wounds.xml](../../XML/WoundDef/Wounds.xml)

- 直下　`Bleeding`、`Elements`、`ID`、`InternalDamage`、`Label`、`MaxHealing`、`MinHealing`、`Pain`、`PartDamage`、`Penetration`、`ScarChance`、`VitalDamage`
- `Elements` の中　`li`
- `Elements/li` に属性IDを指定する。

## EffectDef

効能、詠唱難度、抽選率、対象媒体、致命性、媒体・形態別の価格。[00_Common.xml](../../XML/EffectDef/00_Common.xml)、[01_Effects.xml](../../XML/EffectDef/01_Effects.xml)、[02_BodyEffects.xml](../../XML/EffectDef/02_BodyEffects.xml)、[03_ExtraEffects.xml](../../XML/EffectDef/03_ExtraEffects.xml)、[05_Blind.xml](../../XML/EffectDef/05_Blind.xml)

- 直下　`CastDifficulty`、`Class`、`Description`、`Element`、`Elements`、`Fatal`、`Harmful`、`ID`、`ItemName`、`Label`、`Pool`、`Prices`、`Risk`、`Sources`
- `Elements` の中　`li`
- `Prices` の中　`li`
- `Prices/li` の中　`Max`、`Min`、`Shape`、`Source`
- `Sources` の中　`li`

## ElementDef

属性と傷。[Elements.xml](../../XML/ElementDef/Elements.xml)

- 直下　`ID`、`Label`、`Wound`

## ElementAttackDef

属性別の接触と吸入、残留物。[Elements.xml](../../XML/ElementAttackDef/Elements.xml)

- 直下　`Cloud`、`ElementID`、`Gaze`、`ID`、`Inhales`、`Label`、`Magic`、`Radius`、`Touches`、`Turns`
- `Touches` の中　`li`
- `Touches/li` の中　`Amount`、`Chance`、`Effect`、`Op`、`Threshold`、`Unguarded`
- `Inhales` の中　`li`
- `Inhales/li` の中　`Amount`、`Chance`、`Effect`、`Op`

## TraitDef

生来のフィート。[Traits.xml](../../XML/TraitDef/Traits.xml) の78種と [WoundDef](#wounddef) から生成する傷への耐性9種で計87種。[フィートID一覧](ReferenceIDs.md#traitdef)・[種族と生物への割当](../NewSystems/TraitAssignments.md)

- 直下　`Amount`、`Chance`、`Desc`、`EffectDesc`、`ElementDefFix`、`ID`、`Label`、`RandomApply`、`Target`、`TraitClass`、`Type`
- `ElementDefFix` の子要素名は[属性ID](ReferenceIDs.md#elementdef)。本体では `chaos`、`cold`、`fire`、`magic`、`mental` を使う。
- `RandomApply` が `true` なら個体生成時に `Chance` ％で候補に入る。種族や生物の `Traits/li` に指定したものは必ず付く。

| Type | Target | Amount |
| --- | --- | --- |
| `Special` | なし | なし。個別の挙動はIDや `TraitClass` で指定 |
| `Toughness` | なし | 被ダメージ倍率（％） |
| `Critical` | なし | 物理攻撃の会心率（％） |
| `Growth` | `Strength`、`Endurance`、`Dexterity`、`Intellect`、`Magic`、`Charisma` のいずれか | 成長倍率（％） |
| `SureHit` | なし | 物理攻撃の必中率（％） |
| `SpellPower` | なし | 魔法威力の増加率（％） |
| `Ward` | 属性ID | 耐性の段階数 |
| `Counter` | 属性ID | 近接攻撃に対する反撃の強度 |

## TraitRollDef

ランダムな特殊能力の個数。[Traits.xml](../../XML/TraitRollDef/Traits.xml)

- 直下　`ID`、`MaxRandom`

## EnchantmentDef

装備別の付与候補と素材固有効果。[Enchantments.xml](../../XML/EnchantmentDef/Enchantments.xml)

- 直下　`Admission`、`ID`、`ItemName`、`Kind`、`Max`、`Min`、`NegativeChance`、`Slot`、`Target`、`UniqueMax`、`UniqueMin`、`WholeChance`

## RarityDef

表示色と装備への付与数。[Display.xml](../../XML/RarityDef/Display.xml)

- 直下　`Color`、`Enchantments`、`ID`
- `Enchantments` の中　`NormalMax`、`NormalMin`、`SpecialMax`、`SpecialMin`

## CombatRuleDef

DLLなどで追加する戦闘補正。[CombatRules.xml](../../XML/CombatRuleDef/CombatRules.xml)

本体は空。

## NpcActionDef

標準AIより前に試す行動。[NpcActions.xml](../../XML/NpcActionDef/NpcActions.xml)

本体は空。

## SpellShapeDef

呪文と薬の形態、射程、半径、攻撃用の指定。[SpellShapes.xml](../../XML/SpellShapeDef/SpellShapes.xml)

- 直下　`Form`、`ID`、`MaxRadius`、`MaxRange`、`MinRadius`、`MinRange`、`Offensive`、`PotionRange`

## FormulaDef

固定処方と発動順。[FixedFormulas.xml](../../XML/FormulaDef/FixedFormulas.xml)

- 直下　`Cost`、`Doses`、`ID`、`Label`、`Shape`、`SkillID`、`Spell`、`Workshop`
- `Doses` の中　`li`
- `Doses/li` の中　`Effect`、`Element`、`Power`、`Wound`

## ExposurePathDef

発生手段ごとに使えるトリガー。[Reactions.xml](../../XML/ExposurePathDef/Reactions.xml)

- 直下　`ID`、`Method`、`Triggers`
- `Triggers` の中　`li`

## ExposureRuleDef

空中・滞留の判定条件。[Reactions.xml](../../XML/ExposureRuleDef/Reactions.xml)

- 直下　`Airborne`、`ID`、`Linger`、`ZoneLinger`

## LiquidSourceDef

原液、素材と発見される効能。[Alchemy.xml](../../XML/LiquidSourceDef/Alchemy.xml)

- 直下　`Effects`、`ID`、`Label`、`Max`、`Min`、`Source`
- `Effects` の中　`li`

## AlchemyRuleDef

新たな魔法と薬の発見間隔、複合確率。[Alchemy.xml](../../XML/AlchemyRuleDef/Alchemy.xml)

- 直下　`DoubleSpell`、`ID`、`Interval`、`OnHitChance`、`Potions`、`Spells`、`TripleSpell`
- `Spells` の中　`li`
- `Potions` の中　`li`

## TechniqueStyleDef

武技の装備条件と名前の候補。[MartialArts.xml](../../XML/TechniqueStyleDef/MartialArts.xml)

- 直下　`Debut`、`Endings`、`Equipment`、`ID`、`Max`、`Min`
- `Equipment` の中　`li`
- `Endings` の中　`li`

## TechniqueGenerationDef

武技の発見、古代本、流派と追加効能候補。[MartialArts.xml](../../XML/TechniqueGenerationDef/MartialArts.xml)

- 直下　`AncientMax`、`AncientMin`、`Annual`、`Effects`、`ID`、`Names`、`War`
- `Names` の中　`ID`、`Prefixes`
- `Names/Prefixes` の中　`li`
- `Effects` の中　`Breath`、`Hit`、`ID`、`Use`
- `Effects/Use` の中　`li`
- `Effects/Use/li` の中　`EffectID`
- `Effects/Hit` の中　`li`
- `Effects/Hit/li` の中　`AttackID`、`EffectID`
- `Effects/Breath` の中　`li`
- `Effects/Breath/li` の中　`AttackID`

## ItemDef

金貨、巻物、手帳、薬などのベースアイテム。[Items.xml](../../XML/ItemDef/Items.xml)、[Spellbooks.xml](../../XML/ItemDef/Spellbooks.xml)

- 直下　`Appearance`、`Class`、`Effect`、`ID`、`Kind`、`Label`、`Material`、`Materials`、`Power`、`Price`、`Weight`
- `Materials` の中　`li`
- `Materials/li` の中　`Group`、`MaterialID`

## ToolDef

日用品、機能家具、採掘・伐採の用途と消耗。[Tools.xml](../../XML/ToolDef/Tools.xml)

- 直下　`Appearance`、`Class`、`Description`、`FreshHours`、`ID`、`Label`、`Material`、`ModSettings`、`Power`、`Price`、`UseRule`、`Weight`
- `ModSettings` の中　`Color`、`Glyph`、`Light`、`Turns`、`Use`
- `UseRule` の中　`Efficiency`、`Uses`、`Wear`
- `UseRule/Uses` の中　`li`

## FoodDef

食べ物、栄養、鮮度、調理できる材料。[Foods.xml](../../XML/FoodDef/Foods.xml)

- 直下　`Cooking`、`FreshHours`、`ID`、`Label`、`Material`、`Nutrition`、`Power`、`Price`、`Weight`、`WildOnly`
- `Nutrition` の中　`li`
- `Nutrition/li` の中　`Stat`、`Value`
- `Cooking` の中　`Raw`、`Type`

## ContainerDef

容器と保存性能。[Containers.xml](../../XML/ContainerDef/Containers.xml)

- 直下　`ID`、`Label`、`Material`、`Power`、`Preserve`、`Price`、`Waterproof`、`Weight`

## WeaponDef

[武器の技能、ダイス、命中、攻撃の組](Equipment.md#武器)。[Weapons.xml](../../XML/WeaponDef/Weapons.xml)

- 直下　`Accuracy`、`AttackSetID`、`DiceBonus`、`DiceCount`、`DiceSides`、`ID`、`Kana`、`Label`、`Materials`、`Price`、`Range`、`Style`、`WeaponSkill`、`Weight`
- `Materials` の中　`li`
- `Materials/li` の中　`Group`、`MaterialID`

## ArmorDef

[防具の枠、防御、回避、分類、最低品質](Equipment.md#防具)。[Armor.xml](../../XML/ArmorDef/Armor.xml)

- 直下　`Evasion`、`Heavy`、`ID`、`Kana`、`Label`、`Materials`、`Power`、`Price`、`Rare`、`Slot`、`Weight`
- `Materials` の中　`li`
- `Materials/li` の中　`Group`、`MaterialID`

## MaterialDef

[材質の倍率、固有効果、性質](../Materials.md)。[Materials.xml](../../XML/MaterialDef/Materials.xml)

- 直下　`AccuracyPercent`、`AttackPercent`、`Brittle`、`Burns`、`Conductive`、`Corrodes`、`DefensePercent`、`EvasionPercent`、`Group`、`ID`、`InnateEnchant`、`InnateValue`、`Kana`、`Label`、`Tags`、`WaterWeak`、`WeightPercent`
- `Tags` の中　`li`

## AmmunitionDef

矢束の本数と軸の材質候補。[Arrows.xml](../../XML/AmmunitionDef/Arrows.xml)

- 直下　`ID`、`Shafts`、`Size`
- `Shafts` の中　`li`
- `Shafts/li` の中　`Material`

## CoatingDef

薬の塗布と攻撃時の威力倍率。[Arrows.xml](../../XML/CoatingDef/Arrows.xml)

- 直下　`Attack`、`Effect`、`ID`、`PowerPercent`

## WandRuleDef

魔法杖の使用回数・チャージ費用・宝箱。[Wands.xml](../../XML/WandRuleDef/Wands.xml)

- 直下　`BaseMax`、`BaseMin`、`ChestChance`、`Fee`、`GemWeight`、`ID`

## CatalystDef

触媒ごとの回数と威力。[Wands.xml](../../XML/CatalystDef/Wands.xml)

- 直下　`Charges`、`ID`、`Material`、`Power`

## WorkbenchDef

作業台と設置・習得条件。[Workshop.xml](../../XML/WorkbenchDef/Workshop.xml)

- 直下　`Color`、`Glyph`、`ID`、`Label`、`Material`、`Parts`、`Price`、`Shops`、`Units`、`Weight`
- `Shops` の中　`li`
- `Parts` の中　`li`
- `Parts/li` の中　`Count`、`ID`

## StockMaterialDef

材料の加工品や必要な作業台。[Workshop.xml](../../XML/StockMaterialDef/Workshop.xml)

- 直下　`Bench`、`Group`、`ID`、`Label`、`Price`、`Weight`

## WorkshopSupplyDef

加工用の消耗素材。[Workshop.xml](../../XML/WorkshopSupplyDef/Workshop.xml)

- 直下　`ID`、`Label`、`Material`、`Price`、`Weight`

## RecipeDef

制作・製薬・製本の製法。[Workshop.xml](../../XML/RecipeDef/Workshop.xml)

- 直下　`Bench`、`Binding`、`ID`、`ItemID`、`Kind`、`Label`、`Parts`、`Power`、`Spell`、`Teachers`
- `Teachers` の中　`li`
- `Parts` の中　`li`
- `Parts/li` の中　`Count`、`ID`

## IngredientDef

野生の食材、調味料、調理器具。[Cooking.xml](../../XML/IngredientDef/Cooking.xml)

- 直下　`ID`、`Label`、`Material`、`Nutrition`、`Power`、`Price`、`Raw`、`Type`、`Weight`
- `Nutrition` の中　`li`
- `Nutrition/li` の中　`Stat`、`Value`

## FoodSourceDef

世界に生まれる魚種と木の実、食用不可の生物ID。[Cooking.xml](../../XML/FoodSourceDef/Cooking.xml)

- 直下　`ID`、`Kind`、`Names`、`Type`
- `Names` の中　`li`
- `Names/li` の中　`ID`、`Label`

## CookingRecipeDef

料理の材料と栄養補正。[Cooking.xml](../../XML/CookingRecipeDef/Cooking.xml)

- 直下　`Bonus`、`ID`、`Label`、`Spice`、`Types`
- `Types` の中　`li`

## CorpseValueDef

死体の価格とボス補正。[Cooking.xml](../../XML/CorpseValueDef/Cooking.xml)

- 直下　`BossCorpseMultiplier`、`BossCorpsePerLevel`、`CorpsePrice`、`ID`

## DecayRuleDef

腐敗と消滅の時間。[Cooking.xml](../../XML/DecayRuleDef/Cooking.xml)

- 直下　`CorpseHours`、`DecayHours`、`FleshHours`、`HarvestHours`、`ID`、`MaterialHours`

## PlantDef

固定種ごとの栽培・繁殖・危険な接触経路。[Plants.xml](../../XML/PlantDef/Plants.xml)

- 直下　`Biomes`、`Days`、`Detox`、`Effect`、`Element`、`Exposure`、`ID`、`Label`、`OnEat`、`OnUse`、`Power`、`Range`、`Spores`、`Spread`、`Touch`、`Type`、`Vigor`、`Yield`
- `Biomes` の中　`li`
- `Exposure` の中　`Effect`、`Method`、`Trigger`

## FloraGenerationDef

世界固有の植物の生成数。[Plants.xml](../../XML/FloraGenerationDef/Plants.xml)

- 直下　`Generated`、`ID`

## FishingRuleDef

釣り竿・餌・必要な水域と判定。[Fishing.xml](../../XML/FishingRuleDef/Fishing.xml)

- 直下　`BaitID`、`ID`、`MaxChance`、`MinChance`、`MinTiles`、`PerDexterity`、`PerLevel`、`RodID`、`Skill`

## CatchTableDef

水域ごとの魚種と重み。[Fishing.xml](../../XML/CatchTableDef/Fishing.xml)

- 直下　`Chance`、`DefaultWeight`、`FishList`、`ID`
- `FishList` の中　`li`
- `FishList/li` の中　`FishID`、`Weight`

## PondDef

池の発生場所と大きさ。[Fishing.xml](../../XML/PondDef/Fishing.xml)

- 直下　`Biomes`、`Chance`、`ID`、`Radius`
- `Biomes` の中　`li`

## WorldTerrainDef

島・川・海・地層幅・バイオーム区画幅。[WorldTerrain.xml](../../XML/WorldTerrainDef/WorldTerrain.xml)

- 直下　`CentralWidth`、`Depth`、`FallPeriod`、`ID`、`Islands`、`MaxRadius`、`MinRadius`、`OuterWidth`、`PatchSize`、`RiverPairs`、`SeaSlope`、`Spacing`、`StratumSpan`

## BiomeDef

地形、高度、植生、水辺、記号。[Biomes.xml](../../XML/BiomeDef/Biomes.xml)

- 直下　`Color`、`Cover`、`Elevation`、`Glyph`、`ID`、`Label`、`Magma`、`Oasis`、`Steep`、`Weight`、`Wet`、`Zone`
- `Cover` の中　`li`
- `Cover/li` の中　`Chance`、`Terrain`

## StratumDef

深度帯の鉱床密度・溶岩。[Geology.xml](../../XML/StratumDef/Geology.xml)

- 直下　`Density`、`ID`、`Magma`、`MaxZ`、`MinZ`

## ResourceDepositDef

鉱石・宝石・岩石・樹木の分布。[Geology.xml](../../XML/ResourceDepositDef/Geology.xml)

- 直下　`Biomes`、`Color`、`ID`、`Kind`、`Label`、`Material`、`MaxHeight`、`MaxZ`、`MinHeight`、`MinZ`、`Weight`
- `Biomes` の中　`li`

## LiquidFlowDef

液体が流れる間隔と巻き込み確率。[Flow.xml](../../XML/LiquidFlowDef/Flow.xml)

- 直下　`ID`、`Interval`、`Sweep`

## SettlementRuleDef

集落の初期数と歴史終了時の目標数。[WorldTerrain.xml](../../XML/SettlementRuleDef/WorldTerrain.xml)

- 直下　`ID`、`MaxSurvivingTowns`、`MaxTowns`、`MinSurvivingTowns`、`MinTowns`

## SettlementDef

固有集落と固定図面への参照。[Structures.xml](../../XML/SettlementDef/Structures.xml)

- 直下　`Biome`、`Description`、`FixBuildID`、`ID`、`Label`、`Residents`

## SettlementVariantDef

原始集落と柵の設定。[PrimitiveVillage.xml](../../XML/SettlementVariantDef/PrimitiveVillage.xml)

- 直下　`Chance`、`Glyph`、`ID`

## StructureDef

建物・ダンジョンの型と発生条件。[Structures.xml](../../XML/StructureDef/Structures.xml)

- 直下　`Biomes`、`DepthBandID`、`Flasia`、`GeneratorID`、`Guards`、`ID`、`Kind`、`Label`、`Layout`、`MaxCount`、`MaxLevel`、`Memorial`、`MinCount`、`MinLevel`、`Motif`、`Mountainside`、`Pack`、`Small`、`Wizard`
- `Biomes` の中　`li`
- `Guards` の中　`li`

## StructureRuleDef

構造物の数、扉、地殻変動。[Structures.xml](../../XML/StructureRuleDef/Structures.xml)

- 直下　`DungeonDoorChance`、`DungeonMax`、`DungeonMin`、`FlasiaChance`、`FlasiaRolls`、`ID`、`LockedDoorChance`、`Quota`

## StructureVariantDef

構造物の危険要素と名称の候補。[Structures.xml](../../XML/StructureVariantDef/Structures.xml)

- 直下　`Hazard`、`Hint`、`ID`、`Names`
- `Names` の中　`li`

## LandmarkDef

歴史上の事業で生まれる構造物。[Structures.xml](../../XML/LandmarkDef/Structures.xml)

- 直下　`Aspect`、`Depth`、`Form`、`ID`、`MaxLevel`、`MinLevel`、`Project`

## DepthBandDef

階層数の抽選。[Structures.xml](../../XML/DepthBandDef/Structures.xml)

- 直下　`Bands`、`ID`
- `Bands` の中　`li`
- `Bands/li` の中　`Max`、`Min`、`Weight`

## FloorGeneratorDef

各階に適用する生成命令。[Structures.xml](../../XML/FloorGeneratorDef/Structures.xml)

- 直下　`Floors`、`ID`
- `Floors` の中　`li`
- `Floors/li` の中　`Code`
- `Floors/li/Code` の中　`li`
- `Floors/li/Code/li` の中　`Args`、`Command`
- `Floors/li/Code/li/Args` の中　`li`

## GeneratorCommandDef

生成命令の追加。[Structures.xml](../../XML/GeneratorCommandDef/Structures.xml)

- 直下　`Code`、`ID`
- `Code` の中　`li`
- `Code/li` の中　`Args`、`Command`
- `Code/li/Args` の中　`li`

## FixBuildDef

固定図面、階、施設、家具と生物の指定位置。[FixBuild.xml](../../XML/FixBuildDef/FixBuild.xml)

- 直下　`Decorations`、`Fields`、`Fixtures`、`Floors`、`Houses`、`ID`、`Lifts`、`RadiusX`、`RadiusY`、`Spawns`、`Stairs`、`Stalls`
- `Floors` の中　`li`
- `Floors/li` の中　`Map`、`Z`
- `Stalls` の中　`li`
- `Stalls/li` の中　`Door`、`Height`、`ID`、`ShopID`、`Width`、`X`、`Y`、`Z`
- `Houses` の中　`li`
- `Houses/li` の中　`Door`、`Height`、`ID`、`Kind`、`Open`、`Wall`、`Width`、`X`、`Y`、`Z`
- `Fields` の中　`li`
- `Fields/li` の中　`Height`、`ID`、`Width`、`X`、`Y`、`Z`
- `Stairs` の中　`li`
- `Stairs/li` の中　`ID`、`X`、`Y`、`Z`
- `Lifts` の中　`li`
- `Lifts/li` の中　`ID`、`To`、`X`、`Y`、`Z`
- `Decorations` の中　`li`
- `Decorations/li` の中　`ID`、`Kind`、`X`、`Y`、`Z`
- `Fixtures` の中　`li`
- `Fixtures/li` の中　`ID`、`ItemID`、`X`、`Y`、`Z`
- `Spawns` の中　`li`
- `Spawns/li` の中　`ID`、`ResidentID`、`Species`、`X`、`Y`、`Z`

## RuinRuleDef

廃墟と遺留品の残存率。[Structures.xml](../../XML/RuinRuleDef/Structures.xml)

- 直下　`Difficulty`、`ID`、`MaxLevel`、`MaxRemnants`、`MinLevel`、`MinRemnants`、`WallSurvival`

## SpawnRuleDef

階層ごとの危険度と洞窟の主。[Spawns.xml](../../XML/SpawnRuleDef/Spawns.xml)

- 直下　`CaveGuardians`、`DefaultWeight`、`FloorsPerTier`、`ID`

## EncounterDef

MODで追加する出現条件。[Spawns.xml](../../XML/EncounterDef/Spawns.xml)

本体は空。

## BeastGenerationDef

幻獣の新種・群れ・行動圏。[Spawns.xml](../../XML/BeastGenerationDef/Spawns.xml)

- 直下　`FlasiaBeastChance`、`HerdMax`、`HerdMin`、`HerdWeight`、`ID`、`NestWeight`、`NomadWeight`、`RaiderWeight`

## ClanDef

群れの記号と種族。[Strongholds.xml](../../XML/ClanDef/Strongholds.xml)

- 直下　`Glyph`、`ID`、`Label`

## PackDef

群れが支配する洞窟と廃墟。[Strongholds.xml](../../XML/PackDef/Strongholds.xml)

- 直下　`Clans`、`ID`、`Kind`、`Label`、`Max`、`Min`、`Story`
- `Clans` の中　`li`

## StrongholdRuleDef

占拠拠点の生成数。[Strongholds.xml](../../XML/StrongholdRuleDef/Strongholds.xml)

- 直下　`ID`、`MaxCaves`、`MaxRuins`、`MinCaves`、`MinRuins`

## TrapDef

罠の作用・表示・威力。[Traps.xml](../../XML/TrapDef/Traps.xml)

- 直下　`Attack`、`Bonus`、`Effect`、`ID`、`Info`、`Kind`、`Label`、`Magic`、`Message`、`Placement`、`Weight`

## TrapPlacementDef

床・容器・隠し扉の出現条件。[Traps.xml](../../XML/TrapPlacementDef/Traps.xml)

- 直下　`BoxChance`、`DoorChance`、`DoorDifficulty`、`FirstFloor`、`FloorChance`、`ID`、`Radius`

## BuildingPlanDef

建築と家具の材料・機能。祭壇、床と支持距離もここで設定。[Furniture.xml](../../XML/BuildingPlanDef/Furniture.xml)

- 直下　`Color`、`DungeonChance`、`Glyph`、`Groups`、`ID`、`Interval`、`Kind`、`Label`、`NaturalMaterial`、`Parts`、`Power`、`RuinChance`、`SturdySpan`、`SupportRadius`、`Teachers`、`Units`
- `Groups` の中　`li`
- `Teachers` の中　`li`
- `Parts` の中　`li`
- `Parts/li` の中　`Count`、`ID`

## FurnitureDesignDef

創作家具の基本形。[Furniture.xml](../../XML/FurnitureDesignDef/Furniture.xml)

- 直下　`Color`、`Glyph`、`ID`、`Kind`、`Label`、`Light`

## FurniturePlacementDef

通常の部屋やギルド支部に配置する家具。[TownFurniture.xml](../../XML/FurniturePlacementDef/TownFurniture.xml)

- 直下　`Chance`、`ID`、`Items`、`Rooms`、`Service`
- `Rooms` の中　`li`
- `Items` の中　`li`

## ShopDef

店種、営業時間、商品と仕入れ方法。[General.xml](../../XML/ShopDef/General.xml)、[Specialty.xml](../../XML/ShopDef/Specialty.xml)

- 直下　`CloseMinute`、`Default`、`Extras`、`FacilityID`、`Generators`、`ID`、`KeepKinds`、`Label`、`MaxDays`、`MinDays`、`OpenMinute`、`OpeningBook`、`Rotation`、`Stock`、`TreeFurniture`、`UnidentifiedPercent`、`WizardTower`、`Workshop`
- `Generators` の中　`li`
- `Generators/li` の中　`Chance`、`Count`、`ID`
- `Stock` の中　`li`
- `Stock/li` の中　`Chance`、`Count`、`ID`、`ItemID`、`Rarity`
- `Workshop` の中　`li`
- `Workshop/li` の中　`BenchID`、`Count`、`ID`、`PartID`
- `Rotation` の中　`li`
- `Rotation/li` の中　`Count`、`ID`、`MaterialGroup`
- `KeepKinds` の中　`li`
- `Extras` の中　`li`
- `Extras/li` の中　`Count`、`ID`、`ItemID`

## FacilityDef

施設の色・記号・出現条件。[Display.xml](../../XML/FacilityDef/Display.xml)

- 直下　`Availability`、`Color`、`Glyph`、`ID`
- `Availability` の中　`Compact`、`Slum`、`Town`

## ServiceDef

施設・ギルドの追加サービス。[Services.xml](../../XML/ServiceDef/Services.xml)

本体は空。

## GuildDef

ギルドの支部、料金、創設時の選書数と予約上限。[Guilds.xml](../../XML/GuildDef/Guilds.xml)

- 直下　`Chance`、`Fee`、`ID`、`Label`、`ReservationLimit`、`Service`、`Stock`、`Turns`

## CaravanDef

隊商の組数・補充・売買量。[Trade.xml](../../XML/CaravanDef/Trade.xml)

- 直下　`Caravans`、`DiscoveryBonus`、`ID`、`MinCaravans`、`PerShop`、`Purchases`、`Sales`

## TradeDemandDef

行商人が取引する商品の需要。[Trade.xml](../../XML/TradeDemandDef/Trade.xml)

- 直下　`ID`、`Kind`、`Shop`

## RequestDef

依頼内容・報酬・処理。[Fishing.xml](../../XML/RequestDef/Fishing.xml)、[Requests.xml](../../XML/RequestDef/Requests.xml)

- 直下　`BonusOneIn`、`Brief`、`BuiltIn`、`Chance`、`Class`、`FishingDelivery`、`Goal`、`Gold`、`GoldPerFish`、`Goodwill`、`ID`、`MaxCount`、`MaxGold`、`MinCount`、`MinGold`、`ModSettings`
- `ModSettings` の中　`Items`、`Kind`
- `ModSettings/Items` の中　`li`

## RequestBoardDef

掲示数、更新日、探索距離。[Requests.xml](../../XML/RequestBoardDef/Requests.xml)

- 直下　`Distances`、`ID`、`Period`、`Slots`、`Step`
- `Distances` の中　`li`

## DialogueLineDef

性格や傾向によって変わる台詞。[SmallTalk.xml](../../XML/DialogueLineDef/SmallTalk.xml)

- 直下　`Axis`、`ID`、`Side`、`Text`

## SecretDef

世界の秘密と見出し。[WorldSecrets.xml](../../XML/SecretDef/WorldSecrets.xml)

- 直下　`ID`、`Text`、`Title`

## InformantDef

情報屋の各サービスの料金と購入条件。[Services.xml](../../XML/InformantDef/Services.xml)

- 直下　`Appraisal`、`Certainty`、`ExtraLevels`、`Flasia`、`Hearsay`、`ID`、`Investigation`、`Lesson`、`PerLevel`、`SecretFee`

## LawDef

告発と討伐隊。[Justice.xml](../../XML/LawDef/Justice.xml)

- 直下　`Alert`、`Broadcast`、`Dispatch`、`DistancePerTurn`、`Expedition`、`ID`、`InitialDelay`

## FaithDef

神名・好物・補正と加護。[Faiths.xml](../../XML/FaithDef/Faiths.xml)

- 直下　`Class`、`Description`、`ID`、`Label`、`Likes`、`Names`、`Skills`、`Stats`
- `Names` の中　`li`
- `Likes` の中　`li`
- `Stats` の中　`li`
- `Stats/li` の中　`Every`、`ID`
- `Skills` の中　`li`
- `Skills/li` の中　`Every`、`ID`

## HistoryEventDef

MODが追加する歴史イベント。[HistoryEvents.xml](../../XML/HistoryEventDef/HistoryEvents.xml)

本体は空。

## UniqueToolDef

固有道具のベース品・発動処理と古代限定指定。[UniqueTools.xml](../../XML/UniqueToolDef/UniqueTools.xml)

- 直下　`AncientOnly`、`AncientOrigin`、`Base`、`FallOrigin`、`ID`、`Interval`、`Label`、`Power`、`SiteOrigin`、`Source`
- `Source` の中　`li`
- `Source/li` の中　`Boon`、`Condition`、`ElementID`、`ItemID`、`Kind`、`Mode`、`WonderID`

## WonderDef

古代の道具の特殊な挙動と恩恵の候補。[Wonders.xml](../../XML/WonderDef/Wonders.xml)

- 直下　`Base`、`BoonList`、`Capacity`、`CargoList`、`Conditions`、`FavoredPercent`、`ID`、`Interval`、`Label`、`NormalPercent`、`Power`、`Products`、`Range`、`Stock`、`Strikes`
- `BoonList` の中　`li`
- `BoonList/li` の中　`Effect`、`Label`、`Power`
- `Strikes` の中　`li`
- `Strikes/li` の中　`Element`、`Label`
- `CargoList` の中　`li`
- `CargoList/li` の中　`Kind`、`Label`
- `Conditions` の中　`li`
- `Conditions/li` の中　`Condition`、`Label`
- `Products` の中　`li`
- `Products/li` の中　`Base`

## AncientRelicDef

古代の装備候補と由来。[Relics.xml](../../XML/AncientRelicDef/Relics.xml)

- 直下　`Base`、`ID`、`Origin`

## RelicRuleDef

古代の個数、固有道具・汎用・信仰別の抽選率。[Relics.xml](../../XML/RelicRuleDef/Relics.xml)

- 直下　`AncientExclusiveChance`、`AncientMax`、`AncientMin`、`AncientWonderChance`、`FaithRelicChance`、`FaithSharedChance`、`FaithWorkshopChance`、`GenericToolChance`、`ID`

## RelicIncidentDef

戦争・技術発展などに由来する来歴。[RelicIncidents.xml](../../XML/RelicIncidentDef/RelicIncidents.xml)

- 直下　`Chance`、`ID`、`Origins`、`StageBonus`
- `Origins` の中　`li`
- `Origins/li` の中　`ID`、`Origin`

## RelicEventDef

事業別の遺物と発生条件。[Relics.xml](../../XML/RelicEventDef/Relics.xml)

- 直下　`Chance`、`ID`、`LaterChance`、`Project`、`Relics`、`WonderChance`
- `Relics` の中　`li`
- `Relics/li` の中　`Base`、`Origin`

## RelicWonderDef

歴史上の道具と由来。[Relics.xml](../../XML/RelicWonderDef/Relics.xml)

- 直下　`ID`、`Kind`、`Origin`

## RelicOriginDef

古代・通常・信仰に由来する文章。[AncientToolOrigins.xml](../../XML/RelicOriginDef/AncientToolOrigins.xml)、[AncientWonders.xml](../../XML/RelicOriginDef/AncientWonders.xml)、[FaithOrigins.xml](../../XML/RelicOriginDef/FaithOrigins.xml)、[ToolOrigins.xml](../../XML/RelicOriginDef/ToolOrigins.xml)

- 直下　`Category`、`Faith`、`ID`、`Kind`、`Origin`、`Tool`

## GameDefaultsDef

既定シナリオ、難易度、初期装備一式。[Defaults.xml](../../XML/GameDefaultsDef/Defaults.xml)

- 直下　`DifficultyID`、`ID`、`ScenarioID`、`StartingKitID`

## ScenarioDef

物語の目的、達成条件と報酬。[Scenarios.xml](../../XML/ScenarioDef/Scenarios.xml)

- 直下　`Background`、`Ending`、`Event`、`Glyph`、`Goal`、`History`、`ID`、`Label`、`Log`、`Reward`、`Speech`、`Title`

## DifficultyDef

難易度別の行動時間、成長や所持上限。[Difficulty.xml](../../XML/DifficultyDef/Difficulty.xml)

- 直下　`ActionTime`、`FreeGrams`、`ID`、`Penalty`、`SkillRate`、`Slots`、`StatRate`

## StartingKitDef

開始時の金貨、装備、所持品と技能。[StartingKits.xml](../../XML/StartingKitDef/StartingKits.xml)

- 直下　`Equipment`、`Gold`、`ID`、`Supplies`
- `Equipment` の中　`li`
- `Equipment/li` の中　`Slot`
- `Supplies` の中　`li`
- `Supplies/li` の中　`Count`、`Effect`、`ItemID`、`Kind`

## ActionDef

プレイヤーに追加する操作。[Actions.xml](../../XML/ActionDef/Actions.xml)

本体は空。

## LootTableDef

戦利品抽選と危険度。[Loot.xml](../../XML/LootTableDef/Loot.xml)

- 直下　`Chest`、`ChestEvery`、`DangerBonus`、`EnemyTradeEvery`、`ID`、`KnownEvery`、`MaxDanger`、`MonsterEvery`、`Provision`、`Thresholds`、`TradeEvery`
- `Thresholds` の中　`li`

## LootDropDef

個別の戦利品候補。[Loot.xml](../../XML/LootDropDef/Loot.xml)

- 直下　`ID`、`Kind`、`Weight`

## ItemKindDef

品種別の記号。[Display.xml](../../XML/ItemKindDef/Display.xml)

- 直下　`Glyph`、`ID`

## CombatDisplayDef

演出の表示間隔。[CombatVisuals.xml](../../XML/CombatDisplayDef/CombatVisuals.xml)

- 直下　`ID`、`StepMs`

## CombatStyleDef

弾・光線・範囲の描画。[CombatVisuals.xml](../../XML/CombatStyleDef/CombatVisuals.xml)

- 直下　`AbilityID`、`AttackID`、`Builtin`、`Color`、`ID`、`Mode`、`SkillID`

## HUDDef

付近の生物の表示数。[Display.xml](../../XML/HUDDef/Display.xml)

- 直下　`ID`、`Nearby`

## OptionDef

MODの設定項目。[Display.xml](../../XML/OptionDef/Display.xml)

本体は空。

## PanelDef

MODの表示欄。[Display.xml](../../XML/PanelDef/Display.xml)

本体は空。

## PlaylistDef

曲目、場面、時刻、条件と優先度。[Bgm.xml](../../XML/PlaylistDef/Bgm.xml)

- 直下　`Combat`、`EndHour`、`ID`、`Priority`、`Scenes`、`StartHour`、`Tracks`
- `Scenes` の中　`li`
- `Tracks` の中　`li`
- `Tracks/li` の中　`File`、`ID`

## AudioRuleDef

音楽のフェード時間。[Bgm.xml](../../XML/AudioRuleDef/Bgm.xml)

- 直下　`FadeMs`、`ID`
