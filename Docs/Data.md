# XMLでデータを編集する

[種類別の目次](XML/README.md)　｜　[一覧とID参照](XML/Lists.md)　｜　[旧ファイル名から探す](XML/Migration.md)　｜　[項目の一覧](XML/Fields.md)　｜　[MODの作り方](Modding.md)

本体は [XML](../XML)、配布版は `CoreData/XML` から読み込む。MODは `Mods/パック名/XML` に同じ構成で置く。型ごとにフォルダを分け、1ファイルには同じ型の定義だけを書く。`ID` は同じ型の中で重複できない。表示名は `Label` に日本語で書き、訳は [言語別の表](Localization.md) に置く。

## 食べ物を追加する

[FoodDef/Foods.xml](../XML/FoodDef/Foods.xml) にある黒麦パンを参考に、たとえば `XML/FoodDef/Oats.xml` を作る。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <FoodDef>
    <ID>oatBread</ID>
    <Label>オーツパン</Label>
    <Weight>120</Weight>
    <Power>32</Power>
    <Price>4</Price>
    <Material>grain</Material>
    <Nutrition>
      <li><Stat>Endurance</Stat><Value>14</Value></li>
      <li><Stat>Dexterity</Stat><Value>6</Value></li>
    </Nutrition>
    <Cooking>
      <Type>Bread</Type>
    </Cooking>
  </FoodDef>
</Defs>
```

`Weight` はグラム、`Power` は食べたときの空腹度回復量、`Price` は基本価格、`Material` は [材質のID](../XML/MaterialDef)。`Nutrition` は食事で得る経験値、`Cooking` は料理でどの食材として使えるかを決める。店に置く場合は [店の入荷品](XML/ShopDesign.md) からこのIDを参照する。

## 武器と防具

[Weapons.xml](../XML/WeaponDef/Weapons.xml) の `sword` と `dagger` は、どちらも `Parents="oneHandedBlade"` で材質候補、必要な手の数、攻撃の系統を受け継ぐ。子で `AttackSetID` を指定し、[攻撃の組み合わせ](../XML/AttackSetDef) を選ぶ。別の武器を作るときは新しいIDと固有の数値を指定する。[Armor.xml](../XML/ArmorDef/Armor.xml) では [装備枠と部位](Equipment.md) も選ぶ。[抽象親と継承の例](XML/Inheritance.md) も参照。

工房の普及品ではコモンを0、レジェンダリーを4とする段階値を使う。装備の基礎性能は原型の `Power`、品質、材質補正の合計で最低1。現物には [アイテムレベル](ItemLevels.md) に応じた攻防と能力の補正が加わる。

| 種類 | 品質または効能の上乗せ |
| --- | --- |
| 普及品の武器 | 段階値 × 2 に0～1を加える |
| 普及品の防具 | 段階値に0～1を加える |
| ユニーク装備 | 武器は−3～13、防具は−3～8を独立に抽選 |
| 薬 | 段階値 × 4 に0～4を加える |
| 魔法書・巻物 | 段階値 × 2 に0～1を加える |

## 薬と魔法

[効能](../XML/EffectDef) に媒体の制限、抽選率、価格を指定する。複数の効能を持つ薬や独自の術は [固定処方の例](ModCombat.md) を参照。基本の薬を武器や矢に塗ったときは [薬の換算表](Arrows.md) から追加攻撃を決める。[ギルド](Guilds.md) と魔法店は術を指定した魔法書や巻物も扱う。歴史が進むと工房や商店に [各地の改良品](Technology.md) が並ぶ。

## 生物と表示記号

- [CreatureDef](../XML/CreatureDef) の `Sex` はランダム・男性・女性・不明から選ぶ。`BodyID` で [体型](../XML/BodyDef) を選ぶ。内臓、翼などは [部位と欠損の仕組み](Anatomy.md) を参照。
- [特殊能力](../XML/TraitDef) と [種族の技能適性](../XML/RaceDef) は生物の初期能力を決める。速度は [役割別の範囲](../XML/RoleSpeedDef) と生物側の設定を使う。
- `IsUnique` を有効にすると自然生成の候補から外れる。出現場所は [固有NPC](UniqueNPC.md) と [指定配置](FixSpawn.md) を参照。
- `Glyph` は空白を除く半角英数字か記号1文字にする。`XmlData.Glyph` が `!` から `~` の範囲を検査する。`&` は `&amp;`、`<` は `&lt;` と書く。地図、一覧、凡例に同じ文字と色を使う。

## 検査と保存

定義の読み込みは `dotnet run --project src -c Release -- --validate-data`、ゲーム中の挙動と画面は `dotnet run --project src -c Release -- --check --preview` で検査する。[読み込み順とエラーの確認](XML/Loader.md) も参照。

生物の能力、品物の性能や生成済みの歴史はセーブに記録される。生成処理の変更を確認するときは新しい世界を作る。保存内容に互換性のない変更を入れたときは [Store.Version](../src/Program.cs) を更新し、旧セーブは残す。
