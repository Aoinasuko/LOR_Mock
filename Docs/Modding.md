# MOD を導入する・作る

v0.12、MOD API 2の導入手順。[32 項目の対応表と作例](ModExpansion22.md)から分野別に探せる。道具の追加と入荷、独自 XML、行動、DLL 通知は [拡張手順](ModExtensions.md) にまとめた。開発版 20 の調査と拡張候補は [MOD 拡張調査](ModExpansionAudit.md) を参照。

[データ定義一覧](Data.md)　｜　[翻訳](Localization.md)　｜　[DLL の作り方とイベント一覧](ModHooks.md)　｜　[年代記](HistoryStories.md)　｜　[品物の命名](ItemNames.md)

## 導入先

配布版は [Play/Mods](../Play/Mods)、ソースからの `dotnet run --project src` は [Mods](../Mods) を使う。ゲームを閉じ、MOD ごとにサブフォルダを作って展開する。再起動時にすべての定義を検査する。

```text
CoreData/
  XML/                         本体のデータ定義
  Sound/                       本体の MIDI
  Language/                    日本語と翻訳・生成用の語彙
Mods/
  ModList.xml                  利用者の設定
  TrailFood/
    Mod.xml                    必須
    XML/FoodDef/Trail.xml      追加する食料の定義
    XML/Patches/Price.xml      既存の品物の価格を変更
    XML/PlaylistDef/Day.xml    楽曲の登録と再生条件
    Sound/                     この MOD の MIDI
    Language/English/XML/FoodDef.xml
  SunCharm/
    Mod.xml
    Assemblies/SunCharm.dll    処理を追加する場合
    XML/
    Language/
```

[BGM を追加する例と DLL での条件指定](Bgm.md)

## タイトルから構成を変更する

タイトルの **MOD一覧** または **D** で開く。左は再起動後の構成で、`[+]` が有効、`*` が未保存の変更、右端の数字が実際の読込順。右には選んだ MOD の現在の読込状態、前提、競合を表示する。Core は常に有効。

![MOD一覧の操作例。テスト用の構成で葦原の釣り場を選択](Images/Mods.png)

| キー | 操作 |
|---|---|
| ↑↓、テンキー 8 / 2 | 選択 |
| A～K、M～O | この頁の MOD の有効・無効を切り替える。L は再読込専用。DLL の許可は別途確認 |
| Page Up / Down、Home / End | 14 件ずつ頁送り、先頭・末尾へ移動 |
| Enter または Space | 有効・無効を切り替える。DLL を有効にするときは許可の確認が入る |
| R → Y | 前提や競合を検査し、設定を保存して再起動。冒険のセーブは変更しない |
| L | フォルダと設定を再読込。未保存の変更があれば破棄の確認が入る |
| Esc | タイトルへ戻る。復旧モードではゲームを終了する |
| Y / N または Esc | 確認に対して承認・取り消し |

**DLL はゲームと同じ権限で動く。** 未許可の DLL は一覧で無効になっている。出所と処理を確認し、信頼できるものだけ有効にする。許可は利用者の `ModList.xml` に MOD ID ごとに記録し、一覧で無効にして保存すれば取り消せる。同じ ID の更新時も必ず出所を確認すること。MOD 自身の `Mod.xml` では許可を指定できない。

### 起動に失敗したら

MOD の読込に失敗すると、Core だけで一覧を開く。画面下のエラーを確認し、問題の MOD を無効にして **R → Y** で再起動する。DLL の実行を避けて最初からこの画面を開く場合は `LegendsOfResanagia.exe --manage-mods` または `dotnet run --project src -c Release -- --manage-mods` を使う。

`Mod.xml` や `ModList.xml` 自体が壊れていて一覧を作れない場合は、ファイルを修正して **L** を押す。既存の設定を一覧から変更したときは、保存直前の内容が `Mods/ModList.xml.bak` に残る。再起動に失敗した場合は画面を閉じずに **R** で再試行できる。

## 建物と固有NPCを追加する

[鷹の星見やぐら](../SampleMods/StarLoft) は XML だけで森に2階建ての塔を追加する。フォルダごと `Mods` にコピーし、有効化して再起動すると、新しい世界に現れる。

1. [StructureDef](../SampleMods/StarLoft/XML/StructureDef/Structure.xml) の `FixBuildID` で[図面](FixBuild.md)を指定する。
2. [FixBuildDef](../SampleMods/StarLoft/XML/FixBuildDef/FixBuild.xml) で階ごとに床、壁、扉を描き、階段、家具、[生物](FixSpawn.md)の座標を指定する。作例のタカは `CreatureID` が `hawk`。
3. 世界に1体だけの人物は [CreatureDef](UniqueNPC.md) に `<IsUnique>true</IsUnique>` を指定し、配置先を決める。通常の出現抽選からは外れる。

## XML だけの例

`Mods/TrailFood/Mod.xml` を作る。MODのIDには半角英数字と `.`、`-`、`_` を使える。大文字小文字だけが違うIDも重複になる。`Mod.xml` はパックの起動設定で、定義の書式とは区別する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Mod id="TrailFood" name="旅の保存食" version="1" order="10">
  <Requires>
    <li id="Core" minVersion="45" />
  </Requires>
</Mod>
```

`Mods/TrailFood/XML/FoodDef/Trail.xml` で旅人の焼き菓子を作る。フォルダ名と `Defs` 直下の定義型を合わせる。ファイル名は自由に決められる。同じ型は複数のファイルに分けてもよい。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <FoodDef AbstractID="trailPastry">
    <Appearance>丸い焼き菓子</Appearance>
    <Material>raw</Material>
    <Price>4</Price>
    <Power>18</Power>
    <Weight>120</Weight>
  </FoodDef>
  <FoodDef Parents="trailPastry">
    <ID>trailCake</ID>
    <Label>旅人の焼き菓子</Label>
    <Nutrition>
      <li><Stat>Endurance</Stat><Value>2</Value></li>
    </Nutrition>
  </FoodDef>
</Defs>
```

