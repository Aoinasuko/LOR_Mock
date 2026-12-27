# バイオームと構造物の XML

世界を作るときに [BiomeDef](../XML/BiomeDef/Biomes.xml) の地形候補を使い、500 年の歴史を進めながら [StructureDef](../XML/StructureDef/Structures.xml) の設計に従って建造物や遺跡を配置する。設計の変更は新しい世界で確かめる。バイオームや設計の番号は定義の順序で変わるため、開発中のデータ変更後に以前のセーブを読み直す運用は想定しない。

## 固定図面を使う

都市は [SettlementDef](../XML/SettlementDef/Structures.xml)、塔・砦・地下迷宮は `StructureDef` の `FixBuildID` から [FixBuildDef](../XML/FixBuildDef/FixBuild.xml) の図面を呼び出せる。[地図と設備の書き方](FixBuild.md)、[生物の指定配置](FixSpawn.md)、[サンプルMOD](../SampleMods/StarLoft)を参照。

## 現存する集落の数

[SettlementRuleDef](../XML/SettlementRuleDef/WorldTerrain.xml) で、元年の件数を `MinTowns` と `MaxTowns`（標準 50～70）、500 年後の目標を `MinSurvivingTowns` と `MaxSurvivingTowns`（標準 120～150）で指定する。戦争で滅んだ集落や、放棄される開拓地は現存数から除外して補う。詳しくは[500年後の集落と山の横穴](MountainSettlements.md)を参照。

## 湿地を追加する

MOD の `XML/BiomeDef/Marsh.xml` に次の定義を置く。`Marsh` は新しい ID。C# の列挙型への追記は不要。

```xml
<Defs>
  <BiomeDef>
    <ID>Marsh</ID>
    <Label>湿地</Label>
    <Zone>4</Zone>
    <Weight>30</Weight>
    <Glyph>%</Glyph>
    <Color>71C398</Color>
    <Elevation>2</Elevation>
    <Wet>true</Wet>
    <Wildlife>Forest</Wildlife>
    <Cover>
      <li><Terrain>Berry</Terrain><Chance>10</Chance></li>
      <li><Terrain>Tree</Terrain><Chance>20</Chance></li>
      <li><Terrain>Grass</Terrain><Chance>85</Chance></li>
    </Cover>
  </BiomeDef>
</Defs>
```

この例では草原と同じ気候区に湿地のまとまりができる。草原の重みが 100 でほかの候補がなければ、各地域が湿地になる確率は 30 / 130。世界の中央付近は冒険の出発地点として草原を保つ。

| 要素 | 使い方 |
| --- | --- |
| `ID`、`Label` | 参照用 ID と表示名。ID は一意で大文字と小文字を区別し、数字で始めず、空白や単独の `*` を避ける。標準 10 種の ID は残す。 |
| `Zone`、`Weight` | 陸地は 0 ～ 8 の各気候区に最低 1 種。重みは 1 ～ 10000。`-1` は `Ocean` 専用。[WorldTerrainDef](../XML/WorldTerrainDef/WorldTerrain.xml) の `PatchSize` は分布のまとまりの目安で 32 ～ 5000 タイル。標準は 900。 |
| `Glyph`、`Color` | 地図の記号 1 文字と 6 桁の RGB 色。記号は空白を除く半角英数字・記号から選ぶ。漢字や複数文字は読み込み時にエラーになる。 |
| `Elevation`、`Steep` | 標高の基準値は 0 ～ 90。`<Steep>true</Steep>` の地域では起伏が大きく、川に滝ができることがある。 |
| `Wet` | `<Wet>true</Wet>` で水に種を流す植物が繁殖しやすくなる。 |
| `Oasis`、`Magma` | `<Oasis>true</Oasis>` で泉の候補を配置する。`Magma` は −25 ～ 0。地形の起伏が指定値の 1/10 未満の裸地を溶岩にする。0 に近いほど溶岩が増える。省略時はこの変化を起こさない。 |
| `Cover` | 各 `li` に地形 `Terrain` と**累積百分率** `Chance` を指定し、百分率の小さい順に並べる。上の例は木の実 10%、木 10%、草 65%、残りの 15% は裸地。海岸、川や街道は後から重なる。 |

