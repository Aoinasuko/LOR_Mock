# 生活・身体・地形を拡張する MOD

[拡張調査](ModExpansionAudit.md) の17〜24に対応する。各例はMOD内の指定フォルダにXMLとして保存する。`DefPatch` の対象は定義型とIDで指定する。表示名は日本語、地図記号は色付きの英字か記号1文字を使う。

## 作例を試す

[StoneGrove の XML](../SampleMods/StoneGrove/XML) と [DLL のコード](../SampleMods/StoneGrove/Grove.cs) には、下記 8 系統の実装がある。製薬で花を使えば森の秘薬の効力が増し、魔術店で習える樹霊の祭壇を使うと MP が回復する。離島は草地が多く、迷宮の一部には階ごとに左右が入れ替わる小部屋が付く。

リポジトリのルートで次を実行すると、ソース版の MOD フォルダへ組み立てられる。

```powershell
dotnet build src -c Release
dotnet build SampleMods/StoneGrove -c Release -o Mods/StoneGrove
```

[MOD 一覧](Modding.md) から内容を確認して有効化し、DLL を許可して再起動する。ゲーム本体の DLL は MOD に同梱しない。`dotnet run --project src -c Release -- --check-mods` は StoneGrove の有効時に外部 DLL の 8 系統を検証する。Core 単体の境界値や失敗時の挙動は [WorldExtensionChecks](../Test/WorldExtensionChecks.cs) で検証する。

DLL のクラスは `Resanagia` の各基底クラスを継承し、公開された引数なしコンストラクターを持たせる。対象の行に `<Class>名前空間.クラス名</Class>` と `ID` を指定する。インスタンスは定義ごとに 1 つで、`Configure(XElement)` で `ModSettings` を読み取れる。実行中の例外は対象のハンドラーを停止する。外部コードによる世界の変更は自動で取り消せないため、条件判定や候補生成には副作用を持たせない。

## 17　材質と鉱床

[MaterialDef](../XML/MaterialDef) の `Tags` は1個ずつ `li` に書く。重複はできない。`#ferrous` は本体の鉄と鋼に一致する。装備の材質候補、工房の材料、建築の材質系統に使える。`ModApi.MaterialIds` で材質を列挙し、`ModApi.MaterialMatches("iron", "#ferrous")` で ID・系統・タグとの一致を調べられる。材質の基本 7 系統は従来どおり。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>MaterialDef</Type>
    <ID>iron</ID>
    <Set>
      <Tags>
        <li>ferrous</li>
        <li>magnetic</li>
      </Tags>
      <CollapseDamage>18</CollapseDamage>
    </Set>
  </DefPatch>
</DefPatches>
```

[ResourceDepositDef](../XML/ResourceDepositDef) の `Ore`、`Gem`、`Rock`、`Tree` では `Yield` が道具と技能から求めた個数に掛ける百分率（1〜1000、標準 100）になる。端数切り捨て後は 1〜999 個。表示対象の鉱床には `Glyph` も指定できる。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>ResourceDepositDef</Type>
    <ID>ore_iron</ID>
    <Set>
      <Yield>150</Yield>
      <Glyph>%</Glyph>
    </Set>
  </DefPatch>
</DefPatches>
```

`Material_Behavior` を材質に指定すると、採取完了時に `OnGathered` が 1 回、精錬時に `OnRefined`、武器・防具の鍛造時に `OnForged` が呼ばれる。プレビューでの呼び出しはない。

## 18　工房と料理

[RecipeDef](../XML/RecipeDef) の `ID` は製法の識別子。出力品を指す `ItemID` と分け、同じ品を作る別の製法にも独自のIDを付ける。

`XML/RecipeDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <RecipeDef>
    <ID>GroveTonic</ID>
    <ItemID>healing</ItemID>
    <Label>森の秘薬</Label>
    <Bench>lab</Bench>
    <Teachers>
      <li>Magic</li>
    </Teachers>
    <Spell>heal</Spell>
    <Parts>
      <li>
        <Choices>
          <li>flower</li>
          <li>herb</li>
        </Choices>
        <Count>2</Count>
      </li>
      <li><ID>water</ID><Count>1</Count></li>
    </Parts>
    <Count>2</Count>
    <MinLevel>5</MinLevel>
  </RecipeDef>
</Defs>
```

