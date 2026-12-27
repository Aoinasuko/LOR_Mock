# サンプルMODと起動設定

[定義一覧](README.md)　｜　[読込順とパッチ](Loader.md)　｜　[コンポーネント](Components.md)　｜　[MODの導入](../Modding.md)

[SampleMods](../../SampleMods) には、XMLだけで使える3本とDLLを含む4本がある。各フォルダの `Mod.xml` で本体の最低版を指定し、DLLを使う例は API 2 を指定している。

| サンプル | 内容 | 必要なもの |
| --- | --- | --- |
| [RangerTools](../../SampleMods/RangerTools) | 伐採斧の追加と鍛冶屋への入荷 | XML |
| [RiverFair](../../SampleMods/RiverFair) | 漁師組合、祭りの依頼、奉納剣、商品の流通 | XML |
| [StarLoft](../../SampleMods/StarLoft) | タカのいる2階建ての星見やぐら | XML |
| [Pilgrims](../../SampleMods/Pilgrims) | 別の集落を訪ねて戻る依頼 | XML・DLL |
| [StoneGrove](../../SampleMods/StoneGrove) | 祭壇、秘薬、地形や液体などの処理 | XML・DLL |
| [SunCharm](../../SampleMods/SunCharm) | 贈り物、使用時の効能とフィート、行動の追加 | XML・DLL |
| [Tidewatch](../../SampleMods/Tidewatch) | シナリオ、旅支度、戦利品、技能、右欄の表示 | XML・DLL |

## 導入する

XMLだけなら [SampleMods](../../SampleMods) 内のサンプルのフォルダを `Mods` にコピーする。DLLを含む場合は、リポジトリ直下で本体と対象のサンプルを順にビルドする。次は SunCharm の例。

```powershell
dotnet build src -c Release
dotnet build SampleMods/SunCharm -c Release -o Mods/SunCharm
```

ソースから遊ぶ場合はこのまま `dotnet run --project src -c Release` で起動する。配布版で試す場合は [DLL の導入手順](../ModHooks.md) を参照。

出力先に `Mod.xml`、`XML`、`Language`、`Assemblies/SunCharm.dll` がそろう。タイトルの **MOD一覧** で内容を確認して有効にし、信頼できるDLLだけを許可して再起動する。有効化・順序・DLL許可は利用者の [ModList.xml](../../Mods/ModList.xml) に保存する。

## 各サンプルの見どころ

### RangerTools

[ItemDef](../../SampleMods/RangerTools/XML/ItemDef/Tool.xml) の `Tool` に伐採条件と耐久消費を設定した。[差分](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml) が `ShopDef / Smith` の `StockEntries` に `RangerAxe` を1本追加する。

### RiverFair

[漁師組合](../../SampleMods/RiverFair/XML/GuildDef/Guild.xml) で使える [サービス](../../SampleMods/RiverFair/XML/ServiceDef/Service.xml) と、[祭りの奉納剣](../../SampleMods/RiverFair/XML/HistoryEventDef/HistoryEvent.xml) を定義する。[依頼](../../SampleMods/RiverFair/XML/QuestDef/Request.xml) と [交易の需要](../../SampleMods/RiverFair/XML/ShopDef/TradeDemand.xml) は同じ `RiverFairBait` を別の型で使い、[酒場の入荷表](../../SampleMods/RiverFair/XML/Patches/ShopDef.xml) に釣り餌を追加する。

### StarLoft

[StructureDef](../../SampleMods/StarLoft/XML/StructureDef/Structure.xml) の `FixBuildID` から [StructurePartsDef](../../SampleMods/StarLoft/XML/StructurePartsDef/FixBuild.xml) の `StarLoftLoft` を参照する。`FixBuild` コンポーネントで図面、階段、観測台、灯り、タカの位置を指定する。

### Pilgrims

[QuestDef](../../SampleMods/Pilgrims/XML/QuestDef/Request.xml) で依頼の説明と報酬を設定し、[Pilgrims.Visit](../../SampleMods/Pilgrims/Visit.cs) が目的地を選んで到着を判定する。進捗は依頼ごとに保持する。

### StoneGrove

[祭壇](../../SampleMods/StoneGrove/XML/ItemDef/BuildingPlan.xml)、[秘薬の製法](../../SampleMods/StoneGrove/XML/RecipeDef/Recipe.xml)、[迷宮の生成命令](../../SampleMods/StoneGrove/XML/StructurePartsDef/GeneratorCommand.xml) を追加する。[差分](../../SampleMods/StoneGrove/XML/Patches/StoneGrove.xml) が右手、水、鉄、薬草、回廊、世界地形に [DLL](../../SampleMods/StoneGrove/Grove.cs) の処理や設定値を適用する。

### SunCharm

[独自の定義](../../SampleMods/SunCharm/XML/SunCharmOfferingDef/SunCharmOffering.xml) を [DLL](../../SampleMods/SunCharm/SunCharm.cs) で登録し、冒険開始時の贈り物を選ぶ。[お守り](../../SampleMods/SunCharm/XML/ItemDef/Tool.xml) は2つの処理を組み合わせる。

1. `Tool` の `Handler` が [陽光の恵み](../../SampleMods/SunCharm/XML/EffectDef/Effect.xml) を発動する。
2. `SunCharm.LearnTrait` が `ItemUsed` を受け取り、使用者に [日向の魔力](../../SampleMods/SunCharm/XML/TraitDef/Trait.xml) を付与する。プレイヤーが初めて習得したときだけメッセージを出す。

`GameComponent.Configure` で読むのは次の行。フィートを変えるときは `TraitID` を指定し直す。

```xml
<li>
  <ID>LearnSunTouched</ID>
  <Class>SunCharm.LearnTrait</Class>
  <TraitID>SunCharmSunTouched</TraitID>
  <MessageKey>SunCharm.Learn</MessageKey>
</li>
```

フィート習得後に使える [日光浴](../../SampleMods/SunCharm/XML/CommandDef/Action.xml) は `CommandDef` で定義する。

### Tidewatch

[シナリオ](../../SampleMods/Tidewatch/XML/ScenarioDef/Scenario.xml) と [旅支度](../../SampleMods/Tidewatch/XML/ScenarioDef/StartingKit.xml) はどちらも `ScenarioDef` を使う。旅支度は `StartingKit` コンポーネントで対象のシナリオ、装備、技能などを指定する。[戦利品](../../SampleMods/Tidewatch/XML/ItemGenDef/LootDrop.xml) は `ItemGenDef` の `LootDrop` にまとめた。

[行動](../../SampleMods/Tidewatch/XML/CommandDef/Action.xml) で [潮読みの技能](../../SampleMods/Tidewatch/XML/SkillDef/Skill.xml) を鍛え、[設定](../../SampleMods/Tidewatch/XML/Settings/Game.xml) で右欄の表示を切り替える。候補の選別、達成時の処理、表示内容は [DLL](../../SampleMods/Tidewatch/Tidewatch.cs) が担当する。
