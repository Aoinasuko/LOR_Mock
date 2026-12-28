# Legends of Resanagia の MOD 製作ガイド

**v0.14**　[はじめての MOD](GettingStarted.md)　｜　[サンプル 7 種](XML/Mods.md)　｜　[本体の XML](../XML)

[旅人の焼き菓子を酒場に並べる](GettingStarted.md)ところから始められます。XML だけで動く MOD です。自作の処理を加えたいときは [C# と DLL の手順](ModHooks.md) を参照してください。

## 目的から探す

| やりたいこと | 資料 |
| --- | --- |
| MOD を有効にする、前提と競合を設定する、起動を復旧する | [導入と Mod.xml](Modding.md) |
| どのファイルを編集するか調べる | [46種類の定義](XML/Catalog.md) ・ [項目一覧](XML/Fields.md) ・ [日本語名と ID](XML/ReferenceIDs.md) |
| 能力と技能の成長を設定する | [SkillDefと経験値](XML/Skills.md) |
| 依頼報酬と賞金首を設定する | [QuestDef](XML/Fields.md#questdef) ・ [Core 60 の変更](XML/Migration.md#core-60) |
| 旧版の定義を更新する | [光源と定義の参照](XML/Migration.md#core-59) ・ [能力と通常攻撃の移行](XML/Migration.md) |
| v0.12 の MOD を更新する | [旧ファイルと移行先](XML/Migration.md) |
| 既存データを変更する | [パッチ](XML/Loader.md) ・ [継承](XML/Inheritance.md) ・ [一覧と ID 参照](XML/Lists.md) |
| 装備を作る、店に商品を置く | [武器・防具](XML/Equipment.md) ・ [光源](XML/Equipment.md#光源) ・ [店舗と入荷](XML/ShopDesign.md) |
| 生物に魔法や仕事を割り当てる | [術・状態・戦利品](XML/StatusesAndActions.md) ・ [NPC の行動ツリー](XML/NPCAI.md) |
| 地形や建物を作る | [地形と植物](XML/Terrain.md) ・ [液体](XML/Liquid.md) ・ [固定図面](FixBuild.md) ・ [生物の配置](FixSpawn.md) |
| 表示や音楽を追加する | [翻訳と文章生成](Localization.md) ・ [BGM の設定](Bgm.md) |
| 部品を組み合わせ、イベントで処理を実行する | [コンポーネント](XML/Components.md) ・ [DLL と公開 API](ModHooks.md) |

## 作業場所とバージョン

配布版では実行ファイルの隣にある `Mods/` に、自分の MOD 用のフォルダを作ります。本体の定義を調べる場所は配布版が `CoreData/XML/`、このリポジトリが [XML/](../XML) です。

| 表記 | v0.14 の値 | 用途 |
| --- | --- | --- |
| ゲームの版 | v0.14 | 対応する配布版やソースを選ぶ |
| Core の版 | `60` | `Mod.xml` の `Requires` で本体の最低版を指定する |
| MOD API | `2` | DLL の対応 API を `apiVersion` に指定する |

MOD の構成と版は世界ごとに保存されます。試す前に遊んでいる世界をバックアップし、新しい世界で動作を確かめてください。

[XML 編集ガイド](XML/README.md) ・ [サンプルのソース一式](../SampleMods) ・ [更新履歴](../update.md)
