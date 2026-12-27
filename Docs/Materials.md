# 材質と耐久

装備品は同じ形でも材質で性能と弱点が変わる。たとえば黒曜石は攻撃倍率130％で、強打や落下で割れる。革は火と腐食に弱い。鑑定してから `I` で品物を選ぶと、材質、補正後の性能、残り耐久、弱点を確認できる。

## 材質を追加する

[MaterialDef](../XML/MaterialDef/Materials.xml) の `Defs` 内に材質を一件ずつ記入する。金は筋力 +1、エメラルドは全身に電撃耐性 +2 を与える。どちらも装備のレベルや希少度によらず、同じ材質なら必ず付く。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <MaterialDef Parents="metalBase">
    <ID>gold</ID>
    <WeightPercent>220</WeightPercent>
    <Label>金</Label>
    <Kana>ゴールド</Kana>
    <AttackPercent>90</AttackPercent>
    <DefensePercent>100</DefensePercent>
    <AccuracyPercent>80</AccuracyPercent>
    <EvasionPercent>65</EvasionPercent>
    <InnateEnchant>statStrength</InnateEnchant>
    <InnateValue>1</InnateValue>
  </MaterialDef>
  <MaterialDef Parents="gemBase">
    <ID>emerald</ID>
    <WeightPercent>95</WeightPercent>
    <Label>エメラルド</Label>
    <Kana>エメラルド</Kana>
    <AttackPercent>120</AttackPercent>
    <DefensePercent>120</DefensePercent>
    <AccuracyPercent>105</AccuracyPercent>
    <EvasionPercent>105</EvasionPercent>
    <InnateEnchant>resistLightning</InnateEnchant>
    <InnateValue>2</InnateValue>
    <Brittle>true</Brittle>
  </MaterialDef>
