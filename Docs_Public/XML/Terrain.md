# 地形・植生・構造物

## 世界と気候

[WorldGenDef の World](../../XML/WorldGenDef/WorldTerrain.xml) が 100,000 × 100,000 マスの陸地と水域を決める。地形はシードと座標から必要な範囲だけ計算する。

| 項目 | 本体の設定 |
| --- | --- |
| MinSeaWidth / MaxSeaWidth | 外周の海は 300～700 マス。湾と海峡ではさらに内陸へ入り込む。 |
| Islands / MinRadius / MaxRadius | 離島 12 個。半径 1,250～5,000 マスの範囲で海岸に合わせる。 |
| RiverPairs / CrossRiver | 中央の川、左右各 3 本の川、東西を横断する川を作る。 |
| MinLakeRadius / MaxLakeRadius / LakeSpacing | 2,100 マス角の区画ごとに、半径 100～200 マスの湖を内陸に置く。出発地の近くには置かない。 |

川と湖は、世界地図・建設候補・街道の橋で同じ水域を参照する。湖では池に生息する魚が釣れる。海峡や湾に隔てられた半島では、街道は内陸へ迂回する。経路を確保できなければ別の集落との接続を試す。固定図面の街は首都まで街道が通せる候補地を選ぶ。

[BiomeDef](../../XML/BiomeDef/Biomes.xml) の `Climate` は −5～+5 の気候帯を表す。実際の気温とは別に扱う。`Zone` の間を補間し、隣り合う陸地の気候差を 2 以内に収める。中間の候補が足りない組み合わせは起動時に検出する。`Weight` は気候帯の幅と同じ帯にある候補の出現率に影響する。

## 地形の重なり

[TerrainDef](../../XML/TerrainDef/Surfaces.xml) の `Layer` は下から `Ground`（地盤）、`Liquid`（水や溶岩）、`Floor`（床・橋）、`Object`（木・柱など）、`Trap`（罠）。`UnderlyingID` は下層の TerrainDef を参照する。橋の下には建設前の水域が残る。床の罠と箱の罠は同じ定義を使い、個別に解除できる。

```xml
<TerrainDef>
  <ID>Hedge</ID>
  <Label>生け垣</Label>
  <Layer>Object</Layer>
  <UnderlyingID>Grass</UnderlyingID>
  <Glyph>h</Glyph>
  <Color>7CBD59</Color>
  <Natural>true</Natural>
  <Vegetation>true</Vegetation>
  <Opaque>true</Opaque>
  <Walkable>false</Walkable>
</TerrainDef>
```

- `Glyph` は表示記号。`Variants` に `li` で別の記号も指定できる。`Color` は RGB の 16 進 6 桁。省略時はバイオームの色を使う。
- `Natural` を有効にすると BiomeDef の `Cover` で `Terrain` に ID を指定できる。`Chance` は昇順の累積百分率。残りは地面になる。
- `Walkable` は通行、`Open` は落下する空間、`Opaque` は視線の遮断、`Bearing` は建物の支持を決める。`Soil` は耕作できる地盤、`Vegetation` は燃える植物、`WaterColumn` は深さを持つ水域に使う。
- DLL では `TerrainSurface.TryResolve` で ID を解決し、`Tile.Surface` で地形の性質、`Tile.LayerID` で指定した層の ID を取得する。

## 植物と構造物

[PlantDef](../../XML/PlantDef/Plants.xml) の `IsBase` が有効な植物から世界固有種を作る。原種の `Biomes` 内に生息し、成熟日数・収穫量には個体差がある。`IsCrop` が有効なら作物として扱う。原種に指定した季節・土壌・宿主などの生育条件は固有種にも適用する。

[StructureDef](../../XML/StructureDef/Structures.xml) は `Priority` が高い候補から配置を試す。`StructureClass` には登録済みの `Structure_Behavior` 派生クラスを指定できる。`CanPlace` で立地を判定し、`CarveFloor` で各階の形を調整する。山腹の 6 種は `Resanagia.Structure_Mountain` を使い、急峻な標高 8 以上の地点に横穴を設ける。
