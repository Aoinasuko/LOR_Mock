# 抽象親と継承

[定義の一覧](Catalog.md)　｜　[一覧とID参照](Lists.md)　｜　[定義の読み込み](Loader.md)　｜　[店と在庫](ShopDesign.md)

## 共通項目を親に置く

[剣と長剣](Equipment.md#武器)は抽象親 `swordBase` から武器技能と攻撃の系統を継承する。ダイス、命中、材質の候補、攻撃の組は原型ごとに指定する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <WeaponDef AbstractID="swordBase">
    <WeaponSkill>sword</WeaponSkill>
    <Style>Blade</Style>
  </WeaponDef>
  <WeaponDef Parents="swordBase">
    <ID>sword</ID>
    <Label>剣</Label>
    <Kana>ソード</Kana>
    <DiceCount>1</DiceCount>
    <DiceSides>10</DiceSides>
    <DiceBonus>0</DiceBonus>
    <Accuracy>20</Accuracy>
    <Price>14</Price>
    <Weight>1250</Weight>
    <AttackSetID>sword</AttackSetID>
    <Materials>
      <li><Group>metal</Group></li>
      <li><Group>stone</Group></li>
      <li><Group>gem</Group></li>
      <li><MaterialID>dragonScale</MaterialID></li>
    </Materials>
  </WeaponDef>
  <WeaponDef Parents="swordBase">
    <ID>longsword</ID>
    <Label>長剣</Label>
    <Kana>ロングソード</Kana>
    <DiceCount>1</DiceCount>
    <DiceSides>12</DiceSides>
    <DiceBonus>0</DiceBonus>
    <Accuracy>20</Accuracy>
    <Price>18</Price>
    <Weight>1800</Weight>
    <AttackSetID>longsword</AttackSetID>
    <Materials>
      <li><Group>metal</Group></li>
      <li><MaterialID>dragonScale</MaterialID></li>
    </Materials>
  </WeaponDef>
</Defs>
```

1. `AbstractID` は共通項目の名前。抽象親に `ID` 要素は付けない。親自体は抽選・生成・保存に入らない。
2. `Parents` は同じ型の抽象親を1件指定する。別ファイルの親や親の親も使える。[店の共通設定](../../XML/ShopDef/General.xml)には `shopBase → marketBase → generalStoreBase` の例がある。
3. 具体定義のIDは `<ID>` に書く。同じ型の中で同一のIDを再登録することはできない。既存定義の値を変えるときは[パッチ](Loader.md)を使う。
4. 子に書かなかった値は親から受け継ぐ。明記した `0` や `false` も有効。`Speed` のような複合項目なら `Min` だけを差し替え、`Max` を親から継承できる。
5. 一覧は指定すれば全置換、空の `<Stock />` は在庫なし。省略すると親の一覧を引き継ぐ。子の編集で親や兄弟の値が変わることはない。

## 分野ごとの例

- [生物](../../XML/CreatureDef/Creatures.xml)では同じ系統の体型や性質を共通化している。攻撃力の数値は `BaseAttack`、攻撃方法は `Attacks/li`。技の参照は `Abilities/li/AbilityID` に書く。
- [固有住民](../../XML/CreatureDef/Uniques.xml)は `fairyResident` から `Role`、`CreatureID`、`Sex` を受け継ぐ。名前、性格、固有技、台詞は1人ずつ設定する。`IsUnique` は各個体に明記している。
- [材質](../../XML/MaterialDef/Materials.xml)では金属の通電、石の割れやすさを共通化。腐食する金属だけに個別で `Corrodes` を指定する。
- [構造物](../../XML/StructureDef/Structures.xml)では17系列から58種の建物を生成する。氷柱の岩窟 `frostVein` は同じ系列の建物とは別の生成器、深さ、バイオームを持つ。
- [通常の塔](../../XML/StructureDef/Structures.xml)の `tower0` と `tower1` は同じ親を持つ。歴史上の事業で天文台が建つときは、[事業の指定](../../XML/LandmarkDef/Structures.xml)によりその建物だけに別の深さ分布を使う。
