# 種族と生物のフィート割当

[フィートの効果](../Traits.md)　｜　[フィートのID一覧](../XML/ReferenceIDs.md#traitdef)　｜　[生物目録](../Bestiary.md)

[種族](../../XML/RaceDef/Races.xml)の `Traits` に、[生物](../../XML/CreatureDef)の `Traits` を加える。下表は抽象親を展開した固定分。生物欄の「—」はその種族の分だけが付くことを示す。個体ごとの抽選分と `ElementDef` の耐性値は含めない。

- [通常モンスター](#通常モンスター)と[野生動物](#野生動物)のうち、`Boss` が「○」の種類は固有名のボスとして生まれた個体だけが `RandomUnique` を持つ。
- [ランダム生成](#ランダム生成)の悪魔と巨人には `RandomUnique` が付く。幻獣は種族単位で生成する。
- [固有個体](#固有個体)には `IsUnique` が付く。樹上都市の住民は `CreatureID` で指定する生物の種族を受け継ぐ。
- `Toughness3`、`ImmuneHoly`、`ImmuneMagic`、`ImmunePhysical`、`CounterHoly` の5種は[個体ごとの抽選](../../XML/TraitDef/Traits.xml)でのみ付く。

## 種族

| 種族 | RaceDef ID | 種族共通のフィートID |
| --- | --- | --- |
| 人間 | `human` | `IsHuman`、`GrowthStrength` |
| エルフ | `elf` | `GrowthIntellect`、`WardCold` |
| ドワーフ | `dwarf` | `GrowthEndurance`、`WardFire` |
| ノーム | `gnome` | `GrowthMagic`、`WardLightning` |
| ホビット | `hobbit` | `GrowthDexterity`、`WardPoison` |
| フェアリー | `fairy` | `IsFairy`、`GrowthCharisma` |
| ゴブリン | `goblin` | `IsGoblin`、`Infrared` |
| オーク | `orc` | `GrowthStrength` |
| ニンフ | `nymph` | `GrowthCharisma` |
| ドラゴン | `dragon` | `IsDragon` |
| 復征竜 | `deathlessDragon` | `IsDragon` |
| 幻獣 | `mythicalBeast` | — |
| 巨人 | `giant` | `GrowthStrength`、`Toughness1` |
| 悪魔 | `demon` | `IsDevil` |
| スライム | `slime` | `Painless`、`Bloodless`、`WoundDef_Cut`、`WoundDef_Poke` |
| 魔眼 | `evilEye` | `Floating`、`NoNeedFood` |
| リザードマン | `lizardfolk` | — |
| 人狼 | `werewolf` | — |
| 亡霊 | `wraith` | `IsUndead`、`Breathless`、`Painless`、`Floating`、`IsStealth`、`Bloodless` |
| ゾンビ | `zombie` | `IsUndead`、`Breathless`、`Painless`、`Bloodless` |
| 骸骨 | `skeleton` | `IsUndead`、`Breathless`、`Painless`、`Bloodless` |
| ウサギ | `rabbit` | — |
| リス | `squirrel` | — |
| ウマ | `horse` | — |
| ラクダ | `camel` | — |
| シカ | `deer` | — |
| ウシ | `cattle` | — |
| ゾウ | `elephant` | `Toughness1` |
| ネズミ | `rodent` | — |
| サル | `monkey` | — |
| イノシシ | `boar` | — |
| オオカミ | `wolf` | — |
| イヌ | `dog` | — |
| キツネ | `fox` | — |
| ジャッカル | `jackal` | — |
| ネコ | `cat` | — |
| ヤマネコ | `lynx` | — |
| ヒョウ | `leopard` | — |
| ライオン | `lion` | — |
| サーベルタイガー | `saberToothedTiger` | — |
| クマ | `bear` | — |
| コウモリ | `bat` | `BlindDef` |
| ニワトリ | `chicken` | — |
| コカトリス | `cockatrice` | — |
| タカ | `hawk` | — |
| ヘビ | `snake` | — |
| トカゲ | `lizard` | — |
| バジリスク | `basilisk` | — |
| アリ | `ant` | — |
| ハチ | `bee` | — |
| クモ | `spider` | — |
| ハーフリング | `halfling` | `HasMoney` |
| マインドフレア | `mindFlayer` | `Telepathy`、`HallucinationDef` |
| 苔 | `moss` | `CantMove`、`Painless`、`NoNeedFood`、`Bloodless` |
| イタチ | `weasel` | — |
| 小悪魔 | `imp` | — |
| スズメ | `sparrow` | — |
| カラス | `crow` | — |
| ハゲワシ | `vulture` | — |

## 通常モンスター

[Creatures.xml](../../XML/CreatureDef/Creatures.xml)　79件

| 生物 | CreatureDef ID | 種族ID | 生物で加わるフィートID | Boss |
| --- | --- | --- | --- | :---: |
| 巨大スパイダー | `giantSpider` | `spider` | — | — |
| 巨大灰スパイダー | `giantAshSpider` | `spider` | `WardFire` | — |
| 巨大アリ | `giantAnt` | `ant` | — | — |
| 巨大赤アリ | `giantRedAnt` | `ant` | `WardPhysical` | — |
| 巨大ヒアリ | `giantFireAnt` | `ant` | `WardFire` | — |
| キラービー | `killerBee` | `bee` | `SureHit1` | — |
| ジェノビー | `genoBee` | `bee` | `Critical1` | — |
| ラグナビー | `ragnaBee` | `bee` | `PoisonDef`、`SureHit2` | ○ |
| コウモリ | `bat` | `bat` | — | — |
| 巨大コウモリ | `giantBat` | `bat` | — | — |
| ドラゴンバット | `dragonBat` | `bat` | `WardFire` | — |
| バンパイアの眷属 | `vampireFamiliar` | `bat` | `Regeneration` | — |
| ピロリスク | `pyrolisk` | `cockatrice` | `WardFire` | — |
| バジリスク | `basilisk` | `basilisk` | `ParalysisDef` | — |
| コカトリス | `cockatrice` | `cockatrice` | `StoneDef` | — |
| ジャッカル | `jackal` | `jackal` | `SmallPack` | — |
| ワーグ | `warg` | `wolf` | `Critical1` | — |
| ワーウルフ | `werewolf` | `werewolf` | `IsHuman`、`Regeneration` | — |
| ファイアハウンド | `fireHound` | `dog` | `SmallPack` | — |
| アイスハウンド | `iceHound` | `dog` | `SmallPack` | — |
| ライトニングハウンド | `lightningHound` | `dog` | `SmallPack` | — |
| ポイズンハウンド | `poisonHound` | `dog` | `SmallPack`、`PoisonDef` | — |
| マインドハウンド | `mindHound` | `dog` | `SmallPack`、`HallucinationDef` | — |
| カオスハウンド | `chaosHound` | `dog` | `SmallPack`、`CurseDef` | — |
| フローティングアイ | `floatingEye` | `evilEye` | — | — |
| アイスアイ | `iceEye` | `evilEye` | `WardCold` | — |
| カオスアイ | `chaosEye` | `evilEye` | `WardChaos` | — |
| リフレクトアイ | `reflectEye` | `evilEye` | `Reflect`、`CounterMagic` | — |
| サーベルタイガー | `saberToothedTiger` | `saberToothedTiger` | `Critical3` | ○ |
| ゴブリン | `goblin` | `goblin` | — | — |
| ゴブリンの戦士 | `goblinWarrior` | `goblin` | `Critical1` | — |
| ゴブリンの魔法使い | `goblinMage` | `goblin` | `SpellPower1` | — |
| フェンサーゴブリン | `goblinFencer` | `goblin` | `SureHit2` | — |
| ホブゴブリン | `hobgoblin` | `goblin` | `Toughness1` | ○ |
| ハーフリング | `halfling` | `halfling` | — | — |
| ハーフリングの戦士 | `halflingWarrior` | `halfling` | `SureHit1` | — |
| ハーフリングの魔法使い | `halflingMage` | `halfling` | `SpellPower1` | — |
| リザードマン | `lizardfolk` | `lizardfolk` | `IsHuman`、`WardPhysical` | — |
| マインドフレア | `mindFlayer` | `mindFlayer` | `ImmuneMental`、`CounterMental` | ○ |
| モス | `moss` | `moss` | — | — |
| 赤モス | `redMoss` | `moss` | `WardFire` | — |
| 青モス | `blueMoss` | `moss` | `WardCold` | — |
| スライム | `slime` | `slime` | — | — |
| 酸性スライム | `acidSlime` | `slime` | `CounterPoison` | — |
| ゼラチンキューブ | `gelatinousCube` | `slime` | `TouchRef_Paralysis` | — |
| ニンフ | `nymph` | `nymph` | `WardCold` | — |
| 水のニンフ | `waterNymph` | `nymph` | `SleepDef`、`WardCold` | — |
| 風のニンフ | `windNymph` | `nymph` | `Floating`、`WardCold` | — |
| オーク | `orc` | `orc` | — | — |
| オークの戦士 | `orcWarrior` | `orc` | `Toughness1` | — |
| オークの魔法使い | `orcMage` | `orc` | `SpellPower1` | — |
| オークの狂戦士 | `orcBerserker` | `orc` | `Unyielding`、`Critical2` | ○ |
| フレアスネーク | `flareSnake` | `snake` | `ImmuneFire` | — |
| インプ | `imp` | `imp` | `IsDevil`、`PoisonDef` | — |
| グレムリン | `gremlin` | `imp` | `IsDevil`、`PoisonDef`、`WardLightning` | — |
| テング | `tengu` | `imp` | `ParalysisDef`、`SureHit2` | — |
| ガーゴイル | `gargoyle` | `imp` | `IsDevil`、`PoisonDef`、`StoneDef`、`Toughness2` | — |
| ハゲワシ | `vulture` | `vulture` | `Scavenger` | — |
| レッドドラゴン | `redDragon` | `dragon` | `CounterFire`、`ImmuneFire` | ○ |
| アイスドラゴン | `iceDragon` | `dragon` | `CounterCold`、`ImmuneCold` | — |
| ライトニングドラゴン | `lightningDragon` | `dragon` | `CounterLightning`、`ImmuneLightning` | — |
| ポイズンドラゴン | `poisonDragon` | `dragon` | `CounterPoison`、`PoisonDef`、`ImmunePoison` | — |
| カオスドラゴン | `chaosDragon` | `dragon` | `CounterChaos`、`CurseDef`、`ImmuneChaos` | — |
| 妖精 | `fae` | `fairy` | — | — |
| 火の妖精 | `fireFairy` | `fairy` | `WardFire`、`SpellPower1` | — |
| 氷の妖精 | `iceFairy` | `fairy` | `WardCold`、`SpellPower1` | — |
| 妖精の戦士 | `fairyWarrior` | `fairy` | `SureHit2` | — |
| サキュバス | `succubus` | `demon` | `SleepDef` | — |
| インキュバス | `incubus` | `demon` | `WardMental` | — |
| レッサーデーモン | `lesserDemon` | `demon` | `WardFire`、`SpellPower1` | — |
| グレーターデーモン | `greaterDemon` | `demon` | `ImmuneFire`、`SpellPower3` | — |
| 人間のゾンビ | `humanZombie` | `zombie` | `HeadOnly` | — |
| エルフのゾンビ | `elfZombie` | `zombie` | `HeadOnly` | — |
| ドワーフのゾンビ | `dwarfZombie` | `zombie` | `HeadOnly`、`Toughness1` | — |
| スケルトン | `skeleton` | `skeleton` | `HeadOnly` | — |
| スケルトンの戦士 | `skeletonWarrior` | `skeleton` | `HeadOnly`、`SureHit1` | — |
| ゴースト | `ghost` | `wraith` | — | — |
| ストレイ | `stray` | `wraith` | `WardMagic` | ○ |
| 妹 | `littleSister` | `human` | — | — |

## 野生動物

[Animals.xml](../../XML/CreatureDef/Animals.xml)　38件

| 生物 | CreatureDef ID | 種族ID | 生物で加わるフィートID | Boss |
| --- | --- | --- | --- | :---: |
| 蜘蛛 | `spider` | `spider` | `IsWildlife` | — |
| アリ | `ant` | `ant` | `IsWildlife` | — |
| ミツバチ | `honeybee` | `bee` | `IsWildlife` | — |
| ニワトリ | `chicken` | `chicken` | `IsWildlife` | — |
| 犬 | `dog` | `dog` | `IsWildlife` | — |
| 狼 | `wolf` | `wolf` | `IsWildlife`、`SmallPack` | ○ |
| シルバーウルフ | `silverWolf` | `wolf` | `IsWildlife`、`SmallPack`、`WardCold` | ○ |
| シヴァ | `shiva` | `wolf` | `IsWildlife`、`WardCold`、`Critical2` | — |
| 猫 | `cat` | `cat` | `IsWildlife`、`Infrared` | — |
| 狐 | `fox` | `fox` | `IsWildlife` | — |
| ヤマネコ | `lynx` | `lynx` | `IsWildlife`、`Infrared` | — |
| パンサー | `panther` | `leopard` | `IsWildlife`、`Infrared`、`Critical1` | — |
| ジャガー | `jaguar` | `leopard` | `IsWildlife`、`Infrared`、`SureHit1` | — |
| ライオン | `lion` | `lion` | `IsWildlife`、`Critical1` | — |
| ファイアフォックス | `fireFox` | `fox` | `IsWildlife`、`WardFire` | — |
| ネズミ | `rat` | `rodent` | `IsWildlife` | — |
| ウサギ | `rabbit` | `rabbit` | `IsWildlife` | — |
| リス | `squirrel` | `squirrel` | `IsWildlife` | — |
| 鹿 | `deer` | `deer` | `IsWildlife` | — |
| イノシシ | `boar` | `boar` | `IsWildlife` | — |
| イタチ | `weasel` | `weasel` | `IsWildlife` | — |
| サル | `monkey` | `monkey` | `IsWildlife` | — |
| マーモット | `marmot` | `rodent` | `IsWildlife` | — |
| トカゲ | `lizard` | `lizard` | `IsWildlife` | — |
| オコジョ | `ermine` | `weasel` | `IsWildlife` | — |
| フェネック | `fennec` | `fox` | `IsWildlife` | — |
| グンディ | `gundi` | `rodent` | `IsWildlife` | — |
| 蛇 | `snake` | `snake` | `IsWildlife` | — |
| 毒蛇 | `venomousSnake` | `snake` | `IsWildlife`、`PoisonDef` | — |
| スズメ | `sparrow` | `sparrow` | `IsWildlife` | — |
| カラス | `crow` | `crow` | `IsWildlife`、`Scavenger` | — |
| タカ | `hawk` | `hawk` | `IsWildlife`、`SureHit1` | — |
| バッファロー | `buffalo` | `cattle` | `IsWildlife` | — |
| ゾウ | `elephant` | `elephant` | `IsWildlife` | — |
| ラクダ | `camel` | `camel` | `IsWildlife`、`WardFire` | — |
| クマ | `bear` | `bear` | `IsWildlife`、`GrowthEndurance` | — |
| レッドベアー | `redBear` | `bear` | `IsWildlife`、`Unyielding`、`Critical1` | — |
| 馬 | `horse` | `horse` | `IsWildlife` | — |

## ランダム生成

[Creatures.xml](../../XML/CreatureDef/Creatures.xml)　3件

| 生物 | CreatureDef ID | 種族ID | 生物で加わるフィートID |
| --- | --- | --- | --- |
| 悪魔 | `demon` | `demon` | `RandomUnique` |
| 巨人 | `giant` | `giant` | `RandomUnique` |
| 幻獣 | `mythicalBeast` | `mythicalBeast` | — |

## 住民と盗賊

[Humans.xml](../../XML/CreatureDef/Humans.xml)　9件

| 生物 | CreatureDef ID | 種族ID | 生物で加わるフィートID |
| --- | --- | --- | --- |
| 人間 | `human` | `human` | — |
| エルフ | `elf` | `elf` | — |
| ドワーフ | `dwarf` | `dwarf` | — |
| ノーム | `gnome` | `gnome` | — |
| ホビット | `hobbit` | `hobbit` | — |
| フェアリー | `fairy` | `fairy` | — |
| 人間の盗賊 | `banditHuman` | `human` | — |
| ホビットの盗賊 | `banditHobbit` | `hobbit` | — |
| 妖精の盗賊 | `banditFairy` | `fairy` | — |

## 固有個体

[Uniques.xml](../../XML/CreatureDef/Uniques.xml)　4件

| 生物 | CreatureDef ID | 種族ID | 生物で加わるフィートID |
| --- | --- | --- | --- |
| リザナギア | `resanagia` | `deathlessDragon` | `IsUnique`、`DeathDef`、`SleepDef`、`ParalysisDef`、`StoneDef`、`WardHoly` |
| 小さな冒険家『ナナス』 | `fairy_nanasu` | `fairy` | `IsUnique`、`SleepDef` |
| 雷の『ライナ』 | `fairy_raina` | `fairy` | `IsUnique`、`WardLightning`、`SpellPower2` |
| 毒の『ポイナ』 | `fairy_poina` | `fairy` | `IsUnique`、`PoisonDef`、`SureHit3` |
