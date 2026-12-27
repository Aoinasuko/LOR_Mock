# 500年後の集落と山の横穴

## 旅立ちの時点で残る集落

元年には街と村が **50～70か所**。500年の間に戦争や災害で集落が失われ、新しい土地の開拓が進む。501年の旅立ち時点では、街・村・スラム・部族の集落が合わせて **120～150か所** 存続する。原始人の村も村の一つとして数える。

- 開拓の目標数はワールドごとに抽選する。毎年の損失を反映しながら各地へ徐々に入植し、最後に不足している集落の種類や離島の拠点を補う。
- [住人が去った跡地](World.md#旧市街を探す)は現存する集落から除外する。[群れが住みつく廃墟](Strongholds.md)を確保するための開拓村も、放棄を予定している間は開拓の目標数に含めない。
- 旅立ち以後は戦争や襲撃、プレイヤーの開拓などで数が変わる。最初の目標数で存続数を固定しない。

## 斜面から入る洞窟

山岳や雪山で岩 `^` が途切れているところを探す。山腹の入口は一つで、地表と同じ高さの通路を曲がると奥の間に着く。山肌を掘る道具は要らない。下り階段 `>` で **PgDn** を押せば地下へ降りられる。地表に戻るときは上り階段 `<` で **PgUp**。柱 `O` のマスは通り抜けられる。

![山腹の坑口と階段。自然洞窟、ゴブリンの住処、盗賊の根城が2種類ずつある](Images/MountainMouths.png)

種1で生成された6か所の地表図。坑口の床を図中では緑色で示した。地下の構造も種類ごとに異なる。

| 名前 | ID | 地域 | 地下の特徴 |
| --- | --- | --- | --- |
| 風抜けの横穴 | `breezeCavern` | 山岳・雪山 | 岩室と平行な長い部屋のある迷路が交互に続く |
| 氷柱の岩窟 | `frostVein` | 雪山 | 斜めに延びる枝道や、縦長の広間がある |
| ゴブリンの隠れ里 | `goblinWarren` | 山岳・雪山 | 小部屋が入り組み、斥候や弓兵が潜む |
| ゴブリンの鍛冶場 | `goblinForge` | 山岳・雪山 | 大広間や作業部屋に罠師、衛兵、魔術師などが集まる |
| 盗賊の隠し蔵 | `thievesVault` | 山岳・雪山 | 入り組んだ迷路の奥に蔵が並び、盗賊や暗殺者が守る |
| 山賊の岩屋 | `banditGrotto` | 山岳・雪山 | 横長の岩室と離れた二部屋があり、傭兵や狩人が潜む |

いずれも **1種類につき10～20か所、計60～120か所**。地下3～6階まで続く。氷柱の岩窟・ゴブリンの鍛冶場・山賊の岩屋は5～6階のものが多く、ほかの3種類は3～4階のものが多い。これら6種類は[通常のダンジョンの集計](StructureCounts.md)に含める。

ゴブリンの住処では地表にも地下にも `g` の見張りがいる。盗賊の根城では、地表にいる `@` の見張りが旗と坑口を巡回する。**地表の守備を排除し、赤い旗 `F` のそばで @ → 根城を破壊する**。地下の仲間も敵対をやめ、隠した装備は旗の跡に残る。横穴と階段はその後も使える。[街道の盗賊の行動](Roads.md)も参照。

## XMLで調整する

[SettlementRuleDef](../XML/SettlementRuleDef/WorldTerrain.xml) が集落数を指定する。上限と下限を含めて抽選する。

| 要素 | 標準値 | 意味 |
| --- | ---: | --- |
| `MinTowns` | 50 | 元年の集落数の下限 |
| `MaxTowns` | 70 | 元年の集落数の上限 |
| `MinSurvivingTowns` | 120 | 500年後の現存数の下限 |
| `MaxSurvivingTowns` | 150 | 500年後の現存数の上限 |

元年の範囲は8～120。500年後の範囲は `MaxTowns + 4` 以上、300以下。最後に村・スラム・部族・離島の不足を補えるよう4枠を確保する。

MOD の `XML/StructureDef/Outpost.xml` に[横穴の親定義](../XML/StructureDef/Structures.xml)を継承した建物を加える。`breezeCavernFamily` は `Layout` が `Cave`、階数は `DepthBandID` が `den`、出現先は `Mountain` と `Alpine`。地域を変える場合は [BiomeDef](../XML/BiomeDef/Biomes.xml) で `<Steep>true</Steep>` の地域を `Biomes/li` にIDで指定する。

```xml
<Defs>
  <StructureDef Parents="breezeCavernFamily">
    <ID>goblinOutpost</ID>
    <Label>ゴブリンの見張り穴</Label>
    <Motif>2</Motif>
    <GeneratorID>burrows</GeneratorID>
    <Mountainside>Goblin</Mountainside>
    <Guards>
      <li>goblinScout</li>
      <li>goblinArcher</li>
    </Guards>
  </StructureDef>
</Defs>
```

`Motif` は地表の意匠、`GeneratorID` は地下室の配置を決める。`Mountainside` は `Cave`（自然洞窟）、`Goblin`（地表と地下を守る住処）、`Bandit`（地表に盗賊の根城、地下に仲間）のいずれか。後者二つは `Guards/li` に [CreatureDef](../XML/CreatureDef/Creatures.xml) の通常の敵の ID を一つずつ指定する。上の例ではゴブリンの斥候と弓兵が守る。固有名付き・ボス・別の出現規則に割り当てた生物は指定できない。横穴は `Pack`、`Small`、`Memorial` と併用しない。1種類あたりの個数は[通常のダンジョンと同様](GeographyData.md#種類ごとの生成数)に設定できる。
