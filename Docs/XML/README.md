# XML定義の編集ガイド

ゲームの定義は [XML](../../XML) の下に型ごとに置く。たとえば動物を増やすときは [CreatureDef/Animals.xml](../../XML/CreatureDef/Animals.xml) を開く。同じフォルダに自分のXMLファイルを足すこともできる。

## どこを開くか

| 目的 | 参照先 |
| --- | --- |
| 定義の種類と役割を探す | [本体130種類と全144ファイル](Catalog.md) |
| 種族や技能の日本語名からIDを探す | [14種類の参照先と666件のID](ReferenceIDs.md) |
| 以前のファイル名から探す | [旧76ファイルと現在の編集先](Migration.md) |
| 子要素や一覧の書き方を調べる | [一覧とID参照](Lists.md)・[現在使っている項目](Fields.md)・[抽象親と継承](Inheritance.md) |
| 商品・営業時間・入荷日を変える | [ShopDef の編集](ShopDesign.md) |
| 種族・生物のフィートを変える | [フィートの定義](Fields.md#traitdef)・[種族と生物への割当](../NewSystems/TraitAssignments.md) |
| 固有個体を配置する | [固有NPC](../UniqueNPC.md)・[図面の指定配置](../FixSpawn.md) |
| 本体を変更せずMODで追加・修正する | [定義の読み込みとパッチ](Loader.md)・[サンプルMOD](Mods.md) |
| 表示名や文章を訳す | [言語データ一覧](Language.md)・[翻訳の手順](../Localization.md) |

[英語IDと表示名の対応表](EnglishIDs.md)　｜　[未使用処理の調査](../UnusedCode.md)

本体は具体定義3,092件と抽象親71件を持ち、524件が親を参照する。配布版の読み込み先は `CoreData/XML/`。名前・説明の既定値は日本語。言語データ、マニフェスト、MODの有効化設定は専用の形式で扱う。

## 生物の分け方

| ファイル | 具体定義 | 用途 |
| --- | ---: | --- |
| [Animals.xml](../../XML/CreatureDef/Animals.xml) | 38 | 野生動物。生息域を `Biomes`、速度を `Speed` で指定する |
| [Humans.xml](../../XML/CreatureDef/Humans.xml) | 9 | プレイヤーや一般住民の生物原型6種、盗賊3種。選択可否や種族の適性は [RaceDef](../../XML/RaceDef/Races.xml) を参照 |
| [Creatures.xml](../../XML/CreatureDef/Creatures.xml) | 82 | モンスター79種と悪魔・巨人・幻獣の生成用原型 |
| [Uniques.xml](../../XML/CreatureDef/Uniques.xml) | 4 | ナナス、ライナ、ポイナ、リザナギア |

`<IsUnique>true</IsUnique>` の個体は通常の出現抽選に入らない。固定図面で配置した住民や生物、住処で生成したリザナギアは、登場済みのIDを世界ごとに記録する。固有かどうかはファイル名に依存しない。リザナギアの生物IDは `resanagia`、種族IDは `deathlessDragon`。

## 一緒に編集する設定

| 変更したい内容 | 編集先 |
| --- | --- |
| 店と商品・作業台の入荷、塔の魔術師、営業時間 | [ShopDef](../../XML/ShopDef) の `Stock` や `Generators` など。店の場所は [FixBuildDef](../../XML/FixBuildDef/FixBuild.xml) から `ShopID` で参照 |
| 祭壇と出現率、床の支持距離 | [BuildingPlanDef](../../XML/BuildingPlanDef/Furniture.xml)。`faithAltar` は [信仰用の祭壇](../Altars.md)、`altar` は防護効果を持つ古竜の守護祭壇 |
| ゲーム開始時の選択 | [GameDefaultsDef](../../XML/GameDefaultsDef/Defaults.xml) でシナリオ・難易度・初期装備のIDを設定 |
| 世界の形、バイオーム区画幅、地層の幅 | [WorldTerrainDef](../../XML/WorldTerrainDef/WorldTerrain.xml) |
| 遺物の初期数と古代・汎用・信仰由来の抽選率 | [RelicRuleDef](../../XML/RelicRuleDef/Relics.xml)。来歴本文は [RelicOriginDef](../../XML/RelicOriginDef) に分冊 |
| 魔術師ギルドの選書数・予約上限 | [GuildDef](../../XML/GuildDef/Guilds.xml) の `mages` にある `Stock` と `ReservationLimit`。呪文は[開設時の歴史から抽選](../Guilds.md) |
| 道具の使用条件、食べ物の料理用途、固定植物の接触効果 | [ToolDef](../../XML/ToolDef/Tools.xml) の `UseRule`、[FoodDef](../../XML/FoodDef/Foods.xml) の `Cooking`、[PlantDef](../../XML/PlantDef/Plants.xml) の `Exposure` |
| レアリティの色と付与数、施設の色と出現率 | [RarityDef](../../XML/RarityDef/Display.xml) の `Enchantments`、[FacilityDef](../../XML/FacilityDef/Display.xml) の `Availability` |
| 効能と価格、致命性、出現媒体 | [EffectDef](../../XML/EffectDef) で共通49種と専用196種を管理。価格は `Prices/li` で発生源と形態を指定 |
| 種族初期値と技能適性 | [RaceDef](../../XML/RaceDef/Races.xml) の `Aptitudes`。技能そのものは [SkillDef](../../XML/SkillDef/Skills.xml) |

分類をまたぐ同名のIDもある。たとえば調理済みの魚は `FoodDef`、材料の鮮魚は `IngredientDef` の `fish`。IDの一意性は型の中で検査し、複数型が同じ品物一覧へ入る場合はその一覧でも検査する。
