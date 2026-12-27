# 技能の成立と技能書

## 旅の中で探す

鍛冶屋の棚と迷宮の地下1階で技能書を探せる。世界生成の時点で技能書にできる技には、店に並ぶかどうかにかかわらず地下に一冊ずつ写本がある。技能書を読むと、その人物が技を覚える。使用は `m` の技能欄から。武具の条件や使用間隔とともに、技が生まれた土地や経緯も確認できる。

古代の技能書は、一つの世界に **50～100冊**。一冊ごとに異なる技を伝える。現代の人々はその存在を知らず、年表や噂、鍛冶屋の商品には登場しない。小さな遺跡や迷宮を探索して探し出そう。古代のユニーク道具の生成枠は消費しない。

## いつ、どこで技が生まれるか

- 年ごとに、その時点で存在する集落の夜警、隊商の護衛、武芸者らが技を編み出す機会がある。開戦に際しては、敵国に近い集落の守備隊にも独立した機会がある。
- 年表には成立年、集落、技名と経緯を残す。戦時に生まれた技には敵国名も残る。冒険開始後の年越しや世代交代でも技が増え、視線と霧を除いて以後の入荷候補に加わる。
- 古代の技は成立年を 0 とし、発見場所を由来に記録する。配置先は上り階段から到達できる地下の床に限る。階段、罠、柱、祭壇、吹き抜けの直下や先客のいるマスを除く。
- 技の生成と配置には世界シードから分けた乱数を使う。技能の番号は品物や人物の番号と独立している。配置は通常の噂や依頼を作り終えてから一度だけ行う。

## XML での調整

[TechniqueGenerationDef](../XML/TechniqueGenerationDef/MartialArts.xml) の `Annual` は代表技の成立年を除く年ごとの抽選率、`War` は開戦ごとの抽選率。標準はそれぞれ 10% と 20%。`AncientMin` と `AncientMax` は古代の技能書の冊数で、世界設定の建築数倍率によらない。

`Names` 内の `Prefixes` と [TechniqueStyleDef](../XML/TechniqueStyleDef/MartialArts.xml) の `Endings` は候補を `li` ごとに指定する。英語の対訳は `XML/Language/English/XML/MartialArts.xml` に置く。成立時の文章は各言語の `Keys/MartialHistory.xml` で編集できる。

| 歴史上の範囲 | TechniqueStyleDef の ID | 装備 | 技能書 |
|---|---|---|---|
| 自発 | Guard | 盾 | ○ |
| 手 | Strike・Flurry・Bash | 指定の武器または盾 | ○ |
| 視線 | Gaze | 不要 | ― |
| 吐息 | Breath | 頭防具 | ○ |
| 円 | Sweep | 指定の武器 | ○ |
| 霧 | Mist | 不要 | ― |

`Equipment` は武器のベース ID、盾は `shield`、頭防具は `head`、視線と霧は `natural`。候補は `li` ごとに指定する。`Min` と `Max` は通常攻撃に対する威力の割合。Guard では防御力の上昇率、Gaze と Mist では効能の基礎強度になる。`Debut` は代表技の成立年。

`TechniqueGenerationDef` の `Effects` にある `Use` は使用時、`Hit` は命中時、`Breath` は吐息に使う効能の候補。`<li><EffectID>Haste</EffectID></li>` のように指定する。命中時と吐息には `<li><AttackID>fire1</AttackID></li>` のように [ElementAttackDef](../XML/ElementAttackDef/Elements.xml) の ID も指定できる。
