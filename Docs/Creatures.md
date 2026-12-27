# 生物と部位の XML 定義

[CreatureDef](../XML/CreatureDef) の定義は4ファイルに分かれる。同じ型を追加するときは `XML/CreatureDef/` に好みの名前でXMLを置き、`<Defs>` 直下に `<CreatureDef>` を並べる。抽象親は `AbstractID`、親の参照は `Parents`、具体的な定義の識別子は `<ID>` に書く。

| ファイル | 収録内容 |
| --- | --- |
| [Animals.xml](../XML/CreatureDef/Animals.xml) | 動物38種。複数の生息域を `Biomes/li` で指定 |
| [Humans.xml](../XML/CreatureDef/Humans.xml) | 旅人と住民の原型6種と盗賊3種。[職業](../XML/JobDef/Jobs.xml)の補正を別途適用 |
| [Creatures.xml](../XML/CreatureDef/Creatures.xml) | 通常敵79種と、悪魔・巨人・幻獣の原型3種 |
| [Uniques.xml](../XML/CreatureDef/Uniques.xml) | [固有NPC](UniqueNPC.md)4体。`IsUnique` により自然抽選から除外 |

`Speed` の `Min` と `Max` にはその種の速度を指定する。省略時は[役割別の速度](../XML/RoleSpeedDef/Roles.xml)を使う。生物の体型は[BodyDef](../XML/BodyDef/Bodies.xml)を参照する。開発中は編集後にビルドして起動する。配布版では実行ファイルの下の `CoreData/XML` フォルダのファイルを編集し、ゲームを再起動する。いずれも UTF-8 で保存する。

設定は個体を作るときに読み取る。すでに存在する個体の種族、能力、負傷、体型はセーブに記録される。編集した設定で全種を生成し直すには新しい世界を作る。

生物ごとの `Wits` は[賢さと道具の使い方](Tactics.md)、`Vitality` は[全体HPと気絶の有無](Vitality.md)を指定する。スライムとリザナギアはどちらも `Vitality` が `false`。`Wits` はスライムが「無し」、リザナギアが「高い」。幻獣・悪魔・巨人の全体HPの抽選率は [CreatureMutationDef](../XML/CreatureMutationDef/Mutations.xml) に設定する。

## 狼の例

[Animals.xml](../XML/CreatureDef/Animals.xml) の `wolf` から生息域と群れの設定を抜粋した。`wildAnimal` の共通設定を受け継ぎ、森林と草原に小さな群れを作る。

```xml
<CreatureDef Parents="wildAnimal">
  <ID>wolf</ID>
  <Label>狼</Label>
  <Lineage>wolf</Lineage>
  <Glyph>d</Glyph>
  <BodyID>quadruped</BodyID>
  <Biomes>
    <li>Grass</li>
    <li>Forest</li>
  </Biomes>
  <Traits>
    <li>IsWildlife</li>
    <li>SmallPack</li>
  </Traits>
</CreatureDef>
```

## 体型を定義する

[不死の骸](Traits.md)を付けると、頭を失ったときだけ死亡する。スケルトンの戦士には、武装できて内臓を持たない `armedUndead` を使っている。

標準の 34 体型は、感覚器や内臓も含めて構成が異なる。たとえば人間は 25 部位、フェアリーは左右の翼を含む 27 部位を持つ。`Parts/li` ごとに機能を表す `Slot`、表示する `Label`、基礎 HP の割合 `Percent`（1～500）を指定する。同じ体型で `Slot` を重複させることはできない。記述順は自由。

異界生物の `mindveil` は 11 部位の体型。受信冠が `Head`、思念核が `Core` に対応する。共鳴嚢は思念核の内側にあり、思念核への命中時に 17% の確率で損傷する。

まず頭、胴、左右の前肢と後肢を一つずつ定義する。この六つは防具の範囲と通常攻撃の命中箇所を決める基準になる。鳥や竜のように翼が前肢に当たる場合は、左右の腕の代わりに `LeftWing` と `RightWing` を使える。