陸地の `Cover` には `Ground`、`Rock`、`Tree`、`Berry`、`Grass`、`Lava`、`Oasis` が使える。岩と溶岩だけでは通行できないため、歩ける土地を残す。気候区 0 ～ 8 の標準配置は雪山・雪原・森林、山岳・草原・ジャングル、火山地帯・溶岩地帯・砂漠の 3 行。世界の種で向きと境界が変わる。

### 動植物と資源

- `<Wildlife>Forest</Wildlife>` は森林と同じ動物を出す指定。独自に用意するときは [WildlifeDef](../XML/WildlifeDef/Wildlife.xml) に `ID` が `Marsh` の生息域と `Color` を登録する。[動物の例](../XML/CreatureDef/Animals.xml)と同じく `wildAnimal` を継承した `CreatureDef` の `WildlifeID` を `Marsh` にし、10 ～ 15 種を用意する。
- 生成される植物には追加した地域も選ばれる。固定の植物を育てたい場合は [PlantDef](../XML/PlantDef/Plants.xml) の `Biomes` に `<li>Marsh</li>` を加える。鉱石や樹種の産地は [ResourceDepositDef](../XML/ResourceDepositDef/Geology.xml) の `Biomes` で指定できる。

## 湿地に生まれる迷宮を追加する

上の湿地を追加した後、以下の 3 ファイルを MOD に置く。ファイル名はそれぞれ `Reeds.xml` で構わない。

[FloorGeneratorDef](../XML/FloorGeneratorDef/Structures.xml) は各階の作り方を決める。`XML/FloorGeneratorDef/Reeds.xml` に次を置く。

```xml
<Defs>
  <FloorGeneratorDef>
    <ID>reedGallery</ID>
    <Floors>
      <li>
        <Code>
          <li><Command>Maze</Command></li>
          <li>
            <Command>Room</Command>
            <Args>
              <li>-3</li>
              <li>1</li>
              <li>1</li>
              <li>1</li>
            </Args>
          </li>
          <li>
            <Command>Join</Command>
            <Args>
              <li>4</li>
              <li>-3</li>
            </Args>
          </li>
        </Code>
      </li>
      <li>
        <Code>
          <li><Command>Cavern</Command></li>
        </Code>
      </li>
    </Floors>
  </FloorGeneratorDef>
</Defs>
```

[DepthBandDef](../XML/DepthBandDef/Structures.xml) は階数を抽選する。`XML/DepthBandDef/Reeds.xml` に次を置く。

```xml
<Defs>
  <DepthBandDef>
    <ID>reedDepth</ID>
    <Bands>
      <li><Weight>3</Weight><Min>3</Min><Max>5</Max></li>
      <li><Weight>1</Weight><Min>6</Min><Max>8</Max></li>
    </Bands>
  </DepthBandDef>
</Defs>
```

[StructureDef](../XML/StructureDef/Structures.xml) では本体の抽象親 `mazeFamily` から `Layout` と `Kind` を継承する。`XML/StructureDef/Reeds.xml` に次を置く。

```xml
<Defs>
  <StructureDef Parents="mazeFamily">
    <ID>reedMaze</ID>
    <Label>葦の迷宮</Label>
    <Motif>2</Motif>
    <GeneratorID>reedGallery</GeneratorID>
    <DepthBandID>reedDepth</DepthBandID>
    <MinLevel>18</MinLevel>
    <MaxLevel>32</MaxLevel>
    <Biomes><li>Marsh</li></Biomes>
    <MinCount>3</MinCount>
    <MaxCount>5</MaxCount>
  </StructureDef>
</Defs>
```

この迷宮は湿地だけに出現する。湿地の面積を考慮して生成数を 3～5 か所に絞った。階数は 75% で 3 ～ 5 階、25% で 6 ～ 8 階。各範囲内でさらに一様抽選する。奇数階は小部屋と通路を足した迷路、偶数階は洞窟になる。水没や瓦礫など既存の地勢 30 種が組み合わさる。

