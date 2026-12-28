# 抽象親と継承

[読み込みとパッチ](Loader.md) ・ [一覧と参照](Lists.md) ・ [コンポーネント](Components.md)

## 同じ型の親から引き継ぐ

抽象親は `AbstractID`、継承先は `Parents` を使う。親をさらに継承できる。同じ型の抽象親を1つ指定し、具体定義には子要素の `ID` を書く。抽象親は生成されない。

```xml
<Defs>
  <ItemDef AbstractID="TravelCase">
    <CategoryID>Container</CategoryID>
    <IsBase>true</IsBase>
    <Components>
      <li>
        <ID>Storage</ID>
        <Class>Container</Class>
        <Power>8</Power>
        <Price>30</Price>
        <Weight>600</Weight>
        <Material>Hinoki</Material>
      </li>
    </Components>
  </ItemDef>
  <ItemDef Parents="TravelCase">
    <ID>FieldCooler</ID>
    <Label>野営用の保冷箱</Label>
    <Components>
      <li><ID>Storage</ID><Power>10</Power></li>
      <li><ID>Preservation</ID><Class>KeepFresh</Class></li>
    </Components>
  </ItemDef>
</Defs>
```

野営用の保冷箱は収納数を10に変え、保冷を加える。価格・重量・材質は親のまま。親のIDと `ParentCategoryID` は別に指定する。後者は抽選や検索に使うカテゴリの親を表す。

## 一覧を変える

- 通常の値は子の値で置き換える。`0` と `false` も有効。入れ子の項目は指定した部分を更新する。
- 全行にIDを持つ一覧は同じIDを差分更新し、新しいIDを末尾に加える。部品の順序も保たれる。重複IDは読み込みエラーになる。
- 親から受け継ぐ部品だけを消すときは、削除するIDと `<Remove/>` を指定する。たとえば親にある `Preservation` を外す子には `<Components><li><ID>Preservation</ID><Remove/></li></Components>` と書く。
- IDがない行を含む一覧は子の指定で全体を置き換える。空にする場合は `<Components/>` のように空要素を明示する。必須項目は継承後にも必要になる。

## 本体の親を使う

| 型 | `Parents` の例 | 受け継ぐ値 |
| --- | --- | --- |
| [RaceDef](../../XML/RaceDef/Races.xml) | `NonPlayableRace` | プレイ対象外、HP・MP倍率100 |
| [SkillDef](../../XML/SkillDef/Statuses.xml) | `Status`、`FixedStatus` | 能力の区分。`FixedStatus` では `NoGrouth` も有効 |
| [HistoryEventDef](../../XML/HistoryEventDef/AncientToolOrigins.xml) | `AncientToolOriginGoldUrn` | `RelicOrigin` 部品の分類と道具のID。子で同じ部品IDに `Origin` を記す |

親の定義は `AbstractID`、個々の定義は `ID` で指定する。既存の来歴に変更を加えるときは、親への変更がすべての子に反映される点に注意する。
