# 一覧とID参照の書き方

[編集ガイド](README.md)　｜　[日本語名からIDを探す](ReferenceIDs.md)　｜　[型別の項目](Fields.md)　｜　[継承](Inheritance.md)　｜　[MODのパッチ](Loader.md)

## 単純な一覧

一覧は1件につき `li` を一つ書く。1件だけでも同じ形。次の例は [ニンフの生態](../../XML/EcologyDef/Ecology.xml) の一部で、相手の種族は [RaceDef](../../XML/RaceDef/Races.xml) の `ID` を使う。

```xml
<Partners>
  <li>human</li>
  <li>elf</li>
</Partners>
```

`human` は人間、`elf` はエルフ。大文字と小文字を区別する。表示名は各定義の `Label`、英訳は翻訳表の `name` に書く。参照先を検索するときは対象の型のフォルダで `<ID>human</ID>` のように探す。

名付けの候補や生成文のように、書かれた語そのものを使う一覧には語句を書く。たとえば [神の名前](../../XML/FaithDef/Faiths.xml) は `<Names><li>アグリオス</li><li>ログナ</li></Names>`。表示用の文、地形図、単一の数値・真偽値は一つの値のまま扱う。

## 1件が複数の値を持つ場合

各 `li` の中に項目を書く。次は [リザナギア](../../XML/CreatureDef/Uniques.xml) の通常攻撃。`MethodID` は [AttackMethodDef](../../XML/AttackMethodDef/AttackMethods.xml) を参照し、`PartID` に必要部位、`Power` に威力、`Weight` に使用する重みを書く。

```xml
<Attacks>
  <li><MethodID>gore</MethodID><PartID>Head</PartID><Power>11</Power><Weight>30</Weight></li>
  <li><MethodID>kick</MethodID><PartID>Rear</PartID><Power>10</Power><Weight>30</Weight></li>
  <li><MethodID>wingSlash</MethodID><PartID>Wing</PartID><Power>9</Power><Weight>40</Weight></li>
</Attacks>
```

生滅のブレスは `<Skill><AbilityID>soulBurnBreath</AbilityID></Skill>` から [固有技](../../XML/AbilityDef) を参照する。その技は [効能](../../XML/EffectDef) の `SoulBurn` を使う。複数の固有技を持たせるときは `Abilities/li` ごとに `AbilityID`、`AttackID`、`EffectID` などを一つ指定する。

```xml
<Affinity>
  <li><ElementID>fire</ElementID><Value>7</Value></li>
  <li><ElementID>holy</ElementID><Value>5</Value></li>
</Affinity>
```

```xml
<Proficiencies>
  <li><SkillID>unarmed</SkillID><Level>24</Level></li>
  <li><SkillID>evasion</SkillID><Level>18</Level></li>
  <li><AbilityID>soulBurnBreath</AbilityID><Level>24</Level></li>
</Proficiencies>
```

## 主な参照元と参照先

| 設定する項目 | 参照先と指定例 |
| --- | --- |
| `CreatureDef/Lineage`、`SpawnHalf/li/RaceID`、`EcologyDef/Partners/li` | [種族](../../XML/RaceDef) の `elf` など。ハーフの候補は同じ行の `Chance` に確率を指定 |
| `StructureDef/Guards/li`、食用外の `FoodSourceDef/Names/li` | [生物](../../XML/CreatureDef) の `goblinScout`、`slime` など |
| `CreatureDef/Traits/li`、`RaceDef/Traits/li` | [フィート](ReferenceIDs.md#traitdef) の `Toughness1` など |
| `RaceDef/Aptitudes/li/Skill`、`FaithDef/Skills/li/ID` | [技能](../../XML/SkillDef) の `theft`、`sword`、`heal` など。技能の種類は参照先が持つ |
| `EffectDef/Element`、`Affinity/li/ElementID` | [属性](../../XML/ElementDef) の `fire`、`cold` など |
| `AbilityDef/Attack`、`CreatureDef/ArrowAttack` | [属性攻撃](../../XML/ElementAttackDef) のID。属性と攻撃は別の型 |
| `AlchemyRuleDef/Spells/li`、`Potions/li`、`FormulaDef/Shape` | [形態](../../XML/SpellShapeDef) の `beam`、`mist` など |
| `PlantDef/Exposure/Method`、`FormulaDef/Doses/li/Method` | [発生手段](../../XML/ExposurePathDef) の `thorn`、`spores` など |
| `CatchTableDef/FishList/li/FishID` | [魚種](../../XML/FoodSourceDef) の `Names/li/ID`。例は `flyingFish`。日本語名は同じ行の `Label` |
| `ShopDef/Stock/li/ItemID` | [商品と入荷](ShopDesign.md) を参照。`li/ID` は入荷行のID、`ItemID` は商品の原型ID |
| `RecipeDef/Parts/li` | `ID` と `Count` を指定。代替できる材料は `<Choices><li>flower</li><li>herb</li></Choices>` と `Count` を同じ行に置く |

定義を参照しない分類には、該当する値をそのまま指定する。例として `Stat` の `Strength`、`Sex` の `Female`、`SpellShapeDef/Form` の `Beam` がある。

## 継承とMOD

- 親から一覧を引き継ぐには項目ごと省略する。子で一覧を指定すると丸ごと置き換わる。空にできる項目は `<Stock />` のように書ける。
- `Append` は対象に直接書かれた一覧の末尾へ `li` を追加する。[入荷品の追加例](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml) を参照。継承後の値を見るときは `ModApi.ReadDefinitions` を使う。
- DLLの受け取る要素も同じ書式。例えば `row.Element("Partners")?.Elements("li").Select(e => e.Value)` で種族IDを順に取得できる。
- `Defs` 直下の定義は型名を維持する。翻訳キーや個別の定義訳は [言語データ](Language.md) を参照する。