- `Layout` は地表の構造。`Keep` は `<Kind>Fort</Kind>`、`Tower` は `<Kind>Tower</Kind>` に対応する。`Hall`、`Cave`、`Maze`、`Mine`、`Court`、`Palace` には `<Kind>Dungeon</Kind>` を使う。
- `StructureDef` の ID と名前はそれぞれ一意にする。`Motif` は 0 ～ 4 の意匠番号で、危険度にも関わる。塔に `<Wizard>true</Wizard>` を付けると最上階に魔術師が住む。地下施設に `<Memorial>true</Memorial>` を付けると滅びた街を弔う施設の候補に入る。
- `MinLevel` と `MaxLevel` は 1 ～ 200 の範囲で、住人や敵、各階の宝物のレベルを制限する。`Biomes/li` に陸地の ID を1件ずつ書く。`<li>*</li>` は全陸地を許可する。`Ocean` は指定できない。親の設定は、同じ要素を継承先に置いて個別に上書きできる。
- `DepthBandDef` の `Bands/li` ごとに重み `Weight`、最小階数 `Min`、最大階数 `Max` を指定する。地表を除き、地下は最大 50 階、塔は上へ最大 100 階。一般のダンジョンには最低 3 階を推奨する。4階に固定するには、1件だけを指定し `Min` と `Max` を両方4にする。

### 階を作る命令

`Floors/li` が複数ある場合は地表から離れる順に繰り返す。各階の `Code/li` には命令名を `Command` に書き、引数があれば `Args/li` に一つずつ並べる。最初の命令に基本形を一つ指定する。使える命令は次の六つ。外部のプログラムや C# を実行する機能は持たない。

| 命令 | 処理 |
| --- | --- |
| `Tower` | 塔の階を作る |
| `Maze` | 通路と小部屋を組み合わせた迷路を掘る |
| `DenseMaze` | 細い通路が多い迷路を掘る |
| `Cavern` | 自然の洞窟を掘る |
| `Join`（引数 `x`、`y`） | 指定位置から近くの床まで通路をつなぐ |
| `Room`（引数 `x`、`y`、`rx`、`ry`） | 指定位置を既存の床につなぎ、左右 `rx`、上下 `ry` の半径で部屋を掘る |

`Join` と `Room` は基本形の後で使う。中心を (0, 0) とし、右と下が正。`x` は −5 ～ 5、`y` は −4 ～ 4、`rx` は 1 ～ 5、`ry` は 1 ～ 4。外壁を越える部屋は内側に収める。その後でエンジンが階段、踊り場、吹き抜け、地勢による障害を加える。

### 種類ごとの生成数

[StructureRuleDef](../XML/StructureRuleDef/Structures.xml) の `DungeonMin` と `DungeonMax` は通常の `Dungeon` の建物 1 種ごとの生成数を定める。標準は 10～20 か所。上の湿地の迷宮のように `StructureDef` に `MinCount` と `MaxCount` を加えると、その範囲を優先する。

`MinCount` と `MaxCount` は必ず組で指定し、最小値以上の最大値を設定する。最大値はその基本形で使える地勢の数まで。`LandmarkDef` で予約済みの地勢は除く。`Pack` 付きの `StructureDef` には指定できない。

標準の砦 `Fort` 5 種と塔 `Tower` 6 種には、親定義 `keepFamily` と `towerFamily` で `MinCount` を 10、`MaxCount` を 20 に指定している。通常の `Dungeon` 38 種（[山の横穴](MountainSettlements.md) 6 種を含む）と合わせて、計 49 種に同じ生成範囲が適用される。

`Pack` が付いた[群れの洞窟](Strongholds.md)は別枠で、標準では 1 種類につき 20～30 か所。占拠された廃墟も別に 1 種類につき 10～15 か所作る。どちらも [StrongholdRuleDef](../XML/StrongholdRuleDef/Strongholds.xml) で設定する。[各種類の生成数と実例](StructureCounts.md)も参照。

`Quota`（標準 81）は 500 年間の歴史で扱う公共事業や軍事施設、慰霊施設などの建設枠。建設済みの同じ種類の施設を数えながら、[調査](../src/Content/Structures/Survey.cs)で不足分を補う。このため世界全体の建造物数は `Quota` を超える。各 `StructureDef` の調査で通し番号が 4 の倍数のときは、近隣の集落を基準にせず、全土から立地条件に合う候補を探す。

`StructureDef` に `<Small>true</Small>` を付けると、幅と奥行きが各 7 または 9 マスの小型の建物になる。標準では物見やぐら `watchtower`、小さな遺跡 `relicRuin`、丘の祠 `hillShrine` に使う。階数は `<DepthBandID>small</DepthBandID>` で指定し、`DepthBandDef` の `small` にある階数の範囲（`Min` が2、`Max` が3）を使う。地表から塔は上に、遺跡と祠は下に各 2～3 層を作る。

