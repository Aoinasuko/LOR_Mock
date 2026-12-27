# 効能別の基礎価格

[全245種の価格表](EffectPriceTable.md)　｜　[効能の抽選先](EffectFilters.md)　｜　[MODの作り方](Modding.md)

同じレアリティの魔法書でも、術の効能と強度で値段が変わる。

## XML の書き方

[EffectDef](../XML/EffectDef) で効能ごとに `Prices` を持ち、用途と形態の組み合わせを `li` に書く。[火炎の定義](../XML/EffectDef/01_Effects.xml)では `ID` が `Fire` の行を参照。

火炎の魔法書は通常32～42 G、光線なら43～56 G。光線の巻物は巻物の設定を使うため15～20 G。いずれも単一効能の基礎価格。

| 項目 | 指定方法 |
| --- | --- |
| `Source` | 1行に1用途を指定。ポーションは `Potion`、魔法書は `Spell`、魔法杖は `Wand`、巻物は `Scroll`、収穫物は `Plant`、技能書は `Skill`。 |
| `Shape` | 省略可能。薬・魔法の発動形態を指定すると、その形態に限り用途の標準額に優先する。[SpellShapeDef](../XML/SpellShapeDef) の `ID` を使う。例として光線は `beam`、霧は `mist`。`Plant` と `Skill` には指定できない。 |
| `Min` / `Max` | G 単位の整数。1 ≦ Min ≦ Max ≦ 20,000。両方を同額にすると強度によらず固定額になる。 |

同じ効能内で用途と形態が一致する行は重複できない。抽選対象と出現率は `EffectDef` の `Sources` と `Pool` で決まる。価格の算出に乱数は使わない。

## 品物の価格が決まるまで

1. 品物の生成時に、各効能の用途と形態に合う価格帯を探す。該当する形態の行がなければ、同じ用途の `Shape` を省いた行を使う。
2. 強度1以下で最低額、35以上で最高額。その間は、強度が1増えるごとに価格差の34分の1ずつ増やし、最も近い整数に丸める。
3. 複合薬・複合魔法は発動率が0より大きい各効能の額を足す。技能書は使用時と命中時の共通効能を合算する。属性攻撃から効能を読む場合は、接触・吸入の両方にある同一効能を一度だけ数える。合計の上限は20,000 G。植物は収穫物の主成分を使い、種の価格には影響しない。設定のない効能は合計に含めず、どれにも価格がなければ元の品物の算出方法を使う。
4. 品物に応じてランク、レアリティ、杖の使用回数などの補正を適用する。店の取引額には鑑定状態や値引きも関わる。価格は生成時に決まり、再読込や所持品の表示のたびには変わらない。以前の世界の手持ちや陳列済みの品も元の価格を保つ。

## MODで特定の価格だけを変える

MOD の `XML/Patches/FirePrice.xml` で火炎の魔法書の標準額と光線型の最高額を変更する例。`Set` は `Prices` を丸ごと置き換えるため、変更しない価格帯も含める。新しい組み合わせだけを追加する場合は `Append` に `Prices` と追加分の `Price` を書く。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>EffectDef</Type>
    <ID>Fire</ID>
    <Set>
      <Prices>
        <li><Source>Potion</Source><Min>11</Min><Max>14</Max></li>
        <li><Source>Spell</Source><Min>30</Min><Max>40</Max></li>
        <li><Source>Spell</Source><Shape>beam</Shape><Min>43</Min><Max>65</Max></li>
        <li><Source>Wand</Source><Min>27</Min><Max>35</Max></li>
        <li><Source>Scroll</Source><Min>15</Min><Max>20</Max></li>
        <li><Source>Plant</Source><Min>4</Min><Max>6</Max></li>
        <li><Source>Skill</Source><Min>38</Min><Max>50</Max></li>
      </Prices>
    </Set>
  </DefPatch>
</DefPatches>
```

DLLからは `ModApi.EffectBasePrice("Fire", EffectSource.Spell, 35, Shape.Beam)` で単一効能の基礎価格を参照できる。標準データでは56、上のMODを適用した場合は65を返す。第4引数を省くと用途の標準額、該当する設定がなければ `null` を返す。
