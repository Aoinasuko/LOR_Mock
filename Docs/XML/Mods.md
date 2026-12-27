# サンプルMODと起動設定

[定義一覧](README.md)　｜　[読み込みとパッチ](Loader.md)　｜　[店の設計](ShopDesign.md)　｜　[MODの導入](../Modding.md)

7本のサンプルに、起動設定7件、定義追加24件、翻訳18件、差分3件がある。本体の有効化設定を含めて53ファイル。

各MODの `XML/定義型/` には `Defs` で追加する定義が入る。既存データへの変更は `XML/Patches/` の `DefPatches` にまとめる。`Mod.xml` はMODごとのマニフェストで、定義の読込前に前提・競合・APIの条件を検査する。`Language/` に置いた翻訳とキーは表示のためのデータ。

[ModList.xml](../../Mods/ModList.xml) には有効化・順序・DLL許可を記録する。導入時はサンプルのフォルダだけをコピーし、利用者の設定は残す。DLLが必要な作例は[ビルド手順](../ModHooks.md)に従う。

## Pilgrims　巡礼者の便り

対象の集落に立ち寄って戻る依頼。訪問判定を[DLL](../../SampleMods/Pilgrims/Visit.cs)で実装する。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/Pilgrims/Mod.xml) | 起動設定 | Core 45以上、DLL API 2 |
| [XML/RequestDef/Request.xml](../../SampleMods/Pilgrims/XML/RequestDef/Request.xml) | 定義追加 | `Pilgrims.Visit` |
| [Language/English/XML/RequestDef.xml](../../SampleMods/Pilgrims/Language/English/XML/RequestDef.xml) | 翻訳 | 定義項目1件 |

## RangerTools　山守の道具

山守の斧に伐採条件を持たせ、鍛冶屋の入荷表に追加する。店主からの購入と使用手順は[拡張手順](../ModExtensions.md)を参照。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/RangerTools/Mod.xml) | 起動設定 | Core 45以上、XMLのみ |
| [XML/Patches/ShopDef.xml](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml) | 差分 | `ShopDef / Smith` |
| [XML/ToolDef/Tool.xml](../../SampleMods/RangerTools/XML/ToolDef/Tool.xml) | 定義追加 | `rangerAxe` |

## RiverFair　川開きの祭り

[祭り](../ModSociety.md)で奉納された名剣、漁師組合、祭りの依頼、行商と入荷品を追加する。依頼と需要で同じIDを使っても型で区別できる。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/RiverFair/Mod.xml) | 起動設定 | Core 45以上、XMLのみ |
| [XML/GuildDef/Guild.xml](../../SampleMods/RiverFair/XML/GuildDef/Guild.xml) | 定義追加 | `RiverFair.Anglers` |
| [XML/HistoryEventDef/HistoryEvent.xml](../../SampleMods/RiverFair/XML/HistoryEventDef/HistoryEvent.xml) | 定義追加 | `RiverFair.Sword` |
| [XML/Patches/ShopDef.xml](../../SampleMods/RiverFair/XML/Patches/ShopDef.xml) | 差分 | `ShopDef / Tavern` |
| [XML/RequestDef/Request.xml](../../SampleMods/RiverFair/XML/RequestDef/Request.xml) | 定義追加 | `RiverFair.Bait` |
| [XML/ServiceDef/Service.xml](../../SampleMods/RiverFair/XML/ServiceDef/Service.xml) | 定義追加 | `RiverFair.Knot`、`RiverFair.Tale` |
| [XML/TradeDemandDef/TradeDemand.xml](../../SampleMods/RiverFair/XML/TradeDemandDef/TradeDemand.xml) | 定義追加 | `RiverFair.Bait` |
| [Language/English/XML/GuildDef.xml](../../SampleMods/RiverFair/Language/English/XML/GuildDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/HistoryEventDef.xml](../../SampleMods/RiverFair/Language/English/XML/HistoryEventDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/RequestDef.xml](../../SampleMods/RiverFair/Language/English/XML/RequestDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/ServiceDef.xml](../../SampleMods/RiverFair/Language/English/XML/ServiceDef.xml) | 翻訳 | 定義項目2件 |

## StarLoft　鷹の星見やぐら

星見やぐらに観測台・灯り・タカを配置する。構造物が `FixBuildID` で図面を、図面が `CreatureID` で生物を参照する。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/StarLoft/Mod.xml) | 起動設定 | Core 45以上、XMLのみ |
| [XML/FixBuildDef/FixBuild.xml](../../SampleMods/StarLoft/XML/FixBuildDef/FixBuild.xml) | 定義追加 | `StarLoft.loft` |
| [XML/StructureDef/Structure.xml](../../SampleMods/StarLoft/XML/StructureDef/Structure.xml) | 定義追加 | `StarLoft.watchtower` |

## StoneGrove　石の森の祭壇

