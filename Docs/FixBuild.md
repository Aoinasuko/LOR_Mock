# 図面で建物を指定する

[StructureDef](../XML/StructureDef/Structures.xml) または [SettlementDef](../XML/SettlementDef/Structures.xml) で建物の種類と出現場所を決め、`FixBuildID` で [FixBuildDef](../XML/FixBuildDef/FixBuild.xml) の `ID` を参照する。同じ図面を複数の建物で使える。[生物の出現位置](FixSpawn.md)は図面に、[固有 NPC の人物設定](UniqueNPC.md)は `CreatureDef` に書く。

## 試してみる

[鷹の星見やぐら](../SampleMods/StarLoft)のフォルダを `Mods` にコピーし、有効にして新しく世界を作る。森に建つ小さな塔で、南の扉から入って中央の階段を上ると、星見の筒、蛍灯、タカがいる。DLL は不要。

[この MOD の StructureDef](../SampleMods/StarLoft/XML/StructureDef/Structure.xml) は、森に 2～4 か所建つ塔に `StarLoft.loft` の図面を指定している。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <StructureDef>
    <Layout>Tower</Layout>
    <Kind>Tower</Kind>
    <MinLevel>1</MinLevel>
    <MaxLevel>8</MaxLevel>
    <Biomes>
      <li>Forest</li>
    </Biomes>
    <ID>StarLoft.watchtower</ID>
    <Label>星見やぐら</Label>
    <Motif>2</Motif>
    <Small>true</Small>
    <MinCount>2</MinCount>
    <MaxCount>4</MaxCount>
    <FixBuildID>StarLoft.loft</FixBuildID>
  </StructureDef>
</Defs>
```

## どの建物に使えるか

- **都市** は `SettlementDef` で指定する。世界生成の最終年に本島の指定バイオームに 1 か所建つ。名前と説明は同じ ID で翻訳できる。滅んでも再生成しない。
- **塔・砦・地下迷宮** は `StructureDef` で指定する。図面が階数と地形を決める。図面を指定しない建物は `GeneratorID` で[生成処理](../XML/FloorGeneratorDef/Structures.xml)、`DepthBandID` で[階数の範囲](../XML/DepthBandDef/Structures.xml)を指定する。塔は地上と上階、地下迷宮は地上と地下階を持ち、地下は最大 50 層。魔術師の塔、記念建築、群れの拠点、山の横穴、フラシア、特別な歴史イベント用の建物には固定図面を指定できない。
- 施設区画と郷土の装飾は都市に使う。通常の建物でも家具・作業台・階段・昇降機・生物を指定できる。通常の戦利品や敵の抽選も行う。

[スペクウィング](TreeCity.md)の呼び出し例。標準の住民構成を使う場合は `Residents` を省く。`fairy` は妖精が多く衛兵のいない街を作る。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <SettlementDef>
    <ID>specwing</ID>
    <Label>スペクウィング</Label>
    <Description>妖精が暮らす巨樹の街。幹を巻く木道は樹冠の露店へ続く。</Description>
    <Biome>Forest</Biome>
    <FixBuildID>specwing</FixBuildID>
    <Residents>fairy</Residents>
  </SettlementDef>
</Defs>
```

## 地図を描く

[星見やぐらの FixBuildDef](../SampleMods/StarLoft/XML/FixBuildDef/FixBuild.xml) は各階を `Floors/li` に 1 枚ずつ置き、階段・家具・生物の位置をそれぞれ `Stairs/li`、`Fixtures/li`、`Spawns/li` に書く。

横幅は `RadiusX × 2 + 1`、縦幅は `RadiusY × 2 + 1`。半径は横 1～23、縦 1～18。全階が同じ大きさになる。各階の中心を原点とし、東へ進むほど `X`、南へ進むほど `Y` が増える。上が北。地表の `Z` は 0、2 階は 1、地下 1 階は -1。地表を含め、途中の階を抜かさず書く。記述順は自由。左右の字下げは無視し、地図の中には空白を入れない。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <FixBuildDef>
    <ID>StarLoft.loft</ID>
    <RadiusX>4</RadiusX>
    <RadiusY>4</RadiusY>
    <Floors>
      <li><Z>0</Z><Map>
