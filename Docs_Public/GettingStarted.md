# はじめての MOD　酒場に焼き菓子を追加する

[製作ガイド](README.md) ・ [前提と競合](Modding.md) ・ [サンプル](XML/Mods.md)

酒場で「旅人の焼き菓子」を売る MOD を作ります。以下の 3 ファイルを UTF-8 で保存してください。DLL や開発環境は不要です。

```text
Mods/
  TrailFood/
    Mod.xml
    XML/
      ItemDef/Trail.xml
      Patches/Tavern.xml
```

## 1. MOD を登録する

`Mods/TrailFood/Mod.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Mod id="TrailFood" name="旅の保存食" version="1" order="10">
  <Requires>
    <li id="Core" minVersion="55" />
  </Requires>
</Mod>
```

`id` はこの MOD の識別子、`name` は一覧の表示名です。ほかの MOD や利用者の設定から参照されるため、公開後は同じ `id` を使い続けます。

## 2. 食べ物を作る

`Mods/TrailFood/XML/ItemDef/Trail.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <ItemDef>
    <ID>TrailCake</ID>
    <Label>旅人の焼き菓子</Label>
    <CategoryID>Food</CategoryID>
    <IsBase>true</IsBase>
    <Components>
      <li>
        <ID>Food</ID>
        <Class>Food</Class>
        <Material>Grain</Material>
        <Price>4</Price>
        <Power>18</Power>
        <Weight>120</Weight>
        <Nutrients>
          <li><SkillID>Endurance</SkillID><Value>2</Value></li>
        </Nutrients>
      </li>
    </Components>
  </ItemDef>
</Defs>
```

`TrailCake` が品物の ID です。`CategoryID` は品物の分類を、`Class` はどんな働きをする部品かを指定します。ここでは食料に分類し、食べると空腹度を 18 回復し、耐久の経験値を得るようにしました。`Price` は基礎価格、`Weight` はグラム単位の基礎重量です。

## 3. 入荷表に加える

`Mods/TrailFood/XML/Patches/Tavern.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>ShopDef</Type>
    <ID>Tavern</ID>
    <Append>
      <StockEntries>
        <li>
          <ID>TrailFoodCakeSale</ID>
          <ItemID>TrailCake</ItemID>
          <Count>3</Count>
        </li>
      </StockEntries>
    </Append>
  </DefPatch>
</DefPatches>
```

[酒場の定義](../XML/ShopDef/General.xml) の `StockEntries` に 1 行加えます。`TrailFoodCakeSale` は酒場内で一意な入荷行の ID、`ItemID` が手順 2 の品物の ID です。`Count` を変えると入荷数が変わります。

## 4. 試す

1. ゲームを起動し、タイトルの **MOD一覧** を開きます。「旅の保存食」に `[+]` が付いていることを確認します。無効なら Enter で有効にし、R → Y で保存して再起動します。
2. バックアップを取ってから新しい世界で冒険を始め、酒場の商品棚を調べます。酒場がない集落もあります。
3. 表示されないときは、`TrailFood` の直下に `Mod.xml` があるか、拡張子が `.xml.txt` になっていないか、`TrailCake` の大文字と小文字が一致するかを確認します。編集後はゲームを起動し直します。

[起動時のエラーと復旧方法](Modding.md#起動に失敗したら) ・ [ほかの店や確率付きの入荷](XML/ShopDesign.md)

## 5. 配布する

`TrailFood` フォルダを丸ごと ZIP にします。利用者に「解凍した `TrailFood` を `Mods` に置く」と伝えます。自分の `ModList.xml`、ゲーム本体、セーブファイルは含めません。

英訳を追加する場合は `Mods/TrailFood/Language/English/XML/ItemDef.xml` を作り、同じ ID に訳を付けます。

```xml
<Language>
  <Def id="TrailCake" name="Wayfarer's Cake" />
</Language>
```

次は [親の設定を引き継いだ別の品](XML/Inheritance.md) や [料理と食材の定義](../XML/ItemDef/Foods.xml) を参照できます。