</Defs>
```

| 項目 | 内容 |
|---|---|
| `ID` | 材質の識別子。ほかの材質との重複、系統名と同じ値、空白は使用不可 |
| `Group` | 下表の系統名 |
| `Label` / `Kana` | 和名とカタカナ表記。装備の名前と組み合わせて「竜鱗の剣」「竜鱗製の剣」「ドラゴンスケイルソード」などを作る |
| `AttackPercent` / `AccuracyPercent` | 武器の威力と命中の倍率（1～1000％）。矢の威力は[矢の計算](Arrows.md)に従う |
| `DefensePercent` / `EvasionPercent` | 防具の防御と回避の倍率（1～1000％） |
| `InnateEnchant` | 全装備に付く [EnchantmentDef](../XML/EnchantmentDef/Enchantments.xml) の ID を一つ指定。耐性は全身に適用する |
| `InnateValue` | 固有効果の加算量（1～20）。標準は1か2。装備には使わない `other` は固有効果を省略できる |
| `WeightPercent` | 基準重量に対する百分率。1 ～ 1000。たとえば 70 は元の重さの 7 割。詳しくは [荷物と速度](Inventory.md) を参照 |
| `Conductive` / `WaterWeak` | 通電する、水損しやすい。省略時は `false`。金属・水などは通電性を持つ。水や紙を使った薬・本・巻物は入水や冷気で変質する |
| `Burns` / `Corrodes` / `Brittle` | 燃える、腐食する、割れる。各項目は `true` または `false`。省略した項目は `false` |

[WeaponDef](../XML/WeaponDef/Weapons.xml) と [ArmorDef](../XML/ArmorDef/Armor.xml) では `Materials` の候補を `li` ごとに1件ずつ書く。系統単位なら `<li><Group>metal</Group></li>`、材質を指定するなら `<li><MaterialID>dragonScale</MaterialID></li>` とする。たとえば剣 `sword` は `metal`・`stone`・`gem` の三系統に加えて、皮革・鱗のうち竜鱗だけを使える。追加した材質は対応する系統の候補に入る。[ItemDef](../XML/ItemDef/Items.xml) などで材質を一つに固定するときは `Material` に材質 ID を指定する。

## 標準データ

全50種。森林のフェイウッドと地下深くのエーテルは特に軽い。[採取場所](Mining.md#深さと地形)を参照。

| 系統 | 材質 |
|---|---|
| 木材 `wood` | サボテン、ヒノキ、白樺、アッシュウッド、オーク、マングローブ、ローズウッド、フェイウッド |
| 布 `cloth` | 麻布、木綿、羊毛、絹、霊布 |
| 皮革・鱗 `hide` | 革、竜鱗 |
| 石 `stone` | 粘板岩、石灰岩、砂岩、軽石、花崗岩、大理石、火打石、玄武岩、黒曜石 |
| 宝石 `gem` | ミカ、クリスタル、アメジスト、ルピナス、オパール、ラピス、エメラルド、ダイアモンド |
| 金属 `metal` | 銅、エーテル、鉄、鋼、銀、金、コバルト、オリハルコン、ミスリル、アダマンタイト |
| その他 `other` | 水、紙、生もの、穀物、蝋、塩、珊瑚、血液 |

### 装備に使う42種の倍率と固有効果

[ミスリル製の鎧の例](Images/EnchantArmor.png)では「知性 +2（うち素材 +1）」と表示する。合計は +2。

各倍率の単位は％。固有効果は[エンチャント](XML/ReferenceIDs.md#enchantmentdef)の共通定義を使い、ランダム付与と同じ効果は合算する。鍛冶の素材選択と鑑定後の詳細で固有効果を確認できる。耐久が0になると固有効果も失う。[武器・防具の原型](XML/Equipment.md)ごとに選べる材質が異なる。

| 材質 | ID | 攻撃 | 防御 | 命中 | 回避 | 重量 | 固有効果 | エンチャントID |
|---|---|---:|---:|---:|---:|---:|---|---|
| サボテン | `cactus` | 90 | 90 | 100 | 110 | 45 | 全体HP +2 | `bonusVitality` |
| ヒノキ | `hinoki` | 90 | 100 | 110 | 110 | 50 | 製薬技能 +1 | `skillAlchemy` |
| 白樺 | `birch` | 100 | 90 | 105 | 105 | 65 | 軽防具技能 +1 | `skillLightArmor` |
| アッシュウッド | `ashwood` | 110 | 110 | 115 | 105 | 78 | 弓技能 +1 | `skillBow` |
| オーク | `oak` | 100 | 110 | 100 | 105 | 80 | 耐久 +1 | `statEndurance` |
| マングローブ | `mangrove` | 100 | 110 | 95 | 105 | 86 | 釣り技能 +1 | `skillFishing` |
| ローズウッド | `rosewood` | 110 | 110 | 105 | 105 | 90 | 魅力 +1 | `statCharisma` |
| フェイウッド | `feywood` | 120 | 110 | 120 | 130 | 30 | 魔法威力 +1 | `bonusMagic` |
| 麻布 | `hemp` | 80 | 90 | 95 | 115 | 35 | 農業技能 +1 | `skillFarming` |
| 木綿 | `cotton` | 80 | 90 | 100 | 120 | 30 | 耐久 +1 | `statEndurance` |
| 羊毛 | `wool` | 80 | 100 | 100 | 110 | 46 | 冷気耐性 +2 | `resistCold` |
| 絹 | `silk` | 90 | 100 | 110 | 130 | 22 | 魅力 +1 | `statCharisma` |
| 霊布 | `spiritCloth` | 100 | 110 | 115 | 140 | 20 | 魔法耐性 +1 | `resistMagic` |
| 革 | `leather` | 90 | 100 | 105 | 110 | 70 | 器用 +1 | `statDexterity` |
| 竜鱗 | `dragonScale` | 120 | 130 | 105 | 115 | 70 | 火炎耐性 +2 | `resistFire` |
| 粘板岩 | `slate` | 90 | 100 | 90 | 90 | 125 | 採掘技能 +1 | `skillMining` |
| 石灰岩 | `limestone` | 100 | 100 | 95 | 95 | 110 | 毒耐性 +1 | `resistPoison` |
| 砂岩 | `sandstone` | 100 | 100 | 95 | 95 | 115 | 火炎耐性 +1 | `resistFire` |
| 軽石 | `pumice` | 90 | 100 | 110 | 120 | 45 | 回避技能 +1 | `skillEvasion` |
| 花崗岩 | `granite` | 110 | 120 | 85 | 80 | 150 | 全体防御 +1 | `bonusDefense` |
| 大理石 | `marble` | 110 | 110 | 90 | 85 | 145 | 神聖耐性 +1 | `resistHoly` |
| 火打石 | `flint` | 120 | 100 | 110 | 90 | 120 | 物理ダイス面数 +1 | `bonusDiceSides` |
| 玄武岩 | `basalt` | 110 | 120 | 85 | 80 | 155 | 火炎耐性 +2 | `resistFire` |
| 黒曜石 | `obsidian` | 130 | 100 | 110 | 95 | 115 | 物理ダイス面数 +2 | `bonusDiceSides` |
| ミカ | `mica` | 100 | 100 | 105 | 115 | 52 | 電撃耐性 +1 | `resistLightning` |
| クリスタル | `quartz` | 110 | 110 | 100 | 100 | 110 | 最大MP +2 | `bonusMana` |
| アメジスト | `amethyst` | 120 | 110 | 105 | 100 | 105 | 精神耐性 +2 | `resistMental` |
| ルピナス | `lupinus` | 120 | 110 | 110 | 100 | 100 | 神聖耐性 +2 | `resistHoly` |
| オパール | `opal` | 110 | 110 | 110 | 110 | 90 | 混沌耐性 +2 | `resistChaos` |
| ラピス | `lapis` | 110 | 120 | 100 | 95 | 110 | 冷気耐性 +2 | `resistCold` |
| エメラルド | `emerald` | 120 | 120 | 105 | 105 | 95 | 電撃耐性 +2 | `resistLightning` |
| ダイアモンド | `diamond` | 130 | 130 | 115 | 95 | 125 | 物理耐性 +1 | `resistPhysical` |
| 銅 | `copper` | 90 | 100 | 95 | 85 | 145 | 武器鍛冶技能 +1 | `skillWeaponSmith` |
| エーテル | `ether` | 130 | 110 | 125 | 135 | 38 | 最大MP +2 | `bonusMana` |
| 鉄 | `iron` | 100 | 110 | 100 | 95 | 125 | 耐久 +1 | `statEndurance` |
| 鋼 | `steel` | 110 | 110 | 105 | 95 | 120 | 筋力 +1 | `statStrength` |
| 銀 | `silver` | 110 | 100 | 100 | 85 | 155 | 神聖耐性 +2 | `resistHoly` |
| 金 | `gold` | 90 | 100 | 80 | 65 | 220 | 筋力 +1 | `statStrength` |
| コバルト | `cobalt` | 110 | 120 | 105 | 90 | 130 | 冷気耐性 +1 | `resistCold` |
| オリハルコン | `orichalcum` | 130 | 120 | 105 | 90 | 135 | 魔法威力 +2 | `bonusMagic` |
| ミスリル | `mithril` | 120 | 120 | 120 | 120 | 65 | 知力 +1 | `statIntellect` |
| アダマンタイト | `adamant` | 120 | 130 | 95 | 80 | 145 | 全体防御 +2 | `bonusDefense` |

## 装備の損傷

武器と防具の耐久は 100 から始まる。装備中に下表の原因に遭うと、その性質を持つ品だけが損傷する。唯一品は属性の影響で壊れたり変質したりしない。耐久が 0 になると攻撃・防御の効果が消える。破損品は手元に残り、外すと再装備できない。一部の唯一品が持つ鍛冶神の祝福で、装備中の最も傷んだ品を修復できる。

| 性質 | 原因 | 耐性を加味する前の耐久の減少量 |
|---|---|---|
| 燃える | 火矢、灼熱の息、溶岩 | 火矢は威力の 2 倍。息は 18 ～ 30。[溶岩](Lava.md)は鞄の中を含むすべての可燃物に毎ターン基本 20 |
| 腐食する | 革を蝕む霧、腐炎 | 霧は 35、腐炎は 20。金属などでも `<Corrodes>true</Corrodes>` なら腐食する |
| 割れる | 物理攻撃の衝撃 | 命中時に20％の確率で、攻撃側の武器と命中部位を覆う防具（なければ盾）に各8 |
| 割れる | 地響き、落下 | 地響きは 12 ～ 24。落下は胴への基本ダメージの 4 倍。飛行で衝撃を免れる場合は 0 |
| 宝石の破砕 | 電撃 | 攻撃の種類に応じて 45 または 60 |
| 耐水でない武具 | 入水、冷気による水損 | 入水時に一度だけ5。冷気の水損も基本5で耐性の影響を受ける。どちらも油で防げる |

全身の耐性と装備ごとの耐性は属性による損傷量にも影響する。守護の術が効いている間は所持品や装備も守られる。手荷物のうち可燃物や宝石類は属性の効果で失われることがある。[水濡れ](WaterExposure.md)で薬は水に、本・巻物は白紙になる。耐水鞄や油を塗った鞄にしまうと中身を守れる。
