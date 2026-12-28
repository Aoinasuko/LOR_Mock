# ShopDef　店の種類と入荷

[通常の店舗と共通設定](../../XML/ShopDef/General.xml)　｜　[専門店・塔の魔術師](../../XML/ShopDef/Specialty.xml)　｜　[売り場の配置](../FixBuild.md)

店の種類ごとに、店名、営業時間、入荷周期、品目、販売数、入荷条件を1件の `ShopDef` にまとめる。たとえばパン屋でパンを8個売る場合は `Bakery` の `Bread` 行の `Count` を8に変更する。ほかの店と建物の配置には影響しない。

## 店の種類と配置先

| 施設 `FacilityID` | 通常店のID | 主な商品 | 固定配置で使う店のID |
| --- | --- | --- | --- |
| `Market` | `Market` | 日用品、薬、食料、種、素材、携帯作業台 | `Bakery` パン屋、`Drinks` 飲み物と軽食、`SpecwingGoods` 樹上都市の雑貨店 |
| `Magic` | `Magic` | 魔法書、巻物、杖、薬、製本用品 | `Bookshop` 書店、`TowerMage` 塔の魔術師 |
| `Smith` | `Smith` | 武器、防具、矢、技能書、加工材料、作業台 | 樹冠の鍛冶屋も `Smith` |
| `Tavern` | `Tavern` | 食料、薬、調理用品、調味料 | 幹の中の酒場も `Tavern` |

- [StructurePartsDef](../../XML/StructurePartsDef/Display.xml) の `Facility` が集落案内で使う記号、色、出現条件を持つ。地図には通常の床や壁を表示し、施設の利用は担当者との会話で行う。店主の生まれる上記4施設には、それぞれ `Default` が `true` の店を1つ置く。宿には店主が生まれないため、寝袋は雑貨店で扱う。
- [StructurePartsDef](../../XML/StructurePartsDef/FixBuild.xml) の `FixBuild` 内の `Stalls/li` や `Houses/li` に `<ShopID>Bakery</ShopID>` と書くと、その店の `FacilityID` が使われる。`Kind` と `ShopID` は同時に指定できない。`Kind` だけならその施設の通常店になる。
- 塔上の魔術師には `WizardTower` が `true` の魔法店を割り当てる。該当店は1件まで。指定がなければ通常の魔法店を使う。
- 店舗の在庫、棚、店主、次の入荷日は個別に保存する。`Shopfront.DefinitionId` は店種、`Item.ShopId` は支払い先の店主の個体番号を表す。別の街に同種の店があっても会計は独立している。

## 店を追加する例

MODの `XML/ShopDef/Bakeries.xml` に置く例。本体の `MarketBase` に雑貨店の施設IDと営業時間が設定されている。店名と商品だけを書けばよい。固定図面の店から `VillageBakery` を参照する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <ShopDef Parents="MarketBase">
    <ID>VillageBakery</ID>
    <Label>村のパン屋</Label>
    <StockEntries>
      <li><ID>BreadSale</ID><ItemID>Bread</ItemID><Count>8</Count></li>
      <li><ID>PearSale</ID><ItemID>Pear</ItemID><Count>3</Count><Chance>40</Chance></li>
    </StockEntries>
  </ShopDef>