### 地殻変動で生まれるフラシア

`StructureRuleDef` の `FlasiaRolls` と `FlasiaChance` で抽選回数と当選率を指定する。`StructureDef` の `Flasia` に `Cave`、`Ruin`、`Tower`、`Fort` のいずれかを指定すると、15日周期の専用候補になる。[XML記述例と型ごとの条件](FlasiaStructures.md)を参照。

### 歴史に残る構造物と廃墟

[StructureVariantDef](../XML/StructureVariantDef/Structures.xml) の `Names/li` には修飾語を一つずつ、`Hint` には手がかり、`Hazard` には `Rubble`、`Flood`、`Roots`、`Rift`、`Fire` のいずれかを指定する。修飾語は記述順に危険度が上がり、5 段階で頭打ちになる。基礎形と修飾語を合わせた題名の重複は避ける。

歴史上の特定の建物には [LandmarkDef](../XML/LandmarkDef/Structures.xml) で設計を予約する。`Project` で事業、`Form` で `StructureDef` の ID を指定する。`Tower` は魔術師の塔、`Observatory` は天文台、`Labyrinth` は王家の迷宮、`Refuge` は竜の住処。`Aspect` はすべての修飾語を上から順に 0 から数えた番号。四つの指定を一つずつ残し、竜の住処のレベル範囲にはリザナギアの Lv 50 を含める。最初の 3 件は指定先の `StructureDef` の生成数に含む。竜の住処は独立した 1 か所で、同じ設計の竜穴の数には含めない。

湿地に魔術師の塔を 3 層の高さで建てるには、上の `XML/DepthBandDef/Reeds.xml` の `Defs` に次の階数設定を追加する。

```xml
<DepthBandDef>
  <ID>marshTower</ID>
  <Bands>
    <li><Weight>1</Weight><Min>3</Min><Max>3</Max></li>
  </Bands>
</DepthBandDef>
```

続いて `XML/Patches/Tower.xml` で既存の `LandmarkDef` を変更する。ここでは `Depth` に階数設定の ID、`Generator` に生成命令の ID を指定する。地域が狭すぎると建設可能な土地が見つからないことがある。

```xml
<DefPatches>
  <DefPatch>
    <Type>LandmarkDef</Type>
    <ID>Tower</ID>
    <Set>
      <Depth>marshTower</Depth>
      <Generator>gallery</Generator>
      <MinLevel>60</MinLevel>
      <MaxLevel>65</MaxLevel>
      <Biomes><li>Marsh</li></Biomes>
    </Set>
  </DefPatch>
</DefPatches>
```

包囲戦や災害などで集落が滅びると、`<Memorial>true</Memorial>` の施設を近くに建てることがある。開拓村を放棄したときは慰霊施設を建てない。

滅亡した街の廃墟は [RuinRuleDef](../XML/RuinRuleDef/Structures.xml) でレベル範囲、危険度 `Difficulty`、壁の残り方 `WallSurvival` を決める。壁一枚ごとに指定値の逆数の確率で残り、標準の 3 なら約 3 分の 1。扉は取り除かれる。`MinRemnants` と `MaxRemnants` で[遺留品](Markets.md)の点数を指定できる。範囲は 0～32、標準は 1～3。両方を 0 にすると通常商品は残らない。

### 原始人の村

[SettlementVariantDef](../XML/SettlementVariantDef/PrimitiveVillage.xml) では、村ごとの抽選率を `Chance` に 0～100 の整数で指定する。`0` で無効になり、`100` で対象の村がすべて[原始人の村](World.md#原始人の村)になる。対象はプレイヤーが建設した村を除く `Village`。`Glyph` には木製の柵を表す英字か記号を 1 文字指定する。世界地図上の村の記号は `p`。

```xml
<Defs>
  <SettlementVariantDef>
    <ID>default</ID>
    <Chance>5</Chance>
    <Glyph>|</Glyph>
  </SettlementVariantDef>
</Defs>
```

## 確認方法

リポジトリ直下で `dotnet run --project src -c Release -- --validate-data` を実行すると XML の参照と命令を検査できる。標準設定の一括検証は `dotnet run --project src -c Release -- --check --preview`。[DefinitionChecks.cs](../Test/DefinitionChecks.cs) はメモリ上で湿地と専用の塔を追加し、自然地形、動植物、階段、魔術師、宝物の生成と不正な命令の拒否を確認する。
