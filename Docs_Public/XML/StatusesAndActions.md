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

`Replace` は上書き。持続時間は `BaseTurns + 強度 × PowerRate ÷ PowerDivisor` の整数部を 1 以上、`MaxTurns` 以下に収める。省略時の基礎値は 0、倍率と除数は 1。

`Components` は `Priority` の小さい順、同値なら記述順に実行する。`Messages` は開始・終了のログ、`ElementScale` は属性ダメージの倍率、`MiasmaDamage` と `MiasmaSpread` は瘴気のダメージと伝播を担当する。

DLL では `StatusComponent` を継承し、完全修飾名を `Class` に指定する。`OnApplied`、`OnTimeElapsed`、`OnExpired`、`ModifyDamage` を必要に応じて実装する。残り時間の延長時は `OnApplied` を呼ばない。途中解除でも `OnExpired` が発生する。`ModApi.Statuses` で ID を列挙し、`ApplyStatus`、`StatusTurns`、`ClearStatus` で操作する。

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
