# 武器・防具の原型

[装備と比較](../Equipment.md) ｜ [攻撃手段](../AttackMethods.md) ｜ [材質と耐久](../Materials.md) ｜ [戦闘計算](../NewSystems/BattleReport.md)

## 武器

[WeaponDef](../../XML/WeaponDef/Weapons.xml) には武器ごとに技能、ダイス、命中、攻撃の組を指定する。素手の格闘は武器を持たないときに使う。

| 項目 | 指定 |
|---|---|
| `WeaponSkill` | 技能を共有する代表武器のID。代表自身も同じIDを指定する。標準は剣 `sword`、短剣 `dagger`、鈍器 `mace`、槍 `spear`、弓 `bow` |
| `DiceCount` / `DiceSides` / `DiceBonus` | 個数（1～100）、面数（1～1000）、固定加算（0～999、省略時0）。例として 1、15、3 で 1d15+3 |
| `Accuracy` | 基礎命中。標準では低め5、普通12、高め20 |
| `Style` | `Blade`、`Blunt`、`Bow`。個々の技の斬撃・刺突・打撃は [AttackMethodDef](../../XML/AttackMethodDef/AttackMethods.xml) で指定する |
| `AttackSetID` | [AttackSetDef](../../XML/AttackSetDef/AttackMethods.xml) のID。弓では射撃時の技を指定し、近接時は共通の `bowBash` を使う |
| `Range` | `Bow` のみ必須。射程2～20歩 |

`ID`、`Label`、`Kana`、`Price`、`Weight`、`Materials` は武器と防具で共通。装備名、カタカナ読み、価格、重量は原型ごとに指定する。`Materials/li` は系統を指定する `Group` か、個別の `MaterialID` を持つ。[継承例](Inheritance.md)も参照。

### 武器21種

重量は材質を適用する前のグラム数。射撃のダイスは矢の加算前で、弓で殴るときは一律1d2。

| 名称 | ID | 技能 | ダイス | 命中 | 重量 | 射程 | 攻撃の組 |
|---|---|---|---|---:|---:|---:|---|
| 剣 | `sword` | `sword` | 1d10 | 20 | 1250 | 1 | `sword` |
| 長剣 | `longsword` | `sword` | 1d12 | 20 | 1800 | 1 | `longsword` |
| 大剣 | `greatsword` | `sword` | 1d15+3 | 5 | 2600 | 1 | `greatsword` |
| 刀 | `katana` | `sword` | 1d8 | 20 | 900 | 1 | `katana` |
| 短剣 | `dagger` | `dagger` | 2d3 | 20 | 320 | 1 | `dagger` |
| シミター | `scimitar` | `dagger` | 2d4 | 20 | 1200 | 1 | `slash` |
| ククリ | `kukri` | `dagger` | 1d10 | 12 | 750 | 1 | `slash` |
| 海賊刀 | `cutlass` | `dagger` | 1d12+2 | 12 | 1900 | 1 | `longsword` |
| 包丁 | `kitchenKnife` | `dagger` | 1d10 | 20 | 390 | 1 | `dagger` |
| 杖 | `staff` | `mace` | 1d4 | 20 | 600 | 1 | `staff` |
| メイス | `mace` | `mace` | 1d6+2 | 12 | 1500 | 1 | `mace` |
| 槌 | `hammer` | `mace` | 1d8 | 12 | 1400 | 1 | `hammer` |
| 大槌 | `greatHammer` | `mace` | 1d15+2 | 5 | 3200 | 1 | `hammer` |
| 槍 | `spear` | `spear` | 1d8 | 12 | 1250 | 1 | `spear` |
| ハルバード | `halberd` | `spear` | 1d10 | 12 | 2000 | 1 | `halberd` |
| 薙刀 | `naginata` | `spear` | 1d8 | 12 | 1450 | 1 | `halberd` |
| ランス | `lance` | `spear` | 1d12+2 | 12 | 2700 | 1 | `spear` |
| 弓 | `bow` | `bow` | 1d10 | 12 | 1200 | 10 | `arrows` |
| 短弓 | `shortbow` | `bow` | 1d6 | 20 | 800 | 8 | `arrows` |
| 長弓 | `longbow` | `bow` | 1d15 | 5 | 1800 | 14 | `arrows` |
| クロスボウ | `crossbow` | `bow` | 1d12+2 | 5 | 2000 | 12 | `arrows` |

## 防具