- `Choices` には使える部品のIDを `li` で指定する。花と薬草を合わせて `Count` 個あればよい。素材タグを指定する場合は `<ID>#ferrous</ID>` と書く。同じ素材を複数の候補や必要枠に指定すると読込時にエラーになる。各枠には店で調達できる候補が必要。
- `Count` は工房 1〜50、料理 1〜10。`MinLevel` は対応技能の必要 Lv 1〜99。両方とも標準値は 1。成功時に訓練は 1 回、成果物は個別 ID で生成する。工房は既存の薬・道具類が対象で、鍛造と製本には専用の経路がある。
- [CookingRecipeDef](../XML/CookingRecipeDef) の `Broth` は `Set` に `<Count>2</Count><MinLevel>3</MinLevel>` を指定すると、調理技能Lv3以上を条件に2個作れる。料理の組合せは食材2点と調味料1点。
- `Recipe_Behavior.OnProduced` は材料・所持枠の検査と交換を終えてから、実際に消費した材料と完成品をまとめて受け取る。プレビューや失敗時には呼ばれない。

## 19　植物の生育と定着

[PlantDef](../XML/PlantDef) の固定種に次の任意条件を指定する。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>PlantDef</Type>
    <ID>healleaf</ID>
    <Set>
      <Seasons>
        <li>Spring</li>
        <li>Summer</li>
      </Seasons>
      <Soil>Grass</Soil>
      <Host>Tree</Host>
      <Lifetime>20</Lifetime>
      <Offspring>2</Offspring>
    </Set>
  </DefPatch>
</DefPatches>
```

`Seasons` は Spring、Summer、Autumn、Winter から1件ずつ `li` に指定する。`Soil` は Ground または Grass。`Host` は周囲 8 マスのいずれかに必要な Terrain 値。これらと `Plant_Behavior.Suitable` は野生種選択、播種、成長予測、繁殖元・繁殖先で使う。成長予測は播種・水やり時点の周囲を基準にする。`Offspring` は繁殖 1 回の定着上限（1〜8）、`Lifetime` は拡散株の成熟後の寿命（1〜120 日、標準 12 日）。定着が確定すると `OnRooted` が呼ばれる。既存の繁殖方式、候補地数、区画上限は維持する。

## 20　部位と装備の防護範囲

[BodyPartDef](../XML/BodyPartDef) と [BodyDef](../XML/BodyDef) を組み合わせる。命中部位の基本配分は `Head`・`Core` の百分率と残りの四肢。`Additional` の確率で、健在な追加の外層部位から `Weight`（0〜1000）に比例して抽選する。候補がない場合は基本配分を使う。内層への伝播は体型ごとの親部位と確率を使う。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>HitDistributionDef</Type>
    <ID>default</ID>
    <Set>
      <Additional>30</Additional>
    </Set>
  </DefPatch>
  <DefPatch>
    <Type>BodyPartDef</Type>
    <ID>LeftWing</ID>
    <Set>
      <Weight>3</Weight>
      <Region>2</Region>
    </Set>
  </DefPatch>
  <DefPatch>
    <Type>BodyPartDef</Type>
    <ID>Heart</ID>
    <Set>
      <Lethal>true</Lethal>
      <Harvest>true</Harvest>
    </Set>
  </DefPatch>
  <DefPatch>
    <Type>ArmorCoverageDef</Type>
    <ID>Body</ID>
    <Set>
      <Regions>
        <li>1</li>
        <li>2</li>
        <li>3</li>
      </Regions>
    </Set>
  </DefPatch>
</DefPatches>
```

`Region` と `Regions` は 0 頭、1 胴、2 左腕、3 右腕、4 左脚、5 右脚。内層の防護は対応する外層で判定し、首飾りの首保護と両手武器の左腕保護は追加で適用する。`Harvest` は解体の対象。`Lethal` で致命部位を追加できるが、頭・胴・脳・首は外せない。頭部破壊のみで死亡する特殊能力は優先される。

