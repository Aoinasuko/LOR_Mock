# 街や村の機能家具

普通の街・村でも、[スペクウィング](TreeCity.md)で使われる14種類の家具を利用できる。足元か隣で **b** を押し、方角と家具を選ぶ。足元は **5** または **.** 。使い方と材料は[家具の一覧](TreeFurniture.md)を参照。

## 戦士ギルドで稽古する

地上で **@ → ギルド支部を訪れる → 戦士ギルド** を開く。最後の行の **枝組みの稽古人形** を選ぶと、設置場所まで歩いていける。人形の記号は `Y`。武器を持っていればその武器の技能、素手なら格闘が伸びる。

| [戦士ギルドの一覧](Images/GuildDummyMenu.png) | [稽古場に到着](Images/GuildDummyArrival.png) |
| --- | --- |
| ![一覧にある稽古人形への案内](Images/GuildDummyMenu.png) | ![稽古人形のそばに立つ旅人](Images/GuildDummyArrival.png) |

## どこに置かれるか

| 場所 | 家具 |
| --- | --- |
| 戦士ギルドのある集落 | 稽古人形。衛兵宿舎、役場、広場の順に設置場所を探す |
| 魔術師ギルドのある集落 | 星見の筒。魔法店、役場の順に設置場所を探す |
| 民家 | 暖炉か焼き台。30%で吊り鉢も置く |
| 宿 | 吊り寝台。75%で腰掛けも置く |
| 酒場 | 醸造樽。65%で熟成棚、75%で腰掛けも置く |
| 雑貨店 | 65%で熟成棚を置く |
| 鍛冶屋 | 炭焼き窯 |
| 魔法店 | 蛍灯 |
| 衛兵宿舎 | 糧食機 |
| 役場 | 蛍灯 |
| 寺院・教会 | 風鈴か吊り鉢 |
| 広場 | 井戸 |

店や住居がない場合や、設置できる空きマスがない場合は置かれない。備え付けの家具は自由に使える。持ち去る場合は窃盗になる。撤去したものは商品の再入荷では復活しない。

## 配置を変更する

[FurniturePlacementDef](../XML/FurniturePlacementDef/TownFurniture.xml) を上から順に処理する。住民の持ち場、商品棚、作業台、既存の家具、出入口の周囲などを避け、集落ごとに位置を決める。プレイヤーが新しく作る集落も対象。[固定図面](FixBuild.md)を使う都市は図面の配置に従う。

```xml
<Defs>
  <FurniturePlacementDef>
    <ID>training</ID>
    <Service>Training</Service>
    <Rooms>
      <li>Barracks</li>
      <li>Hall</li>
      <li>None</li>
    </Rooms>
    <Items>
      <li>crownDummy</li>
    </Items>
  </FurniturePlacementDef>
  <FurniturePlacementDef>
    <ID>kitchen</ID>
    <Rooms>
      <li>Home</li>
    </Rooms>
    <Items>
      <li>crownHearth</li>
      <li>crownGrill</li>
    </Items>
  </FurniturePlacementDef>
  <FurniturePlacementDef>
    <ID>garden</ID>
    <Rooms>
      <li>Home</li>
    </Rooms>
    <Items>
      <li>crownHerb</li>
    </Items>
    <Chance>30</Chance>
  </FurniturePlacementDef>
</Defs>
```

- `ID` は設定ごとに一意にする。`Items` に [ToolDef](../XML/ToolDef/Tools.xml) の機能家具のIDを `li` ごとに1つ書く。候補のうち1点を選ぶ。
- `Rooms` は対象の施設IDを `li` ごとに指定する。通常は該当する部屋ごとに配置する。`None` は広場。
- `Service` を指定すると、該当サービスの支部がある集落でだけ配置する。`Rooms` の先頭から調べ、最初に置けた1点で終わる。
- `Chance` は空きのある部屋ごとの抽選率。0～100で指定し、省略時は100。