| 機能枠 | 役割 |
| --- | --- |
| `Head`、`Core` | 通常はどちらかを失うと即死。この 2 部位の最大 HP の合計が全体 HP の基準になる |
| `LeftArm`、`RightArm` | 攻撃の命中率。前脚や触腕などにも使う |
| `LeftLeg`、`RightLeg` | 回避率。後脚、尾、鰭、根などに使う |

次に、その種族が持つ部位を追加する。各部位が独立した HP を持ち、HP が 0 になると欠損する。定義のない器官は、その器官を失った場合の悪影響を受けない。

| 追加する `Slot` の例 | 欠損したとき |
| --- | --- |
| `Neck` | 首。外層に置く。通常は欠損で即死し、全体 HP への損失は部位の実損の 2 倍 |
| `Brain` | 通常は欠損で即死 |
| `LeftEye`、`RightEye`、`LeftSensor`、`RightSensor` | 視界が狭まる。視覚を担う部位をすべて失うと周囲 1 マスだけが見える |
| `Heart`、`Liver`、`Pump`、`Filter` | 一つでも失うと[臓器不全](Vitality.md)が始まる |
| `LeftLung`、`RightLung`、`LeftKidney`、`RightKidney` | 肺は速度、腎臓は毒耐性に影響。肺か腎臓のどちらかが一つも残らないと臓器不全になる |
| `LeftHand`、`RightHand`、`LeftFoot`、`RightFoot` | 命中や回避に影響。腕や脚を失うと、その先の手や足も失う |
| `LeftWing`、`RightWing` | 片翼を失うと飛べなくなる。飛行中に必要な翼は左右一組で指定する |

腕と翼を別々に持つ種族は、両腕と両翼をそれぞれ定義する。同じ体型を飛行種と地上種で共有する場合は `BodyDef` に `<OptionalWings>true</OptionalWings>` を付ける。`CreatureDef` の `<Flies>true</Flies>` の個体だけに左右の翼が加わる。省略時は定義した翼を全個体が持つ。

### 外層と内層を指定する

次は人間の体型の `Parts` からの抜粋。頭、首、左目は外層にあり、脳は頭の内側にある。

```xml
<Parts>
  <li><Slot>Head</Slot><Label>頭</Label><Percent>100</Percent></li>
  <li><Slot>Neck</Slot><Label>首</Label><Percent>72</Percent></li>
  <li><Slot>LeftEye</Slot><Label>左目</Label><Percent>24</Percent></li>
  <li><Slot>Brain</Slot><Label>脳</Label><Percent>58</Percent><Inside>Head</Inside><Chance>12</Chance></li>
</Parts>
```

- 外層の部位には `Inside` と `Chance` を付けない。頭、胴、左右の前肢と後肢の基本 6 部位は必ず外層に置く。
- 内層には同じ体型にある外層の `Slot` と、1〜100 の整数の重みを両方指定する。内層を別の内層の親にはできない。飛行種にだけ追加する翼も親にはできない。
- 頭を貫通した攻撃は脳を傷つける。`Percent` は部位の最大 HP、`Chance` は貫通時の臓器の選択に使う。[貫通率と内傷](Anatomy.md)は傷の種類で決まる。

全部位の ID は [BodySlot](../src/Content/Bodies/BodyDefinition.cs)、欠損の影響・対処は[身体の仕組み](Anatomy.md)、画面での確認方法は[負傷と欠損の見方](AnatomyUI.md)を参照。

## 生物の種類と出現条件

| `CreatureDef` の `Role` または職業定義 | 初期数 | 使用する場面 |
| --- | ---: | --- |
| `Player` | 6 | 住民、仲間の候補。旅人が選べる種族と順序は [Races.xml](../XML/RaceDef/Races.xml) の `Playable` と記載順で決まる |
| `JobDef` | 5 | 住民、商人、衛兵、酒場の仲間、捕虜の攻防と表示色 |
| `Animal` | 38 | 海を除く9つのバイオームに分布。地表の初期配置と未訪問地域の生成 |
| `Monster` | 79＋盗賊3 | ダンジョンなどの[通常敵](Bestiary.md)。`Tier` で出現する危険度 1～5 を指定する |
| `Demon`・`Giant`・`Beast` | 3 | 悪魔と巨人は洞窟の最深部、[幻獣](BeastSpecies.md)は各生息域とフラシアに現れる |
| [Uniques.xml](UniqueNPC.md) の `Resident` | 3 | [固定図面で配置](FixSpawn.md)する固有住民。各個体の種族、性格、口調、技能を指定する |
| [Uniques.xml](UniqueNPC.md) の `Boss` | 1 | リザナギア。生物名・種族は復征竜、`Label` は個体名 |