- 具体定義は `ID`、抽象定義は `AbstractID` で識別する。同じ型の中では重複不可。名前の翻訳で参照が切れないように、ほかの定義からはIDで参照する。標準の表示名は日本語で書く。
- 属性には `AbstractID` と `Parents` だけを使う。抽象定義をさらに継承できる。親は同じ型の抽象定義1件。親の未登録や循環は読込時にエラーになる。
- 一覧の各項目は `li` に書く。たとえば栄養価の `Nutrition` には `Stat` と `Value` の組を一つずつ書く。参照先がある項目には対象の `ID` を使う。
- 子で書かなかった値は引き継ぐ。`false` と `0` も指定した値で上書きする。リストは指定すると全体が置き換わり、空要素で指定すると空になる。抽象定義自体は出現しない。
- 地図上の記号は `XmlData.Glyph` で検査される半角英数字か記号1文字。独自の定義型が必要な場合は、許可したDLLで [RegisterDefinitions](ModExtensions.md) を使う。

## 既存の定義を変更する

`Mods/TrailFood/XML/Patches/Price.xml` で短剣の価格を変える。対象はファイル名を問わず型名とIDで選ぶ。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>WeaponDef</Type>
    <ID>dagger</ID>
    <Set>
      <Price>15</Price>
    </Set>
  </DefPatch>
</DefPatches>
```

| 操作 | 結果 |
| --- | --- |
| `Set` | 指定した値を変更する。[複数の定義を調整する例](../SampleMods/StoneGrove/XML/Patches/StoneGrove.xml) |
| `Append` | リストに `li` を足す。[鍛冶屋に斧を追加する例](../SampleMods/RangerTools/XML/Patches/ShopDef.xml) |
| `Remove` | 定義を削除する。残った定義が削除したIDを参照していればエラー |

1件の `DefPatch` に1操作を書く。抽象定義を変える場合は `ID` の代わりに `AbstractID` を子要素に書く。差分を適用した後、親を展開する。複数の店が親から受け取る商品一覧をまとめて変更する場合は、一覧を書いた親に対して変更する。変更先を間違えた場合は新規作成されず、起動時に読込エラーが表示される。

## 前提と競合

`Mod.xml` では前提MODを `Requires`、競合MODを `Conflicts` に分け、各MODを `li` で指定する。同じ一覧やIDを重複させない。下の例は「葦原の釣り場」を使うために本体45以上とHarbor 1.2以上を必要とし、Iceと併用できない。品物を付与するDLLでは、容量と支払いを確認してから `g.Player.ReceiveItem(item)` を使うと、入手順も記録される。

```xml
<Mod id="Reeds" name="葦原の釣り場" version="2.1" apiVersion="2" order="10">
  <Requires>
    <li id="Core" minVersion="45" />
    <li id="Harbor" minVersion="1.2" />
  </Requires>
  <Conflicts>
    <li id="Ice" />
  </Conflicts>
</Mod>
```

- `minVersion` は省略可。指定する場合は双方の版を 1～4 個の整数で表し、各要素の数値を順に比べる。例えば 1.10 は 1.2 より新しい。足りない桁は 0 として扱う。
- `apiVersion` は省略可。指定する場合は一覧右上の [ModApi.Version](../src/Engine/Modding/ModApi.cs) と一致する整数を使う。本体の開発版や MOD 自身の版とは別に扱う。
- 前提は利用者が有効にする。前提不足、古い版、循環、競合、API の不一致があると画面下に理由を表示し、保存を止める。競合は片方の宣言だけで有効。

## 順序と記録

[ModList.xml](../Mods/ModList.xml) は利用者の設定で、同じ ID の有効状態と順序を優先する。XML だけなら登録は任意。DLL を含む例の設定は次の通り。

```xml
<Mods>
  <li id="TrailFood" enabled="true" order="10" />
  <li id="SunCharm" enabled="true" order="50" code="true" />
</Mods>
```

1. 本体を先頭に置き、前提をすべて読んだ MOD から `order` が最小のものを順に読み込む。同値なら ID の序数順。上の例では Harbor の `order` が 50 でも Reeds より先になる。
2. 既定は有効、順序 0、バージョン 1。同じMOD内の定義はパスの序数順で読み、パッチを適用する。すべての変更を適用した後に本体と同じ検査を行う。
3. XML 定義または DLL 許可のある MOD の ID、バージョン、順序、コード許可状態を世界と一緒に記録する。再開できない場合は表示された保存時の構成に戻す。内容に互換性のない変更を入れた作者は `version` を更新する。DLL を使わず `PlaylistDef`・`AudioRuleDef` のみを持つ MOD は後から着脱できる。翻訳だけの MOD は `XML` を作らず `Language` 以下に配置すれば冒険の構成に含まれない。

## 検査

プロジェクト直下で `dotnet run --project src -c Release -- --validate-data` を実行すると、現在の構成で読込を確認できる。英語の定義も検査する場合は `--language English` を追加する。結果は `artifacts/report.txt` に残る。複数の MOD が同じ項目に異なる値を上書きすると `WARN XML merge` に変更元を記録する。この警告だけでは起動を止めない。DLL を許可した環境では検査時にもコードが動く。標準の全項目テストは MOD を無効にした日本語の本体で実行する。
