# 種族の能力と技能

[種族の定義](../../XML/RaceDef/Races.xml)　｜　[能力値のID](../../XML/SkillDef/Statuses.xml)　｜　[技能のID](../../XML/SkillDef/Skills.xml)　｜　[生物ごとの補正](Lists.md)

## 基礎値

`RaceDef` の `SkillBaseValues` には `SkillDef` の ID を項目名にして基礎値を書く。次はフェアリーの例。

```xml
<SkillBaseValues>
  <Strength>5</Strength>
  <Endurance>7</Endurance>
  <Dexterity>11</Dexterity>
  <Intelligence>10</Intelligence>
  <Magical>14</Magical>
  <Charisma>13</Charisma>
  <DodgeValue>30</DodgeValue>
</SkillBaseValues>
```

| 項目 | 指定する値 |
|---|---|
| `Strength`、`Endurance`、`Dexterity`、`Intelligence`、`Magical`、`Charisma` | 筋力・耐久・器用・知力・魔力・魅力。6項目とも1～99で指定 |
| `PartsDefenceValue`、`DefenceValue`、`DodgeValue`、`AccuracyValue` | 部位防御力・全体防御力・回避力・命中力。−999～999。省略時0 |
| `AttackDiceBonus`、`AttackDamageBonus` | `XdY+Z` の Y と Z に加える値。−999～999。省略時0 |
| `Casting`、`Dagger` など | 行動・武器技能の初期レベル。1～99。省略すると技能の既定値 |

## 成長率

`Aptitudes/li` で各技能の成長率を指定する。`Skill` は技能の ID、`Rate` は百分率で1～500。同じ技能に基礎値と成長率の両方を指定できる。以下はエルフの設定の一部。

```xml
<Aptitudes>
  <li><Skill>Casting</Skill><Rate>120</Rate></li>
  <li><Skill>Magical</Skill><Rate>120</Rate></li>
  <li><Skill>Strength</Skill><Rate>80</Rate></li>
</Aptitudes>
```

`NoGrouth` が `true` の能力は成長しない。回避力の初期値は `DodgeValue`、回避技能の成長率は `Evasion` に指定する。

## フィート

`Traits/li` には [TraitDef](../../XML/TraitDef/Traits.xml) の ID を書く。種族・生物双方に同じ ID があっても1つとして扱う。

```xml
<Traits>
  <li>SpellPower1</li>
</Traits>
```
