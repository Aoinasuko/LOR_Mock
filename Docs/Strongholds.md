# 群れが棲みついた洞窟と廃墟

洞窟の入口で **; → Enter** を押して土地を調べよう。発見した場所は **Shift+M** の地図からも確認できる。たとえば「二つ牙の岩屋　[o] オークの群れ」なら、奥の階にも `o` の敵が待ち受けている。オークの戦士、魔法使い、狂戦士では攻撃方法が違う。狭い通路や曲がり角を利用しよう。

![二つ牙の岩屋の地下1階で、5体のオーク o に出会った](Images/Stronghold.png)

## 10 種類の拠点

群れの拠点は通常のダンジョンと別に数える。新しい世界を作るとき、拠点の種類ごとに数を抽選する。世界の種が同じなら抽選結果も同じになる。[建造物ごとの生成数](StructureCounts.md)で実際の内訳を確認できる。

| 場所 | 種類 | 1 種類あたり | 世界全体 |
| --- | --- | --- | --- |
| 群れの洞窟 | 5 種 | 20～30 か所 | 100～150 か所 |
| 占拠された廃墟 | 5 種 | 10～15 か所 | 50～75 か所 |

同じ種類でも、洞窟の地勢は重複せず、支配する群れは場所ごとに決まる。他の場所で選ばれていない系統を優先する。下表の記号は大文字と小文字を区別する。

| 拠点 | 場所の特徴 | 候補の記号 | 1 階あたり |
| --- | --- | --- | --- |
| 二つ牙の岩屋 | 左右に分かれた二つの巣穴 | `o g d` | 3～5 体 |
| 口笛の風穴 | 風の抜ける長い通路 | `d b f g` | 3～5 体 |
| 銀糸の縦穴 | 縦穴の両側に張り出す岩棚 | `c s a h g` | 3～5 体 |
| 鳴り石の洞 | 足音の響く中央の広間 | `o g F n u` | 3～4 体 |
| 月映えの水窟 | 両岸に窪みのある岩室 | `i s e b d` | 3～4 体 |
| 折れ槍の関門 | 門番の槍が残る廃墟 | `o g d n` | 3～5 体 |
| 麦殻の市庭 | 石畳に麦が芽吹いた廃市 | `h a d f g` | 3～5 体 |
| 弔鐘の墓所 | 鐘楼を焼かれた墓地 | `Z e b d` | 3～4 体 |
| 封蝋の宝庫 | 封印が残る宝庫跡 | `o g u i e` | 3～4 体 |
| 赤灰の炉跡 | 炉から井戸まで足跡が続く廃墟 | `o d Z F c` | 3～5 体 |

- 最初の 5 種は地下 3～6 階の洞窟。既存の洞窟や竜の住処とは別に建設される。階段付近や罠、吹き抜けの真下を避け、仲間が見える範囲に集まって出現する。置き場所が足りなければ数が減る。
- 後の 5 種は歴史の中で滅んだ街や村に現れる。元の地名、街並み、滅亡の記録、わずかに残る品物はそのまま。500 年間の歴史の中で新しく開かれ、のちに放棄された村の跡も候補に入る。開拓村の放棄では慰霊施設は建たない。
- **Shift + H** で年代記を開くと、どの群れがいつ棲みついたかが分かる。街の噂にも群れの情報が付く。群れの活動時間は各生物の[生活リズム](Rest.md)に従う。
- 洞窟の最深階や廃墟の群れには固有名を持つ長が 1 体いる。長の生成には同じ階の群れで最も高い基礎レベルを使い、通常の抽選結果と施設の最低レベルの高い方に 5 を加える。施設のレベル区間内で、上限側の 2 レベルをその階の長のために空けておく。[ボス](Creatures.md#種名固有名歴史に残るボス)と同じく部位と全体の HP が 1.5 倍になる。歴史の中で生まれる討伐依頼の対象とは別個体。

## XML と MOD

[StrongholdRuleDef](../XML/StrongholdRuleDef/Strongholds.xml)で、種類ごとの生成数の下限と上限を指定する。範囲内の整数を等確率で選ぶ。洞窟は同じ種類の中で地勢を重複させないため、`MaxCaves` は地勢の種類数（標準 30）まで。`MaxCaves` に洞窟の種類数を掛けた値は 400 以下にする。廃墟は滅んだ集落の跡に割り当てる。

```xml
<Defs>
  <StrongholdRuleDef>
    <ID>default</ID>
    <MinCaves>20</MinCaves>
    <MaxCaves>30</MaxCaves>
    <MinRuins>10</MinRuins>
    <MaxRuins>15</MaxRuins>
  </StrongholdRuleDef>
</Defs>
```

[ClanDef](../XML/ClanDef/Strongholds.xml) は [CreatureDef](../XML/CreatureDef/Creatures.xml) にいる通常敵の `Glyph` と群れの名前を対応付ける。たとえば `d` は猟犬、ジャッカル、ワーグなどを含む。固有の悪魔や巨人、リザナギア、[個別の出現規則](../XML/EncounterDef/Spawns.xml)で管理される種は候補に入らない。

```xml
<Defs>
  <ClanDef>
    <ID>orc</ID>
    <Glyph>o</Glyph>
    <Label>オーク</Label>
  </ClanDef>
</Defs>
```

[PackDef](../XML/PackDef/Strongholds.xml) の `Clans/li` に [ClanDef](../XML/ClanDef/Strongholds.xml) の ID を一つずつ指定する。`Min` と `Max` は各階に出現する敵の数で、2～12 体の範囲を指定する。

```xml
<Defs>
  <PackDef>
    <ID>twinFangs</ID>
    <Label>二つ牙の岩屋</Label>
    <Kind>Cave</Kind>
    <Clans>
      <li>orc</li>
      <li>goblin</li>
      <li>dog</li>
    </Clans>
    <Min>3</Min>
    <Max>5</Max>
    <Story>白い岩が牙のように突き出た二つの穴に、別々の道から獲物が運び込まれた。</Story>
  </PackDef>
</Defs>
```

洞窟は [StructureDef](../XML/StructureDef/Structures.xml) の `Layout` が `Cave` の建物に `<Pack>twinFangs</Pack>` のように 1 対 1 で結び付ける。廃墟は `PackDef` に `<Kind>Ruin</Kind>` を指定するだけでよい。DLL からは `Site.StrongholdId`、`Site.ClanId`、`Site.PackGlyph` を参照できる。

[世界の生成](World.md)　｜　[地形の定義](GeographyData.md)　｜　[旅の手引き](README.md)
