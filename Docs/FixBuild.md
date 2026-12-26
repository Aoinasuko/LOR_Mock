# 図面で建物を指定する

[Structures.xml](../XML/Structures.xml) で建物の種類と出現場所を決め、[FixBuild.xml](../XML/FixBuild.xml) の `Build` を `fixBuild` で呼び出す。同じ図面を複数の建物で使える。[生物の出現位置](FixSpawn.md)は図面に、[固有NPCの人物設定](UniqueNPC.md)は別の定義に書く。

## 試してみる

[梟の星見やぐら](../SampleMods/StarLoft)のフォルダを `Mods` にコピーし、有効にして新しく世界を作る。森に建つ小さな塔で、南の扉から入って中央の階段を上ると、星見の筒、蛍灯、モリフクロウがいる。DLL は不要。

[このMODの Structures.xml](../SampleMods/StarLoft/XML/Structures.xml) では次のように図面と出現条件を結び付けている。

```xml
<Structures>
  <Family layout="Tower" kind="Tower" minLevel="1" maxLevel="8" biomes="Forest">
    <Form id="StarLoft.watchtower" name="星見やぐら" motif="2" small="true"
          minCount="2" maxCount="4" fixBuild="StarLoft.loft" />
  </Family>
</Structures>
```

[このMODの FixBuild.xml](../SampleMods/StarLoft/XML/FixBuild.xml) の `Build id="StarLoft.loft"` に2枚の地図と次の配置がある。

```xml
<Stair id="stairs" x="0" y="0" z="0" />
<Fixture id="scope" item="crownScope" x="0" y="-3" z="1" />
<Fixture id="lamp" item="crownLamp" x="2" y="1" z="1" />
<Spawn id="owl" creature="モリフクロウ" x="-2" y="-1" z="1" />
```

## どの建物に使えるか

- **都市** は `Structures` の直下に `Settlement` を書く。世界生成の最終年に本島の指定バイオームに1か所建つ。名前と説明は同じIDで翻訳できる。無くなっても再生成しない。
- **塔・砦・地下迷宮** は通常の `Family` 内の `Form` に指定する。階数と地形は図面が決める。図面を指定しない建物は従来の [Generator と Depth](GeographyData.md) を使う。塔は地上と上階、地下迷宮は地上と地下階を持ち、地下は最大50層。魔術師の塔、記念建築、群れの拠点、山の横穴、フラシア、特別な歴史イベント用の `Landmark` には指定できない。
- 施設区画と郷土の装飾は都市に使う。通常の建物でも家具・作業台・階段・昇降機・生物を指定できる。通常の戦利品や敵の抽選も行われる。

[スペクウィング](TreeCity.md)の呼び出し例。標準の住民構成を使う場合は `residents` を省く。`fairy` は妖精が多く衛兵のいない街を作る。

```xml
<Settlement id="specwing" name="スペクウィング" biome="Forest" fixBuild="specwing"
            description="妖精が暮らす巨樹の街。幹を巻く木道は樹冠の露店へ続く。" residents="fairy" />
```

## 地図を描く

`<FixBuild>` 内に `<Build id="..." radiusX="4" radiusY="4">` を置き、中に階ごとの `Floor` と配置要素を書く。横幅は `radiusX × 2 + 1`、縦幅は `radiusY × 2 + 1`。半径は横1～23、縦1～18。全階が同じ大きさになる。

各階の中心が `x="0" y="0"`。東へ進むほど x が増え、南へ進むほど y が増える。上が北。地表は `z="0"`、2階は `z="1"`、地下1階は `z="-1"`。地表を含め、途中の階を抜かさず1枚ずつ書く。記述順は自由。左右の字下げは無視し、地図の中には空白を入れない。

```xml
<Floor z="0">
  ,,,,,,,,,
  ,,#####,,
  ,#o...o#,
  ,#.....#,
  ,#.....#,
  ,#.....#,
  ,#o...o#,
  ,,##+##,,
  ,,,,R,,,,
</Floor>
```

| 図面の文字 | 生成するもの |
| --- | --- |
| `.` / `=` | 床 / 頑丈な床 |
| `#` / `X` / `+` | 壁 / 巨樹の壁 / 閉じた扉 |
| `o` / `O` / `P` | 花崗岩の柱 / 巨樹の柱 / 自然の植生に巨樹の柱 |
| `R` / `^` | 道 / 岩 |
| `g` / `,` | 地面 / 草地 |
| `Y` / `:` / `?` | 木 / 木の実 / シードに応じた木・木の実・草地 |
| `v` | 吹き抜け。着地点が通れない場所・施設・扉なら掘り抜かない |
| `_` | そのマスを変更しない。既存地形や上空を残す |

## 設備を置く

各要素には同じ図面内で重複しない `id` と `x`、`y`、`z` を付ける。位置は1マスの設備ではそのマス、長方形の区画では北西の角を指す。

| 要素 | 指定方法 |
| --- | --- |
| `Stair` | 下側の階に書く。真上の階とつながる。同じ列に続けて置ける。 |
| `Lift` | 下側の階と最上部の `to` を指定し、間の全階に乗り場を作る。 |
| `Fixture` | `item` に[機能家具](TreeFurniture.md)か[作業台](Workshop.md)のベースアイテムIDを指定する。 |
| `Decor` | `kind` に `Plant`、`Emblem`、`Rug`、`Seat`、`Table`、`Bed` のいずれかを指定する。街の歴史で生まれた意匠を使う。 |
| `Field` | 地表の地面・草地に `width` × `height` の畑を作る。 |
| `House` | 施設の `kind` と幅・高さ、入口の向き `door` を指定する。巨樹の外壁は `wall="tree"`、壁のない住居は `kind="Home" open="true"`。 |
| `Stall` | 壁のない売り場。種類は `Market`、`Tavern`、`Smith`、`Magic`。[露店の会計](ShopZones.md)も利用できる。 |
| `Spawn` | [動物・魔物・住民](FixSpawn.md)を1体指定する。固有住民はIDにつき世界で1人まで。 |

施設区画には外周込みで縦横ともに6マス以上の床が必要。外周1マスは壁か通路になる。扉や売り場が向く方角は `North`、`South`、`East`、`West`。品ぞろえを指定する店では `stock` に [ShopProfiles.xml](../XML/ShopProfiles.xml) のIDを入れる。

図面の幅・高さ、階の重複、隣接階を結ぶ階段や昇降機の有無、設備同士の重なり、未定義の家具・生物などを読み込み時に検査する。通路のつながりや支えの位置は実際に歩いて確認する。MODで階全体を差し替える場合は `<Build id="specwing" op="merge">` の中で `<Floor op="replace" match="z=4" z="4">` のように対象を指定する。