`Body_Behavior.OnChanged` は欠損、再生、義肢装着時に対象の配列位置と `PartChange` を通知する。身体・装備の枠 ID と先頭 6 部位は固定。防護範囲を変更しても義肢の取付先は変わらない。

## 21　建築と家具

[BuildingPlanDef](../XML/BuildingPlanDef) の `<Kind>Shrine</Kind>` では `Effect` に登録済み共通効能、`Power` に 1〜35、`Interval` に再使用までのターン数 1〜34560 を指定する。工法を習い、建築メニューから作成できる。

`XML/BuildingPlanDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <BuildingPlanDef>
    <ID>GroveShrine</ID>
    <Label>樹霊の祭壇</Label>
    <Kind>Shrine</Kind>
    <Glyph>*</Glyph>
    <Color>5CF3A6</Color>
    <Groups>
      <li>#ferrous</li>
    </Groups>
    <Units>2</Units>
    <Teachers>
      <li>Magic</li>
    </Teachers>
    <Supports>true</Supports>
    <Light>4</Light>
    <Effect>Mana</Effect>
    <Power>6</Power>
    <Interval>40</Interval>
  </BuildingPlanDef>
</Defs>
```

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>BuildingPlanDef</Type>
    <ID>floor</ID>
    <Set><SupportRadius>8</SupportRadius></Set>
  </DefPatch>
</DefPatches>
```

[建築定義](../XML/BuildingPlanDef)のうち、`floor` の `SupportRadius` は通常の床、`sturdyFloor` の `SturdySpan` は頑丈な床が支えなしで耐える距離。信仰用の祭壇は `faithAltar`、古竜の守護祭壇は `altar`。

`Light` は半径 0〜24。壁灯は既定で前方 5、それ以外は全方位で既定 0。`Supports` は荷重を支えるかを示す。柱は既定で有効。壁・扉・壁灯は支持設定を持てず、床・階段・橋は家具用の属性とクラスを持てない。`SupportRadius` は 7〜16 で標準 7。材質の `CollapseDamage`（1〜200）に重量分 1〜10 を加えて崩落ダメージを求める。

`Furniture_Behavior` は建築確定の `OnBuilt`、到着時の `OnEntered`、発動家具の条件 `CanUse` と完了 `OnUsed`、撤去・破壊の `OnRemoved` を提供する。利用拒否時は再使用待ちを消費しない。

## 22　離島・河川・地表

[WorldTerrainDef](../XML/WorldTerrainDef) の ID `world` を変更する。地帯の広さは `PatchSize`、地層の幅は `StratumSpan` で指定する。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>WorldTerrainDef</Type>
    <ID>world</ID>
    <Set>
      <Islands>8</Islands>
      <RiverPairs>2</RiverPairs>
      <OuterWidth>15</OuterWidth>
      <Depth>8</Depth>
    </Set>
  </DefPatch>
</DefPatches>
```

| 属性 | 範囲と意味 |
|---|---|
| islands | 離島 2〜20 個。最初の 2 島には初期の町ができる |
| minRadius / maxRadius | 最小半径 1000〜2400、最大半径は最小以上 5000 以下。本島・外海との間隔で制限される |
| riverPairs / spacing | 中央河川の左右に各 0〜4 本、中心の間隔 6500〜9000 |
| centralWidth / outerWidth | 中央・左右の半幅 4〜30。蛇行に沿って変化する |
| depth / fallPeriod | 最大深度 1〜25、急峻な地帯の滝の間隔 5〜5000 |
| seaSlope | 沖で水深が 1 増すごとの距離 1〜100 |
| minTowns / maxTowns | 元年に置く街・村の総数の下限と上限。8 ≦ minTowns ≦ maxTowns ≦ 120。標準は 50～70。開拓や滅亡で 501 年には変わる |

