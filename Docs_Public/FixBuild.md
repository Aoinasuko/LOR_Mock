# 図面で建物を指定する

[StructureDef](../XML/StructureDef/Structures.xml) で建物の種類と出現場所を決め、`FixBuildID` で [StructurePartsDef](../XML/StructurePartsDef/FixBuild.xml) の `ID` を参照する。同じ図面を複数の建物で使える。[生物の出現位置](FixSpawn.md)は図面に、[固有 NPC の人物設定](../XML/NPCDef/Uniques.xml)は `NPCDef` に書く。

## 試してみる

[鷹の星見やぐら](../SampleMods/StarLoft)のフォルダを `Mods` にコピーし、有効にして新しく世界を作る。森に建つ小さな塔で、南の扉から入って中央の階段を上ると、星見の筒、蛍灯、タカがいる。DLL は不要。

[この MOD の StructureDef](../SampleMods/StarLoft/XML/StructureDef/Structure.xml) は、森に 2～4 か所建つ塔に `StarLoftLoft` の図面を指定している。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <StructureDef>
    <ID>StarLoftWatchtower</ID>
    <Layout>Tower</Layout>
    <Kind>Tower</Kind>
    <MinLevel>1</MinLevel>
    <MaxLevel>8</MaxLevel>
    <Biomes>
      <li>Forest</li>
    </Biomes>
    <Label>星見やぐら</Label>
    <Motif>2</Motif>
    <Small>true</Small>
    <MinCount>2</MinCount>
    <MaxCount>4</MaxCount>
    <FixBuildID>StarLoftLoft</FixBuildID>
  </StructureDef>