</Defs>
```

`ShopBase` は全店の共通設定、`MarketBase` は雑貨店系の基本条件。`GeneralStoreBase` は一般の雑貨店と樹上都市の雑貨店が共有する入荷内容を持つ。`MagicBase` は通常の魔法店、書店、塔の店が共有する。これらは `AbstractID` の付いた抽象親で、図面から直接指定できない。一覧は省略すると継承する。全行に ID がある一覧では、同じ ID の行を更新し、新しい ID の行を末尾に加える。たとえば `<StockEntries />` は継承元の固定商品をすべて外す。

## 営業時間と入荷条件

| 項目 | 意味 |
| --- | --- |
| `OpenMinute` / `CloseMinute` | 0時からの分数。標準は360から1320まで。開店時刻を含み、閉店時刻を含まない。日付をまたぐ場合は開店時刻を大きくする。終日営業は0と1440 |
| `MinDays` / `MaxDays` | 入荷間隔の下限と上限。各1～365日。店主の性格による補正後もこの範囲に収める |
| `UnidentifiedPercent` | 新規入荷した武器・防具・薬・魔法書・巻物・杖が未鑑定になる確率。0～100%。記録媒体は除く。返却や支払いで再抽選しない |
| `TreeFurniture` | 樹上の機能家具を1回に入荷する点数。省略時は0。`SpecwingGoods` では1 |
| `OpeningBook` | 塔の魔術師が開店時に追加する魔法書1冊のレアリティ。ユニーク不可。通常入荷では補充しない |

扉の施錠、店主の休息、売買、会計、作業台の利用は同じ営業時間を参照する。露店や塔の店には施錠する専用の扉がない。

### 固定商品と条件付き商品

`StockEntries` は通常の商品、`KeepKinds` は通常入荷から残す品種、`Extras` は絞り込み後に加える商品。書店は `KeepKinds` に `li` として `Book`、`Manual`、`Scroll`、`Journal` を並べ、さらに白紙の魔法書と手帳を各2点加える。地域の発明品とユニーク品は絞り込みで消えない。

`StockEntries` と `Extras` の1行を `li` とする。

| 項目 | 内容 |
| --- | --- |
| `ID` | この店の行ID。`StockEntries` と `Extras` をまたいで一意。抽選に店主の番号、日付、行IDを使用する |
| `ItemID`、`MaterialID`、`Rarity` | ベース品のID、任意の材質、任意のレアリティ。省略したレアリティはコモン。金貨、不老不死の血、ユニークの定期入荷は不可 |
| `Count`、`Chance` | 数は1～99個。確率は0～100%、省略時100%。1行につき1度判定し、当選したら指定個数を作る |
| `TownKind`、`Polity`、`MinYear`、`MinMerchantLevel` | 集落の種類、政体、年、店主の最低レベル。指定した条件をすべて満たす店が対象 |
| `TechnologyKind` と `MinStage` | 薬 `Potion` または防具 `Armor` の発明がその集落に伝わっていること。段階の省略時は1 |
| `Class` | 許可済みDLLの `Stock_Behavior.Quantity` が当選後の個数を0～99個に調整する。`Class` に名前空間を含む型名を指定する |

### 店主や世界に応じた商品

`Generators` の中に `<li><ID>Wands</ID><Count>3</Count></li>` のように指定する。抽選方式を特定するIDは店内で重複できない。

| ID | 店の設定と処理 |
| --- | --- |
| `Equipment` | `Count` はコモンから順に何段階の武器・防具を置くか。1～5。さらに地域の装備候補を部位ごとに選ぶ |
| `SpellCatalog`、`SpellSchool` | 固定術の書物と、店主の習得術・地域の発明を反映した書物。`SpellSchool` の `Chance` は未習得の魔法書を追加する確率 |
| `Wands` | `Count` 本の杖を、その時代に杖へ込められる呪文から作る |
| `Tributes`、`Containers`、`Foods`、`FieldGoods` | 交換品、容器、食料、看板・檻・塗布用品などの分類ごとに品ぞろえを作る |
| `Torch` | `Count` 本の松明を置く |
| `Healing`、`Antidote`、`MagicPotion`、`MutationPotion`、`RandomPotion` | 治癒、解毒、魔力、変異、世界で発明された薬の抽選 |
| `Prosthesis` | `Chance` で義手または義足の片方を入荷する。標準は20%で各10% |
| `Arrows`、`Manual` | 材質別の矢、すでに発見された技能書 |
| `Cooking`、`Seeds`、`Research` | 調理用品、地域の種、発見済みの薬や液体と関連する植物 |

### 携帯作業台と材料

`WorkshopEntries` に `li` ごとの `ID`、`BenchID` または `PartID`、`Count` を書く。これが携帯作業台や加工素材の販売先になる。[作業台](../../XML/ItemDef/Workshop.xml)の `Shops` は設置・伝授する施設を示す。`Rotations` は `li` ごとに `ID`、`MaterialGroup`、`Count` を指定し、常備する材料を除いた各系統から1種ずつ選ぶ。

## 既存の店に商品を追加する

[山守の斧](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml)は鍛冶屋 `Smith` に1本追加する。[川開きの祭り](../../SampleMods/RiverFair/XML/Patches/ShopDef.xml)は500年以降の街の酒場 `Tavern` に釣り餌を3点追加する。パッチは継承展開前に処理するため、雑貨店の共通在庫に商品を加える場合は `<AbstractID>GeneralStoreBase</AbstractID>` を指定する。

[通常の入荷処理](../../src/Features/Trade/Markets.cs)の最後に、DLLの `OnDelivery` を呼び、商品棚へ並べる。売れ残った通常入荷品だけを交換する。買い取った品、手元にある未払い品、店主の私物、備え付けの作業台はそのまま。隊商による売買やギルドの注文は別々に処理する。