[石の森の祭壇](../ModWorld.md)に必要な建築・製法・迷宮の命令を新設し、既存6件への変更を1つのパッチファイルにまとめる。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/StoneGrove/Mod.xml) | 起動設定 | Core 45以上、DLL API 2 |
| [XML/BuildingPlanDef/BuildingPlan.xml](../../SampleMods/StoneGrove/XML/BuildingPlanDef/BuildingPlan.xml) | 定義追加 | `GroveShrine` |
| [XML/GeneratorCommandDef/GeneratorCommand.xml](../../SampleMods/StoneGrove/XML/GeneratorCommandDef/GeneratorCommand.xml) | 定義追加 | `GroveAnnex` |
| [XML/Patches/StoneGrove.xml](../../SampleMods/StoneGrove/XML/Patches/StoneGrove.xml) | 差分 | `BodyPartDef / RightHand`、`LiquidFlowDef / Water`、`MaterialDef / iron`、`PlantDef / healleaf`、`FloorGeneratorDef / gallery`、`WorldTerrainDef / world` |
| [XML/RecipeDef/Recipe.xml](../../SampleMods/StoneGrove/XML/RecipeDef/Recipe.xml) | 定義追加 | `GroveTonic` |
| [Language/English/XML/BuildingPlanDef.xml](../../SampleMods/StoneGrove/Language/English/XML/BuildingPlanDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/RecipeDef.xml](../../SampleMods/StoneGrove/Language/English/XML/RecipeDef.xml) | 翻訳 | 定義項目1件 |

## SunCharm　日だまりのお守り

贈り物を管理する独自型 `SunCharmOfferingDef` を [DLL](../../SampleMods/SunCharm/SunCharm.cs)が登録する。`Configure` に `ModSettings/Interval` を渡す。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/SunCharm/Mod.xml) | 起動設定 | Core 45以上、DLL API 2 |
| [XML/ActionDef/Action.xml](../../SampleMods/SunCharm/XML/ActionDef/Action.xml) | 定義追加 | `SunCharm.Bask` |
| [XML/EffectDef/Effect.xml](../../SampleMods/SunCharm/XML/EffectDef/Effect.xml) | 定義追加 | `SunCharm.Sunlight` |
| [XML/TraitDef/Trait.xml](../../SampleMods/SunCharm/XML/TraitDef/Trait.xml) | 定義追加 | `SunCharm.SunTouched` |
| [XML/SunCharmOfferingDef/SunCharmOffering.xml](../../SampleMods/SunCharm/XML/SunCharmOfferingDef/SunCharmOffering.xml) | 定義追加 | `first` |
| [XML/ToolDef/Tool.xml](../../SampleMods/SunCharm/XML/ToolDef/Tool.xml) | 定義追加 | `sunCharm` |
| [Language/English/Keys/SunCharm.xml](../../SampleMods/SunCharm/Language/English/Keys/SunCharm.xml) | 翻訳 | キー4件 |
| [Language/English/XML/ActionDef.xml](../../SampleMods/SunCharm/Language/English/XML/ActionDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/EffectDef.xml](../../SampleMods/SunCharm/Language/English/XML/EffectDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/TraitDef.xml](../../SampleMods/SunCharm/Language/English/XML/TraitDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/ToolDef.xml](../../SampleMods/SunCharm/Language/English/XML/ToolDef.xml) | 翻訳 | 定義項目1件 |
| [Language/Japanese/Keys/SunCharm.xml](../../SampleMods/SunCharm/Language/Japanese/Keys/SunCharm.xml) | 翻訳 | キー4件 |

## Tidewatch　潮読みの旅

[潮読みの旅](../ModJourney.md)を追加する。物語、初期装備、行動、技能、戦利品、設定、画面を別の型で管理する。

| XML | 用途 | 対象 |
| --- | --- | --- |
| [Mod.xml](../../SampleMods/Tidewatch/Mod.xml) | 起動設定 | Core 45以上、DLL API 2 |
| [XML/ActionDef/Action.xml](../../SampleMods/Tidewatch/XML/ActionDef/Action.xml) | 定義追加 | `Tidewatch.Observe` |
| [XML/LootDropDef/LootDrop.xml](../../SampleMods/Tidewatch/XML/LootDropDef/LootDrop.xml) | 定義追加 | `Tidewatch.Bait` |
| [XML/OptionDef/Option.xml](../../SampleMods/Tidewatch/XML/OptionDef/Option.xml) | 定義追加 | `Tidewatch.Meter` |
| [XML/PanelDef/Panel.xml](../../SampleMods/Tidewatch/XML/PanelDef/Panel.xml) | 定義追加 | `Tidewatch.Status` |
| [XML/ScenarioDef/Scenario.xml](../../SampleMods/Tidewatch/XML/ScenarioDef/Scenario.xml) | 定義追加 | `Tidewatch` |
| [XML/SkillDef/Skill.xml](../../SampleMods/Tidewatch/XML/SkillDef/Skill.xml) | 定義追加 | `tideWatch` |
| [XML/StartingKitDef/StartingKit.xml](../../SampleMods/Tidewatch/XML/StartingKitDef/StartingKit.xml) | 定義追加 | `Tidewatch.Pupil` |
| [Language/English/Keys/Tide.xml](../../SampleMods/Tidewatch/Language/English/Keys/Tide.xml) | 翻訳 | キー10件 |
| [Language/English/XML/ActionDef.xml](../../SampleMods/Tidewatch/Language/English/XML/ActionDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/OptionDef.xml](../../SampleMods/Tidewatch/Language/English/XML/OptionDef.xml) | 翻訳 | 定義項目1件 |
| [Language/English/XML/ScenarioDef.xml](../../SampleMods/Tidewatch/Language/English/XML/ScenarioDef.xml) | 翻訳 | 定義項目1件 |
| [Language/Japanese/Keys/Tide.xml](../../SampleMods/Tidewatch/Language/Japanese/Keys/Tide.xml) | 翻訳 | キー10件 |
