# NPC とモンスターの技

生物の初期値は [CreatureDef](../XML/CreatureDef)、職業の補正は [JobDef](../XML/JobDef/Jobs.xml)、固有技は [AbilityDef](../XML/AbilityDef) で設定する。[固有技能31種の一覧](NewSystems/Abilities.md)。生物を調べて知識が「具体的」に達すると、固有技・呪文・武技の名前が分かる。

## 固有技を持たせる

[生物](../XML/CreatureDef/Creatures.xml)の `Abilities` には、技ごとに `li` を置く。固有技は `AbilityID`、[固定呪文](../XML/FormulaDef/FixedFormulas.xml)は `FormulaID`、[属性攻撃](../XML/ElementAttackDef/Elements.xml)は `AttackID`、[共通効能](SharedEffects.md)は `EffectID` で指定する。

```xml
<Abilities>
  <li><AbilityID>fireBreath</AbilityID></li>
  <li><FormulaID>MagicArrow</FormulaID></li>
</Abilities>
```

[火炎の吐息](../XML/AbilityDef/InnateArts.xml)は親から形状・射程・強度・再使用時間を引き継ぐ。

```xml
<AbilityDef Parents="innateBreath">
  <ID>fireBreath</ID>
  <Label>火炎の吐息</Label>
  <Effect>Damage</Effect>
  <Element>fire</Element>
  <Wound>Burn</Wound>
  <ManualEquipment>head</ManualEquipment>
</AbilityDef>
```

| `Shape` | 対象 | `Radius` | 例 |
|---|---|---|---|
| `Direct`（省略可） | 単体。`<Self>true</Self>` なら自分 | 0 | 死の指、闘志 |
| `Projectile` | 指定した生物と、半径を設定した場合はその周囲 | 0～10 | 針 |
| `Gaze` | 目の合う相手だけに届く矢 | 0 | 石化の視線 |
| `Ray` | 射線上の生物 | 0 | 雷の光線 |
| `Cone` | 前方5マスに広がる | 2 | 火炎の吐息 |
| `Ring` | 自身を除く周囲の生物 | 1～10 | スウォーム |
| `Mist` | 霧の中で行動を終えた生物 | 2 | 吸血の霧 |
| `Burst` | 相手の周囲。`<Self>true</Self>` なら自身を除く自分の周囲 | 1～10 | ― |

