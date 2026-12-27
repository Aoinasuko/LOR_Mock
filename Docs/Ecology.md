# 野生生物の繁殖と成長

[種族と血統](RaceCatalog.md) ｜ [狩り・襲撃・巡回](SpeciesActions.md) ｜ [卵と孵化](Eggs.md) ｜ [家族と世代交代](Family.md)

## 旅の途中で見つかるもの

- 草食獣や肉食獣には、同じ地域でつがいになる個体がいる。親の近くには子がいることもある。成長するまで親の近くで過ごす。
- ゴブリンとオークは動物を狩り、仲間がそろうと集落を襲う。両種族とも生まれて 5 日で成体になる。異種の血統は継がない。
- ドラゴンは巣の近くを見回り、雌は産卵のために巣へ帰る。卵を拾って持ち歩くと、孵った子が旅人になつく。リザナギアは産卵せず、ハーフにもならない。
- ニンフには、集落を訪ねる個体もいる。未婚で血縁のない人間やエルフの住民と惹かれ合うと、出会いと出産が年代記に残る。どちらも成長を終えた 18 歳以上の NPC が対象となる。
- 新生児の血統は受胎・産卵時に確定する。家族情報には親の名前と血統の内訳が出る。生まれつきのハーフには実在しない親を作らず、血統だけを表示する。

## 日付が変わるとき

同じ階で近くにいる成体を探し、雌ごとに受胎を抽選する。胎生の場合、周囲で誕生する予定の子も上限に数えてから受胎を抽選する。受胎時に出産日を決め、予定日に母親の近くの空きマスを探す。周囲に安全な空きがないときや、近くに同種の個体が十分いるときは翌日以降に再判定する。水生種の子には水域が必要。野生の有精卵の孵化にも場所と個体数の条件があるが、旅人が所持している卵には野生個体数の上限を適用しない。

死亡・引退による 2 年の経過中も 240 日分の成長・繁殖・産卵・孵化を日ごとに処理する。生まれた日の年齢は 0 歳。種族ごとの `AdultDays` に達すると `AdultAge` 歳になり、以後 120 日ごとに 1 歳ずつ加齢する。人間は 60 日で 13 歳になり、自立する。婚姻と恋愛イベントは 18 歳から。

## XML で生態を作る

[EcologyDef](../XML/EcologyDef/Ecology.xml) に生態ごとの `ID` を付ける。[RaceDef](../XML/RaceDef/Races.xml) の `Ecology` にその ID を指定すると種族の標準になる。[CreatureDef](../XML/CreatureDef) にも `Ecology` があれば、その生物だけ別の規則を使う。

次は本編から草食動物とニンフの規則を抜粋したもの。MOD に新しい規則を追加するときは、`XML/EcologyDef/` にファイルを作り、重複しない ID を使う。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <EcologyDef>
    <ID>grazer</ID>
    <BreedChance>35</BreedChance>
    <PregnancyMin>3</PregnancyMin>
    <PregnancyMax>10</PregnancyMax>
    <Range>18</Range>
    <PopulationLimit>8</PopulationLimit>
    <SeedPairs>true</SeedPairs>
  </EcologyDef>
  <EcologyDef>
    <ID>nymph</ID>
    <Partners>
      <li>human</li>
      <li>elf</li>
    </Partners>
    <Courtship>true</Courtship>
    <BreedChance>8</BreedChance>
    <PregnancyMin>5</PregnancyMin>
    <PregnancyMax>8</PregnancyMax>
    <Range>12</Range>
    <PopulationLimit>4</PopulationLimit>
  </EcologyDef>
</Defs>
```

| 子要素 | 意味 | 省略時 |
|---|---|---|
| `Household` | 住民の家族・婚姻の対象にする | false |
| `BreedChance` | 成体の雌が 1 日に受胎する確率。0～100% | 0 |
| `PregnancyMin`、`PregnancyMax` | 受胎から出産までの最短・最長日数。両端を含む | 3、10（最低日数が 10 を超えれば両方同じ） |
| `Range` | 同じ階で相手を探し個体数を数える半径。1～64 マス | 12 |
| `PopulationLimit` | 半径内の同種族の個体数上限。1～100 | 6 |
| `Partners` | 相手の [種族ID](../XML/RaceDef/Races.xml)。`li` に1件ずつ書く | 同じ種族 |
| `Courtship` | 住民との出会いと年代記への記録。`Partners` が必要 | false |
| `SeedPairs` | 野生動物の初期配置で性別がランダムな個体の近くに異性の同種を置く。新しく探索した地域では既定の頭数内で 1 組まで | false |
| `EggInterval`、`Incubation` | 産卵間隔・孵化までの日数。産卵する種族では胎生の `BreedChance` を 0 とする | 産卵なし。産卵を指定した場合は 4 日で孵化 |

| 生態 ID | 受胎率／日 | 出産まで | 地域上限 |
|---|---:|---:|---:|
| grazer | 35% | 3～10 日 | 8 |
| predator | 18% | 3～10 日 | 5 |
| fish | 35% | 3～6 日 | 10 |
| insect | 28% | 3～5 日 | 8 |
| goblin | 20% | 3～5 日 | 8 |
| orc | 16% | 4～6 日 | 8 |
| nymph | 8% | 5～8 日 | 4 |

`people` は住民の家族処理、`none` は専用の繁殖行動なし。卵生の `bird`、`reptile`、`dragon` は[卵の設定](Eggs.md)を参照。

[生態定義](../src/Content/Races/EcologyRule.cs) ／ [日付処理](../src/Content/Races/Ecology.cs) ／ [周辺の個体と出生](../src/Content/Races/EcologyPopulation.cs) ／ [遺伝](../src/Content/Races/Genetics.cs)
