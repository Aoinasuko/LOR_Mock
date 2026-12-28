# DLL で処理を追加する

[サンプル7種](XML/Mods.md)　｜　[コンポーネント](XML/Components.md)　｜　[行動ツリーと仕事](XML/NPCAI.md)　｜　[MODの導入](Modding.md)

[日だまりのお守り](../SampleMods/SunCharm) で、ゲーム全体のイベント、道具と効能の処理、使用後の追加処理を試せる。新たに旅立つ主人公は木彫りのお守りを受け取る。これを使うとMPと灯りを得て、昼間の地表でMPを補うフィートを習得する。

## ビルドと導入

[MOD 読み込みの基本](Modding.md)　｜　[サンプルの C#](../SampleMods/SunCharm/SunCharm.cs)　｜　[公開 API](../src/Engine/Modding/ModApi.cs)　｜　[松明の装備処理](../src/Components/Items/Item_Torch.cs)

**DLL はゲームと同じ権限で動作する。** コードの出所と内容を確認し、信頼できる MOD だけを個別に許可する。配布された MOD に同梱された設定で自動的に許可されることはない。

1. リポジトリの直下で次の 2 行を実行する。Windows と .NET 10 SDK を使う。
   ```powershell
   dotnet build src/LegendsOfResanagia.csproj -c Release
   dotnet build SampleMods/SunCharm/SunCharm.csproj -c Release
   ```
2. `SampleMods/SunCharm/bin/Release/net10.0-windows/` の **Mod.xml、Assemblies、XML、Language** を、新規フォルダ `Mods/SunCharm/` の直下にコピーする。`dotnet run --project src` ではリポジトリの Mods、配布版では実行ファイルと同じ階層の Mods を使用する。
3. [MOD一覧](Modding.md) で SunCharm を選び、Enter → Y で許可して R → Y で再起動する。手動で設定する場合は `Mods/ModList.xml` の `<Mods>` 内に次の 1 行を追加する。既に同じ ID があればその行を編集する。
   ```xml
   <li id="SunCharm" enabled="true" code="true" />
   ```
4. 新しい世界で持ち物にお守りがあることと、使用後にフィートが付くことを確認する。外すときは一覧で無効にして再起動する。セーブ再開時は保存時のパック、バージョン、順序をそろえる。

サンプルの [プロジェクト](../SampleMods/SunCharm/SunCharm.csproj) は本体の Release ビルドを参照する。別の場所の参照 DLL を使う場合はビルド時に `-p:GameDll=絶対パス` を付ける。配布時には本体と同じ版の参照 DLL を使い、パックに本体 DLL は同梱しない。

## データとクラス

[サンプルの処理](../SampleMods/SunCharm/SunCharm.cs) は名前空間 `SunCharm` に 6 クラスを定義する。すべて public な具象クラスで、引数のない public コンストラクターが必要。名前空間を含む型名はほかのパックと重複できない。型名は大文字・小文字を区別する。

| 拡張点 | 定義・発火時点 |
|---|---|
| `GameMod` | 有効かつコード許可済みパックの Assemblies 直下のマネージド DLL から自動検出。クラスごとに 1 インスタンス |
| `GameComponent` | [実行時のイベント](../src/Components/Events/GameComponent.cs)を処理する。`Components/li/Class` にDLLの型名を指定。`Events` に受け取る通知を宣言し、`Handle` に処理を書く |
| `NpcJob_Behavior` | `NPCAIJobDef/JobClass` にDLLの型名を指定。手番ごとの処理と中断・完了の通知は[行動ツリー](XML/NPCAI.md)を参照 |
| [Item_Behavior](../src/Components/Items/Item_Behavior.cs) | 単体の [ItemDef](XML/Fields.md#itemdef) の `Class`、または `Weapon` や `Armor` など組み込みコンポーネント内の `Handler`。定義からの作成後に `OnCreated`。装備変更が確定したら外した品すべてに `OnUnequipped`、次いで着けた品に `OnEquipped`。初期装備、防具立て、共有収納、欠損、武装解除、死亡による変更も対象。失敗や取消では通知しない。[光源](XML/Equipment.md#光源)は `WearSlot.LightSource` を渡す。松明が燃え尽きたときも取り外しを通知する |
| `Item_Usable` | [道具の例](../SampleMods/SunCharm/XML/ItemDef/Tool.xml)。組み込みの `Tool` では `Handler` に型名を指定。所有・支払い・使用条件の確認後、既定の使用動作を置き換える。戻り値 `UseResult` は `Cancel`（不成立）、`Keep`（再利用）、`Consume`（1 点消費）。消費は本体が処理する |
| `Action_Behavior` | [行動の例](../SampleMods/SunCharm/XML/CommandDef/Action.xml)。`CommandDef/Class` に型名を指定。探索中の行動一覧で `Unavailable` を確認し、`Execute` が成功すると 1 行動分進む |
| `Stock_Behavior` | 商品の `Quantity` を入荷前に調整。[店と入荷](XML/ShopDesign.md) |
| `Fishing_Behavior` | [釣り](../XML/ItemGenDef/Fishing.xml)の魚種別重みと釣り上げた後の処理 |
| `TraitBase` | [フィートの例](../SampleMods/SunCharm/XML/TraitDef/Trait.xml)。`<Type>Special</Type>` と `TraitClass` を指定。`EquipRestriction` は装備可否を判定。`OnTick` は所有者の代謝時。`OnTrigger` は命中・反撃・撃破・死亡・危機・定期判定の各タイミング。発動中の能力の付与と解除には `ModApi.GrantTrait` と `ModApi.RemoveTrait` を使う |
| `Effect_Behavior` | [効能の例](../SampleMods/SunCharm/XML/EffectDef/Effect.xml)。`Class` を指定した独自 ID を共通の効能候補に追加。`Apply` は対象・威力・発動者・魔法判定・生成シードを受け取る。反射と無効化、有害な効能の耐性判定を本体で処理する |

`OnCreated` は定義から品物を作って個体 ID を付けるときに 1 回呼ばれる。店で製本した魔法書や巻物、店で調合した薬、作業台で完成した品も対象となる。レシピのプレビュー、材料不足などによる製作失敗、セーブの読み込みでは呼ばれない。既存のひな型を複製する場合は、元の `ModData` を個体ごとに独立した辞書として引き継ぎ、新規 ID を付けた品には `OnCopied` を呼ぶ。

### お守りを使った後にフィートを付与する

[ItemDef](../SampleMods/SunCharm/XML/ItemDef/Tool.xml) の `Components` にある `Tool` が使用を処理する。同じ一覧の次の行が、使用が成功したときに実行する処理を指定する。

```xml
<li>
  <ID>LearnSunTouched</ID>
  <Class>SunCharm.LearnTrait</Class>
  <TraitID>SunCharmSunTouched</TraitID>
  <MessageKey>SunCharm.Learn</MessageKey>
</li>
```

[LearnTrait](../SampleMods/SunCharm/SunCharm.cs) は `ComponentEvent.ItemUsed` を受け取る。`Configure` が `li` から読み取ったフィートを、`Handle` が `context.Target` に付与する。NPCが使った場合も同じ処理が動く。付与できた場合だけ、プレイヤー本人に習得メッセージを出す。

- `GameComponent` では `Id` が所有する定義のID、`ComponentID` が行のIDになる。上の例では順に `SunCharm` と `LearnSunTouched`。`Configure(XElement)` にはその行の複製を渡す。
- 組み込みコンポーネントの `Handler` に指定した外部DLLの処理には、継承・差分適用後の定義全体の複製を渡す。例えば `definition.Element("Components")?.Elements("li")` で一覧を取得できる。
- 同じ定義の処理は個体間で共有する。各個体の状態は `ModData` に記録する。

### XMLから品物を参照する

[贈り物](../SampleMods/SunCharm/XML/SunCharmOfferingDef/SunCharmOffering.xml) は `GameMod.RegisterDefinitions` 内で `registry.Table("SunCharmOfferingDef", ...)` を呼び、サンプル独自の型として登録する。表の読み取り時に `ItemID` を確認し、`ModApi.ItemKey` で生成用のキーに変換する。

```csharp
var row = ModApi.ReadDefinitions("SunCharmOfferingDef")
    .Single(x => (string?)x.Element("ID") == "First");
var id = (string?)row.Element("ItemID") ?? throw new InvalidDataException("ItemID");
var gift = ModApi.CreateItem(game, ModApi.ItemKey(id));
```

`ReadDefinitions` はXMLの複製を返す。上の生成例は `OnHeroStarted(Game game)` など、定義が確定しゲームを受け取った時点で使う。実際の付与時は容量を確認して `game.Player.ReceiveItem(gift)` で受け取る。

## 分野別のイベント

`GameMod` のメソッドをオーバーライドすると、特定の定義に限定せず通知を受け取れる。

| 設計と定義 | 通知 |
|---|---|
| [物語と旅支度](../src/Features/Scenarios/Scenarios.cs) | `OnJourneyStarted`、`OnScenarioCompleted` |
| [攻撃](../src/Features/Combat/CombatExtensions.cs)・[矢と塗布](../src/Features/Spells/FixedFormulas.cs) | `OnStrikeResolved`、`OnWeaponCoated`、`OnArrowCoated`、`OnArrowHit` |
| [取引と依頼、司法、家族、王統](../src/Engine/Modding/SocietyExtensions.cs) | `OnTrade`、`OnInformationBought`、`OnErrandChanged`、`OnJustice`、`OnBondChanged`、`OnMarriage`、`OnBirth`、`OnAccession` |

画面表示・候補評価・条件判定は同じターンに何度も呼ばれる。品物の消費や経験の加算、文章の記録は行動が確定するメソッドで行う。

## ゲーム全体のイベント

登録順はパックの読込順、DLL のファイル名順、完全修飾クラス名順。基本の引数と型は [ModApi.cs](../src/Engine/Modding/ModApi.cs) と [ModExtensions.cs](../src/Engine/Modding/ModExtensions.cs) にある。`Damage`、`Effect`、`ItemUsed` など両方に通知される処理では、先に `GameComponent`、次に `GameMod` の順で呼ぶ。

| タイミング | GameMod のメソッド |
|---|---|
| XML 一覧の作成前 | `RegisterDefinitions` で独自の XML 表を登録する。[贈り物の登録例](../SampleMods/SunCharm/SunCharm.cs) |
| 年次処理の前後 | `OnYearStarted`、`OnYearEnded`。生成中の各年は initial が true、プレイ中と世代交代は false |
| 開店・入荷時 | `OnDelivery`。店主の一時的な商品袋から棚に並べる直前に発火 |
| Shift+D の作業完了時・釣りで餌を消費した時 | `OnToolUsed`。task は loggingAxe / shovel / pickaxe / fishing。実際に選ばれた品物は tool |
| 定義をすべて検査した後 | `OnDefinitionsLoaded` |
| 世界の生成後、主人公の決定後 | `OnWorldCreated`、`OnHeroStarted` |
| 保存直前、再開直後 | `OnSaving`、`OnLoaded` |
| ターン番号更新後、日付変化時、ターン終了時 | `OnTurnStarted`、`OnDayStarted`、`OnTurnEnded` |
| 外傷の耐性処理後、死亡処理時 | `OnDamage`、`OnDeath`。ダメージは `ref int` で変更可能。内傷への伝播では再発火しない |
| 主人公の通常使用・NPC の戦術行動で品物の使用が成功した時、共通効能の無効化判定後 | `OnItemUsed`、`OnEffect`。効能の威力を 0 にするとそこで中止 |

`ModApi` は品目・能力・効能の一覧と名前、`CreateItem`、`GrantTrait`、`ApplyEffect`、`Damage` を公開する。イベント中に発生した追加ダメージでは `OnDamage` を再入させない。発動の連鎖は既存の効能・先天能力の深さ制限にも従う。読込時の型不一致は起動時に報告される。実行中に例外を投げた処理はそのインスタンスを停止し、ログに記録する。例外前の変更は自動では戻らない。

## セーブと翻訳

`Game.ModData`、`Actor.ModData`、`Item.ModData` は文字列の辞書。初回に `??= []` で用意し、キーを MOD ID で始める。個体別の状態はこれらに保存する。共有インスタンス上のフィールドはセーブに含まれない。追加クラスはゲーム本体の型を利用し、セーブには文字列の識別子と値を保存する。

[日本語キー](../SampleMods/SunCharm/Language/Japanese/Keys/SunCharm.xml)と[英語キー](../SampleMods/SunCharm/Language/English/Keys/SunCharm.xml)は `Loc.T` で参照する。品名は [XML の日本語名](../SampleMods/SunCharm/XML/ItemDef/Tool.xml) と [英語の対応表](../SampleMods/SunCharm/Language/English/XML/ItemDef.xml) に分ける。画面用の品名は `item.Label`、判定には `item.BaseId` を使う。