- 視線は互いの目が見えるときだけ当たる。MP、再使用時間、強度は各100%。属性攻撃は `ElementAttackDef` に `<Gaze>true</Gaze>` を指定する。
- `WeaponHits` は隣接または円での武器攻撃回数。`ManualEquipment` のある技は[技能書](MartialManuals.md)にもなる。必要装備は `weapon`（近接武器）、`head`（頭防具）、`shield`（盾）から選ぶ。
- `Range` は 1～20 マス。同じ階の見通せる相手を狙う。壁は射線と範囲を遮る。人間並み以上の知性がある生物や仲間は、範囲に自分や味方を巻き込む技を避ける。
- `Attack` は [ElementAttackDef](../XML/ElementAttackDef/Elements.xml) の `ID`。例えば「灼熱の息」`fire2` は火炎属性で、着火や煙などその攻撃の性質を引き継ぐ。`<Magic>true</Magic>` で魔法として扱う。
- `WeaponSkill` に [WeaponDef](../XML/WeaponDef/Weapons.xml) の武器IDを指定すると、その武器技能の威力補正を足し、発動時に技能経験を得る。`Attack` と併用し、`Class` は指定しない。実物の装備は不要。
- `Effect` は [共通効能](SharedEffects.md) の ID。`Element` で属性 ID を指定できる。`Attack` と組み合わせた場合は、属性攻撃を受けて生き残った相手ごとに効能を判定する。`Chance` は発動率 1～100%（省略時 100%）。
- `Power` は基礎強度。固有技の熟練と魔力で増減し、魔法では詠唱強化を加味する。追加効能だけ強度を固定する場合は `EffectPower` を指定する。生物側の初期熟練は `Proficiencies` に `<li><AbilityID>fireBreath</AbilityID><Level>14</Level></li>` のように書く。
- `Cost` は基本消費 MP。`CooldownMin` と `CooldownMax` は再使用までの基本ターン数。どちらも形状で変わる。[生滅のブレス](SharedEffects.md#魂消耗と生滅のブレス)は `<Breath>true</Breath>` で基礎強度 7～11。DLL の `Class` や `<Breath>true</Breath>` は `Direct` で使う。[準備や中断の設定](ModCombat.md)も参照。

射程・消費 MP・再使用までの標準値は [AbilityRuleDef](../XML/AbilityRuleDef/EnemySkills.xml) にまとめている。

## 吸血と命中時の追加呪文

[吸血](../XML/AbilityDef/EnemySkills.xml)（`Vampirism`）は隣の生物に刺し傷を与える。命中すると自分に治癒を発動する。吸血鬼も回復できるよう、治癒の属性は毒にした。

```xml
<Shape>Direct</Shape>
<Range>1</Range>
<Effect>Damage</Effect>
<Element>physical</Element>
<Wound>Puncture</Wound>
<Power>5</Power>
<OnHitEffect>Heal</OnHitEffect>
<OnHitShape>self</OnHitShape>
<OnHitElement>poison</OnHitElement>
<OnHitPower>2</OnHitPower>
```

`AbilityDef` では `Effect` と同じ階層に、固定魔法の `FormulaDef` では対象の `Doses/li` に書く。`OnHitEffect`・`OnHitShape`・`OnHitPower` で効能ID・[形態ID](../XML/SpellShapeDef/SpellShapes.xml)・強度を指定する。`OnHitElement` は属性ID、負傷の `OnHitWound` は傷IDで、どちらも省略できる。追加呪文からさらに別の術は発生しない。

## 樹上の妖精の技

[樹上の住民](UniqueNPC.md#スペクウィングの住民)の技能は、提供されたキャラクター表の `actCombat` に対応する。射程、威力、消費MPは本作での設定。威力は熟練・装備・耐性による補正をかける前の値。

| 技 | 射程 | 基本MP | 効果 |
|---|---:|---:|---|
| 猫の目 | 5 | 4 | 自分と見通せる味方に30ターンの暗視と透明看破を与える。壁、水中、目の欠損による視界制限は残る。 |
| 破呪 | 6 | 4 | 身体の呪いを解き、解いた数だけ対象のマスと隣接8マスの敵に強度2の神聖攻撃を放つ。 |
| 眠りの手 | 1 | 2 | 強度3の睡眠。すでに意識のない相手は狙わない。 |
| 雷の光線 | 8 | 5 | 強度5の電撃が直線上の敵を貫通する。 |
| 雷の矢 | 7 | 3 | 強度6の電撃が指定した1体に当たる。 |
| 雷の瘴気 | 6 | 5 | 強度6の[瘴気](Miasma.md)を付与する。電撃耐性が有効。 |
| 毒の瘴気 | 6 | 5 | 強度6の瘴気を付与する。毒耐性が有効。 |
| 毒の剣 | 1 | 3 | 強度6の毒属性攻撃。剣技能も威力に乗り、毒に侵すことがある。 |

猫の目は仲間なら旅人と仲間たちに、街の住民なら同じ街の友好側に届く。破呪は戦闘中でなくても自分・味方に使う。対象は死の宣告、筋萎縮、熱病、再生封じ、瘴気。装備の呪いと加護は残す。敵にかけた呪いを破呪で砕くと、その敵自身も光の破片を受ける。

複数の敵が並ぶと高い知性を持つ術者は光線を優先する。味方が標的の手前にいれば、標的だけに当たる矢を選べる。水や金属を伝って自分や味方に通電する位置では両方を控える。瘴気は感染中の相手にかけ直さない。

技の用途は『Elin』の[キャラクターの技能欄](https://mazimenigame.com/elin/monsters/fairy_nanasu/)、[魔法図鑑](https://privespa.org/elin/charamahou/mahou.html)、[魔法システムの解説](https://elins-inn.wikiru.jp/?%E9%AD%94%E6%B3%95%E3%82%B7%E3%82%B9%E3%83%86%E3%83%A0=)も参照した。

## 世界史から習得する数

`CreatureDef` や `JobDef` に `<HistoryMagic>2</HistoryMagic>`、`<HistorySkill>1</HistorySkill>` と指定すると、歴史上の呪文を最大2種、技能を最大1種覚える。各項目は0～100で省略時は0。種族と職業の上限を合算し、生成時点の候補から重複なしで抽選する。固有技・固定魔法は別枠。店主は未習得の術も販売できる。

- 呪文は最大 MP で使える術、攻撃・治療の術、地元で生まれた術を順に優先する。実際に使うときもその世界で決まった形状・効能・消費 MP を用いる。NPC は MP 不足時に無理な詠唱をしない。
- 武技は初期装備で使える技と地元の技を優先する。未発見の古代の技能書からは習得しない。視線と霧は武具を必要としない。ほかの技能は対応する武具、装備レベル、耐久、使用可能な手、射程を確認する。武技ごとの再使用時間を持ち、沈黙や MP 切れの間も使える。装備を失うと条件が整うまで使えない。
- 呪文と固有技の熟練は技ごとに、武技の攻撃は使った武器または格闘の技能に加算する。複数の相手を巻き込む固有技でも練習は 1 回分。習得内容と熟練、再使用の時刻は生物ごとに保存する。