</Defs>
```

## どの建物に使えるか

- **都市** は `StructureDef` の `Settlement` コンポーネントに `Biome` と `FixBuildID` を指定する。世界生成の最終年に本島の指定バイオームに 1 か所建つ。名前と説明は同じ ID で翻訳できる。滅んでも再生成しない。
- **塔・砦・地下迷宮** は `StructureDef` で指定する。図面が階数と地形を決める。図面を指定しない建物は `GeneratorID` で[生成処理](../XML/StructurePartsDef/Structures.xml)、`DepthBandID` で[階数の範囲](../XML/StructureDef/Structures.xml)を指定する。塔は地上と上階、地下迷宮は地上と地下階を持ち、地下は最大 50 層。魔術師の塔、記念建築、群れの拠点、山の横穴、フラシア、特別な歴史イベント用の建物には固定図面を指定できない。
- 施設区画と郷土の装飾は都市に使う。通常の建物でも家具・作業台・階段・昇降機・生物を指定できる。通常の戦利品や敵の抽選も行う。

[スペクウィング](../XML/StructureDef/Structures.xml)は [StructureDef の `Specwing`](../XML/StructureDef/Structures.xml) が [同名の図面](../XML/StructurePartsDef/FixBuild.xml)を参照する。`Settlement` で `<Residents>Fairy</Residents>` を指定すると妖精の多い、衛兵のいない街になる。標準の住民構成を使う場合は `Residents` を省く。

## 地図を描く

[星見やぐらの StructurePartsDef](../SampleMods/StarLoft/XML/StructurePartsDef/FixBuild.xml) の `Components/li` に `FixBuild` を置く。各階を `Floors/li` に 1 枚ずつ置き、階段・家具・生物の位置をそれぞれ `Stairs/li`、`Fixtures/li`、`Spawns/li` に書く。

横幅は `RadiusX × 2 + 1`、縦幅は `RadiusY × 2 + 1`。半径は横 1～23、縦 1～18。全階が同じ大きさになる。各階の中心を原点とし、東へ進むほど `X`、南へ進むほど `Y` が増える。上が北。地表の `Z` は 0、2 階は 1、地下 1 階は -1。地表を含め、途中の階を抜かさず書く。記述順は自由。左右の字下げは無視し、地図の中には空白を入れない。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <StructurePartsDef>
    <ID>StarLoftLoft</ID>
    <Components>
      <li>
        <ID>FixBuild</ID>
        <Class>FixBuild</Class>
        <RadiusX>4</RadiusX>
        <RadiusY>4</RadiusY>
        <Floors>
          <li>
            <Z>0</Z>
            <Map>
,,,,,,,,,
,,#####,,
,#o...o#,
,#.....#,
,#.....#,
,#.....#,
,#o...o#,
,,##+##,,
,,,,R,,,,
</Map>
          </li>
          <li>
            <Z>1</Z>
            <Map>
_________
__=====__
_=======_
_=======_
_===.===_
_=======_
_=======_
__=====__
_________
</Map>
          </li>
        </Floors>
        <Stairs>
          <li>
            <ID>Stairs</ID>
            <X>0</X>
            <Y>0</Y>
            <Z>0</Z>
          </li>
        </Stairs>
        <Fixtures>
          <li>
            <ID>Scope</ID>
            <ItemID>CrownScope</ItemID>
            <X>0</X>
            <Y>-3</Y>
            <Z>1</Z>
          </li>
          <li>
            <ID>Lamp</ID>
            <ItemID>CrownLamp</ItemID>
            <X>2</X>
            <Y>1</Y>
            <Z>1</Z>
          </li>
        </Fixtures>
        <Spawns>
          <li>
            <ID>Hawk</ID>
            <CreatureID>Hawk</CreatureID>
            <X>-2</X>
            <Y>-1</Y>
            <Z>1</Z>
          </li>
        </Spawns>
      </li>
    </Components>
  </StructurePartsDef>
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
| `Fixtures/li` | `ItemID` に[機能家具](../XML/ItemDef)か[作業台](../XML/ItemDef/Workshop.xml)のベースアイテム ID を指定する。 |
| `Decorations/li` | `Kind` に `Plant`、`Emblem`、`Rug`、`Seat`、`Table`、`Bed` のいずれかを指定する。街の歴史で生まれた意匠を使う。 |
| `Fields/li` | 地表の地面・草地に `Width` × `Height` の畑を作る。 |
| `Houses/li` | 施設の `Kind` と幅・高さ、入口の向き `Door` を指定する。巨樹の外壁は `<Wall>tree</Wall>`。壁のない住居は `<Kind>Home</Kind>` と `<Open>true</Open>` を指定する。 |
| `Stalls/li` | 壁のない売り場。種類は `Market`、`Tavern`、`Smith`、`Magic`。[露店の会計](XML/ShopDesign.md)も利用できる。 |
| `Spawns/li` | `CreatureID` または `ResidentID` で[動物・魔物・住民](FixSpawn.md)を 1 体指定する。固有住民は ID につき世界で 1 人まで。 |

施設区画には外周込みで `Width`、`Height` ともに 6 マス以上の床が必要。外周 1 マスは壁か通路になる。扉や売り場の向き `Door` は `North`、`South`、`East`、`West`。品ぞろえを指定する店では `ShopID` に [ShopDef](XML/ShopDesign.md) の ID を入れる。施設種別は店から取得するため、`Kind` は省略する。

ギルド支部は `Houses/li` で指定する。施設の種類を示す欄には `<GuildID>Fighters</GuildID>` のように [GuildDef](../XML/GuildDef/Guilds.xml) の ID だけを書く。`Kind`・`ShopID` との併記、同じ配置内での同一ギルドの重複、露店への指定はできない。開設には室内に担当者を配置できる空き床が必要。固定配置の集落では指定した建物にだけ支部ができる。

```xml
<Houses>
  <li>
    <ID>TrainingHall</ID>
    <GuildID>Fighters</GuildID>
    <Z>0</Z>
    <X>-9</X>
    <Y>2</Y>
    <Width>7</Width>
    <Height>7</Height>
    <Door>East</Door>
  </li>
</Houses>
```


## 既存の図面を変更する

MOD の `XML/Patches/` に `DefPatch` を置く。次の例では星見やぐらの `Spawns` にタカをもう 1 体追加する。パッチを別の MOD に入れる場合は `StarLoft` を前提 MOD に指定する。

```xml
<DefPatches>
  <DefPatch>
    <Type>StructurePartsDef</Type>
    <ID>StarLoftLoft</ID>
    <Set>
      <Components>
        <li>
          <ID>FixBuild</ID>
          <Spawns>
            <li>
              <ID>SecondHawk</ID>
              <CreatureID>Hawk</CreatureID>
              <X>2</X><Y>-1</Y><Z>1</Z>
            </li>
          </Spawns>
        </li>
      </Components>
    </Set>
  </DefPatch>
</DefPatches>
```

`Set` は `Components` 内の `FixBuild`、その中の `Spawns` を `ID` で照合する。既存の `Hawk` は残り、新しい `SecondHawk` が加わる。配置を移動する場合は既存の `ID` と変更する座標だけを書く。`Floors` は各 `li` に `ID` がないため一覧全体を置き換える。変更しない階を含めて全階を書く。詳しくは[継承とパッチ](XML/Inheritance.md)を参照。

図面の幅・高さ、階の重複、隣接階を結ぶ階段や昇降機の有無、設備同士の重なり、未定義の家具・生物などを読み込み時に検査する。通路のつながりや支えの位置は実際に歩いて確認する。