`Terrain_Behavior.Sample` は座標・シード・バイオーム ID・島番号から標高 0〜100 と地表を返す。地表は Ground、Grass、Tree、Berry、Rock、Lava、Oasis。海岸・池・オアシス・河川・道路を本体が後から適用する。縮図・探索・再開で評価順が変わるため、同じ入力には常に同じ結果を返し、時刻や乱数の状態に依存させない。

## 23　ダンジョンの命令

各階を1マスずつ指定する場合は、[固定図面と生物の配置](FixBuild.md)を使う。[鷹の星見やぐら](../SampleMods/StarLoft)では、同じ塔が複数か所に建ち、どの塔の2階にもタカが現れる。

建造物の数や階数の指定は[地形と建造物の XML](GeographyData.md)、初期配置の例は[建造物ごとの生成数](StructureCounts.md)を参照。

[GeneratorCommandDef](../XML/GeneratorCommandDef) の 各命令は繰り返し使える部品。`Code` には Join と Room だけを並べる。再帰参照はできない。各階は Tower、Maze、DenseMaze、Cavern のいずれかから開始し、展開後は 64 命令まで。

`XML/GeneratorCommandDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <GeneratorCommandDef>
    <ID>Twin</ID>
    <Code>
      <li>
        <Command>Join</Command>
        <Args>
          <li>0</li>
          <li>2</li>
        </Args>
      </li>
      <li>
        <Command>Room</Command>
        <Args>
          <li>-3</li>
          <li>2</li>
          <li>1</li>
          <li>1</li>
        </Args>
      </li>
      <li>
        <Command>Room</Command>
        <Args>
          <li>3</li>
          <li>2</li>
          <li>1</li>
          <li>1</li>
        </Args>
      </li>
    </Code>
  </GeneratorCommandDef>
</Defs>
```

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>FloorGeneratorDef</Type>
    <ID>gallery</ID>
    <Set>
      <Floors>
        <li>
          <Code>
            <li><Command>Maze</Command></li>
            <li><Command>Twin</Command></li>
          </Code>
        </li>
        <li>
          <Code>
            <li><Command>Cavern</Command></li>
            <li><Command>GalleryWing</Command></li>
          </Code>
        </li>
      </Floors>
    </Set>
  </DefPatch>
</DefPatches>
```

`Code` の各 `li` に `Command` で命令を指定する。引数がある命令は `Args` 内に順番に `li` を足す。`Code` の代わりに `Class` を指定した命令は、整数の引数を 0〜8 個（各 −1000〜1000）受け取る。`Carving_Behavior.Validate` は読込時、`Generate` は各階の生成時に呼ばれる。`FloorBrush.Join(x,y)` と `Room(x,y,rx,ry)` で当該階の中央から x=−5〜5、y=−4〜4 を指定する。部屋の半径は横 1〜5、縦 1〜4 で外周は切り詰める。1 回の呼び出しにつき 64 編集まで。例外時にはその命令の編集を破棄し、階段の接続・吹き抜け・柱の処理を本体が続ける。

## 24　流体

[LiquidFlowDef](../XML/LiquidFlowDef) で地形の水系と溶岩を設定する。海・池・滝も Water に含む。薬液の残留時間・効能は別の仕組みを使う。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>LiquidFlowDef</Type>
    <ID>Water</ID>
    <Set>
      <Interval>2</Interval>
      <Sweep>65</Sweep>
      <Contact>Antidote</Contact>
      <Power>1</Power>
      <Mix>Ward</Mix>
      <MixPower>2</MixPower>
    </Set>
  </DefPatch>
</DefPatches>
```

`Interval` は流下を処理する世界ターンの周期 1〜120。`Sweep` は押し流しの確率 0〜100％。流入先の生物に `Contact`、異なる液体が上下でなく隣接するたびに接する両マスの生物に `Mix` を適用する。`Power` と `MixPower` はそれぞれ対応する効能と対で 1〜100 を指定する。安定した水面で反応を繰り返すことはない。

`Liquid_Behavior.CanCarry` は押し流しを拒否できる。`OnAdvanced` は流入後、`OnMixed` は新たに接した上下を除く 4 方向の異種液体ごとに 1 回。流入方向・橋・更新対象・流れの持ち主の管理は本体が行う。
