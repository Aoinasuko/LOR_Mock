# 卵と孵化

野生の卵をペットにしたいときは、**g → 方角** で有精卵を拾い、孵るまで持ち歩く。持ち物の中の鞄に入れてもよい。孵った子はあなたを親と認識してペットになる。**Shift＋I → 方角** で名前をつけられる。実際の血統はそのまま残り、プレイヤーの子として世代交代の候補に入ることはない。

| 入手方法 | 表示例 | 孵化 |
| --- | --- | --- |
| 野生の動物やモンスターの足元 | 卵（雌鶏・有精卵） | する |
| ドラゴンの巣 | ドラゴンの卵（レッドドラゴン・有精卵） | する |
| 雑貨屋や酒場 | 卵（無精卵） | しない |

商店で売られる卵は食用の無精卵。売った有精卵を買い戻しても孵らない。ドラゴンの卵は通常の入荷品には含まれない。

[持ち物で有精卵と無精卵を見分ける](Images/HatchlingEggs.png)　｜　[孵化後に名前を付ける](Images/HatchlingPet.png)

![日付が変わり、レッドドラゴンが卵から孵って旅人になついたところ](Images/HatchlingImprint.png)

## 産卵と成長

産卵するのは成体の雌。初回の産卵日は個体ごとにずれる。産卵時に近くに同種の成体の雄がいれば父親の情報も残る。単独の雌が産む卵も有精卵になり、この場合は父親を「不明」として母親の血統を引き継ぐ。

| 生態の例 | 産卵間隔 | 産卵から孵化まで | 産卵場所 |
| --- | ---: | ---: | --- |
| ニワトリ、ガチョウ、コカトリス | 3日 | 4日 | 雌の足元 |
| 爬虫類 | 7日 | 6日 | 雌の足元 |
| ドラゴン | 15日 | 10日 | 巣とその周囲1マス |

ドラゴンは巡回中に産卵日を迎えると巣へ戻る。巣にたどり着くまで産卵は延期される。足元が階段や罠であれば、巣の中の隣接マスに産む。リザナギアは産卵しない。

孵化は日付の変わり目に判定する。卵の移動やセーブ・再開で予定日は変わらない。地面や地面の箱に残した卵は、その場所で野生の個体として孵る。孵化可能なマスがない場合や、野生の同種個体が付近の上限に達した場合は翌日以降に再判定する。持ち歩く卵には野生個体の上限を適用しない。腐った卵は孵らない。世代交代で経過する2年間も地面の卵は毎日、孵化と腐敗を判定する。

## 料理と依頼

有精卵・無精卵・ドラゴンの卵は、いずれも[料理](Cooking.md)の「卵」に使える。生のまま食べると、人間などは軽い食中毒になる。焚火や旅鍋で卵だけを焼くか、次の組み合わせを試作できる。調理した卵からは孵らない。

| 料理 | 卵に加える食材 | 調味料 |
| --- | --- | --- |
| 野菜のオムレツ | 野菜 | 香草 |
| 肉の卵とじ | 肉 | 岩塩 |
| 白身魚の卵蒸し | 魚 | 香草 |
| 卵サンド | パン | 岩塩 |
| 木の実の卵焼き | 木の実 | 香草 |

街や村の掲示板には通常の卵を1～2個、まれにドラゴンの卵を1個求める納品依頼が出る。料理の食材区分は共通でも、納品には依頼された種類の卵が必要になる。

## XML の設定

[RaceDef](../XML/RaceDef/Races.xml) または [CreatureDef](../XML/CreatureDef) の `Ecology` に[生態の ID](Ecology.md)を書く。次は [EcologyDef](../XML/EcologyDef/Ecology.xml) から抜粋したドラゴンの産卵規則。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <EcologyDef>
    <ID>dragon</ID>
    <PatrolChance>20</PatrolChance>
    <NestRadius>7</NestRadius>
    <NestEggs>true</NestEggs>
    <EggItem>dragonEgg</EggItem>
    <EggInterval>15</EggInterval>
    <Incubation>10</Incubation>
    <Range>14</Range>
    <PopulationLimit>4</PopulationLimit>
  </EcologyDef>
</Defs>
```

- `EggInterval` は産卵間隔を日数で指定する。0で産卵しない。胎生用の `BreedChance` と併用しない。
- `Incubation` は孵化までの日数。産卵する生態での既定値は4日。
- `<NestEggs>true</NestEggs>` は巣での産卵を指定する。`NestRadius` は普段の巡回範囲。
- `Range` は雄を探す範囲と同種の個体数を数える半径。`PopulationLimit` はその範囲の野生個体の上限。
- `EggItem` は [FoodDef](../XML/FoodDef/Foods.xml) の ID。省略時は `egg`。店の定番品に含めない食材には `<WildOnly>true</WildOnly>` を付ける。`FreshHours` は孵化までの日数の 24 倍より長くする。
- 新しい卵を既存の料理に使うには、同じ `FoodDef` の `Cooking` に食材の分類と生食の扱いを指定する。次はドラゴンの卵からの抜粋。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <FoodDef>
    <ID>dragonEgg</ID>
    <Weight>1800</Weight>
    <Label>ドラゴンの卵</Label>
    <Power>70</Power>
    <Price>180</Price>
    <Material>raw</Material>
    <Nutrition>
      <li><Stat>Strength</Stat><Value>20</Value></li>
      <li><Stat>Endurance</Stat><Value>25</Value></li>
      <li><Stat>Magic</Stat><Value>30</Value></li>
    </Nutrition>
    <WildOnly>true</WildOnly>
    <FreshHours>720</FreshHours>
    <Cooking>
      <Type>Egg</Type>
      <Raw>true</Raw>
    </Cooking>
  </FoodDef>
</Defs>
```
