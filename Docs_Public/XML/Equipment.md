# 武器・防具・光源の原型

[定義一覧](Catalog.md) ・ [攻撃手段](../../XML/AttackMethodDef) ・ [材質](../../XML/MaterialDef) ・ [付与効果](../../XML/EnchantmentDef)

## 武器

[ItemDef](../../XML/ItemDef/Weapons.xml) の `Weapon` コンポーネントには武器ごとに技能、ダイス、命中、攻撃の組を指定する。素手の格闘は武器を持たないときに使う。

| 項目 | 指定 |
|---|---|
| `WeaponSkill` | [SkillDef](../../XML/SkillDef/Skills.xml) で `Kind` が `Weapon` の技能を指定する。標準は剣 `Sword`、短剣 `Dagger`、鈍器 `Mace`、槍 `Spear`、弓 `Bow` |
| `DiceCount` / `DiceSides` / `DiceBonus` | 個数（1～100）、面数（1～1000）、固定加算（0～999、省略時0）。例として 1、15、3 で 1d15+3 |
| `AccuracyValue` | 基礎命中力。0～1000。標準では低め5、普通12、高め20 |
| `Style` | `Blade`、`Blunt`、`Bow`。個々の技の斬撃・刺突・打撃は [AttackMethodDef](../../XML/AttackMethodDef/AttackMethods.xml) で指定する |
| `AttackSetID` | [AttackSetDef](../../XML/AttackSetDef/AttackMethods.xml) のID。弓では射撃時の技を指定し、近接時は共通の `BowBash` を使う |
| `Range` | `Bow` のみ必須。射程2～20歩 |

`ID` と `Label` は `ItemDef` 直下に置く。`Kana`、`Price`、`Weight`、`Materials` は `Weapon` または `Armor` コンポーネント内に置く。装備名、カタカナ読み、価格、重量は原型ごとに指定する。`Materials/li` は系統を指定する `Group` か、個別の `MaterialID` を持つ。[継承例](Inheritance.md)も参照。

### ダメージロール

攻撃式 `XdY+Z` の X は個数、Y は面数、Z は固定値。近接では筋力、射撃では器用の3分の1を Y、6分の1を Z に足す。装備レベルと強化は Z に加算する。矢の加算、技能や攻撃手段の倍率、相手の防御は別に計算する。

