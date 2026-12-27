# 表示言語と翻訳

[MOD の基本](Modding.md)　｜　[年代記の組み立て](../XML/Language/Japanese/Strings/History.xml)　｜　[品物の銘](../XML/Language/Japanese/Strings/ItemNames.xml)　｜　[表示処理](../src/Engine/Localization/Loc.cs)

タイトルまたは Esc メニューで **オプション → グラフィック → 言語 / Language** を選ぶ。Enter で選択し、ゲームを再起動する。設定は世界と別に保存する。日本語が既定。英語は主要画面と一部の本文を翻訳した段階で、未訳の部分には日本語が表示される。既に生成した人名、品物の銘、年代記やログは発生時の文章を保持する。

```text
CoreData/                                 配布版。ソースの翻訳は XML/Language
  XML/                                    本体のラベルは日本語
  Language/
    English/
      Language.xml                        表示名
      XML/                                定義の表示用翻訳
      Keys/                               画面・説明・通知・ログ
      Strings/                            ランダム文章と単語
    Japanese/
      Language.xml
      Keys/
      Strings/
```

追加言語は MOD の `Language/<言語ID>/Language.xml` に `<Language name="Français" />` のように書く。同じ言語の部分訳を追加するだけなら、このファイルは省略できる。日本語の本体 → 日本語の MOD → 選択言語の本体 → 選択言語の MOD の順に重ねる。言語が見つからないときは日本語で起動する。

## 画面やメッセージを訳す

[日本語のキー](../XML/Language/Japanese/Keys) を検索し、変えたいものだけを `Language/English/Keys/MyUI.xml` などに書く。ファイル名は任意。文を途中で分割せず、値の場所に番号を付ける。

```xml
<Language>
  <Text key="UI.Title.NewWorld">Create a world</Text>
  <Text key="Items.Unique">★{0} “{1}”</Text>
</Language>
```

- C# と外部 DLL では `Loc.T("Items.Unique", basis, title)` と呼ぶ。名前や入力文字列は引数としてそのまま渡る。ゲームの判定や ID に表示結果を使用しない。
- 同じパック、同じ言語内でキーを重複させない。空欄や不正な書式は読み込み時にエラーになる。置換の番号は 0 始まり。語順は変更できる。数字の書式を維持し、改行には `&#10;`、文字としての中括弧には `{{` と `}}` を使う。
- どの言語にも定義がないキーや引数に適用できない書式は `[キー名]` として表示される。新しいキーは日本語を含めて定義し、公開後は C# のメソッド名を変えてもキーを維持する。

## 定義の表示名を訳す

[松明](../XML/ItemDef/Items.xml)の訳は [Language/English/XML/ItemDef.xml](../XML/Language/English/XML/ItemDef.xml) に置く。同じ型の定義を複数のファイルに分けても、翻訳先は型名で決まる。日本語の原文は各具体定義の `Label` などに置き、翻訳側の `id` は定義の `ID` とそろえる。たとえば `ItemDef` が複数のファイルに分かれていても、道具・武器・防具の訳は `ItemDef.xml` にまとめる。

```xml
<Language>
  <Def id="Torch" name="Torch" />
  <Def id="Dagger" name="Dagger" />
</Language>
```

`Loc.Xml("ItemDef", "Torch", "name", original)` は該当する訳を返す。訳がない場合は original を返す。[生物](../XML/Language/English/XML/NPCDef.xml) や [技能](../XML/Language/English/XML/SkillDef.xml) も同じ形で訳せる。[部位名](../XML/Language/English/XML/Bodies.xml) など専用の語彙表は [言語データ一覧](XML/Language.md) を参照。

表示処理で `Loc.Label(value)` を使うと登録したラベルと完全に一致する文字列を翻訳できる。同じラベルが複数の意味を持つ場合は型名、ID、属性を明示する。判定に使う値、識別子や表示記号は翻訳しない。

[NPCが唱える電撃の矢](../XML/NPCDef/Uniques.xml) と [魔法書](../XML/ItemDef/Spellbooks.xml) は同じ技を使う。技の名前は `ActionDef.xml` の `<Def id="LightningArrow" name="Lightning Arrow" />`、本の品名は `ItemDef.xml` の `<Def id="SpellLightningArrowBook" name="Spellbook of Lightning Arrow" />` で個別に指定する。

## 複数の名前候補を訳す

[神名の候補](../XML/Language/English/XML/FaithDef.xml) は `Names`、[武技の流派名と語尾](../XML/Language/English/XML/MartialArts.xml) は `Prefixes` と `Endings` に、候補を一つずつ `li` で書く。たとえば `Sky Wolf` は空白を含む一つの候補として扱う。

```xml
<Language>
  <Def id="schools">
    <Prefixes>
      <li>Sky Wolf</li>
      <li>Silver Moon</li>
    </Prefixes>
  </Def>
</Language>
```

`Loc.XmlList("MartialArts", "schools", "prefixes", original)` で訳の一覧を取得できる。項目があればその一覧が置き換わる。翻訳を省略した項目には元の候補を使う。

## ランダム生成

- [Vocabulary.xml](../XML/Language/Japanese/Strings/Vocabulary.xml) は人名、地名、住民の特徴、落書き、薬・植物・装備の語句など 30 組、計 432 語句。翻訳は同じグループと ID で上書きする。別 ID なら末尾に追加する。元の候補数を下回るような重複は受理しない。
- [History.xml](../XML/Language/Japanese/Strings/History.xml) は年代記、[ItemNames.xml](../XML/Language/Japanese/Strings/ItemNames.xml) は品物の銘を定義する。[年代記の文章パーツ](../XML/Language/Japanese/Strings/History.xml) や [品名の語彙と接続](../XML/Language/Japanese/Strings/ItemNames.xml) も `li` に候補を一つずつ書く。

例えば、道端の落書きを追加するには MOD の `Language/Japanese/Strings/Vocabulary.xml` に次の内容を書く。

```xml
<Vocabulary>
  <List key="TradeRoutes.Inscriptions">
    <li id="TrailFood.road">峠の宿まであと少し。焼き菓子は残しておいてくれ。</li>
  </List>
</Vocabulary>
```
