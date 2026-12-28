# 能力と技能を設定する

[編集ガイド](README.md)　｜　[種族](Races.md)　｜　[生物と攻撃](Lists.md)　｜　[装備](Equipment.md)

## 行動技能を指定する

`Kind` が `Action` で、IDが本体の行動技能名と一致すれば `Talent` は省略できる。たとえば `Unarmed` はIDだけで格闘に対応する。別のIDで対応を明示する場合は `Talent` を指定する。同じ行動技能を重複して登録しない。MOD独自の技能は独自IDで登録する。

## 成長先を指定する

[行動・武器技能](../../XML/SkillDef/Skills.xml) の `ParentsSkill` に、鍛えたい[能力のID](../../XML/SkillDef/Statuses.xml)を一つ書く。次は釣りで器用を鍛える例。

```xml
<SkillDef>
  <ID>Fishing</ID>
  <Kind>Action</Kind>
  <Label>釣り</Label>
  <Points>4</Points>
  <ParentsSkill>Dexterity</ParentsSkill>
</SkillDef>
```

- `Points` は成長率100%で1レベル上げるのに必要な標準の練習回数。省略すると `Default` の `SkillGrowth` が使われる。
- 経験値は0.001単位で、1.000たまると1上がる。通常の練習1回で釣りに0.250、その半分の0.125が器用に入る。器用の成長率が120%なら0.150になる。
- 戦士ギルドで訓練を受けると、対象技能の成長率に10ポイント加算する。技能が1上がるごとに訓練分を10ポイント減らす。
- DLLの `Skill_Behavior.Training` は0.001を1とする整数を受け取り、補正後の値を同じ単位で返す。[潮読みの例](../../SampleMods/Tidewatch/Tidewatch.cs)を参照。

## 能力を参照する

`Kind` が `Status` の定義には `IsStatus` を指定する。`IsStatus` が true の項目は技能一覧に出ない。`NoGrouth` が true なら経験値でも生成レベルでも上がらない。

| SkillDef の ID | 内容 | 成長 |
| --- | --- | --- |
| `Strength`、`Endurance`、`Dexterity` | 筋力・耐久・器用 | あり |
| `Intelligence`、`Magical`、`Charisma` | 知力・魔力・魅力 | あり |
| `PartsDefenceValue`、`DefenceValue`、`DodgeValue`、`AccuracyValue` | 部位防御力・全体防御力・回避力・命中力 | なし |
| `AttackDiceBonus`、`AttackDamageBonus` | `XdY+Z` の Y と Z への補正 | なし |

[種族](../../XML/RaceDef/Races.xml)の `SkillBaseValues` ではIDを項目名に使う。成長率は `Aptitudes/li` の `Skill` にID、`Rate` に百分率を書く。生物と職業は `SkillOffsets/li/SkillID`、信仰は `Skills/li/SkillID` を使う。

## 食事で鍛える

[食材](../../XML/ItemDef/Foods.xml)の `Nutrients` からも能力や技能を参照できる。`Value` の1は一食分で経験値0.010に相当する。満腹に近ければ、実際に回復する空腹度に応じて減る。

```xml
<Nutrients>
  <li><SkillID>Intelligence</SkillID><Value>16</Value></li>
  <li><SkillID>Dexterity</SkillID><Value>12</Value></li>
</Nutrients>
```
