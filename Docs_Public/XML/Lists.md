# 一覧とID参照の書き方

[編集ガイド](README.md)　｜　[日本語名からIDを探す](ReferenceIDs.md)　｜　[型別の項目](Fields.md)　｜　[継承](Inheritance.md)　｜　[MODのパッチ](Loader.md)

## 単純な一覧

一覧は1件につき `li` を一つ書く。1件だけでも同じ形。次の例は [ニンフの生態](../../XML/EcologyDef/Ecology.xml) の一部で、相手の種族は [RaceDef](../../XML/RaceDef/Races.xml) の `ID` を使う。

```xml
<Partners>
  <li>Human</li>
  <li>Elf</li>
</Partners>
```

`Human` は人間、`Elf` はエルフ。大文字と小文字を区別する。表示名は各定義の `Label`、英訳は翻訳表の `name` に書く。参照先を検索するときは対象の型のフォルダで `<ID>Human</ID>` のように探す。

名付けの候補や生成文のように、書かれた語そのものを使う一覧には語句を書く。たとえば [神の名前](../../XML/FaithDef/Faiths.xml) は `<Names><li>アグリオス</li><li>ログナ</li></Names>`。表示用の文、地形図、単一の数値・真偽値は一つの値のまま扱う。

## 1件が複数の値を持つ場合

各 `li` の中に項目を書く。次は [リザナギア](../../XML/NPCDef/Uniques.xml) の通常攻撃。`MethodID` は [AttackMethodDef](../../XML/AttackMethodDef/AttackMethods.xml) を参照し、`PartID` に必要部位、`Power` に威力、`Weight` に使用する重みを書く。

```xml
<Attacks>
  <li><MethodID>Gore</MethodID><PartID>Head</PartID><Power>11</Power><Weight>30</Weight></li>
  <li><MethodID>Kick</MethodID><PartID>Rear</PartID><Power>10</Power><Weight>30</Weight></li>
  <li><MethodID>WingSlash</MethodID><PartID>Wing</PartID><Power>9</Power><Weight>40</Weight></li>
</Attacks>
```

生滅のブレスは `<Skill><ActionID>SoulBurnBreath</ActionID></Skill>` で [ActionDef](../../XML/ActionDef/EnemySkills.xml) を参照する。技の `Ability` コンポーネントに [効能](../../XML/EffectDef) の `SoulBurn` や威力、再使用までの時間を設定する。

複数の行動を使う場合は `Abilities/li` に1件ずつ書く。次は [ライナ](../../XML/NPCDef/Uniques.xml) の例。[電撃の矢の魔法書](../../XML/ItemDef/Spellbooks.xml) も同じ [LightningArrow](../../XML/ActionDef/FixedFormulas.xml) を参照する。

```xml
<Abilities>
  <li><ActionID>LightningBolt</ActionID></li>
  <li><ActionID>LightningArrow</ActionID></li>
  <li><ActionID>LightningMiasma</ActionID></li>
</Abilities>
```

[技能](../../XML/SkillDef/Skills.xml) と技の初期レベルは種類ごとに `SkillID` または `ActionID` を選ぶ。次はリザナギアの設定。

```xml
<Proficiencies>
  <li><SkillID>Unarmed</SkillID><Level>24</Level></li>
  <li><SkillID>Evasion</SkillID><Level>18</Level></li>
  <li><SkillID>Detection</SkillID><Level>18</Level></li>
  <li><ActionID>SoulBurnBreath</ActionID><Level>24</Level></li>
</Proficiencies>
```

属性別の耐性は、`NPCDef` 内の `ElementDef` で [属性ID](../../XML/ElementDef/Elements.xml) を項目名にする。

```xml
<ElementDef>
  <Fire>7</Fire>
  <Cold>13</Cold>
</ElementDef>
```

## 主な参照元と参照先

表の「内」は `Components/li` で `Class` を指定したコンポーネントの中を表す。

| 設定する項目 | 参照先と指定例 |
| --- | --- |
| `NPCDef/Lineage`、`MixedRaces/li/RaceID`、`EcologyDef/Partners/li` | [種族](../../XML/RaceDef) の `Elf` など。ハーフの候補は同じ行の `Chance` に確率を指定 |
| `StructureDef/Guards/li` | [生物](../../XML/NPCDef/Creatures.xml) の `Goblin`、`GoblinWarrior` など |
| `NPCDef/Traits/li`、`RaceDef/Traits/li` | [フィート](../../XML/TraitDef/Traits.xml) の `Toughness1` など |
| `NPCDef/AITreeID`、`ProfessionDef/AITreeID` | [行動ツリー](NPCAI.md) の `Standard` など |
| `RaceDef/Aptitudes/li/Skill`、`FaithDef/Skills/li/ID` | [技能](../../XML/SkillDef) の `Sword`、`Heal` など |
| `EffectDef/Element`、`NPCDef/ArrowAttack` | [属性と属性攻撃](../../XML/ElementDef) を定義。属性は `Fire` や `Cold`、矢には `ElementAttack` を持つ `Poison` など |
| `ActionDef/Shape`、`ActionGenDef` の `AlchemyRule` 内の `Spells/li` と `Potions/li` | [形態](../../XML/ActionShapeDef/SpellShapes.xml) の `Beam`、`Mist` など |
| `PlantDef/Exposure/Method` | [発生手段](../../XML/ActionShapeDef/Reactions.xml) の `ExposurePathThorn`、`ExposurePathSpores` など |
| [ItemGenDef](../../XML/ItemGenDef/Fishing.xml) の `CatchTable` 内の `FishEntries/li/FishID` | [魚種](../../XML/ItemGenDef/Cooking.xml) の `FoodSource` 内の `Names/li/ID`。例は `FlyingFish`。日本語名は同じ行の `Label` |
| `ShopDef/StockEntries/li/ItemID` | [商品と入荷](ShopDesign.md) を参照。`li/ID` は入荷行のID、`ItemID` は品物の原型ID |
| `RecipeDef/Parts/li` | `ID` と `Count` を指定。代替できる材料は `<Choices><li>Flower</li><li>MedicinalHerb</li></Choices>` と `Count` を同じ行に置く |

分類には定められた値をそのまま指定する。例として `Stat` の `Strength`、`Sex` の `Female`、`ActionShapeDef/Form` の `Beam` がある。

## 継承とMOD

- 親から一覧を引き継ぐには項目ごと省略する。通常の一覧は、子で指定すると丸ごと置き換わる。`Components` は同じ `ID` の行を引き継ぎ、子の項目だけを上書きする。空にできる項目は `<StockEntries />` のように書ける。
- `Append` は対象に直接書かれた一覧の末尾へ `li` を追加する。[入荷品の追加例](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml) を参照。継承後の値を見るときは `ModApi.ReadDefinitions` を使う。
- DLLの受け取る要素も同じ書式。例えば `row.Element("Partners")?.Elements("li").Select(e => e.Value)` で種族IDを順に取得できる。
- `Defs` 直下の定義は型名を維持する。翻訳キーや個別の定義訳は [言語データ](Language.md) を参照する。
