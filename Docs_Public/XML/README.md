# XML定義の編集ガイド

[MOD 製作ガイド](../README.md) ・ [最初の MOD](../GettingStarted.md)

本体の定義は [XML](../../XML) の下に型別に置く。配布版では `CoreData/XML/` を読む。名前と説明の既定値は日本語で、言語を変えても参照先の ID は変わらない。

| 編集する内容 | 参照先 |
| --- | --- |
| 本体の46種類を調べる | [定義とファイル](Catalog.md) ・ [型別の項目](Fields.md) ・ [IDと名称](ReferenceIDs.md) |
| 以前のファイルから探す | [v0.12の移行先](Migration.md) |
| 共通の値や処理を持たせる | [継承](Inheritance.md) ・ [一覧とID](Lists.md) ・ [コンポーネント](Components.md) |
| マップ、植物、液体を変える | [地形の層と世界生成](Terrain.md) ・ [液体](Liquid.md) ・ [固定図面](../FixBuild.md) |
| 生物の能力と行動を変える | [NPCDef](Fields.md#npcdef) ・ [仕事と行動ツリー](NPCAI.md) ・ [フィート](../../XML/TraitDef) |
| 魔法書とNPCの術を共有する | [ActionDef、継続状態、戦利品](StatusesAndActions.md) |
| ステータスや技能を調整する | [成長・訓練・食事](Skills.md) |
| 店、武器・防具・光源を変える | [入荷と営業時間](ShopDesign.md) ・ [装備](Equipment.md) ・ [光源](Equipment.md#光源) |
| 操作の初期値を変える | [CommandDef](../../XML/CommandDef/Bindings.xml) |
| MODを作る | [読み込みと差分](Loader.md) ・ [サンプル](Mods.md) ・ [外部DLL](../ModHooks.md) |
| 表示を翻訳する | [言語データ](Language.md) ・ [翻訳手順](../Localization.md) |

具体定義には `<ID>IceDragon</ID>` のような先頭大文字の英数字を使う。参照先も大文字小文字をそろえる。記号は英字か記号1文字。レアリティ、HUD、起動時の選択値、演出間隔は [Settings/Game.xml](../../XML/Settings/Game.xml) で管理する。
