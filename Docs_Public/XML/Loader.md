# 定義の読み込みと変更

[編集ガイド](README.md)　｜　[継承の規則](Inheritance.md)　｜　[一覧とID参照](Lists.md)　｜　[サンプルMOD](Mods.md)　｜　[DLLの拡張](../ModHooks.md)

## 読み込む順序

1. 本体と有効なMODの順序を決める。DLLは `RegisterDefinitions` で自身が扱う型を登録する。
2. 各パックの `XML/` を再帰的に調べ、パス順に定義を読む。最初のフォルダ名が定義型になる。`XML/NPCDef/Animals.xml` なら `<Defs>` の直下には `<NPCDef>` だけを書ける。ファイル名は自由。同じ型の中では具体定義と抽象親を合わせてIDを一意にする。大文字と小文字を区別する。
3. そのパックの追加定義がそろってから、`XML/Patches/` にある変更を順に適用する。後から読み込むMODの定義はまだ変更できない。
4. 全パックの変更が終わってから継承を解決する。抽象親自体は生成候補に入らない。未定義の親、具体定義への継承、循環参照は読み込みエラーになる。
5. 本体は各型の値と参照先を検査し、ゲーム中で使う表を構築する。DLLに渡す定義も継承解決後の具体定義になる。

## MODから既存の定義を変える

例として `XML/Patches/Dragon.xml` でリザナギアの基礎レベルだけを変更する。本体の [Uniques.xml](../../XML/NPCDef/Uniques.xml) はそのまま残せる。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>NPCDef</Type>
    <ID>Resanagia</ID>
    <Set>
      <BaseLevel>57</BaseLevel>
    </Set>
  </DefPatch>
</DefPatches>
```

対象は `Type` と `ID` で指定する。抽象親を変更するときは `ID` の代わりに `<AbstractID>MonsterBase</AbstractID>` と書く。1件の `DefPatch` には一つの操作を書く。

| 操作 | 動作 |
| --- | --- |
| `Set` | 指定した値を変更する。入れ子の項目は差分を反映する。ID付きの一覧はID単位で更新し、IDのない一覧は全体を置き換える |
| `Append` | 対象に直接書かれた一覧の末尾に行を足す。例は [鍛冶屋に山守の斧を追加するパッチ](../../SampleMods/RangerTools/XML/Patches/ShopDef.xml)。親から受け継ぐ一覧を全ての子で増やしたいときは親に適用する |
| `<Remove />` | 指定した定義全体を削除する。参照元の変更も必要になる |

同じ型とIDをもう一度定義するとエラーになる。別のMODに依存する変更は [Mod.xml](../Modding.md) に前提MODを記載する。

## DLLと本体の境界

DLL API 2 では `ModRegistry.Table("ExampleDef", read)` で型を登録できる。ファイルは `XML/ExampleDef/` に置く。`ModApi.ReadDefinitions("NPCDef")` などで既存の定義を参照する。値は `row.Element("ID")` のように子要素から取得する。

- [DefinitionCatalog.cs](../../src/Engine/Modding/DefinitionCatalog.cs) が読み込み、出典の追跡、パッチ、継承を担当する。[DefinitionFields.cs](../../src/Engine/Modding/DefinitionFields.cs) は一覧と個別項目を区別する。[DefinitionLists.cs](../../src/Engine/Modding/DefinitionLists.cs) と [DefinitionReferences.cs](../../src/Engine/Modding/DefinitionReferences.cs) は `li` ごとの値と、指定された型のIDを解決する。
- [ComponentSchemas.cs](../../src/Components/Data/ComponentSchemas.cs) と[分野別の登録表](../../src/Components/Data)が46型と組み込み部品の対応を定める。[DomainRows.cs](../../src/Engine/Modding/DomainRows.cs) が各定義を分野別の行に展開し、全行が揃ってから参照先を解決する。
- [CoreComponents.cs](../../src/Components/CoreComponents.cs) は本体の処理クラスを登録し、[ComponentSystem.cs](../../src/Components/Events/ComponentSystem.cs) が[イベントを配信](Components.md)する。
- [DefinitionTables.cs](../../src/Engine/Modding/DefinitionTables.cs)、[DefinitionJoins.cs](../../src/Engine/Modding/DefinitionJoins.cs)、[CreatureTables.cs](../../src/Engine/Modding/CreatureTables.cs) はゲーム内部の各処理が使う表に値を渡す。コードにある内部の表名からXMLファイルを探す必要はない。
- [ModExtensions.cs](../../src/Engine/Modding/ModExtensions.cs) がDLLの登録と読み出しを扱う。

## 読み込みを確認する

タイトルの **MOD一覧** で対象を有効にして再起動する。エラーが出たら、表示されたファイル名・行番号・項目を確認する。[起動できないときの復旧](../Modding.md#起動に失敗したら)も参照。旧形式のファイルを同じフォルダに残さず、[移行表](Migration.md)で新しい型と記述先を確認する。
