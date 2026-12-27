# 固有NPC

[固有4体](../XML/CreatureDef/Uniques.xml)も[通常生物](Creatures.md)と同じ `CreatureDef` で管理する。`<IsUnique>true</IsUnique>` を指定した生物は、通常の出現抽選から除外される。最初に配置したときにその `ID` を世界の登場済み一覧へ記録する。移住、死亡、建物の再生成、セーブ・再開、世代交代があっても同じ個体は再登場しない。

| `Role` | 使い方 |
| --- | --- |
| `Resident` | 固有住民。`IsUnique` は必ず `true`。図面の `ResidentID` で指定する。 |
| `Boss` | 物語の討伐対象。`IsUnique` は必ず `true`。世界に1種類とし、専用の住処で生成する。 |
| `Monster`、`Animal` | 通常は自然に出現する。`IsUnique` を `true` にすると、[固定図面](FixSpawn.md)の `CreatureID` から一度だけ配置できる。 |
| `Player`、`Demon`、`Giant`、`Beast` | 種族やランダム個体の生成に使うひな型。ここには `IsUnique=true` を指定できない。 |

`IsUnique` の省略値は `false`。通常の `Monster`・`Animal` は[フィート](Traits.md)の `IsUnique` でも固定できる。`RandomUnique` は通常種から生まれた名持ちや、ランダムな悪魔・巨人に付く。

フィールド `Boss` は通常種から歴史上のボスを生む設定で、固有個体には併用できない。`Named` と `Juvenile` も固有個体と併用できない。`random` は一般住民用の予約語なので定義IDには使えない。

## 不老不死の竜リザナギア

かつて人の実験に使われたリザレビューイが、憎しみから願いを抱き、不死の竜へ姿を変えたという。傷はすぐに塞がり、たとえ倒れても蘇る。幾度も封印を逃れ、数多の世界を旅した末にこの世界へ辿り着いた。

不老不死の竜の住処の最深部に、水色の `D` で現れる。生物の知識が「具体的」以上になると、調査画面で外見と経歴を読める。額には白い角が一本、銀灰の翼には鎌のような刃が二本ずつある。胸元の水色の鱗と金色の爪が目印だ。

| 近接攻撃 | 種別 | 必要な部位 | 無傷時の抽選率 |
| --- | --- | --- | ---: |
| 角突き `gore` | 刺突 | 頭 | 30% |
| 蹴り `kick` | 打撃 | 脚 | 30% |
| 翼の斬撃 `wingSlash` | 斬撃 | 翼 | 40% |

部位を失うと対応する技が候補から外れる。近接攻撃のほかに、触れた部位のHPを耐性に関係なく奪う[生滅のブレス](SharedEffects.md#魂消耗と生滅のブレス)を使う。撃破するとリザナギアが旅人の力を認め、不老不死の血を授ける。物語上の復活によって同じ世界に討伐対象が繰り返し生成されることはない。

[Uniques.xml](../XML/CreatureDef/Uniques.xml) の `resanagia` で設定する。`BaseLevel` はボスと不老不死の血のレベルで、標準は50。`Species` は `dragon`、`Lineage` は `deathlessDragon`。`Description` は外見、`Background` は経歴。`Skill/AbilityID` に[生滅のブレス](../XML/AbilityDef/EnemySkills.xml)のID `soulBurnBreath` を、`Attacks/li` ごとに[攻撃手段](../XML/AttackMethodDef/AttackMethods.xml)と必要部位・威力・重みを指定する。

由来は「B.E.P Fairy Tech Revival」の `BEPFT_Resanagia.xml` にあるリザナギアの説明をもとにした。外見は `Wished_Resanagia` の正面・側面・背面を参考にし、GitHub Pages の紹介用AAでは正面から見た姿を文字で描いた。[スマートフォンでの表示](Images/ResanagiaAA390.png) も確認できる。

![銀灰の翼を広げたリザナギアの正面AA](Images/ResanagiaAA1440.png)

次の例ではMODの `XML/Patches/Dragon.xml` でボスのレベルだけを変更する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>CreatureDef</Type>
    <ID>resanagia</ID>
    <Set>
      <BaseLevel>57</BaseLevel>
    </Set>
  </DefPatch>
</DefPatches>
```

## スペクウィングの住民

スペクウィングには衛兵がいない。5階では民家に5人が暮らし、東に張り出した足場にも住民がいる。最上階には[露店](ShopZones.md)と三つの住居がある。同じ階で隣に立ち、**Shift＋I** と方角で話しかける。

| 9階の住居 | 固有ID | 住民 | 表示 | 初期Lv | 固有技 |
| --- | --- | --- | --- | ---: | --- |
| 北 | `fairy_nanasu` | 小さな冒険家『ナナス』 | 紫の `F` | 8 | 猫の目、破呪、眠りの手 |
| 西 | `fairy_raina` | 雷の『ライナ』 | 黄色の `F` | 19 | 雷の光線、雷の矢、雷の瘴気 |
| 東 | `fairy_poina` | 毒の『ポイナ』 | 灰色の `F` | 24 | 毒の瘴気、毒の剣 |

3人は提供された `charas.csv` のデータをもとにしている。自宅の近くを歩き、夜は自分の階で休む。同じ階で敵対生物が近づけば[固有技](EnemySkills.md)を使って自衛する。友好度、会話、婚姻、負傷や死亡は他の住民と共通。

## 固有住民の設定

[Uniques.xml](../XML/CreatureDef/Uniques.xml) では、次の親を `Parents="fairyResident"` で3人が継承する。親は出現しない。

```xml
<CreatureDef AbstractID="fairyResident">
  <Role>Resident</Role>
  <CreatureID>fairy</CreatureID>
  <Sex>Female</Sex>
</CreatureDef>
```

| 子要素 | 内容 |
| --- | --- |
| `ID`、`IsUnique` | 名前や住所が変わっても残る固有ID。固有住民には `true` を指定する。 |
| `CreatureID` | [Humans.xml](../XML/CreatureDef/Humans.xml) などの `Role=Player` のID。記号や体型を引き継ぐ。 |
| `Label`、`Description`、`Background`、`Greeting` | 名前、外見、経歴、会話時の挨拶。固有住民の名前は重複できない。 |
| `Color` | 6桁の16進数で表した表示色。 |
| `Age`、`Sex` | 初期年齢は18～9999。性別は `Female`、`Male`、`Unknown` のいずれか。 |
| `BaseLevel` | 初期レベルは1～200。階層や通常住民の個体差による補正は加えない。 |
| `Abilities/li/AbilityID` | [技のID](../XML/AbilityDef/EnemySkills.xml)を1要素につき1つ（例 `catsEye`）、重複なく並べる。`<Abilities />` は固定技なし。 |
| `Traits/li` | [フィート](Traits.md) の ID。 |
| `PersonalityValues/li` | [性格軸](../XML/PersonalityAxisDef/Personality.xml)の `AxisID` と −100～100 の `Value` の組。指定しない軸は中立。`<PersonalityValues />` ですべて中立。 |

人数と持ち場は [FixBuild.xml](../XML/FixBuildDef/FixBuild.xml) の `specwing` にある [Spawns/li](FixSpawn.md) で指定する。

## 翻訳

[固有NPCの英語訳](../XML/Language/English/XML/CreatureDef.xml)は表示のための辞書。`Def` の `id` に固有IDを使い、ボスは `title`、`description`、`background`、住民は `name`、`description`、`background`、`greeting` を指定する。