[ArmorDef](../../XML/ArmorDef/Armor.xml) の `Slot` は装備枠、`Power` は基礎防御、`Evasion` は基礎回避。`Heavy` が `true` なら重防具、`false` または省略時は軽防具になる。

`Rare` が `true` の原型はレア以上の品質で生成する。工房ではレア以上の抽選時か、その原型しか候補に残っていないときに選ばれる。初期装備からは除く。鍛冶で作る場合も最低品質はレア。

### 防具・装飾品35種とペット用2種

| 名称 | ID | 枠 | 分類 | 防御 | 回避 | 重量 | 最低品質 |
|---|---|---|---|---:|---:|---:|---|
| 帽子 | `hat` | `Head` | 軽 | 1 | 4 | 150 | コモン |
| ヘルム | `helmet` | `Head` | 重 | 6 | 0 | 1400 | コモン |
| フェアリーハット | `fairyHat` | `Head` | 軽 | 2 | 3 | 220 | コモン |
| バニーガールの耳 | `bunnyEars` | `Head` | 軽 | 2 | 4 | 95 | レア |
| シャツ | `tunic` | `Body` | 軽 | 1 | 4 | 230 | コモン |
| 服 | `clothes` | `Body` | 軽 | 2 | 3 | 480 | コモン |
| ローブ | `robe` | `Body` | 軽 | 3 | 2 | 720 | コモン |
| 鎧 | `armor` | `Body` | 重 | 10 | 0 | 4800 | コモン |
| 合成鎧 | `mail` | `Body` | 重 | 8 | 1 | 3400 | コモン |
| 軽鎧 | `cuirass` | `Body` | 軽 | 5 | 2 | 1800 | コモン |
| バニーガールの衣装 | `bunnySuit` | `Body` | 軽 | 3 | 4 | 370 | レア |
| スクール水着 | `swimsuit` | `Body` | 軽 | 2 | 4 | 200 | レア |
| 手袋 | `gloves` | `Arms` | 軽 | 2 | 3 | 200 | コモン |
| 軽い手袋 | `lightGloves` | `Arms` | 軽 | 1 | 4 | 90 | コモン |
| 籠手 | `bracer` | `Arms` | 重 | 6 | 0 | 1050 | コモン |
| 合成籠手 | `compositeGauntlets` | `Arms` | 重 | 5 | 1 | 870 | コモン |
| パンツ | `trousers` | `Legs` | 軽 | 1 | 4 | 340 | コモン |
| グリーヴ | `greaves` | `Legs` | 重 | 7 | 0 | 1550 | コモン |
| ショース | `chausses` | `Legs` | 軽 | 4 | 2 | 910 | コモン |
| タイツ | `tights` | `Legs` | 軽 | 2 | 4 | 145 | レア |
| ブーツ | `boots` | `Feet` | 軽 | 3 | 2 | 720 | コモン |
| プレートブーツ | `plateBoots` | `Feet` | 重 | 6 | 0 | 1400 | コモン |
| 合成靴 | `shoes` | `Feet` | 重 | 4 | 1 | 820 | コモン |
| わらじ | `sandals` | `Feet` | 軽 | 1 | 4 | 160 | コモン |
| バックラー | `buckler` | `Shield` | 軽 | 2 | 3 | 860 | コモン |
| シールド | `shield` | `Shield` | 軽 | 4 | 2 | 1900 | コモン |
| 騎士盾 | `knightShield` | `Shield` | 重 | 6 | 1 | 2900 | コモン |
| タワーシールド | `towerShield` | `Shield` | 重 | 8 | 0 | 4500 | コモン |
| 指輪 | `ringGuard` | `Ring` | 軽 | 1 | 1 | 25 | コモン |
| 合成指輪 | `compositeRing` | `Ring` | 軽 | 2 | 0 | 50 | コモン |
| 装飾の指輪 | `signet` | `Ring` | 軽 | 1 | 2 | 38 | コモン |
| 首輪 | `collar` | `Neck` | 軽 | 2 | 1 | 200 | コモン |
| ブローチ | `brooch` | `Neck` | 軽 | 1 | 2 | 45 | コモン |
| ネックレス | `necklace` | `Neck` | 軽 | 1 | 1 | 130 | コモン |
| アミュレット | `amulet` | `Neck` | 軽 | 2 | 1 | 160 | コモン |
| 獣鎧 | `barding` | `Pet` | 重 | 8 | 0 | 3000 | コモン |
| 獣衣 | `petVest` | `Pet` | 軽 | 3 | 3 | 650 | コモン |
