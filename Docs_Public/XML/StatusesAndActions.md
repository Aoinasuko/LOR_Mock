# 固定呪文・継続状態・戦利品

## NPC と魔法書

[固定呪文](../../XML/ActionDef/FixedFormulas.xml)を [NPC](../../XML/NPCDef/Uniques.xml) の `Abilities` と[魔法書](../../XML/ItemDef/Spellbooks.xml)の両方から `ActionID` で参照する。呼び名、形、消費 MP、基礎威力、命中時の処理を共有する。

| 使い手 | ActionID | 呪文 |
| --- | --- | --- |
| ライナ | LightningArrow | 電撃の矢 |
| ライナ | LightningBolt | 電撃の光線 |
| ポイナ | PoisonSword | 毒の剣 |

知性の高い使い手は射線と属性耐性を考慮する。同等の威力なら単体には矢を、複数の敵を貫けるときには光線を優先する。味方の呪いを解くナナスの「祓いの祈り」は固有の技能として残る。巨大灰スパイダーの「鈍足の糸」は手の届く範囲で使う技能で、矢を飛ばす魔法書の「鈍足」とは射程と消費条件が異なる。

## ランダム生物の原型

`NPCDef` の `IsRandomNPC` を有効にすると、生成時に [NPCGenDef](../../XML/NPCGenDef/Mutations.xml) から体の特徴、部位の強さ、耐性、弱点、追加の技能を抽選する。元の技能は残る。腕が必要な体や既に独立した翼がある体には、腕を翼に変える変異が起きない。

初期設定では幻獣・巨人・悪魔に適用する。`Monster` と `Animal` にも指定できる。種族のフィートを含めて `IsUnique` が有効な個体や、プレイヤー、住民には指定できない。

## 継続状態

[StatusDef](../../XML/StatusDef/Conditions.xml) は持続時間と重ね掛け、開始・経過・終了時の処理を定義する。残り時間は各生物に保存する。

| ID | Stacking | 動作 |
| --- | --- | --- |
| Blind | Longest | 残り時間と新しい持続時間の長い方を取る |
| Wet | Extend | 残り時間に加算し、MaxTurns で止める |
| Miasma | PerElement | 異なる属性の瘴気を個別に扱う。同じ属性の感染中は重複しない |
| Poison | Extend | 毒量を加算。行動ごとに残量に応じたダメージを受け、毒量が1減る |
| Paralysis | Longest | 麻痺で行動が止まる |
| Sleep | Longest | 効能による睡眠。疲れが回復しても持続し、攻撃などで目を覚ます |
| Petrification | Longest | 石化で行動と出血が止まる |
| Hallucination | Longest | 幻覚で周囲の見え方が変わる。持続は強度の2倍 |

`Replace` は上書き。持続時間は `BaseTurns + 強度 × PowerRate ÷ PowerDivisor` の整数部を 1 以上、`MaxTurns` 以下に収める。省略時の基礎値は 0、倍率と除数は 1。

`Clock` は通常 `Turn`（世界の1ターン）で、`Action` なら本人の行動終了時に進む。`Wet`・`Blind`・`Miasma` は専用の処理で経過するため省略する。`ImmunityEffect` で無効化判定に使う [効能ID](../../XML/EffectDef) を指定する。`BlocksActions` が有効な間は行動できない。休息や疲労で自然に眠った時間は `Sleep` の残り時間に含めない。

毒の `OnsetTurns` は遅効毒の発症までのターン数。`PoisonDamage` は減少前の毒量を `PowerDivisor` で割り、端数を切り上げてダメージを与える。最も早く受けた毒から消費し、`StatusContext.SourceID` でその発生元を取得できる。`Sim.Detox(game, actor, power)` で発症中の毒、神経毒、遅効毒の順に減らす。

`Components` は `Priority` の小さい順、同値なら記述順に実行する。`Messages` は開始・終了のログ、`ElementScale` は属性ダメージの倍率、`MiasmaDamage` と `MiasmaSpread` は瘴気のダメージと伝播を担当する。

DLL では `StatusComponent` を継承し、完全修飾名を `Class` に指定する。`OnApplied`、`OnTimeElapsed`、`OnExpired`、`ModifyDamage` を必要に応じて実装する。残り時間の延長時は `OnApplied` を呼ばない。途中解除でも `OnExpired` が発生する。`ModApi.Statuses` で ID を列挙し、`ApplyStatus`、`StatusTurns`、`ClearStatus` で操作する。

## 持ち物の分類

[品物](../../XML/ItemDef)の `CategoryID` で指定した [ItemCategoryDef](../../XML/ItemCategoryDef) の `Label` が基本情報に入る。表示は「それは槍に分類される。」の形。未鑑定でも分類は分かる。子にラベルがなければ親を順に探し、どこにもなければ品物の種類名を使う。[英語の分類名](../../XML/Language/English/XML/ItemCategoryDef.xml) は同じIDに `name` を指定する。

| 品物 | 分類のID | 表示 |
| --- | --- | --- |
| ランス | `WeaponSpear` | 槍 |
| 金貨 | `Gold` | 通貨 |
| 松明・ランタン | `Torch` の親 `LightSource`、または `LightSource` | 光源 |
| 包帯・ロープ・つるはし | `Tool` | ツール |
| 金床・調薬台 | `CraftStation` | 制作施設 |
| 祭壇・稽古人形 | `Furniture` | 家具 |

## 戦利品

[ItemCategoryDef](../../XML/ItemCategoryDef/Categories.xml) の `ParentCategoryID` が親を示す。装備品の抽選に `Equipment` を指定すると、`Weapon` から `WeaponDagger` まで下位の分類も対象になる。各品の分類は `ItemDef.CategoryID`、原型の指定は `IsBase` で行う。親の循環と参照先の誤りは読み込み時に検査する。

[ItemGenDef](../../XML/ItemGenDef/Loot.xml) の `LootDrop` では `CategoryID`、`ItemID`、`None=true` のいずれかを指定する。カテゴリ抽選は `IsBase=true` の具体的な品から野生限定品と不老不死の血を除く。通常の装備・魔法用品には該当する工房の製品があれば、その来歴や材質を引き継ぐ。

```xml
<ItemGenDef>
  <ID>DaggerCache</ID>
  <Components>
    <li>
      <ID>LootDrop</ID>
      <Class>LootDrop</Class>
      <Source>Chest</Source>
      <CategoryID>WeaponDagger</CategoryID>
      <Weight>2</Weight>
    </li>
  </Components>
</ItemGenDef>
```

DLL では `ModApi.ItemsInCategory("WeaponDagger")` で原型の XML ID を列挙できる。取得した ID を `ModApi.CreateItem` に渡すと個別に生成できる。
