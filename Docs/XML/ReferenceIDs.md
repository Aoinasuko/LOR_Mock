# 日本語名からIDを探す

[一覧の書き方](Lists.md)　｜　[定義型ごとのファイル](Catalog.md)　｜　[項目の一覧](Fields.md)

まず参照先の型を選び、ページ内検索で名称を探す。IDのリンクから定義ファイルを開ける。たとえば火炎耐性や火炎追撃の `Target` は属性の `fire`、黒煙を伴う火炎攻撃には属性攻撃の `fire` を使う。

| 参照先 | 主な用途 | 件数 |
| --- | --- | ---: |
| [種族](#racedef) | 生物の血統、ハーフの候補、求愛相手 | 59 |
| [生物](#creaturedef) | 守備役、固定図面、食用にできない生物 | 133 |
| [フィート](#traitdef) | 種族や生物の特徴、傷への耐性 | 87 |
| [技能](#skilldef) | 技能レベル、種族適性、信仰の補正、製法に必要な呪文 | 59 |
| [固有技](#abilitydef) | 生物が使う固有技、技ごとの初期レベル | 44 |
| [属性](#elementdef) | 耐性、変異、攻撃の属性 | 9 |
| [属性攻撃](#elementattackdef) | 固有技や矢で使う攻撃、罠の攻撃 | 25 |
| [薬の塗布](#coatingdef) | 固定の薬と命中時効果の対応 | 9 |
| [発生手段](#exposurepathdef) | 植物の効能や固定処方で使う発生手段 | 9 |
| [形態](#spellshapedef) | 呪文・薬の生成候補、固定処方、媒体別の価格 | 15 |
| [固定処方](#formuladef) | 決まった効能を持つ魔法書・巻物の処方 | 45 |
| [攻撃方法](#attackmethoddef) | 攻撃の組み合わせ、必要部位と攻撃方法 | 86 |
| [魚種](#foodsourcedef) | 水域別の釣果表 | 10 |
| [エンチャント](#enchantmentdef) | 素材固有の補正、部位別の追加効果 | 76 |

## RaceDef

種族のID。生物の血統、ハーフの候補、求愛相手に使う。

| 名称 | ID |
| --- | --- |
| アリ | [`ant`](../../XML/RaceDef/Races.xml) |
| イタチ | [`weasel`](../../XML/RaceDef/Races.xml) |
| イヌ | [`dog`](../../XML/RaceDef/Races.xml) |
| イノシシ | [`boar`](../../XML/RaceDef/Races.xml) |
| ウサギ | [`rabbit`](../../XML/RaceDef/Races.xml) |
| ウシ | [`cattle`](../../XML/RaceDef/Races.xml) |
| ウマ | [`horse`](../../XML/RaceDef/Races.xml) |
| エルフ | [`elf`](../../XML/RaceDef/Races.xml) |
| オオカミ | [`wolf`](../../XML/RaceDef/Races.xml) |
| オーク | [`orc`](../../XML/RaceDef/Races.xml) |
| カラス | [`crow`](../../XML/RaceDef/Races.xml) |
| キツネ | [`fox`](../../XML/RaceDef/Races.xml) |
| クマ | [`bear`](../../XML/RaceDef/Races.xml) |
| クモ | [`spider`](../../XML/RaceDef/Races.xml) |
| コウモリ | [`bat`](../../XML/RaceDef/Races.xml) |
| コカトリス | [`cockatrice`](../../XML/RaceDef/Races.xml) |
| ゴブリン | [`goblin`](../../XML/RaceDef/Races.xml) |
| サル | [`monkey`](../../XML/RaceDef/Races.xml) |
| サーベルタイガー | [`saberToothedTiger`](../../XML/RaceDef/Races.xml) |
| シカ | [`deer`](../../XML/RaceDef/Races.xml) |
| ジャッカル | [`jackal`](../../XML/RaceDef/Races.xml) |
| スズメ | [`sparrow`](../../XML/RaceDef/Races.xml) |
| スライム | [`slime`](../../XML/RaceDef/Races.xml) |
| ゾウ | [`elephant`](../../XML/RaceDef/Races.xml) |
| ゾンビ | [`zombie`](../../XML/RaceDef/Races.xml) |
| タカ | [`hawk`](../../XML/RaceDef/Races.xml) |
| トカゲ | [`lizard`](../../XML/RaceDef/Races.xml) |
| ドラゴン | [`dragon`](../../XML/RaceDef/Races.xml) |
| ドワーフ | [`dwarf`](../../XML/RaceDef/Races.xml) |
| ニワトリ | [`chicken`](../../XML/RaceDef/Races.xml) |
| ニンフ | [`nymph`](../../XML/RaceDef/Races.xml) |
| ネコ | [`cat`](../../XML/RaceDef/Races.xml) |
| ネズミ | [`rodent`](../../XML/RaceDef/Races.xml) |
| ノーム | [`gnome`](../../XML/RaceDef/Races.xml) |
| ハゲワシ | [`vulture`](../../XML/RaceDef/Races.xml) |
| ハチ | [`bee`](../../XML/RaceDef/Races.xml) |
| ハーフリング | [`halfling`](../../XML/RaceDef/Races.xml) |
| バジリスク | [`basilisk`](../../XML/RaceDef/Races.xml) |
| ヒョウ | [`leopard`](../../XML/RaceDef/Races.xml) |
| フェアリー | [`fairy`](../../XML/RaceDef/Races.xml) |
| ヘビ | [`snake`](../../XML/RaceDef/Races.xml) |
| ホビット | [`hobbit`](../../XML/RaceDef/Races.xml) |
| マインドフレア | [`mindFlayer`](../../XML/RaceDef/Races.xml) |
| ヤマネコ | [`lynx`](../../XML/RaceDef/Races.xml) |
| ライオン | [`lion`](../../XML/RaceDef/Races.xml) |
| ラクダ | [`camel`](../../XML/RaceDef/Races.xml) |
| リザードマン | [`lizardfolk`](../../XML/RaceDef/Races.xml) |
| リス | [`squirrel`](../../XML/RaceDef/Races.xml) |
| 亡霊 | [`wraith`](../../XML/RaceDef/Races.xml) |
| 人狼 | [`werewolf`](../../XML/RaceDef/Races.xml) |
| 人間 | [`human`](../../XML/RaceDef/Races.xml) |
| 小悪魔 | [`imp`](../../XML/RaceDef/Races.xml) |
| 巨人 | [`giant`](../../XML/RaceDef/Races.xml) |
| 幻獣 | [`mythicalBeast`](../../XML/RaceDef/Races.xml) |
| 復征竜 | [`deathlessDragon`](../../XML/RaceDef/Races.xml) |
| 悪魔 | [`demon`](../../XML/RaceDef/Races.xml) |
| 苔 | [`moss`](../../XML/RaceDef/Races.xml) |
| 骸骨 | [`skeleton`](../../XML/RaceDef/Races.xml) |
| 魔眼 | [`evilEye`](../../XML/RaceDef/Races.xml) |

## CreatureDef

生物のID。守備役、固定図面、食用にできない生物に使う。

[悪魔のフィート](#traitdef) `IsDevil` は種族 `demon` の全個体と、`u` のうちインプ、グレムリン、ガーゴイルが持つ。`demon` には `U` の4種とランダム生成の悪魔が含まれる。

| 名称 | ID |
| --- | --- |
| アイスアイ | [`iceEye`](../../XML/CreatureDef/Creatures.xml) |
| アイスドラゴン | [`iceDragon`](../../XML/CreatureDef/Creatures.xml) |
| アイスハウンド | [`iceHound`](../../XML/CreatureDef/Creatures.xml) |
| アリ | [`ant`](../../XML/CreatureDef/Animals.xml) |
| イタチ | [`weasel`](../../XML/CreatureDef/Animals.xml) |
| イノシシ | [`boar`](../../XML/CreatureDef/Animals.xml) |
| インキュバス | [`incubus`](../../XML/CreatureDef/Creatures.xml) |
| インプ | [`imp`](../../XML/CreatureDef/Creatures.xml) |
| ウサギ | [`rabbit`](../../XML/CreatureDef/Animals.xml) |
| エルフ | [`elf`](../../XML/CreatureDef/Humans.xml) |
| エルフのゾンビ | [`elfZombie`](../../XML/CreatureDef/Creatures.xml) |
| オコジョ | [`ermine`](../../XML/CreatureDef/Animals.xml) |
| オーク | [`orc`](../../XML/CreatureDef/Creatures.xml) |
| オークの戦士 | [`orcWarrior`](../../XML/CreatureDef/Creatures.xml) |
| オークの狂戦士 | [`orcBerserker`](../../XML/CreatureDef/Creatures.xml) |
| オークの魔法使い | [`orcMage`](../../XML/CreatureDef/Creatures.xml) |
| カオスアイ | [`chaosEye`](../../XML/CreatureDef/Creatures.xml) |
| カオスドラゴン | [`chaosDragon`](../../XML/CreatureDef/Creatures.xml) |
| カオスハウンド | [`chaosHound`](../../XML/CreatureDef/Creatures.xml) |
| カラス | [`crow`](../../XML/CreatureDef/Animals.xml) |
| ガーゴイル | [`gargoyle`](../../XML/CreatureDef/Creatures.xml) |
| キラービー | [`killerBee`](../../XML/CreatureDef/Creatures.xml) |
| クマ | [`bear`](../../XML/CreatureDef/Animals.xml) |
| グレムリン | [`gremlin`](../../XML/CreatureDef/Creatures.xml) |
| グレーターデーモン | [`greaterDemon`](../../XML/CreatureDef/Creatures.xml) |
| グンディ | [`gundi`](../../XML/CreatureDef/Animals.xml) |
| コウモリ | [`bat`](../../XML/CreatureDef/Creatures.xml) |
| コカトリス | [`cockatrice`](../../XML/CreatureDef/Creatures.xml) |
| ゴブリン | [`goblin`](../../XML/CreatureDef/Creatures.xml) |
| ゴブリンの戦士 | [`goblinWarrior`](../../XML/CreatureDef/Creatures.xml) |
| ゴブリンの魔法使い | [`goblinMage`](../../XML/CreatureDef/Creatures.xml) |
| ゴースト | [`ghost`](../../XML/CreatureDef/Creatures.xml) |
| サキュバス | [`succubus`](../../XML/CreatureDef/Creatures.xml) |
| サル | [`monkey`](../../XML/CreatureDef/Animals.xml) |
| サーベルタイガー | [`saberToothedTiger`](../../XML/CreatureDef/Creatures.xml) |
| シルバーウルフ | [`silverWolf`](../../XML/CreatureDef/Animals.xml) |
| シヴァ | [`shiva`](../../XML/CreatureDef/Animals.xml) |
| ジェノビー | [`genoBee`](../../XML/CreatureDef/Creatures.xml) |
| ジャガー | [`jaguar`](../../XML/CreatureDef/Animals.xml) |
| ジャッカル | [`jackal`](../../XML/CreatureDef/Creatures.xml) |
| スケルトン | [`skeleton`](../../XML/CreatureDef/Creatures.xml) |
| スケルトンの戦士 | [`skeletonWarrior`](../../XML/CreatureDef/Creatures.xml) |
| スズメ | [`sparrow`](../../XML/CreatureDef/Animals.xml) |
| ストレイ | [`stray`](../../XML/CreatureDef/Creatures.xml) |
| スライム | [`slime`](../../XML/CreatureDef/Creatures.xml) |
| ゼラチンキューブ | [`gelatinousCube`](../../XML/CreatureDef/Creatures.xml) |
| ゾウ | [`elephant`](../../XML/CreatureDef/Animals.xml) |
| タカ | [`hawk`](../../XML/CreatureDef/Animals.xml) |
| テング | [`tengu`](../../XML/CreatureDef/Creatures.xml) |
| トカゲ | [`lizard`](../../XML/CreatureDef/Animals.xml) |
| ドラゴンバット | [`dragonBat`](../../XML/CreatureDef/Creatures.xml) |
| ドワーフ | [`dwarf`](../../XML/CreatureDef/Humans.xml) |
| ドワーフのゾンビ | [`dwarfZombie`](../../XML/CreatureDef/Creatures.xml) |
| ニワトリ | [`chicken`](../../XML/CreatureDef/Animals.xml) |
| ニンフ | [`nymph`](../../XML/CreatureDef/Creatures.xml) |
| ネズミ | [`rat`](../../XML/CreatureDef/Animals.xml) |
| ノーム | [`gnome`](../../XML/CreatureDef/Humans.xml) |
| ハゲワシ | [`vulture`](../../XML/CreatureDef/Creatures.xml) |
| ハーフリング | [`halfling`](../../XML/CreatureDef/Creatures.xml) |
| ハーフリングの戦士 | [`halflingWarrior`](../../XML/CreatureDef/Creatures.xml) |
| ハーフリングの魔法使い | [`halflingMage`](../../XML/CreatureDef/Creatures.xml) |
| バジリスク | [`basilisk`](../../XML/CreatureDef/Creatures.xml) |
| バッファロー | [`buffalo`](../../XML/CreatureDef/Animals.xml) |
| バンパイアの眷属 | [`vampireFamiliar`](../../XML/CreatureDef/Creatures.xml) |
| パンサー | [`panther`](../../XML/CreatureDef/Animals.xml) |
| ピロリスク | [`pyrolisk`](../../XML/CreatureDef/Creatures.xml) |
| ファイアハウンド | [`fireHound`](../../XML/CreatureDef/Creatures.xml) |
| ファイアフォックス | [`fireFox`](../../XML/CreatureDef/Animals.xml) |
| フェアリー | [`fairy`](../../XML/CreatureDef/Humans.xml) |
| フェネック | [`fennec`](../../XML/CreatureDef/Animals.xml) |
| フェンサーゴブリン | [`goblinFencer`](../../XML/CreatureDef/Creatures.xml) |
| フレアスネーク | [`flareSnake`](../../XML/CreatureDef/Creatures.xml) |
| フローティングアイ | [`floatingEye`](../../XML/CreatureDef/Creatures.xml) |
| ホビット | [`hobbit`](../../XML/CreatureDef/Humans.xml) |
| ホビットの盗賊 | [`banditHobbit`](../../XML/CreatureDef/Humans.xml) |
| ホブゴブリン | [`hobgoblin`](../../XML/CreatureDef/Creatures.xml) |
| ポイズンドラゴン | [`poisonDragon`](../../XML/CreatureDef/Creatures.xml) |
| ポイズンハウンド | [`poisonHound`](../../XML/CreatureDef/Creatures.xml) |
| マインドハウンド | [`mindHound`](../../XML/CreatureDef/Creatures.xml) |
| マインドフレア | [`mindFlayer`](../../XML/CreatureDef/Creatures.xml) |
| マーモット | [`marmot`](../../XML/CreatureDef/Animals.xml) |
| ミツバチ | [`honeybee`](../../XML/CreatureDef/Animals.xml) |
| モス | [`moss`](../../XML/CreatureDef/Creatures.xml) |
| ヤマネコ | [`lynx`](../../XML/CreatureDef/Animals.xml) |
| ライオン | [`lion`](../../XML/CreatureDef/Animals.xml) |
| ライトニングドラゴン | [`lightningDragon`](../../XML/CreatureDef/Creatures.xml) |
| ライトニングハウンド | [`lightningHound`](../../XML/CreatureDef/Creatures.xml) |
| ラクダ | [`camel`](../../XML/CreatureDef/Animals.xml) |
| ラグナビー | [`ragnaBee`](../../XML/CreatureDef/Creatures.xml) |
| リザナギア | [`resanagia`](../../XML/CreatureDef/Uniques.xml) |
| リザードマン | [`lizardfolk`](../../XML/CreatureDef/Creatures.xml) |
| リス | [`squirrel`](../../XML/CreatureDef/Animals.xml) |
| リフレクトアイ | [`reflectEye`](../../XML/CreatureDef/Creatures.xml) |
| レッサーデーモン | [`lesserDemon`](../../XML/CreatureDef/Creatures.xml) |
| レッドドラゴン | [`redDragon`](../../XML/CreatureDef/Creatures.xml) |
| レッドベアー | [`redBear`](../../XML/CreatureDef/Animals.xml) |
| ワーウルフ | [`werewolf`](../../XML/CreatureDef/Creatures.xml) |
| ワーグ | [`warg`](../../XML/CreatureDef/Creatures.xml) |
| 人間 | [`human`](../../XML/CreatureDef/Humans.xml) |
| 人間のゾンビ | [`humanZombie`](../../XML/CreatureDef/Creatures.xml) |
| 人間の盗賊 | [`banditHuman`](../../XML/CreatureDef/Humans.xml) |
| 妖精 | [`fae`](../../XML/CreatureDef/Creatures.xml) |
| 妖精の戦士 | [`fairyWarrior`](../../XML/CreatureDef/Creatures.xml) |
| 妖精の盗賊 | [`banditFairy`](../../XML/CreatureDef/Humans.xml) |
| 妹 | [`littleSister`](../../XML/CreatureDef/Creatures.xml) |
| 小さな冒険家『ナナス』 | [`fairy_nanasu`](../../XML/CreatureDef/Uniques.xml) |
| 巨人 | [`giant`](../../XML/CreatureDef/Creatures.xml) |
| 巨大アリ | [`giantAnt`](../../XML/CreatureDef/Creatures.xml) |
| 巨大コウモリ | [`giantBat`](../../XML/CreatureDef/Creatures.xml) |
| 巨大スパイダー | [`giantSpider`](../../XML/CreatureDef/Creatures.xml) |
| 巨大ヒアリ | [`giantFireAnt`](../../XML/CreatureDef/Creatures.xml) |
| 巨大灰スパイダー | [`giantAshSpider`](../../XML/CreatureDef/Creatures.xml) |
| 巨大赤アリ | [`giantRedAnt`](../../XML/CreatureDef/Creatures.xml) |
| 幻獣 | [`mythicalBeast`](../../XML/CreatureDef/Creatures.xml) |
| 悪魔 | [`demon`](../../XML/CreatureDef/Creatures.xml) |
| 毒の『ポイナ』 | [`fairy_poina`](../../XML/CreatureDef/Uniques.xml) |
| 毒蛇 | [`venomousSnake`](../../XML/CreatureDef/Animals.xml) |
| 水のニンフ | [`waterNymph`](../../XML/CreatureDef/Creatures.xml) |
| 氷の妖精 | [`iceFairy`](../../XML/CreatureDef/Creatures.xml) |
| 火の妖精 | [`fireFairy`](../../XML/CreatureDef/Creatures.xml) |
| 犬 | [`dog`](../../XML/CreatureDef/Animals.xml) |
| 狐 | [`fox`](../../XML/CreatureDef/Animals.xml) |
| 狼 | [`wolf`](../../XML/CreatureDef/Animals.xml) |
| 猫 | [`cat`](../../XML/CreatureDef/Animals.xml) |
| 蛇 | [`snake`](../../XML/CreatureDef/Animals.xml) |
| 蜘蛛 | [`spider`](../../XML/CreatureDef/Animals.xml) |
| 赤モス | [`redMoss`](../../XML/CreatureDef/Creatures.xml) |
| 酸性スライム | [`acidSlime`](../../XML/CreatureDef/Creatures.xml) |
| 雷の『ライナ』 | [`fairy_raina`](../../XML/CreatureDef/Uniques.xml) |
| 青モス | [`blueMoss`](../../XML/CreatureDef/Creatures.xml) |
| 風のニンフ | [`windNymph`](../../XML/CreatureDef/Creatures.xml) |
| 馬 | [`horse`](../../XML/CreatureDef/Animals.xml) |
| 鹿 | [`deer`](../../XML/CreatureDef/Animals.xml) |

## SkillDef

技能のID。技能レベル、種族適性、信仰の補正、製法に必要な呪文に使う。

| 名称 | ID |
| --- | --- |
| 鈍器 | [`mace`](../../XML/SkillDef/Skills.xml) |
| 交渉 | [`negotiation`](../../XML/SkillDef/Skills.xml) |
| 伐採 | [`felling`](../../XML/SkillDef/Skills.xml) |
| 冷気 | [`frost`](../../XML/SkillDef/Skills.xml) |
| 凍傷の息 | [`freezingBreath`](../../XML/SkillDef/Skills.xml) |
| 制圧 | [`subdue`](../../XML/SkillDef/Skills.xml) |
| 剣 | [`sword`](../../XML/SkillDef/Skills.xml) |
| 受け身 | [`breakfall`](../../XML/SkillDef/Skills.xml) |
| 回避 | [`evasion`](../../XML/SkillDef/Skills.xml) |
| 守護 | [`ward`](../../XML/SkillDef/Skills.xml) |
| 帰還 | [`recall`](../../XML/SkillDef/Skills.xml) |
| 弓 | [`bow`](../../XML/SkillDef/Skills.xml) |
| 採掘 | [`mining`](../../XML/SkillDef/Skills.xml) |
| 採食 | [`foraging`](../../XML/SkillDef/Skills.xml) |
| 探知 | [`detection`](../../XML/SkillDef/Skills.xml) |
| 料理 | [`cooking`](../../XML/SkillDef/Skills.xml) |
| 書道 | [`calligraphy`](../../XML/SkillDef/Skills.xml) |
| 格闘 | [`unarmed`](../../XML/SkillDef/Skills.xml) |
| 槍 | [`spear`](../../XML/SkillDef/Skills.xml) |
| 武器鍛冶 | [`weaponSmith`](../../XML/SkillDef/Skills.xml) |
| 歪みの呪い | [`distortion`](../../XML/SkillDef/Skills.xml) |
| 毒 | [`poison`](../../XML/SkillDef/Skills.xml) |
| 毒氷の槍 | [`venomIceSpear`](../../XML/SkillDef/Skills.xml) |
| 水泳 | [`swimming`](../../XML/SkillDef/Skills.xml) |
| 治癒 | [`heal`](../../XML/SkillDef/Skills.xml) |
| 浄化 | [`purify`](../../XML/SkillDef/Skills.xml) |
| 浄化の光 | [`cleansingLight`](../../XML/SkillDef/Skills.xml) |
| 火矢 | [`fireArrow`](../../XML/SkillDef/Skills.xml) |
| 灯明 | [`light`](../../XML/SkillDef/Skills.xml) |
| 灼熱の息 | [`scorchingBreath`](../../XML/SkillDef/Skills.xml) |
| 目眩の呪文 | [`vertigo`](../../XML/SkillDef/Skills.xml) |
| 眠れる毒煙 | [`sleepingSmoke`](../../XML/SkillDef/Skills.xml) |
| 短剣 | [`dagger`](../../XML/SkillDef/Skills.xml) |
| 石化の視線 | [`petrifyingGaze`](../../XML/SkillDef/Skills.xml) |
| 神経毒の霧 | [`nerveMist`](../../XML/SkillDef/Skills.xml) |
| 神聖 | [`holy`](../../XML/SkillDef/Skills.xml) |
| 窃盗 | [`theft`](../../XML/SkillDef/Skills.xml) |
| 腐炎 | [`corrosiveFlame`](../../XML/SkillDef/Skills.xml) |
| 致死毒の呪い | [`deadlyCurse`](../../XML/SkillDef/Skills.xml) |
| 製本 | [`binding`](../../XML/SkillDef/Skills.xml) |
| 製薬 | [`alchemy`](../../XML/SkillDef/Skills.xml) |
| 解呪 | [`removeCurse`](../../XML/SkillDef/Skills.xml) |
| 読書 | [`reading`](../../XML/SkillDef/Skills.xml) |
| 調合 | [`mixing`](../../XML/SkillDef/Skills.xml) |
| 調教 | [`taming`](../../XML/SkillDef/Skills.xml) |
| 農業 | [`farming`](../../XML/SkillDef/Skills.xml) |
| 道具製作 | [`toolmaking`](../../XML/SkillDef/Skills.xml) |
| 釣り | [`fishing`](../../XML/SkillDef/Skills.xml) |
| 鑑定 | [`identify`](../../XML/SkillDef/Skills.xml) |
| 防具鍛冶 | [`armorSmith`](../../XML/SkillDef/Skills.xml) |
| 雷光 | [`thunder`](../../XML/SkillDef/Skills.xml) |
| 電撃 | [`shock`](../../XML/SkillDef/Skills.xml) |
| 革を蝕む霧 | [`leatherMist`](../../XML/SkillDef/Skills.xml) |
| 風切りの息 | [`razorWind`](../../XML/SkillDef/Skills.xml) |
| 魔力充填 | [`recharge`](../../XML/SkillDef/Skills.xml) |
| 魔力吸収 | [`manaDrain`](../../XML/SkillDef/Skills.xml) |
| 軽防具 | [`lightArmor`](../../XML/SkillDef/Skills.xml) |
| 重防具 | [`heavyArmor`](../../XML/SkillDef/Skills.xml) |
| 詠唱 | [`casting`](../../XML/SkillDef/Skills.xml) |


## AbilityDef

固有技のID。生物が使う固有技、技ごとの初期レベルに使う。

| 名称 | ID |
| --- | --- |
| スウォーム | [`swarm`](../../XML/AbilityDef/InnateArts.xml) |
| 二連攻撃 | [`doubleStrike`](../../XML/AbilityDef/InnateArts.xml) |
| 冷気の吐息 | [`coldBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 冷気の視線 | [`coldGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 吸血 | [`Vampirism`](../../XML/AbilityDef/EnemySkills.xml) |
| 吸血の霧 | [`vampireMist`](../../XML/AbilityDef/EnemySkills.xml) |
| 死の宣告 | [`deathSentence`](../../XML/AbilityDef/InnateArts.xml) |
| 死の指 | [`deathTouch`](../../XML/AbilityDef/InnateArts.xml) |
| 死人返し | [`turnUndead`](../../XML/AbilityDef/InnateArts.xml) |
| 毒の剣 | [`poisonSword`](../../XML/AbilityDef/EnemySkills.xml) |
| 毒の吐息 | [`poisonBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 毒の瘴気 | [`poisonMiasma`](../../XML/AbilityDef/EnemySkills.xml) |
| 毒の視線 | [`poisonGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 毒針飛ばし | [`poisonNeedle`](../../XML/AbilityDef/InnateArts.xml) |
| 気合 | [`focus`](../../XML/AbilityDef/InnateArts.xml) |
| 混沌の吐息 | [`chaosBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 混沌の視線 | [`chaosGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 火炎の吐息 | [`fireBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 火炎の視線 | [`fireGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 猫の目 | [`catsEye`](../../XML/AbilityDef/EnemySkills.xml) |
| 生滅のブレス | [`soulBurnBreath`](../../XML/AbilityDef/EnemySkills.xml) |
| 眠りの手 | [`sleepTouch`](../../XML/AbilityDef/EnemySkills.xml) |
| 睡眠の吐息 | [`sleepBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 睡眠の視線 | [`sleepGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 石化の吐息 | [`stoneBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 石化の視線 | [`stoneGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 破呪 | [`curseBreak`](../../XML/AbilityDef/EnemySkills.xml) |
| 精神の吐息 | [`mentalBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 精神の視線 | [`mentalGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 金盗み | [`stealGold`](../../XML/AbilityDef/InnateArts.xml) |
| 針 | [`needle`](../../XML/AbilityDef/InnateArts.xml) |
| 鈍足の糸 | [`slowWeb`](../../XML/AbilityDef/EnemySkills.xml) |
| 闘志 | [`fightingSpirit`](../../XML/AbilityDef/InnateArts.xml) |
| 防御態勢 | [`defensiveStance`](../../XML/AbilityDef/InnateArts.xml) |
| 雷の光線 | [`lightningRay`](../../XML/AbilityDef/EnemySkills.xml) |
| 雷の瘴気 | [`lightningMiasma`](../../XML/AbilityDef/EnemySkills.xml) |
| 雷の矢 | [`lightningArrow`](../../XML/AbilityDef/EnemySkills.xml) |
| 電撃の吐息 | [`lightningBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 電撃の視線 | [`lightningGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 魅了 | [`charm`](../../XML/AbilityDef/EnemySkills.xml) |
| 魔力の吐息 | [`magicBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 魔力の視線 | [`magicGaze`](../../XML/AbilityDef/InnateArts.xml) |
| 麻痺の吐息 | [`paralysisBreath`](../../XML/AbilityDef/InnateArts.xml) |
| 麻痺の視線 | [`paralysisGaze`](../../XML/AbilityDef/InnateArts.xml) |

## ElementDef

属性のID。耐性、変異、攻撃の属性に使う。

| 名称 | ID |
| --- | --- |
| 冷気 | [`cold`](../../XML/ElementDef/Elements.xml) |
| 毒 | [`poison`](../../XML/ElementDef/Elements.xml) |
| 混沌 | [`chaos`](../../XML/ElementDef/Elements.xml) |
| 火炎 | [`fire`](../../XML/ElementDef/Elements.xml) |
| 物理 | [`physical`](../../XML/ElementDef/Elements.xml) |
| 神聖 | [`holy`](../../XML/ElementDef/Elements.xml) |
| 精神 | [`mental`](../../XML/ElementDef/Elements.xml) |
| 電撃 | [`lightning`](../../XML/ElementDef/Elements.xml) |
| 魔法 | [`magic`](../../XML/ElementDef/Elements.xml) |

## ElementAttackDef

属性攻撃のID。固有技や矢で使う攻撃、罠の攻撃に使う。

| 名称 | ID |
| --- | --- |
| 冷気 | [`cold`](../../XML/ElementAttackDef/Elements.xml) |
| 凍傷の息 | [`cold2`](../../XML/ElementAttackDef/Elements.xml) |
| 歪みの呪い | [`chaos2`](../../XML/ElementAttackDef/Elements.xml) |
| 毒 | [`poison`](../../XML/ElementAttackDef/Elements.xml) |
| 毒氷の槍 | [`cold3`](../../XML/ElementAttackDef/Elements.xml) |
| 浄化の光 | [`holy2`](../../XML/ElementAttackDef/Elements.xml) |
| 混沌 | [`chaos`](../../XML/ElementAttackDef/Elements.xml) |
| 火炎 | [`fire`](../../XML/ElementAttackDef/Elements.xml) |
| 灼熱の息 | [`fire2`](../../XML/ElementAttackDef/Elements.xml) |
| 物理 | [`physical`](../../XML/ElementAttackDef/Elements.xml) |
| 目眩の呪文 | [`mental2`](../../XML/ElementAttackDef/Elements.xml) |
| 眠れる毒煙 | [`poison6`](../../XML/ElementAttackDef/Elements.xml) |
| 石化の視線 | [`mental3`](../../XML/ElementAttackDef/Elements.xml) |
| 神経毒の霧 | [`poison5`](../../XML/ElementAttackDef/Elements.xml) |
| 神聖 | [`holy`](../../XML/ElementAttackDef/Elements.xml) |
| 精神 | [`mental`](../../XML/ElementAttackDef/Elements.xml) |
| 腐炎 | [`fire3`](../../XML/ElementAttackDef/Elements.xml) |
| 致死毒の呪い | [`poison3`](../../XML/ElementAttackDef/Elements.xml) |
| 雷光 | [`lightning2`](../../XML/ElementAttackDef/Elements.xml) |
| 電撃 | [`lightning`](../../XML/ElementAttackDef/Elements.xml) |
| 革を蝕む霧 | [`poison2`](../../XML/ElementAttackDef/Elements.xml) |
| 風切りの息 | [`physical2`](../../XML/ElementAttackDef/Elements.xml) |
| 魔力吸収 | [`magic2`](../../XML/ElementAttackDef/Elements.xml) |
| 魔法 | [`magic`](../../XML/ElementAttackDef/Elements.xml) |
| 麻痺毒の矢 | [`poison4`](../../XML/ElementAttackDef/Elements.xml) |

## CoatingDef

薬の塗布のID。固定の薬と命中時効果の対応に使う。

| 名称 | ID |
| --- | --- |
| 変異 | [`mutation`](../../XML/CoatingDef/Arrows.xml) |
| 毒液 | [`venom`](../../XML/CoatingDef/Arrows.xml) |
| 水 | [`water`](../../XML/CoatingDef/Arrows.xml) |
| 治癒 | [`healing`](../../XML/CoatingDef/Arrows.xml) |
| 火油 | [`fireOil`](../../XML/CoatingDef/Arrows.xml) |
| 神経毒 | [`nerveOil`](../../XML/CoatingDef/Arrows.xml) |
| 解毒 | [`antidote`](../../XML/CoatingDef/Arrows.xml) |
| 雷油 | [`stormOil`](../../XML/CoatingDef/Arrows.xml) |
| 魔力 | [`mana`](../../XML/CoatingDef/Arrows.xml) |

## ExposurePathDef

発生手段のID。植物の効能や固定処方で使う発生手段に使う。

| 名称 | ID |
| --- | --- |
| 光線 | [`ray`](../../XML/ExposurePathDef/Reactions.xml) |
| 分泌液 | [`sap`](../../XML/ExposurePathDef/Reactions.xml) |
| 棘 | [`thorn`](../../XML/ExposurePathDef/Reactions.xml) |
| 胞子 | [`spores`](../../XML/ExposurePathDef/Reactions.xml) |
| 花粉 | [`pollen`](../../XML/ExposurePathDef/Reactions.xml) |
| 薬液 | [`potion`](../../XML/ExposurePathDef/Reactions.xml) |
| 霧 | [`mist`](../../XML/ExposurePathDef/Reactions.xml) |
| 飛沫 | [`spray`](../../XML/ExposurePathDef/Reactions.xml) |
| 魔力波 | [`wave`](../../XML/ExposurePathDef/Reactions.xml) |

## SpellShapeDef

形態のID。呪文・薬の生成候補、固定処方、媒体別の価格に使う。

| 名称 | ID |
| --- | --- |
| 光線 | [`beam`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 円 | [`ring`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 吐息 | [`breath`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 塗布 | [`coat`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 接触 | [`touch`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 液溜まり | [`pool`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 球 | [`ball`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 発射物 | [`projectile`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 罠 | [`trap`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 胞子 | [`spore`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 自己中心 | [`self`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 視線 | [`gaze`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 霧 | [`mist`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 飛散 | [`splash`](../../XML/SpellShapeDef/SpellShapes.xml) |
| 魔法陣 | [`sigil`](../../XML/SpellShapeDef/SpellShapes.xml) |

## FormulaDef

固定処方のID。決まった効能を持つ魔法書・巻物の処方に使う。

| 名称 | ID |
| --- | --- |
| テレポート | [`Teleport`](../../XML/FormulaDef/FixedFormulas.xml) |
| 全快治癒 | [`ExHeal`](../../XML/FormulaDef/FixedFormulas.xml) |
| 冷気の光線 | [`IceBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 冷気の剣 | [`IceSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 冷気の球 | [`IceBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 冷気の矢 | [`IceArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 加速 | [`Haste`](../../XML/FormulaDef/FixedFormulas.xml) |
| 毒の光線 | [`PoisonBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 毒の剣 | [`PoisonSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 毒の球 | [`PoisonBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 毒の矢 | [`PoisonArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 浄化 | [`RemoveCurse`](../../XML/FormulaDef/FixedFormulas.xml) |
| 混沌の光線 | [`ChaosBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 混沌の剣 | [`ChaosSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 混沌の球 | [`ChaosBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 混沌の矢 | [`ChaosArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 火炎の光線 | [`FireBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 火炎の剣 | [`FireSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 火炎の球 | [`FireBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 火炎の矢 | [`FireArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 破呪 | [`ShutterHex`](../../XML/FormulaDef/FixedFormulas.xml) |
| 神聖の光線 | [`HolyBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 神聖の剣 | [`HolySword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 神聖の球 | [`HolyBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 神聖の矢 | [`HolyArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 精神の光線 | [`MindBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 精神の剣 | [`MindSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 精神の球 | [`MindBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 精神の矢 | [`MindArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 致命傷治癒 | [`BigHeal`](../../XML/FormulaDef/FixedFormulas.xml) |
| 英雄 | [`Hero`](../../XML/FormulaDef/FixedFormulas.xml) |
| 虚弱 | [`Frailty`](../../XML/FormulaDef/FixedFormulas.xml) |
| 解呪 | [`RemoveItemCurse`](../../XML/FormulaDef/FixedFormulas.xml) |
| 軽傷治癒 | [`SmallHeal`](../../XML/FormulaDef/FixedFormulas.xml) |
| 重症治癒 | [`MidleHeal`](../../XML/FormulaDef/FixedFormulas.xml) |
| 鈍足 | [`Slow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 鑑定 | [`Identify`](../../XML/FormulaDef/FixedFormulas.xml) |
| 電撃の光線 | [`LightningBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 電撃の剣 | [`LightningSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 電撃の球 | [`LightningBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 電撃の矢 | [`LightningArrow`](../../XML/FormulaDef/FixedFormulas.xml) |
| 魔法の光線 | [`MagicBolt`](../../XML/FormulaDef/FixedFormulas.xml) |
| 魔法の剣 | [`MagicSword`](../../XML/FormulaDef/FixedFormulas.xml) |
| 魔法の球 | [`MagicBall`](../../XML/FormulaDef/FixedFormulas.xml) |
| 魔法の矢 | [`MagicArrow`](../../XML/FormulaDef/FixedFormulas.xml) |

## AttackMethodDef

攻撃方法のID。攻撃の組み合わせ、必要部位と攻撃方法に使う。

| 名称 | ID |
| --- | --- |
| あがき | [`struggle`](../../XML/AttackMethodDef/AttackMethods.xml) |
| かじり | [`gnaw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| くちばし | [`peck`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 仮足打ち | [`blob`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 体当たり | [`slam`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 傘打ち | [`spore`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 冷気格闘 | [`coldBrawl`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 凝視 | [`gaze`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 刈り取り | [`hook`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 刺突 | [`thrust`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 前脚打ち | [`swipe`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 包み込み | [`engulf`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 双尾打ち | [`twinTail`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 双顎 | [`doubleBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 叩き潰し | [`crush`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 吐息 | [`exhale`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 吸血 | [`bloodFangs`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 咬み砕き | [`jaw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 唐竹割り | [`cleave`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 噛みつき | [`bite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 大顎 | [`mandible`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 射撃 | [`shoot`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 尾払い | [`tail`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 尾撃 | [`tailTip`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 岩の突進 | [`rock`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 峰打ち | [`flat`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 引き切り | [`draw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 引っかき | [`claw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 打撃 | [`bash`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 拳打 | [`punch`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 振り下ろし | [`smash`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 斬撃 | [`slash`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 枝打ち | [`branch`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 柄打ち | [`pommel`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 柄払い | [`shaft`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 根縛り | [`root`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 殻挟み | [`clam`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒噛み | [`venom`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒噛みつき | [`toxicBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒尾 | [`barb`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒格闘 | [`poisonBrawl`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒牙 | [`snakeBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒針 | [`sting`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 毒針 | [`toxicSting`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 氷の爪 | [`iceClaw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 氷の牙 | [`iceBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 氷拳 | [`frost`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 激痛の噛みつき | [`agonyBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 火炎噛みつき | [`flareBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 火炎格闘 | [`fireBrawl`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 炎の爪 | [`fireClaw`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 炎の牙 | [`flameBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 炎拳 | [`fire`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 牙 | [`fangs`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 牙突き | [`tusk`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 甲羅打ち | [`shell`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 盾打ち | [`shieldBash`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 眠りの掌 | [`sleepTouch`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 石突き | [`butt`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 絡め取り | [`grip`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 締めつけ | [`coil`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 翼の斬撃 | [`wingSlash`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 翼打ち | [`wing`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 聖なる牙 | [`holyBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 聖拳 | [`holy`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 菌糸縛り | [`hypha`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 薙ぎ払い | [`sweep`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 角突き | [`gore`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 触手打ち | [`whip`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 貫通射撃 | [`skewer`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 踏みつけ | [`stomp`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 蹄蹴り | [`hoof`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 蹴り | [`kick`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 酸の粘液 | [`acid`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 鉤爪 | [`talon`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 鋏 | [`pincer`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 鎌斬り | [`sickle`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 雷の牙 | [`boltBite`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 雷拳 | [`thunder`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 霊の手 | [`touch`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 霊気 | [`haunt`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 頭突き | [`headbutt`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 風切り | [`wind`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 食いちぎり | [`rend`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 魔眼 | [`glare`](../../XML/AttackMethodDef/AttackMethods.xml) |
| 鰭打ち | [`fin`](../../XML/AttackMethodDef/AttackMethods.xml) |

## FoodSourceDef

魚種のID。水域別の釣果表に使う。

| 名称 | ID |
| --- | --- |
| クリスタルキス | [`crystalWhiting`](../../XML/FoodSourceDef/Cooking.xml) |
| コーラルタイ | [`coralBream`](../../XML/FoodSourceDef/Cooking.xml) |
| サーディン | [`sardine`](../../XML/FoodSourceDef/Cooking.xml) |
| シルバーシャーク | [`silverShark`](../../XML/FoodSourceDef/Cooking.xml) |
| スターマカレル | [`starMackerel`](../../XML/FoodSourceDef/Cooking.xml) |
| トビウオ | [`flyingFish`](../../XML/FoodSourceDef/Cooking.xml) |
| ベルバス | [`bellBass`](../../XML/FoodSourceDef/Cooking.xml) |
| ミストアユ | [`mistAyu`](../../XML/FoodSourceDef/Cooking.xml) |
| ムーントラウト | [`moonTrout`](../../XML/FoodSourceDef/Cooking.xml) |
| レッドカープ | [`redCarp`](../../XML/FoodSourceDef/Cooking.xml) |

## EnchantmentDef

[素材](../Materials.md)の `InnateEnchant` には全装備用のプラス効果を指定できる。[付与の条件と値](../Equipment.md)を参照。

| 名称 | ID |
| --- | --- |
| 筋力 | [`statStrength`](../../XML/EnchantmentDef/Enchantments.xml) |
| 耐久 | [`statEndurance`](../../XML/EnchantmentDef/Enchantments.xml) |
| 器用 | [`statDexterity`](../../XML/EnchantmentDef/Enchantments.xml) |
| 知力 | [`statIntellect`](../../XML/EnchantmentDef/Enchantments.xml) |
| 魔力 | [`statMagic`](../../XML/EnchantmentDef/Enchantments.xml) |
| 魅力 | [`statCharisma`](../../XML/EnchantmentDef/Enchantments.xml) |
| 体力 | [`bonusVitality`](../../XML/EnchantmentDef/Enchantments.xml) |
| マナ | [`bonusMana`](../../XML/EnchantmentDef/Enchantments.xml) |
| 火炎 | [`resistFire`](../../XML/EnchantmentDef/Enchantments.xml) |
| 冷気 | [`resistCold`](../../XML/EnchantmentDef/Enchantments.xml) |
| 電撃 | [`resistLightning`](../../XML/EnchantmentDef/Enchantments.xml) |
| 毒 | [`resistPoison`](../../XML/EnchantmentDef/Enchantments.xml) |
| 精神 | [`resistMental`](../../XML/EnchantmentDef/Enchantments.xml) |
| 混沌 | [`resistChaos`](../../XML/EnchantmentDef/Enchantments.xml) |
| 神聖 | [`resistHoly`](../../XML/EnchantmentDef/Enchantments.xml) |
| 魔法 | [`resistMagic`](../../XML/EnchantmentDef/Enchantments.xml) |
| 物理 | [`resistPhysical`](../../XML/EnchantmentDef/Enchantments.xml) |
| 加護 | [`bonusDefense`](../../XML/EnchantmentDef/Enchantments.xml) |
| 不運 | [`bonusDefenseDown`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（格闘） | [`skillUnarmed`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（回避） | [`skillEvasion`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（軽防具） | [`skillLightArmor`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（重防具） | [`skillHeavyArmor`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（詠唱） | [`skillCasting`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（交渉） | [`skillNegotiation`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（調教） | [`skillTaming`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（採食） | [`skillForaging`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（調合） | [`skillMixing`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（制圧） | [`skillSubdue`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（水泳） | [`skillSwimming`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（受け身） | [`skillBreakfall`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（料理） | [`skillCooking`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（武器鍛冶） | [`skillWeaponSmith`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（防具鍛冶） | [`skillArmorSmith`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（製薬） | [`skillAlchemy`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（道具製作） | [`skillToolmaking`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（製本） | [`skillBinding`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（農業） | [`skillFarming`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（伐採） | [`skillFelling`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（採掘） | [`skillMining`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（探知） | [`skillDetection`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（読書） | [`skillReading`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（窃盗） | [`skillTheft`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（釣り） | [`skillFishing`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（剣） | [`skillSword`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（短剣） | [`skillDagger`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（鈍器） | [`skillMace`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（槍） | [`skillSpear`](../../XML/EnchantmentDef/Enchantments.xml) |
| 技量（弓） | [`skillBow`](../../XML/EnchantmentDef/Enchantments.xml) |
| 生活（書道） | [`skillCalligraphy`](../../XML/EnchantmentDef/Enchantments.xml) |
| 物激 | [`bonusDiceSides`](../../XML/EnchantmentDef/Enchantments.xml) |
| 魔激 | [`bonusMagic`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対毒 | [`immunityPoison`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対睡眠 | [`immunitySleep`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対麻痺 | [`immunityParalysis`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対石化 | [`immunityPetrification`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対幻覚 | [`immunityHallucination`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対盲目 | [`immunityBlind`](../../XML/EnchantmentDef/Enchantments.xml) |
| 火炎追撃 | [`elementalFire`](../../XML/EnchantmentDef/Enchantments.xml) |
| 冷気追撃 | [`elementalCold`](../../XML/EnchantmentDef/Enchantments.xml) |
| 電撃追撃 | [`elementalLightning`](../../XML/EnchantmentDef/Enchantments.xml) |
| 毒追撃 | [`elementalPoison`](../../XML/EnchantmentDef/Enchantments.xml) |
| 精神追撃 | [`elementalMental`](../../XML/EnchantmentDef/Enchantments.xml) |
| 混沌追撃 | [`elementalChaos`](../../XML/EnchantmentDef/Enchantments.xml) |
| 神聖追撃 | [`elementalHoly`](../../XML/EnchantmentDef/Enchantments.xml) |
| 魔法追撃 | [`elementalMagic`](../../XML/EnchantmentDef/Enchantments.xml) |
| 人間特攻 | [`slayerHuman`](../../XML/EnchantmentDef/Enchantments.xml) |
| 妖精特攻 | [`slayerFairy`](../../XML/EnchantmentDef/Enchantments.xml) |
| 不死特攻 | [`slayerUndead`](../../XML/EnchantmentDef/Enchantments.xml) |
| 竜特攻 | [`slayerDragon`](../../XML/EnchantmentDef/Enchantments.xml) |
| 赤外線 | [`senseInfrared`](../../XML/EnchantmentDef/Enchantments.xml) |
| テレパシー | [`senseTelepathy`](../../XML/EnchantmentDef/Enchantments.xml) |
| 対霧 | [`immunityMist`](../../XML/EnchantmentDef/Enchantments.xml) |
| 反射 | [`bonusReflection`](../../XML/EnchantmentDef/Enchantments.xml) |
| 幸運 | [`bonusLuck`](../../XML/EnchantmentDef/Enchantments.xml) |
| 浮遊 | [`bonusLevitation`](../../XML/EnchantmentDef/Enchantments.xml) |

## TraitDef

`RaceDef` と `CreatureDef` の `Traits/li` で指定する。[割当表](../NewSystems/TraitAssignments.md)には種族と生物の両方の設定を反映した。末尾の9件は傷ごとに生成される。刺し傷 `Puncture` の耐性は `WoundDef_Poke`。

| 名称 | ID |
| --- | --- |
| 人間 | [`IsHuman`](../../XML/TraitDef/Traits.xml) |
| 妖精 | [`IsFairy`](../../XML/TraitDef/Traits.xml) |
| アンデッド | [`IsUndead`](../../XML/TraitDef/Traits.xml) |
| ドラゴン | [`IsDragon`](../../XML/TraitDef/Traits.xml) |
| ゴブリン | [`IsGoblin`](../../XML/TraitDef/Traits.xml) |
| 野生動物 | [`IsWildlife`](../../XML/TraitDef/Traits.xml) |
| 頑丈1 | [`Toughness1`](../../XML/TraitDef/Traits.xml) |
| 頑丈2 | [`Toughness2`](../../XML/TraitDef/Traits.xml) |
| 頑丈3 | [`Toughness3`](../../XML/TraitDef/Traits.xml) |
| 会心1 | [`Critical1`](../../XML/TraitDef/Traits.xml) |
| 会心2 | [`Critical2`](../../XML/TraitDef/Traits.xml) |
| 会心3 | [`Critical3`](../../XML/TraitDef/Traits.xml) |
| 筋力成長 | [`GrowthStrength`](../../XML/TraitDef/Traits.xml) |
| 耐久成長 | [`GrowthEndurance`](../../XML/TraitDef/Traits.xml) |
| 器用成長 | [`GrowthDexterity`](../../XML/TraitDef/Traits.xml) |
| 学習成長 | [`GrowthIntellect`](../../XML/TraitDef/Traits.xml) |
| 魔力成長 | [`GrowthMagic`](../../XML/TraitDef/Traits.xml) |
| 魅力成長 | [`GrowthCharisma`](../../XML/TraitDef/Traits.xml) |
| 必中1 | [`SureHit1`](../../XML/TraitDef/Traits.xml) |
| 必中2 | [`SureHit2`](../../XML/TraitDef/Traits.xml) |
| 必中3 | [`SureHit3`](../../XML/TraitDef/Traits.xml) |
| 魔法威力1 | [`SpellPower1`](../../XML/TraitDef/Traits.xml) |
| 魔法威力2 | [`SpellPower2`](../../XML/TraitDef/Traits.xml) |
| 魔法威力3 | [`SpellPower3`](../../XML/TraitDef/Traits.xml) |
| 毒無効 | [`PoisonDef`](../../XML/TraitDef/Traits.xml) |
| 睡眠無効 | [`SleepDef`](../../XML/TraitDef/Traits.xml) |
| 麻痺無効 | [`ParalysisDef`](../../XML/TraitDef/Traits.xml) |
| 石化無効 | [`StoneDef`](../../XML/TraitDef/Traits.xml) |
| 幻覚無効 | [`HallucinationDef`](../../XML/TraitDef/Traits.xml) |
| 盲目無効 | [`BlindDef`](../../XML/TraitDef/Traits.xml) |
| 即死無効 | [`DeathDef`](../../XML/TraitDef/Traits.xml) |
| 呪い無効 | [`CurseDef`](../../XML/TraitDef/Traits.xml) |
| 不屈 | [`Unyielding`](../../XML/TraitDef/Traits.xml) |
| 呼吸不要 | [`Breathless`](../../XML/TraitDef/Traits.xml) |
| 無痛 | [`Painless`](../../XML/TraitDef/Traits.xml) |
| 無血 | [`Bloodless`](../../XML/TraitDef/Traits.xml) |
| 魔法反射 | [`Reflect`](../../XML/TraitDef/Traits.xml) |
| 火炎耐性 | [`WardFire`](../../XML/TraitDef/Traits.xml) |
| 冷気耐性 | [`WardCold`](../../XML/TraitDef/Traits.xml) |
| 電撃耐性 | [`WardLightning`](../../XML/TraitDef/Traits.xml) |
| 毒耐性 | [`WardPoison`](../../XML/TraitDef/Traits.xml) |
| 精神耐性 | [`WardMental`](../../XML/TraitDef/Traits.xml) |
| 混沌耐性 | [`WardChaos`](../../XML/TraitDef/Traits.xml) |
| 神聖耐性 | [`WardHoly`](../../XML/TraitDef/Traits.xml) |
| 魔法耐性 | [`WardMagic`](../../XML/TraitDef/Traits.xml) |
| 物理耐性 | [`WardPhysical`](../../XML/TraitDef/Traits.xml) |
| 火炎免疫 | [`ImmuneFire`](../../XML/TraitDef/Traits.xml) |
| 冷気免疫 | [`ImmuneCold`](../../XML/TraitDef/Traits.xml) |
| 電撃免疫 | [`ImmuneLightning`](../../XML/TraitDef/Traits.xml) |
| 毒免疫 | [`ImmunePoison`](../../XML/TraitDef/Traits.xml) |
| 精神免疫 | [`ImmuneMental`](../../XML/TraitDef/Traits.xml) |
| 混沌免疫 | [`ImmuneChaos`](../../XML/TraitDef/Traits.xml) |
| 神聖免疫 | [`ImmuneHoly`](../../XML/TraitDef/Traits.xml) |
| 魔法免疫 | [`ImmuneMagic`](../../XML/TraitDef/Traits.xml) |
| 物理免疫 | [`ImmunePhysical`](../../XML/TraitDef/Traits.xml) |
| 火炎反撃 | [`CounterFire`](../../XML/TraitDef/Traits.xml) |
| 冷気反撃 | [`CounterCold`](../../XML/TraitDef/Traits.xml) |
| 電撃反撃 | [`CounterLightning`](../../XML/TraitDef/Traits.xml) |
| 毒反撃 | [`CounterPoison`](../../XML/TraitDef/Traits.xml) |
| 精神反撃 | [`CounterMental`](../../XML/TraitDef/Traits.xml) |
| 混沌反撃 | [`CounterChaos`](../../XML/TraitDef/Traits.xml) |
| 神聖反撃 | [`CounterHoly`](../../XML/TraitDef/Traits.xml) |
| 魔法反撃 | [`CounterMagic`](../../XML/TraitDef/Traits.xml) |
| 浮遊 | [`Floating`](../../XML/TraitDef/Traits.xml) |
| 赤外線視 | [`Infrared`](../../XML/TraitDef/Traits.xml) |
| テレパシー | [`Telepathy`](../../XML/TraitDef/Traits.xml) |
| 再生 | [`Regeneration`](../../XML/TraitDef/Traits.xml) |
| ユニーク | [`IsUnique`](../../XML/TraitDef/Traits.xml) |
| ランダムユニーク | [`RandomUnique`](../../XML/TraitDef/Traits.xml) |
| 悪魔 | [`IsDevil`](../../XML/TraitDef/Traits.xml) |
| 不死の骸 | [`HeadOnly`](../../XML/TraitDef/Traits.xml) |
| 隠密 | [`IsStealth`](../../XML/TraitDef/Traits.xml) |
| 金持ち | [`HasMoney`](../../XML/TraitDef/Traits.xml) |
| 食事不要 | [`NoNeedFood`](../../XML/TraitDef/Traits.xml) |
| 移動不可 | [`CantMove`](../../XML/TraitDef/Traits.xml) |
| 集団行動 | [`SmallPack`](../../XML/TraitDef/Traits.xml) |
| 腐肉食 | [`Scavenger`](../../XML/TraitDef/Traits.xml) |
| 麻痺の体 | [`TouchRef_Paralysis`](../../XML/TraitDef/Traits.xml) |
| 切り傷耐性 | [`WoundDef_Cut`](../../XML/WoundDef/Wounds.xml) |
| 刺し傷耐性 | [`WoundDef_Poke`](../../XML/WoundDef/Wounds.xml) |
| 打撲痕耐性 | [`WoundDef_Bruise`](../../XML/WoundDef/Wounds.xml) |
| 火傷耐性 | [`WoundDef_Burn`](../../XML/WoundDef/Wounds.xml) |
| 凍傷耐性 | [`WoundDef_Frost`](../../XML/WoundDef/Wounds.xml) |
| 幻傷耐性 | [`WoundDef_Phantom`](../../XML/WoundDef/Wounds.xml) |
| 酸火傷耐性 | [`WoundDef_Acid`](../../XML/WoundDef/Wounds.xml) |
| 混沌裂傷耐性 | [`WoundDef_Chaos`](../../XML/WoundDef/Wounds.xml) |
| 魂傷耐性 | [`WoundDef_Soul`](../../XML/WoundDef/Wounds.xml) |