### 共通項目

- [生物目録](Bestiary.md)で記号、速度、生得能力を確認できる。`Traits` に [Traits.xml](../XML/TraitDef/Traits.xml) の能力 ID を `li` に1件ずつ指定できる。`<ColdBlooded>true</ColdBlooded>` の冷血種は通常時、赤外線では看破できない。
- `Sex` は「ランダム」「男性」「女性」「不明」から選ぶ。固定指定は、新しく生成される住民や子にも適用される。
- `Lineage` は [Races.xml](../XML/RaceDef/Races.xml) の種族 ID。`StatOffsets` の6つの `li` は種族の筋力・耐久・器用・知力・魔力・魅力に足す差分。住民はさらに `JobDef` の `Stats` を 10 基準の職業補正として加える。
- `SpawnHalf/li` は生成時のハーフ候補の `RaceID` と確率 `Chance`（%）の組。交配時の確率は `HalfChance`、ハーフを禁止する場合は `<PureOnly>true</PureOnly>`。詳しくは[種族一覧と血統の設定](RaceCatalog.md)を参照。
- `BaseLevel`、`Proficiencies`、`HistoryMagic`、`HistorySkill` と、子要素 `Attacks/li`、`Abilities/li` は [基礎レベル・技能・攻撃の設定](CreatureRoster.md) を参照。

- `Label` は生物名、`BodyID` は体型 ID、`Glyph` は画面上の半角英数記号 1 文字。固定の悪魔は `U`、小型悪魔は `u`。ランダム生成される悪魔の `&` は XML 内で `&amp;` と書く。表示色は `75E5FF` のように赤・緑・青の順で 6 桁の 16 進数にする。
- `HP` は部位 HP の基準値。`BaseAttack` と `Defense` は装備を除いた攻撃力と防御力。`MP` は能力補正前の MP で、省略時は 20。
- `<Flies>true</Flies>` の生物は飛行中に水面を渡れ、段差や吹き抜けで落下ダメージを受けない。翼で飛ぶ種族は両翼が必要。翼の部位がない精霊などは翼の欠損による制限を受けない。「浮遊」が付いた足装備でも翼なしで水面を渡れ、落下で傷を負わない。
- `ElementDef` の各属性IDに生まれつきの耐性を指定する。レッドドラゴンは `<fire>20</fire>` で火炎を無効化する。
- `Abilities/li` で[固有技](EnemySkills.md)と固定魔法を指定する。

### 種名、固有名、歴史に残るボス

通常の野生動物とモンスターには種名を表示する。同じ名前でも体力や知識、討伐判定は個体ごとに管理する。人間の住民や盗賊などには引き続き個人名がある。仲間にしたペットには [Shift＋I → 方向](Interaction.md) で名前を付けられる。

[Creatures.xml](../XML/CreatureDef/Creatures.xml) では、次の子要素を指定できる。

| 対象 | 子要素 | 使い方 |
|---|---|---|
| `Animal`・`Monster`・`Demon`・`Giant`・`Beast` | `Title` | 通常個体の固定名。省略すると種名のまま |
| `Demon`・`Giant`・`Beast` | `<Named>true</Named>` | 個体ごとに名を生成する。標準では悪魔、巨人、幻獣が対象。`Title` との同時指定は不可 |
| `Animal`・`Monster` | `<Boss>true</Boss>` | その種の通常個体に加えて、歴史に固有のボスが 1 体生まれる。省略時は無効 |
| `Animal`・`Monster` | `BossName` | ボスだけに使う固定名。省略すると世界ごとに命名する |

例えば狼の定義に `<Boss>true</Boss><BossName>月喰らい</BossName>` を指定すると、野生の狼とは別に、月喰らいが現れる。標準では動物 2 種、モンスター 7 種にボスがいる。

