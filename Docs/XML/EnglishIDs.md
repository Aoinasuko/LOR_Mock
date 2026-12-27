# 英語IDと表示名

v0.11 では、定義の参照と判定には英語のIDを使う。日本語の表示名は [XML](../../XML) の Label、案内とエラー文は [Language/Japanese/Keys](../../XML/Language/Japanese/Keys) に置く。言語や名前が変わっても判定は同じ。

## 参照の例

```xml
<ItemDef>
  <ID>blankScroll</ID>
  <Kind>Scroll</Kind>
  <Label>白紙の巻物</Label>
  <Effect>Blank</Effect>
  <Power>1</Power>
  <Price>5</Price>
  <Material>paper</Material>
  <Weight>80</Weight>
</ItemDef>
```

- 白紙の魔法書と巻物には `Blank` を指定。固定魔法書・巻物・杖の Effect は [FormulaDef](../../XML/FormulaDef) や [SkillDef](../../XML/SkillDef) を参照する。例として `fireArrow` は「火矢」、`FireArrow` は「火炎の矢」。大文字と小文字を区別する。
- [ToolDef](../../XML/ToolDef) の使用説明は `Description`。[CoatingDef](../../XML/CoatingDef) の Effect は薬の内部名を指定する。治癒のポーションは ItemDef の `healing` から CoatingDef の `heal` を参照する。
- 属性と基本の属性攻撃は同じ英語IDを使う。たとえば `fire1` は `fire`。拡張した属性攻撃は別IDを持つ。技の参照には `AbilityID`、`AttackID`、`EffectID` など参照先の型を使う。共通効能の内部キーは `Effect:Heal` の形式。
- 読み込み時の表示名は `Loc.Label(id)`、個別の翻訳は `Loc.Xml` を使う。詳細は [翻訳](Language.md) と [ID一覧](ReferenceIDs.md) を参照。

## 値の対応

| 用途 | 日本語 → 英語 |
| --- | --- |
| Shape | 通常 → `Normal`、罠 → `Trap`、発射物 → `Projectile`、接触 → `Touch`、光線 → `Beam`、自己中心 → `Self`、霧 → `Mist`、吐息 → `Breath`、円 → `Ring`、球 → `Ball`、胞子 → `Spore`、魔法陣 → `Sigil`、飛散 → `Splash`、液溜まり → `Pool`、塗布 → `Coat`、視線 → `Gaze` |
| SexRule | ランダム → `Random`、男性 → `Male`、女性 → `Female`、不明 → `Unknown` |
| Intellect | 無し → `None`、低い → `Low`、人間並み → `Human`、高い → `High` |
| Stat | 筋力 → `Strength`、耐久 → `Endurance`、器用 → `Dexterity`、知力 → `Intellect`、魔力 → `Magic`、魅力 → `Charisma` |
| Talent | 格闘 → `Unarmed`、回避 → `Evasion`、交渉 → `Negotiation`、調教 → `Taming`、採食 → `Foraging`、調合 → `Mixing`、制圧 → `Subdue`、水泳 → `Swimming`、受け身 → `Breakfall`、料理 → `Cooking`、武器鍛冶 → `WeaponSmith`、防具鍛冶 → `ArmorSmith`、製薬 → `Alchemy`、道具製作 → `Toolmaking`、製本 → `Binding`、農業 → `Farming`、伐採 → `Felling`、採掘 → `Mining`、探知 → `Detection`、読書 → `Reading`、窃盗 → `Theft` |
| Trigger | 接触 → `Contact`、体内 → `Internal`、吸入 → `Inhaled`、傷口 → `Wound`、水濡れ → `Wet`、高温 → `Heat`、滞在 → `Stay` |
| Delivery | 直接 → `Direct`、分泌液 → `Sap`、棘 → `Thorn`、胞子 → `Spores`、花粉 → `Pollen`、霧 → `Mist`、薬液 → `Potion`、飛沫 → `Spray`、光線 → `Ray`、魔力波 → `Wave` |
| DecorKind | 飾り → `Ornament`、絨毯 → `Rug`、観葉植物 → `Houseplant`、食卓 → `Table`、腰掛け → `Seat`、衝立 → `Screen`、飾り棚 → `Cabinet`、寝台 → `Bed` |
| 食材と植物 | パン → `Bread`、卵 → `Egg`、木の実 → `Nuts`、肉 → `Meat`、野菜 → `Vegetable`、魚 → `Fish`、調味料 → `Seasoning`、調理器具 → `Cookware`、キノコ → `Mushroom`、作物 → `Crop`、薬草 → `Herb`、料理 → `Dish` |
| 液体の採取場所 | オアシス → `Oasis`、川 → `River`、店 → `Shop`、木 → `Tree`、海 → `Sea`、滝 → `Waterfall`、火山 → `Volcano`、草地 → `Grass` |
| [装備の補正](../Equipment.md) | 全体HP → `Vitality`、最大MP → `Mana`、物理ダイス面数 → `DiceSides`、魔法威力 → `Magic`、反射 → `Reflection`、幸運 → `Luck`、浮遊 → `Levitation`。素材からは[エンチャントID](ReferenceIDs.md#enchantmentdef)を指定する |
| 白紙、攻撃、薬 | 白紙 → `Blank`、出血 → `Bleed`、震盪 → `Concussion`、治癒 → `heal`、魔力 → `mana`、解毒 → `antidote`、変異 → `mutation`、水 → `water`、毒液 → `venom`、火油 → `fireOil`、雷油 → `stormOil`、神経毒 → `nerveOil` |

## 確認範囲

本体とサンプルMODのC#、定義XML、翻訳XMLのキーとIDを検査。生物名、説明、物語、会話、ランダム名の候補は表示用の日本語を維持する。v0.11公開版の保存形式は49。

- [巻物](../Scrolls.md) ｜ [魔法書](../Reading.md) ｜ [ポーション](../Potions.md) ｜ [魔法杖](../Wands.md)
- [未使用コードの調査と整理](../UnusedCode.md)
