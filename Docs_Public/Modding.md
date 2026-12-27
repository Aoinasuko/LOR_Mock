# MOD の導入・前提・競合

v0.13 は46種類の定義と、組み合わせて使えるコンポーネントを読み込む。MOD API は 2 を使う。

[最初の MOD](GettingStarted.md)　｜　[定義一覧](XML/README.md)　｜　[読込順とパッチ](XML/Loader.md)　｜　[継承](XML/Inheritance.md)　｜　[コンポーネント](XML/Components.md)　｜　[サンプル7種](XML/Mods.md)　｜　[翻訳](Localization.md)

## 導入先

配布版では実行ファイルの横の `Mods`、ソースからの `dotnet run --project src` は [Mods](../Mods) を使う。ゲームを閉じ、MOD ごとにサブフォルダを作って展開する。再起動時にすべての定義を検査する。

```text
CoreData/
  XML/                         本体のデータ定義
  Sound/                       本体の MIDI
  Language/                    日本語と翻訳・生成用の語彙
Mods/
  ModList.xml                  利用者の設定
  TrailFood/
    Mod.xml                    必須
    XML/ItemDef/Trail.xml      追加する食料の定義
    XML/Patches/Tavern.xml     酒場の商品を追加
    XML/BGMDef/Day.xml         楽曲の登録と再生条件
    Sound/                     この MOD の MIDI
    Language/English/XML/ItemDef.xml
  SunCharm/
    Mod.xml
    Assemblies/SunCharm.dll    処理を追加する場合
    XML/
    Language/
```

[BGM を追加する例と DLL での条件指定](Bgm.md)

## タイトルから構成を変更する

タイトルの **MOD一覧** または **D** で開く。左は再起動後の構成で、`[+]` が有効、`*` が未保存の変更、右端の数字が実際の読込順。右には選んだ MOD の現在の読込状態、前提、競合を表示する。Core は常に有効。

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
2. [StructurePartsDef](../SampleMods/StarLoft/XML/StructurePartsDef/FixBuild.xml) の `FixBuild` コンポーネントに各階の床・壁・扉を描き、階段、家具、生物の座標を指定する。作例のタカの `CreatureID` は `Hawk`。
3. 世界に1体だけの人物は [NPCDef](../XML/NPCDef/Uniques.xml) に `<IsUnique>true</IsUnique>` を指定し、配置先を決める。通常の出現抽選からは外れる。

## パックの設定と読み込み順

MOD の ID には半角英数字と `.`、`-`、`_` を使える。大文字と小文字だけが異なる ID は同一扱いになる。定義の ID と MOD の ID を区別して扱う。

## 前提と競合

`Mod.xml` では前提MODを `Requires`、競合MODを `Conflicts` に分け、各MODを `li` で指定する。同じ一覧やIDを重複させない。下の例は「葦原の釣り場」を使うために本体55以上とHarbor 1.2以上を必要とし、Iceと併用できない。

```xml
<Mod id="Reeds" name="葦原の釣り場" version="2.1" apiVersion="2" order="10">
  <Requires>
    <li id="Core" minVersion="55" />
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
3. XML 定義または DLL 許可のある MOD の ID、バージョン、順序、コード許可状態を世界と一緒に記録する。再開できない場合は表示された保存時の構成に戻す。内容に互換性のない変更を入れた作者は `version` を更新する。DLL を使わず `BGMDef` のみを持つ MOD は後から着脱できる。翻訳だけの MOD は `XML` を作らず `Language` 以下に配置すれば冒険の構成に含まれない。