世界の歴史が進む間に、すでに建った砦・塔・ダンジョンから棲みかを選ぶ。年代記には名前と出現年、棲みかが残り、人々の噂にもなる。原則として最奥の階に現れる。リザナギアの住処、群れが占拠した構造物、魔術師が暮らす塔は候補から外す。

歴史に残るボス、[群れの長](Strongholds.md)、悪魔、巨人、幻獣、リザナギアは、狼『月喰らい』のように種名の後に固有名を添える。各部位の最大 HP は耐久などの補正後に 1.5 倍して端数を切り上げる。全体 HP を持つ生物は補正後の頭と胴の最大 HP を足して全体 HP を求める。

歴史に残るボスは通常の攻撃・防御に約 50% を加え、[生成レベル](ItemLevels.md)を 8 上げてから棲みかのレベル区間に収める。[討伐依頼](Errands.md) は名指しされた 1 体が対象。討伐後は[死体や遺骸](Butchery.md#ボスの死体と遺骸)を売却できる。討伐依頼のボスを倒しても、リザナギアから不老不死の血を得るという目的は変わらない。

### 旅人と住民

[Humans.xml](../XML/CreatureDef/Humans.xml) で `Role` が `Player` の生物は、`Gift` がキャラクター作成画面の説明、`LongEars` が長耳の表示。能力を編集したら説明も合わせる。プレイヤーはどの種族でも `@` で、住民は種族の `Glyph` を使う。

[職業](../XML/JobDef/Jobs.xml)に `Races/li` を指定すると、その種族IDに限って住民を抽選する。衛兵の候補は人間・エルフ・ドワーフ。住民は `Weight` の比率で抽選し、年齢は [Races.xml](../XML/RaceDef/Races.xml) の `MinAge` ～ `MaxAge` 歳になる。体型、基礎 MP、食性、飛行は種族に従う。[六大能力](Progression.md) を基に、部位 HP と MP の上限や攻防を補正する。攻撃力は職業の `BaseAttack` ～ `MaxAttack`、防御力は `Defense`。色は `Colors/li` に1件ずつ書いた候補から選ぶ。寿命・性別・血統と世代交代は [種族と家族](Family.md) を参照。

### 野生動物とランダム生物

- 野生動物の色は個体定義の `Color` を優先する。`Diet` が `Herbivore` なら草食、`Carnivore` なら肉食。`Territorial` で縄張りを守る。
- 悪魔・巨人・幻獣は `HP` ～ `MaxHP` を抽選してから体型を適用する。さらに `CreatureMutationDef` の `MinPercent` ～ `MaxPercent` の割合を部位ごとに抽選して掛ける。体型の前肢と後肢の表示名は [BeastLimbDef](../XML/BeastLimbDef/Bodies.xml) の `Side` が `Front` と `Rear` の候補から左右一組ずつ抽選する。
- `Front` の `Attack` は攻撃力の抽選値に加算し、`Rear` の `Defense` は防御力に加算する。`<Wings>true</Wings>` の前肢は左右とも 1 HP 以上あるときに飛行できる。
- `CreatureMutationDef` の `Forms` と `Hides` から外見を、`Wards` から耐性（+4 ～ +14 段階）を選び、別の属性から弱点（−2 ～ −10 段階）も選ぶ。`Skills` から `MinSkills` ～ `MaxSkills` 個の技を重複なしで抽選する。候補は `li` ごとに指定する。幻獣は[種族ごとに生態](BeastSpecies.md)、食性、縄張り意識を抽選する。
- [活動リズムと疲れ](Rest.md)は `Cycle` に `Diurnal`（昼行性）、`Nocturnal`（夜行性）、`Tireless`（疲れない）のいずれかを指定する。省略時は幻獣は種族ごと、巨人は個体ごとに3種類から等確率で抽選し、悪魔は `Tireless` 固定。ほかの生物で省略すると `Diurnal` になる。

[戦闘・生存と生態](Simulation.md) に被弾、回復、行動の仕組みをまとめている。生まれた後に突然変異のポーションや混沌によって生じる変異は [傷と属性、突然変異](Elements.md) を参照。
