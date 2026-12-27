# XML・DLL 拡張の基本

開発版45での定義の追加とMOD API 2の用例。[最新の 32 項目の対応表](ModExpansion22.md)から分野別の仕様を確認できる。

[MOD の有効化と再起動](Modding.md)　｜　[イベントと API](ModHooks.md)　｜　[本体の定義一覧](Data.md)　｜　[開発版 20 の調査](ModExpansionAudit.md)

## XML だけで斧を追加する

[SampleMods/RangerTools](../SampleMods/RangerTools) を Mods にフォルダごと置く。タイトルの **D** から有効にし、**R → Y** で再起動する。鍛冶屋の棚で「山守の斧」を取り、店主と会計を済ませる。木の隣で **Shift+D → 木の方角** と入力する。

| ファイル | 山守の斧の例 | 動作 |
| --- | --- | --- |
| [ToolDef](../SampleMods/RangerTools/XML/ToolDef/Tool.xml) | `ID` が `rangerAxe`、`Material` が `iron`、`Power` が4 | 品目・材質・基本性能を定義 |
| 同じファイルの `UseRule` | `Uses` が `Fell`、`Targets` が `wood`、`Efficiency` が180、`Wear` が2 | 性能評価が180%になり、伐採に成功すると耐久が2減る |
| [ShopDef の入荷パッチ](../SampleMods/RangerTools/XML/Patches/ShopDef.xml) | `Smith` の `Stock` に商品 `rangerAxe` を追加 | 開店と再入荷で毎回1本を追加 |

`Uses` は伐採 Fell、地表の掘削 Dig、岩・地下の採掘 Mine を `li` で1件ずつ書く。未精算、未鑑定、破損、唯一品を除く。道具の威力・レベル・希少度から出した評価に効率を掛け、適合する中で最も高いものを選ぶ。作業時間には身体能力・技能・速度も影響する。中断時は耐久を消費しない。柱の撤去にも同じ判定を使う。

[店の品ぞろえ](XML/ShopDesign.md)は `ShopDef` にまとめる。`Stock` の各 `li` に店内で一意な `ID` と商品を指す `ItemID` を指定する。`Chance` は0〜100%、`Count` は1〜99個。抽選を通過した行に `Class` があれば `Stock_Behavior.Quantity` が数量を調整する。全体の追加・変更は `GameMod.OnDelivery` で店主の袋を編集する。再入荷の際、店主の私物は別途退避されている。

## 独自の定義型を登録する

[SunCharm](../SampleMods/SunCharm/SunCharm.cs) は贈り物を [SunCharmOfferingDef](../SampleMods/SunCharm/XML/SunCharmOfferingDef/SunCharmOffering.xml) から選ぶ。起動時、許可したDLLの `GameMod.RegisterDefinitions` で型名と読込処理を登録する。

```csharp
string itemId = "";
public override void RegisterDefinitions(ModRegistry registry) =>
    registry.Table("SunCharmOfferingDef", rows =>
    {
        var gift = rows.Single(e => (string?)e.Element("ID") == "first");
        itemId = (string?)gift.Element("ItemID") ?? throw new InvalidDataException("ItemID");
        if (!ModApi.Items.Contains(itemId)) throw new InvalidDataException(itemId);
    });
```

型名は半角英字で始め、末尾を `Def` にする。本体や他のMODが登録済みの型名と重複させない。本体の各定義を読み込んだ後、`OnDefinitionsLoaded` 前に読込処理が実行される。登録した処理には、継承とパッチを適用済みの具体定義が `IReadOnlyList<XElement>` で渡される。独自型の項目・参照の検査は登録側で行う。

別のMODから贈り物を変える場合は前提に `SunCharm` を指定し、`XML/Patches/Gift.xml` に以下を記述する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>SunCharmOfferingDef</Type>
    <ID>first</ID>
    <Set>
      <ItemID>torch</ItemID>
    </Set>
  </DefPatch>
</DefPatches>
```

`Class` のある定義に固有の設定を渡すには `<ModSettings><Interval>12</Interval></ModSettings>` のように書く。[先天能力](../SampleMods/SunCharm/XML/TraitDef/Trait.xml)の魔力回復の間隔は、`Configure(XElement definition)` 内で `(int?)definition.Element("ModSettings")?.Element("Interval")` から取得する。

## 行動と NPC

- [ActionDef の例](../SampleMods/SunCharm/XML/ActionDef/Action.xml)の「日光浴」は Tab の行動一覧、検索、お気に入りに対応する。グループは Explore、Items、Society、Craft、Records から選ぶ。`<Nearby>true</Nearby>` なら実行可能な時だけ Enter の一覧にも出る。翻訳は [Language/English/XML/ActionDef.xml](../SampleMods/SunCharm/Language/English/XML/ActionDef.xml) を使う。
- `Action_Behavior.Unavailable` は実行可能なら空文字、実行できない場合は理由を返す。表示と実行直前の両方で評価されるため、状態を変えない。`Execute` が true のときだけ本体が行動時間を進める。
- `Item_Usable.NpcScore` で戦闘中・要治療時の優先度を返す。既定の 0 は不使用。正の場合に候補に加わり、選ばれると `OnNpcUse` に敵または null が渡る。既定では `OnUse` を共用する。消費と成功通知は本体が処理する。取消時は消費されない。
- [釣り](Fishing.md)と鮮魚依頼は本体に含まれる。技能の追加、魚種ごとの抽選、釣り上げた時の特別処理にそれぞれ拡張口がある。

## 定義の照会と再現性

- `ModApi.ReadDefinitions("ToolDef")` は継承と変更を反映した道具定義の複製を返す。戻り値の変更は本体に反映されない。繰り返し使う値は定義読込時に取り出す。
- `ModApi.RandomFor(game, "MyMod.Festival", site.Id, game.Year)` で本体の乱数を進めず、世界・用途・対象・回数に応じた乱数列を取得できる。年次イベントには `OnYearStarted`、`OnYearEnded` を使う。生成中の 1～500 年と、通常プレイ・死亡後 2 年の進行を区別できる。生成途中は主人公や全施設がまだ揃っていない。
- `ModApi.ShowSpell` と `ShowBurst` は画面効果だけを予約する。[射線と演出](Targeting.md)を参照。
- 合成時の項目の変更元を記録する。異なる MOD が同じ項目を異なる値で上書きしたら `--validate-data` の報告に警告を出し、後の値を使う。明示的な競合指定は有効化を止める。
- 冒険には有効なデータ・DLL の構成と、番号で保存するバイオーム・構造物の定義順を記録する。国の政体は語彙の `li` の `id` で記録し、国名の翻訳から判定しない。保存データに関わる MOD の変更では版を上げる。

## 確認範囲

上記 2 例を有効にして `dotnet run --project src -c Release -- --check-mods` を実行すると、購入・使用・耐久・再入荷・保存、独自の定義・行動、NPC による使用を確認できる。標準設定に戻した後に本体の総合テストを行う。

開発版 20 の調査にある全 32 候補のうち、開発版 21 は共通基盤、店と道具、釣りと依頼、行動追加、射撃と演出、年次・装備通知を中心に対応した。開発版 22 で[戦利品と物語](ModJourney.md)、[施設と歴史事件](ModSociety.md)、[地形と建築](ModWorld.md)、[戦闘と術](ModCombat.md)などに対応範囲を広げた。
