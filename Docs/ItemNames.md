# 品名と効能

[未鑑定の品](ItemKnowledge.md)は、希少度にかかわらず「未鑑定のポーション」「未鑑定の鎧」のように種類だけを表示する。同じ品を使ったことがあっても、鑑定までは品名に効能を出さない。

## コモンからエピックまで

鑑定すると、基本名の前に異なる効能が最大2つ付く。効能が3つ以上あっても、すべての効能が働く。残りは品物の詳細で確認できる。

| 品名 | 読み方 |
|---|---|
| 治癒の毒のポーション | 傷を癒やす作用と毒の両方を持つ |
| 炎上の即死のポーション | 炎上と即死を引き起こしうる |
| 朦朧の遅効毒の巻物 | 朦朧と遅効毒の効能を持つ |
| 神経毒のパン | 食べると麻痺する危険がある |
| 対炎のアイアンアーマー | 鉄製の鎧に火炎耐性がある |

![鑑定済みの品と未鑑定の品が並ぶ持ち物画面](Images/ItemPrefixes.png)

- ポーション、魔法書、巻物、魔法杖、薬を塗った矢は処方に並ぶ順に選ぶ。発生条件や威力は詳細に残る。
- 食料には摂取時の毒や植物の作用を付ける。加熱で無毒になった食材の毒は料理の名前に含めない。
- 武器と防具には材質と種類のカタカナ名を使う。付与は同じ対象の値を合算し、差し引きゼロの候補は省く。追加攻撃・種族特効、看破、耐性、能力補正の順で優先する。火炎耐性が負なら「弱点・炎」になる。
- 世界や MOD の処方は、表示名が同じでも別々に扱う。手帳の記録や品物を見分ける知識は元の処方に結び付く。

## レジェンダリーとユニーク

鑑定後は、これまでどおり世界ごとに生まれた銘を表示する。

| 種類 | 表記例 |
|---|---|
| レジェンダリーの武器 | 忘却の狩人・竜鱗の剣 |
| レジェンダリーの改良防具 | 素晴らしき明日・鋼の鎧〈2型〉 |
| ユニーク装備 | ★ミスリルソード『ブシフレイム』 |
| 装備以外の唯一品 | ★鞄『今日はきっと略奪者』 |

ユニーク装備は[材質](../XML/MaterialDef/Materials.xml)の `Kana` と[武器](../XML/WeaponDef/Weapons.xml)または[防具](../XML/ArmorDef/Armor.xml)の `Kana` を順につなぐ。★は品名の一部で、地図上の記号は変わらない。鍛冶の作者や地域の製法は鑑定後の説明に残る。[製作の歴史](Relics.md)や[博物館](Museum.md)でも同じ銘を使う。

![所持品に並ぶ銘と、唯一品の来歴](Images/Relic.png)

## 組み立て方

[日本語の ItemNames.xml](../XML/Language/Japanese/Strings/ItemNames.xml) は前半 200 語、後半 200 語と 6 種類の接続規則を持つ。前半の語に合う後半のグループとつなぎ方を選ぶ。例えば動作の後には生物や人物が来る。世界の種と品物の ID から専用の乱数で抽選する。戦闘や歴史の抽選列は進めない。既存の唯一品と同じ名前を引いたら再抽選する。

| 形式 | 前半 | 接続 | 後半 | 結果 |
|---|---|---|---|---|
| verb | あえぐ | なし | 妖精 | あえぐ妖精 |
| the | ザ | ・ | サン | ザ・サン |
| adjective | 素晴らしき | なし | 明日 | 素晴らしき明日 |
| sentence | 今日は | きっと | 略奪者 | 今日はきっと略奪者 |
| kana | ブシ | なし | フレイム | ブシフレイム |
| of | 忘却 | の | 狩人 | 忘却の狩人 |

## MOD で表示を調整する

[EffectDef](../XML/EffectDef) と [EnchantmentDef](../XML/EnchantmentDef) の各行に `ItemName` を指定する。「の」を含めず短い名詞を書く。省略すると効能の通常名や装備の対象から表示を決める。翻訳には付与効果の `ID` を使う。

例えば MOD の `XML/Patches/Heal.xml` に次の差分を置くと、治癒を品名に使うときだけ「快癒」と表示する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>EffectDef</Type>
    <ID>Heal</ID>
    <Set>
      <ItemName>快癒</ItemName>
    </Set>
  </DefPatch>
</DefPatches>
```

翻訳は `Language/English/XML/EffectDef.xml` の `Def` に同じ ID で `itemName` を書く。語順や接続は [品名の翻訳キー](../XML/Language/Japanese/Keys/ItemNames.xml) で変えられる。DLL で画面やログに品名を出すときは `Item.Label` を用いる。`Item.Name` は元の銘として保存する。

## MOD で銘の語彙を追加する

`Mods/<フォルダ>/Language/Japanese/Strings/ItemNames.xml` に差分を書く。翻訳と語彙は各言語ファイルの形式に合わせる。次の例は新しい前半、接続規則、後半をそれぞれ一つ追加する。

```xml
<ItemNames>
  <Forms>
    <li id="Harbor.place" pattern="{0}{1}{2}">
      <Groups>
        <li>people</li>
      </Groups>
      <Joins>
        <li>で待つ</li>
        <li>で踊る</li>
      </Joins>
    </li>
  </Forms>
  <First>
    <li id="Harbor.pier" group="Harbor.place">桟橋</li>
  </First>
  <Second>
    <li id="Harbor.sailor" group="people">船乗り</li>
  </Second>
</ItemNames>
```

`First` の `group` で `Forms` の接続規則をID指定する。`Groups` は使用できる後半語のグループID、`Joins` は接続の候補を一つずつ `li` に書く。`<li />` は何も挟まず、`<li> </li>` は半角空白を一つ挟む。`pattern` の 0・1・2 は前半・接続・後半に対応する。

訳語には元と同じ `id` を付け、`li` の本文に訳を書く。[英語](../XML/Language/English/Strings/ItemNames.xml)では、例えば `of` の語順を `{2}{1}{0}` とする。★と括弧は [Items.Unique](../XML/Language/Japanese/Keys/Content.xml) で調整する。