,,,,,,,,,
,,#####,,
,#o...o#,
,#.....#,
,#.....#,
,#.....#,
,#o...o#,
,,##+##,,
,,,,R,,,,
</Map></li>
      <li><Z>1</Z><Map>
_________
__=====__
_=======_
_=======_
_===.===_
_=======_
_=======_
__=====__
_________
</Map></li>
    </Floors>
    <Stairs>
      <li><ID>stairs</ID><X>0</X><Y>0</Y><Z>0</Z></li>
    </Stairs>
    <Fixtures>
      <li><ID>scope</ID><ItemID>crownScope</ItemID><X>0</X><Y>-3</Y><Z>1</Z></li>
      <li><ID>lamp</ID><ItemID>crownLamp</ItemID><X>2</X><Y>1</Y><Z>1</Z></li>
    </Fixtures>
    <Spawns>
      <li><ID>hawk</ID><CreatureID>hawk</CreatureID><X>-2</X><Y>-1</Y><Z>1</Z></li>
    </Spawns>
  </FixBuildDef>
</Defs>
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

各一覧の `li` ごとに図面内で重複しない `ID` と `X`、`Y`、`Z` を付ける。位置は 1 マスの設備ではそのマス、長方形の区画では北西の角を指す。

| 一覧 / 1 件の要素 | 指定方法 |
| --- | --- |
| `Stairs/li` | 下側の階に書く。真上の階とつながる。同じ列に続けて置ける。 |
| `Lifts/li` | 下側の階と最上部の `To` を指定し、間の全階に乗り場を作る。 |
| `Fixtures/li` | `ItemID` に[機能家具](TreeFurniture.md)か[作業台](Workshop.md)のベースアイテム ID を指定する。 |
| `Decorations/li` | `Kind` に `Plant`、`Emblem`、`Rug`、`Seat`、`Table`、`Bed` のいずれかを指定する。街の歴史で生まれた意匠を使う。 |
| `Fields/li` | 地表の地面・草地に `Width` × `Height` の畑を作る。 |
| `Houses/li` | 施設の `Kind` と幅・高さ、入口の向き `Door` を指定する。巨樹の外壁は `<Wall>tree</Wall>`。壁のない住居は `<Kind>Home</Kind>` と `<Open>true</Open>` を指定する。 |
| `Stalls/li` | 壁のない売り場。種類は `Market`、`Tavern`、`Smith`、`Magic`。[露店の会計](ShopZones.md)も利用できる。 |
| `Spawns/li` | `CreatureID` または `ResidentID` で[動物・魔物・住民](FixSpawn.md)を 1 体指定する。固有住民は ID につき世界で 1 人まで。 |

施設区画には外周込みで `Width`、`Height` ともに 6 マス以上の床が必要。外周 1 マスは壁か通路になる。扉や売り場の向き `Door` は `North`、`South`、`East`、`West`。品ぞろえを指定する店では `ShopID` に [ShopDef](XML/ShopDesign.md) の ID を入れる。施設種別は店から取得するため、`Kind` は省略する。

## 既存の図面を変更する

MOD の `XML/Patches/` に `DefPatch` を置く。次の例では星見やぐらの `Spawns` にタカをもう 1 体追加する。星見やぐらの MOD が先に読み込まれている必要がある。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>FixBuildDef</Type>
    <ID>StarLoft.loft</ID>
    <Append>
      <Spawns>
        <li>
          <ID>secondOwl</ID>
          <CreatureID>hawk</CreatureID>
          <X>2</X><Y>-1</Y><Z>1</Z>
        </li>
      </Spawns>
    </Append>
  </DefPatch>
</DefPatches>
```

`Append` は対象の定義に直接書かれた一覧に追記する。地図を置き換える場合は `Set` の中に `Floors` を置き、変更しない階も含めて全階を `li` に1階ずつ書く。継承でも子の一覧が親の一覧を丸ごと置き換える。

図面の幅・高さ、階の重複、隣接階を結ぶ階段や昇降機の有無、設備同士の重なり、未定義の家具・生物などを読み込み時に検査する。通路のつながりや支えの位置は実際に歩いて確認する。