| [SkillDef](../../XML/SkillDef/Statuses.xml) のID | 戦闘中の補正 |
|---|---|
| `AttackDiceBonus` | Y に加算する。自然攻撃では[攻撃の組](Lists.md#1件が複数の値を持つ場合)の `Methods/li/AttackDiceBonus` も加え、最後に最低1とする |
| `AttackDamageBonus` | Z に加算する |
| `PartsDefenceValue` | 部位防御力（PPV）。防具の付与効果はその防具で覆う部位に有効 |
| `DefenceValue` | 全体防御力（PV） |
| `DodgeValue` | 回避力（DV）。回避技能 `Evasion` とは別に加算する |
| `AccuracyValue` | 命中力。武器の基礎命中力に、器用÷3、武器技能のレベル、種族・個体・装備などの補正を加える |

`NPCDef/SkillOffsets` では `SkillID` と `Level` の組で指定する。装備では [EnchantmentDef](../../XML/EnchantmentDef/Enchantments.xml) の `Kind` に `Skill`、`TargetID` に上表のIDを指定する。例えば `1d12+3` に `AttackDiceBonus` +2、`AttackDamageBonus` +1、材質倍率120％を適用すると `(1d14+4)×120%` になる。

### 剣と帽子を追加する例

MOD の `XML/ItemDef/TrailGear.xml` に置く。`SwordBase` から武器種・技能・攻撃スタイル、`HeadBase` から分類と装備枠を継承する。子の `Components/li` は親と同じ `ID` を持つため、`Class` は親の設定をそのまま使える。

```xml
<Defs>
  <ItemDef Parents="SwordBase">
    <ID>TrailSword</ID>
    <Label>旅人の剣</Label>
    <Components>
      <li>
        <ID>Weapon</ID>
        <Kana>トレイルソード</Kana>
        <DiceCount>1</DiceCount>
        <DiceSides>8</DiceSides>
        <AccuracyValue>15</AccuracyValue>
        <Price>13</Price>
        <Weight>980</Weight>
        <AttackSetID>Sword</AttackSetID>
        <Materials>
          <li><MaterialID>Iron</MaterialID></li>
        </Materials>
      </li>
    </Components>
  </ItemDef>
  <ItemDef Parents="HeadBase">
    <ID>TrailHat</ID>
    <Label>旅人の帽子</Label>
    <Components>
      <li>
        <ID>Armor</ID>
        <Kana>トレイルハット</Kana>
        <PartsDefenceValue>1</PartsDefenceValue>
        <DodgeValue>3</DodgeValue>
        <Price>7</Price>
        <Weight>120</Weight>
        <Materials>
          <li><Group>Cloth</Group></li>
        </Materials>
      </li>
    </Components>
  </ItemDef>
</Defs>
```

### 武器21種

重量は材質を適用する前のグラム数。射撃のダイスは矢の加算前で、弓で殴るときは一律1d2。

| 名称 | ID | 技能 | ダイス | 命中力 | 重量 | 射程 | 攻撃の組 |
|---|---|---|---|---:|---:|---:|---|
| 剣 | `Sword` | `Sword` | 1d10 | 20 | 1250 | 1 | `Sword` |
| 長剣 | `Longsword` | `Sword` | 1d12 | 20 | 1800 | 1 | `Longsword` |
| 大剣 | `Greatsword` | `Sword` | 1d15+3 | 5 | 2600 | 1 | `Greatsword` |
| 刀 | `Katana` | `Sword` | 1d8 | 20 | 900 | 1 | `Katana` |
| 短剣 | `Dagger` | `Dagger` | 2d3 | 20 | 320 | 1 | `Dagger` |
| シミター | `Scimitar` | `Dagger` | 2d4 | 20 | 1200 | 1 | `Slash` |
| ククリ | `Kukri` | `Dagger` | 1d10 | 12 | 750 | 1 | `Slash` |
| 海賊刀 | `Cutlass` | `Dagger` | 1d12+2 | 12 | 1900 | 1 | `Longsword` |
| 包丁 | `KitchenKnife` | `Dagger` | 1d10 | 20 | 390 | 1 | `Dagger` |
| 杖 | `Staff` | `Mace` | 1d4 | 20 | 600 | 1 | `Staff` |
| メイス | `Mace` | `Mace` | 1d6+2 | 12 | 1500 | 1 | `Mace` |
| 槌 | `Hammer` | `Mace` | 1d8 | 12 | 1400 | 1 | `Hammer` |
| 大槌 | `GreatHammer` | `Mace` | 1d15+2 | 5 | 3200 | 1 | `Hammer` |
| 槍 | `Spear` | `Spear` | 1d8 | 12 | 1250 | 1 | `Spear` |
| ハルバード | `Halberd` | `Spear` | 1d10 | 12 | 2000 | 1 | `Halberd` |
| 薙刀 | `Naginata` | `Spear` | 1d8 | 12 | 1450 | 1 | `Halberd` |
| ランス | `Lance` | `Spear` | 1d12+2 | 12 | 2700 | 1 | `Spear` |
| 弓 | `Bow` | `Bow` | 1d10 | 12 | 1200 | 10 | `Arrows` |
| 短弓 | `Shortbow` | `Bow` | 1d6 | 20 | 800 | 8 | `Arrows` |
| 長弓 | `Longbow` | `Bow` | 1d15 | 5 | 1800 | 14 | `Arrows` |
| クロスボウ | `Crossbow` | `Bow` | 1d12+2 | 5 | 2000 | 12 | `Arrows` |

## 防具

[ItemDef](../../XML/ItemDef/Armor.xml) の `Armor` コンポーネントの `Slot` は装備枠、`DodgeValue` は基礎回避力（0～1000）。防御力（1～9999）は通常の防具で `PartsDefenceValue`、盾（`Slot` が `Shield`）で `DefenceValue` を指定する。`Heavy` が `true` なら重防具、`false` または省略時は軽防具になる。

`Rare` が `true` の原型はレア以上の品質で生成する。工房ではレア以上の抽選時か、その原型しか候補に残っていないときに選ばれる。初期装備からは除く。鍛冶で作る場合も最低品質はレア。

### 防具・装飾品35種とペット用2種

| 名称 | ID | 枠 | 分類 | 防御 | 回避 | 重量 | 最低品質 |
|---|---|---|---|---:|---:|---:|---|
| 帽子 | `Hat` | `Head` | 軽 | 1 | 4 | 150 | コモン |
| ヘルム | `Helmet` | `Head` | 重 | 6 | 0 | 1400 | コモン |
| フェアリーハット | `FairyHat` | `Head` | 軽 | 2 | 3 | 220 | コモン |
| バニーガールの耳 | `BunnyEars` | `Head` | 軽 | 2 | 4 | 95 | レア |
| シャツ | `Tunic` | `Body` | 軽 | 1 | 4 | 230 | コモン |
| 服 | `Clothes` | `Body` | 軽 | 2 | 3 | 480 | コモン |
| ローブ | `Robe` | `Body` | 軽 | 3 | 2 | 720 | コモン |
| 鎧 | `Armor` | `Body` | 重 | 10 | 0 | 4800 | コモン |
| 合成鎧 | `Mail` | `Body` | 重 | 8 | 1 | 3400 | コモン |
| 軽鎧 | `Cuirass` | `Body` | 軽 | 5 | 2 | 1800 | コモン |
| バニーガールの衣装 | `BunnySuit` | `Body` | 軽 | 3 | 4 | 370 | レア |
| スクール水着 | `Swimsuit` | `Body` | 軽 | 2 | 4 | 200 | レア |
| 手袋 | `Gloves` | `Arms` | 軽 | 2 | 3 | 200 | コモン |
| 軽い手袋 | `LightGloves` | `Arms` | 軽 | 1 | 4 | 90 | コモン |
| 籠手 | `Bracer` | `Arms` | 重 | 6 | 0 | 1050 | コモン |
| 合成籠手 | `CompositeGauntlets` | `Arms` | 重 | 5 | 1 | 870 | コモン |
| パンツ | `Trousers` | `Legs` | 軽 | 1 | 4 | 340 | コモン |
| グリーヴ | `Greaves` | `Legs` | 重 | 7 | 0 | 1550 | コモン |
| ショース | `Chausses` | `Legs` | 軽 | 4 | 2 | 910 | コモン |
| タイツ | `Tights` | `Legs` | 軽 | 2 | 4 | 145 | レア |
| ブーツ | `Boots` | `Feet` | 軽 | 3 | 2 | 720 | コモン |
| プレートブーツ | `PlateBoots` | `Feet` | 重 | 6 | 0 | 1400 | コモン |
| 合成靴 | `Shoes` | `Feet` | 重 | 4 | 1 | 820 | コモン |
| わらじ | `Sandals` | `Feet` | 軽 | 1 | 4 | 160 | コモン |
| バックラー | `Buckler` | `Shield` | 軽 | 2 | 3 | 860 | コモン |
| シールド | `Shield` | `Shield` | 軽 | 4 | 2 | 1900 | コモン |
| 騎士盾 | `KnightShield` | `Shield` | 重 | 6 | 1 | 2900 | コモン |
| タワーシールド | `TowerShield` | `Shield` | 重 | 8 | 0 | 4500 | コモン |
| 指輪 | `RingGuard` | `Ring` | 軽 | 1 | 1 | 25 | コモン |
| 合成指輪 | `CompositeRing` | `Ring` | 軽 | 2 | 0 | 50 | コモン |
| 装飾の指輪 | `Signet` | `Ring` | 軽 | 1 | 2 | 38 | コモン |
| 首輪 | `Collar` | `Neck` | 軽 | 2 | 1 | 200 | コモン |
| ブローチ | `Brooch` | `Neck` | 軽 | 1 | 2 | 45 | コモン |
| ネックレス | `Necklace` | `Neck` | 軽 | 1 | 1 | 130 | コモン |
| アミュレット | `Amulet` | `Neck` | 軽 | 2 | 1 | 160 | コモン |
| 獣鎧 | `Barding` | `Pet` | 重 | 8 | 0 | 3000 | コモン |
| 獣衣 | `PetVest` | `Pet` | 軽 | 3 | 3 | 650 | コモン |

## 光源

光源専用の装備枠は `WearSlot.LightSource`。装備中だけ発光し、世界の1ターンにつき燃料を1消費する。外すと消費が止まる。燃料の消費量は個々の品の `Item.FuelSpent` に保存され、耐久力とは別に扱う。

| 原型 | [ItemDef](../../XML/ItemDef) の設定 | 燃料 |
| --- | --- | --- |
| [松明](../../XML/ItemDef/Items.xml) | 直下の `Kind` は `Torch`、`Class` は `Resanagia.Item_Torch` | `Power` が燃焼ターン数。本体は1,000。燃え尽きると取り外されて消滅する |
| [ランタン](../../XML/ItemDef/Tools.xml) | `Tool` 部品の `Handler` は `Resanagia.Item_Expedition`、`ModSettings/Use` は `Lantern` | `Power` が灯油瓶1本分。本体は2,000ターンで最大5本分。空になっても光源枠に残る |
| [灯油瓶](../../XML/ItemDef/Tools.xml) | 同じ `Handler` で `ModSettings/Use` に `LampOil` を指定 | 給油量はランタン側の `Power` で決まる。装備中のランタンを優先し、次に手持ちで消費量が最も多いものを選ぶ |

[古代の道具](../../XML/ItemDef/UniqueTools.xml)の `UniqueTool` 部品では `Base` に `Torch`、`PowerSources/li` に `EternalTorch` を指定すると消えない松明になる。消えないランタンは `Lantern` と `EternalLantern` の組み合わせ。どちらも装備中だけ光り、燃料を消費しない。

DLLの [Item_Behavior](../../src/Components/Items/Item_Behavior.cs) では `OnEquipped` と `OnUnequipped` の `slot` が `WearSlot.LightSource` かどうかで判定できる。松明の燃え尽きは取り外しを通知する。ランタンの燃料切れでは装備枠が変わらない。[発光と燃料消費の処理](../../src/Features/Lighting/LightSources.cs)
