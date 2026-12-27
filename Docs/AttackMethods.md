# 武器と生物の攻撃手段

通常攻撃のたびに、今使える技から一つを選ぶ。操作は従来の近接攻撃・射撃と共通。技の数だけ連続で攻撃するわけではない。二刀流では左右の武器ごとに抽選する。

| 攻撃元 | 使える技と無傷のときの選択率 |
| --- | --- |
| 剣 | 斬撃 76%、刺突 16%、柄打ち 8% |
| 短剣、包丁 | 引き切り 50%、刺突 50% |
| 弓系の射撃 | 射撃 88%、貫通射撃 12% |
| 弓系の近接 | 打撃 100% |
| 狼 | 噛みつき 54%、引っかき 28%、食いちぎり 18% |
| レッドドラゴン | 噛みつき 38%、鉤爪 30%、尾払い 19%、翼打ち 13% |
| [リザナギア](UniqueNPC.md#不老不死の竜リザナギア) | 角突き 30%、蹴り 30%、翼の斬撃 40% |

例えば柄打ちは威力 85% の打撃で、命中すると 18% の確率で震盪を起こす。震盪はめまいを2ターン分与え、相手の次の行動時にも速度・命中・回避が下がる。狼が前脚を片方失っても、残った前脚で引っかくことができる。両前脚を失うと頭を使う二つの技だけが残り、その重みの比は 54 対 18 になる。必要な部位が一つも残らない場合だけ、威力 45% の「あがき」を使う。部位が再生すると技も戻る。

## 画面で確認する

鑑定済みの武器を持ち物で選び、**→** で「攻撃時」を開く。頻度は技を選ぶ割合。命中率は別に判定する。例えば剣の柄打ちは8％で選ばれ、実際に傷を与えると18％の確率で震盪が起きる。武器を持たないときは **W** の手の欄に素手の技が出る。

![カッパーソードの斬撃、刺突、柄打ち](Images/WeaponMethods.png)

相手への知識が「具体的」になると、[生物の情報](CreatureLore.md)で使用可能な技と発動率が分かる。[ログ](BattleLog.md)では命中時の動詞からも技を見分けられる。

![二つの口、触手、根を持つ幻獣の攻撃手段](Images/BeastMethods.png)

## 生物の生成

固定種は [種別ごとの攻撃リスト](CreatureRoster.md) に必要な部位と基礎攻撃力を記す。例えば同じ四足の体型でも、狼は牙と爪、馬は蹄や体当たりを使う。[武器21種](XML/Equipment.md#武器21種)にはそれぞれ1つ以上の技がある。

幻獣・巨人・悪魔は生成時に次の四つの特徴から技を決める。

| 特徴 | 例 |
| --- | --- |
| 前肢 | 翼で打つ、鎌で切る、鋏で挟む、腕で殴る、触手で打つ |
| 後肢 | 脚で蹴る、鰭で打つ、根で締める、尾で打つ、蹄で蹴る |
| 形態 | 岩に似た体で突進する、無数の眼で睨む、角で突く、二つの口で噛む |
| 食性・種別 | 草食の幻獣は頭突き、肉食の幻獣と悪魔は噛みつき、巨人は体当たり |

各技の重みは個体ごとに 15～45 で決まる。物理以外の属性に生まれつき強い個体は、前肢か後肢の技一つにその属性の命中効果を帯びる。発動率は 12～25%、強度は 1～3。物理に強い個体は出血や震盪など本来の効果を保つ。武器を使う生成個体も、近接時の 4 回に 1 回の割合で生来の技を選ぶ。

生成時には世界のシード、個体 ID、種別に基づく独立した乱数を使う。技の ID、重み、命中効果、発動率、強度は個体とともに保存される。戦闘中の抽選には副次効果の乱数を使い、一覧の表示では乱数を進めない。

## XML と MOD

個々の技は [AttackMethodDef](../XML/AttackMethodDef/AttackMethods.xml)、抽選候補の組は [AttackSetDef](../XML/AttackSetDef/AttackMethods.xml) で定義する。標準では 76 の技と 93 の組がある。剣の柄打ちを鍔打ちに差し替える MOD では、まず `XML/AttackMethodDef/Guard.xml` に新しい技を追加する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <AttackMethodDef>
    <ID>guardStrike</ID>
    <Label>鍔打ち</Label>
    <Active>鍔で打った</Active>
    <Passive>鍔で打たれた</Passive>
    <Form>Blunt</Form>
    <Part>Weapon</Part>
    <Percent>90</Percent>
    <Effect>Concussion</Effect>
    <Chance>15</Chance>
    <Power>2</Power>
  </AttackMethodDef>
</Defs>
```

続いて `XML/Patches/Sword.xml` に剣の抽選候補を指定する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>AttackSetDef</Type>
    <ID>sword</ID>
    <Set>
      <Methods>
        <li><MethodID>slash</MethodID><Weight>76</Weight></li>
        <li><MethodID>thrust</MethodID><Weight>16</Weight></li>
        <li><MethodID>guardStrike</MethodID><Weight>8</Weight></li>
      </Methods>
    </Set>
  </DefPatch>
</DefPatches>
```

| 項目 | 内容 |
| --- | --- |
| `ID` | 技または組の識別子。技の ID に空白と `:` は使えない。 |
| `Label`、`Active`、`Passive` | 表示名、攻撃側の「相手を～」、被攻撃側の「相手に～」に続く過去形の文言。句点を除く。訳は [英語の AttackMethodDef.xml](../XML/Language/English/XML/AttackMethodDef.xml) の `Def` に記載する。 |
| `Form` | `Cut` 斬撃、`Pierce` 刺突、`Blunt` 打撃。斬撃と刺突は切傷、打撃は打撲になる。 |
| `Percent` | 防御を引く前に掛ける攻撃力の割合。1～500、省略時 100。 |
| `Effect` | 任意。切傷の出血を促す「出血」、めまいを起こす「震盪」、[ElementAttackDef](../XML/ElementAttackDef/Elements.xml) の `<AttackID>fire1</AttackID>`、または共通効能の `<EffectID>Acid</EffectID>` などを入れる。 |
| `Chance`、`Power` | 効果があるときに指定する発動率 1～100% と強度 1～999。出血の強度は 1 固定。属性・効能の耐性や無効化は各効果の処理に従う。 |
| `Methods` | 各 `li` に技の ID `MethodID` と重み `Weight` を書く。重みは各 1～10000。合計を 100 にそろえる必要はない。 |

### 必要な部位

技の `Part` と生物側の `Attacks/li/PartID` は、実際に個体が持っていて HP が残っている部位に照らして確認する。

| 値 | 使用条件 |
| --- | --- |
| `Weapon` | 武器用。生物用の組には含められない。 |
| `Core`、`Head`、`Eyes` | それぞれ胴、頭、頭と片方以上の目。 |
| `Front`、`Rear` | 左右いずれかの前肢または後肢。独立した手・足があれば同じ側の手・足も必要。 |
| `Wing`、`Tail` | 一方以上の翼、または独立した尾。 |
| `Fangs` | 頭と片方以上の牙。蛇などで前肢の枠を牙に使う。 |
| `Teeth` | ミミックの口蓋と歯列。歯列は左後肢の枠にある。 |
| `TailTip` | 蛇の尾元と尾先。左右の後肢の枠を使う。左右独立の尾は `Rear` を使う。 |

### 割り当て

- [WeaponDef](../XML/WeaponDef/Weapons.xml) の `AttackSetID` に武器用の組を指定する。省略時は `Blade` が `sword`、`Blunt` が `mace`、`Bow` が `arrows`。弓系の近接攻撃には `bowBash` を使う。
- [BodyDef](../XML/BodyDef/Bodies.xml) の `AttackSetID` が体型の標準。省略時は `unarmed`。[CreatureDef](../XML/CreatureDef) の `Attacks` に `li` を並べると、個体の技を体型の標準より優先する。
- [BeastLimbDef](../XML/BeastLimbDef/Bodies.xml) の `Method` に生成個体の前肢・後肢が使う技の ID を記す。技の `Part` は前肢なら `Front`、翼なら `Wing`、後肢なら `Rear`。
- [CreatureMutationDef](../XML/CreatureMutationDef/Mutations.xml) の `FormMethods` は `Forms` と同じ順で形態ごとに一つずつ技の ID を並べる。動作に必要な部位が体型にある技を選ぶ。
- DLL からは物理攻撃の `StrikeContext.MethodId` で選ばれた技を識別できる。
