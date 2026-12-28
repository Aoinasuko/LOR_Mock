# コンポーネントと発火のタイミング

[型の一覧](Catalog.md) ・ [差分の書き方](Inheritance.md) ・ [DLLサンプル](../../SampleMods/SunCharm/SunCharm.cs)

## 部品の選び方

| 用途 | 記述先 | 実装例 |
| --- | --- | --- |
| 容量、価格、素材などの設定を追加 | `Components/li/Class` に組み込みの部品名 | [品物の部品](../../src/Components/Data/Items/ItemParts.cs) |
| 個々の品の使用や装備変更を処理 | 原型の `Class` または組み込み部品の `Handler` に完全型名 | [松明](../../src/Components/Items/Item_Torch.cs)・[ランタン](../../src/Components/Items/Item_Expedition.cs) |
| 作成や時間経過などを受け取る | `Components/li/Class` に `GameComponent` の派生型を指定 | [保冷処理](../../src/Components/Events/KeepFresh.cs) |
| 状態の適用、経過、解除を制御 | `StatusDef` に[状態用の部品](StatusesAndActions.md)を指定 | [状態用の実装](../../src/Components/Statuses) |

[本体の型登録](../../src/Components/CoreComponents.cs)と[各機能の処理](../../src/Features)を参照できる。DLLからは名前空間 `Resanagia` の公開型を使う。

## 保冷箱の例

[クーラーボックス](../../XML/ItemDef/Containers.xml)は、収納と保冷を別々の部品で指定する。収納部品は容量・価格・重量・材質を持つ。保冷部品は容器の中身を経年処理する直前に経過時間を0にする。普通の箱を中に入れても、その中身まで保冷される。

```xml
<Components>
  <li>
    <ID>Container</ID>
    <Class>Container</Class>
    <Power>12</Power>
    <Price>45</Price>
    <Weight>2400</Weight>
    <Material>Hinoki</Material>
  </li>
  <li>
    <ID>KeepFresh</ID>
    <Class>KeepFresh</Class>
  </li>
</Components>
```

`ID` はその定義内の部品名、`Class` は実行するクラスまたは本体のデータの種類。継承とパッチの適用後に組み立てる。各型で使われている部品は[項目一覧](Fields.md)で確認できる。

## 稽古人形の例

[CrownDummy](../../XML/ItemDef/Tools.xml) の `Tool` 部品は `Handler` に `Resanagia.Item_TreeFurniture`、`ModSettings/Use` に `Dummy` を指定する。設置すると防御力と回避力が0の壊れない的になる。命中時に全体HPへのダメージを表示し、追加ダメージは属性ごとに行を分ける。待ち時間の `Turns` は不要。

## DLLで処理を追加する

`ItemDef`、`NPCDef`、`TraitDef`、`EffectDef`、`ActionDef`、`ScenarioDef` の `Components/li/Class` に公開クラスの完全名を指定する。クラスは [GameComponent](../../src/Components/Events/GameComponent.cs) を継承する。`Configure` はその部品の `li` の複製を受け取り、`Id` は所有する定義の ID、`ComponentID` は部品の ID を返す。

```csharp
namespace Example;

public sealed class ColdLining : Resanagia.GameComponent
{
    public override System.Collections.Generic.IEnumerable<Resanagia.ComponentEvent> Events
        => [Resanagia.ComponentEvent.AgeContents];

    public override void Handle(Resanagia.ComponentContext context, ref int amount)
        => amount = 0;
}
```

同じ所有者、同じイベントでは `Priority` の小さい順、同値は解決済みの一覧順に処理する。省略時は0。可変値は次の処理に渡す。例外を出した部品はその読み込み中は停止する。呼び出し中の同じ部品への再入を抑止する。

| イベント | 発火する場面 | 変更できる数値 |
| --- | --- | --- |
| Created | アイテムの実体を作りIDを割り当てたとき | — |
| ItemUsed | 使用通知を受けたとき | — |
| Equipped / Unequipped | 装備、取り外し | — |
| AgeContents | 容器の中身の腐敗を進める直前 | 経過時間 |
| ActorTick | 生物の体調処理 | — |
| ActionCast | 固定呪文・固有技能の発動時 | — |
| Effect | 効能を適用するとき | 強度 |
| Damage | 部位ダメージの適用前 | ダメージ |
| Death | 生物の死亡時 | — |
| TurnStarted / TurnEnded / DayStarted | シナリオのターン開始、終了、日付変更 | — |

シナリオ、使用品、効能、発動した術のうち、イベントに関係する定義を呼ぶ。生物が関わるときは対象の NPC 定義とフィートも呼び、発動時は使い手を参照する。被害、死亡、効能、体調処理、術の発動では装備品も対象になる。個々の状態は生物・品物・世界側に保存する。部品インスタンスは同じ定義を使う全個体で共有する。

継続状態には [StatusComponent](StatusesAndActions.md)、仕事には [NPCAIJobDef](NPCAI.md)、構造物には [StructureClass](Terrain.md) の各専用処理もある。既存の型別ハンドラと世界全体の `GameMod` は引き続き使える。
