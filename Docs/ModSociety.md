# MOD で広げる街と歴史

[拡張候補一覧](ModExpansionAudit.md) の 01、07、08、25〜29 に対応する。実例は [川開きの祭り](../SampleMods/RiverFair/) にある。DLL は不要。フォルダごと `Mods/RiverFair` にコピーし、タイトルで有効にして新しい世界を作る。導入した状態で `dotnet run --project src -c Release -- --check-mods` を実行すると、支部・情報屋・入荷・会計・依頼・唯一品を検証する。

1. 最初の街でギルド一覧から漁師組合を開く。4 G で釣り糸の結び方を習える。
2. 通常都市では酒場に釣り餌が入荷し、行商人も仕入れを優先する。掲示板には期限 7 日の餌の納品依頼が出る。
3. 酒場の情報屋から祭りの話を買う。年表の 500 年に記された街に奉納剣が置かれる。直接持ち歩くか装備して鑑定すると、24 ターンごとに魔力が回復する。

## 定義の置き方

`Mods/<MOD名>/XML` 内の指定フォルダに各例を保存する。独自の定義は型ごとに分け、既存の定義は `Patches` にある `DefPatch` から変更する。数値の `Chance` は 0〜100 の百分率。集落種別 `Town` には `Town`、`Village`、`Slum`、`Tribe` がある。`Polity` は [政体語彙](../XML/Language/Japanese/Strings/Vocabulary.xml) の `WorldHistory.Polities` の `li` の `id` で、王国は `001`。

日本語は定義に直接書く。英訳は `Language/English/XML/` に型名ごとの対応表を置く。`GuildDef.xml` は `name`、`ServiceDef.xml` は `name`・`info`・`note`、`RequestDef.xml` は `goal`・`brief`、`HistoryEventDef.xml` は `story` を各 `Def` の属性に書く。[英訳例](../SampleMods/RiverFair/Language/English/XML/) も参照。文を翻訳しても判定に使う ID は同じにする。

DLL の `Class` には以下の `Resanagia` 名前空間の公開クラスを継承した型の完全名を記述する。インスタンスは定義ごとに共有される。可否や重みを返す処理はメニュー表示や再検査でも呼ばれるので、ここで所持品や状態を変えない。保存する値はゲーム側に置く。例外になったインスタンスは停止する。DLL が変更した値は自動では巻き戻らない。

## 01　店と行商

[ShopDef](XML/ShopDesign.md) の `Stock/li` には `ItemID`、`MaterialID`、`Count`、`Chance` に加えて、`TownKind`、`Polity`、`MinYear`、`MinMerchantLevel`（店主）を指定できる。`<TechnologyKind>Potion</TechnologyKind>`（薬）か `<TechnologyKind>Armor</TechnologyKind>`（防具）と `<MinStage>2</MinStage>` を併記すると、その街で第 2 段階以上の製法が普及した場合に限り入荷する。設定した条件すべてを満たした店が対象になる。独自の技術条件は `Stock_Behavior.Quantity` で店主の所属先を参照し、条件外なら 0 を返す。

[CaravanDef](../XML/CaravanDef) では隊数下限 `MinCaravans`、隊数上限 `Caravans`、一度の訪問での仕入れ候補数 `Purchases`、一店舗あたりの候補数 `PerShop`、売り込み点数 `Sales`、発明品の加点 `DiscoveryBonus` を調整する。

隊数の指定範囲は `0 ≤ minCaravans ≤ caravans ≤ 100`。標準は 20～30 組で、新しい世界ごとに目標数を抽選する。固定数にしたい場合は両方に同じ値を指定する。`MinCaravans` を省略した場合は `Caravans` と同じ値になる。減少した隊商は[日付変更時に補充](Roads.md)される。

`XML/TradeDemandDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <TradeDemandDef>
    <ID>Port.Bait</ID>
    <ItemID>fishingBait</ItemID>
    <Town>Town</Town>
    <Shop>Tavern</Shop>
    <Priority>6</Priority>
  </TradeDemandDef>
</Defs>
```

`Demand` は `ItemID`、`Kind`、`Town`、`Polity` で絞り込む。該当するすべての `Priority` と `Demand_Behavior.Adjust` を順に適用し、同じ店では高得点から仕入れる。納入先は一致する最後の `Shop` を優先し、該当店がなければ雑貨屋などへ回す。売買が成立すると品物ごとに `GameMod.OnTrade` が届く。客から見た購入・売却が `Purchase`・`Sale`、行商人が客のときは `CaravanPurchase`・`CaravanSale` になる。

## 07　掲示板と依頼

[RequestBoardDef](../XML/RequestBoardDef) の `Period` は 1〜120 日、`Slots` は 1〜50。`RequestDef` のうち `BuiltIn` が真のものは金額帯、好感度、掲示率、追加報酬の分母 `BonusOneIn`（0 は無し）を変更できる。物資の報酬は商品代に金額帯を足す。鮮魚依頼の個別設定は [FishingRuleDef](../XML/FishingRuleDef) の Delivery にある。

`XML/RequestDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <RequestDef>
    <ID>Port.Bait</ID>
    <Town>Town</Town>
    <Role>Merchant</Role>
    <Goal>釣り餌</Goal>
    <Brief>三包み届けてください。</Brief>
    <ItemID>fishingBait</ItemID>
    <Count>3</Count>
    <Days>7</Days>
    <Gold>11</Gold>
    <Goodwill>4</Goodwill>
    <Reward>rations</Reward>
  </RequestDef>
  <RequestDef>
    <ID>Port.Test</ID>
    <Goal>組合の試験</Goal>
    <Brief>釣りを Lv 3 にして報告してください。</Brief>
    <Skill>fishing</Skill>
    <Level>3</Level>
    <Chance>30</Chance>
    <Gold>20</Gold>
    <Goodwill>5</Goodwill>
  </RequestDef>
</Defs>
```

各 `Request` は標準枠より先に、定義順で一集落一件まで判定する。住民一人につき同時に一件で、`Role`（Resident、Merchant、Guard）と `Facility` で依頼人を絞れる。期限は `Days` と次の一斉更新の早い方。金額は依頼人の性格で変動する。

- `ItemID` はベース品 ID。容器と不老不死の血は指定できない。鑑定済みの通常品が対象で、未払い品・盗品・唯一品は渡せない。`Reward` は材質候補が一つで、武具・魔法杖・血以外の品。
- `Skill` は行動技能 ID。`ItemID` と `Skill` と DLL 条件を併記した場合はすべて必要。納品物がない場合は `ErrandKind.Assignment` となる。必要な技能や独自条件は依頼文にも書く。
- `Request_Behavior.CanPost` で依頼主を絞り、`Ready` で独自条件を判定する。`Changed` と全体向けの `GameMod.OnErrandChanged` は `Posted`、`Accepted`、`Completed`、`Withdrawn`、`Expired` を通知する。報告と報酬は本体が一度だけ確定する。

```csharp
using Resanagia;

namespace Port;

public sealed class Visit : Request_Behavior
{
    public override bool Ready(Game game, Errand request) =>
        game.Sites.Exists(s => s.Discovered && s.IsTown && s.Id != request.TownId);
}
```

`RequestDef` の `ID` と `Class` に `Port.Visit`、`Goal` に「他の街を知る」、`Brief` に「別の集落を一つ発見してください。」、`Gold` に30、`Goodwill` に7を指定する。この例では受注前に訪れた集落も数える。

### 運送と調査の追加

[フラシア攻略](../src/Content/Requests/FlasiaRequests.cs)の `Resanagia.Request_Flasia` は地殻変動に連動する。通常の `Slots` に加えて各集落 1 件まで、期限は次の地殻変動まで。掲示率は `Chance`、報酬額は `Gold`、好感度は `Goodwill` で設定する。通常の `Request_Expedition` はフラシアを調査先から除く。独自の依頼が `request.Destination(site, z)` でフラシアを指定した場合も、崩壊すると期限切れになる。

標準の [運送と調査](../src/Content/Requests/TravelRequests.cs) も同じ `Request_Behavior` を使う。クラスを再利用すれば XML だけでも追加できる。以下を MOD 側の `XML/RequestDef/` に置く。

`XML/RequestDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <RequestDef>
    <ID>Port.Bandages</ID>
    <Class>Resanagia.Request_Courier</Class>
    <Goal>包帯の運送</Goal>
    <Brief>次の集落へ包帯を運んでください。</Brief>
    <Gold>70</Gold>
    <Goodwill>9</Goodwill>
    <ModSettings>
      <Items>
        <li>bandage</li>
      </Items>
    </ModSettings>
  </RequestDef>
  <RequestDef>
    <ID>Port.Tower</ID>
    <Class>Resanagia.Request_Expedition</Class>
    <Goal>塔の調査</Goal>
    <Brief>塔の最上階に登ってから戻ってください。</Brief>
    <Gold>140</Gold>
    <Goodwill>15</Goodwill>
    <ModSettings>
      <Kind>Tower</Kind>
    </ModSettings>
  </RequestDef>
</Defs>
```

運送の `ModSettings/Items` には品目のIDを `li` で一つずつ書く。単一素材で、金貨・血・容器・杖・武具以外の品を指定する。調査の `Kind` は `Dungeon`、`Fort`、`Tower` から選ぶ。運送と調査は独自の達成条件を持つため、これらのクラスには通常の納品用 `ItemID` と `Count` を指定しない。

`RequestBoardDef` の標準値は `Period` が15、`Slots` が7、`Distances` が 500・1000・3000・5000、`Step` が2000。探索半径 `Distances` は正の整数を小さい順に `li` で並べる。最後の半径を超えると `Step` ずつ広げる。`ModApi.NearbyRequestTargets(origin, candidates)` は依頼元を除き、最初に候補が見つかった距離帯の地点だけを配列で返す。距離は X・Y の差の大きい方。受取人がいる街など、対象として適切な候補に絞ってから渡す。

### DLL で独自の進行条件を持たせる

[サンプル MOD「巡礼者の便り」](../SampleMods/Pilgrims/Visit.cs) は指定された集落に受注後に入ると報告可能になる。リポジトリのルートで `dotnet build src -c Release` を実行し、続いて `dotnet build SampleMods/Pilgrims -c Release`。出力先の `Mod.xml`、`XML`、`Language`、`Assemblies` を `Mods/Pilgrims/` にコピーし、信頼する DLL だけを有効化する。コードは [RequestRules.cs](../src/Content/Requests/RequestRules.cs) のフックを使う。

| メソッド | 呼び出し時点と役割 |
|---|---|
| `Configure(definition)` | 読み込み時に `ModSettings` を検査する。インスタンスは定義ごとに一つ |
| `Prepare(game, town, client, request, random)` | 掲示前の下書きに目標を設定する。候補がなければ `false` で枠を空ける。乱数は引数のものを使う |
| `Valid(game, request)` | 受取人や目的地が有効か調べる。表示中にも呼ぶため状態は変更しない |
| `Begin(game, request)` | 受注直前の荷渡しなど。`false` で受注を取りやめる。持てるかを先に確認する |
| `Arrived(game, request, site, z)` | 受注後にプレイヤーが移動するたびに呼ぶ。野外は `site == null`。目的地への初到着を `request.Progress` に記録できる |
| `Ready(game, request)` | 条件が揃ったら `true`。一覧の表示中にも呼ぶため報酬はここで渡さない |

`request.Destination(site, z)` は記録と地図案内に使う地点と階層を設定する。`DestinationId`、`X`、`Y`、`TargetZ`、`ReportToId`（報告先の人物 ID、0 なら依頼人）、`CargoId`、`Progress` は依頼ごとに保存される。受注後の進行状況は共有インスタンスのフィールドには置かない。

## 08・29　施設、ギルド、会話、情報屋

[FacilityDef](../XML/FacilityDef) の `Availability` は既存区画の配置率を小集落 `Compact`、スラム `Slum`、一般都市 `Town` に分けて持つ。`Facility_Behavior.PlacementChance` で補正できる。最初の街には各施設が揃い、宿舎・民家・雑貨屋は全村に置かれる。他の街で区画候補が揃いすぎたときは従来通り一部を間引く。新サービスには既存の施設や下記の支部を利用する。

`XML/GuildDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <GuildDef>
    <ID>Port.Anglers</ID>
    <Label>漁師組合</Label>
    <Service>Custom</Service>
    <Chance>60</Chance>
    <Fee>4</Fee>
  </GuildDef>
</Defs>
```

`XML/ServiceDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <ServiceDef>
    <ID>Port.Knot</ID>
    <Guild>Port.Anglers</Guild>
    <Label>結び方を習う</Label>
    <Info>釣りの練習をする。</Info>
    <Skill>fishing</Skill>
  </ServiceDef>
  <ServiceDef>
    <ID>Port.Night</ID>
    <Broker>true</Broker>
    <Start>19</Start>
    <End>4</End>
    <Fee>2</Fee>
    <Once>true</Once>
    <Label>夜釣りの話</Label>
    <Info>釣りの助言を手帳に記録する。</Info>
    <Note>小さな水たまりに魚はいない。</Note>
  </ServiceDef>
</Defs>
```

- 上は [GuildDef](../XML/GuildDef)、下は `ServiceDef`。Custom 支部には対応する Service が一つ以上必要。料金は支部の `Fee` が初期値。
- [魔術師ギルド](Guilds.md)の `Stock` は支部ごとの取扱数、`ReservationLimit` は同時に予約できる術の数。支部を開いた時点の歴史にある汎用呪文が候補になる。古代の呪文は除く。[標準設定](../XML/GuildDef/Guilds.xml)では10種類から3種類まで予約できる。
- `Guild` を外すと会話に追加される。`Role`、`Facility`、情報屋限定の `Broker`、必要好感度 `Required`、好感度変化 `Affinity` は会話専用。会話可能な距離、睡眠、敵対、指名手配も確認する。
- 営業時間は `Start` 時から `End` 時の直前まで。夜をまたげる。`Once` は主人公ごとに一回。`Note` は手帳、`Skill` は行動技能の練習、`Effect` と `Power` は利用者への共通効能。`Service_Behavior.Available` は表示条件、`Execute` が成功した場合だけ本体が代金を徴収して標準効果を実行する。会話なら speaker、支部なら branch だけが渡される。
- 情報屋の金額は `InformantDef` の `Hearsay`、`Investigation`、`Lesson`、`Appraisal`、生物情報はレベルあたり `PerLevel` G、情報屋のレベルに `ExtraLevels` を足したところまで。既に発見した対象を調べられる。`Certainty` は高額調査が確実になる率。明確な情報を調査すれば確実になる。購入後の `GameMod.OnInformationBought` は話題と金額を渡す。

## 25・26　年ごとの事件と唯一品

[HistoryEventDef](../XML/HistoryEventDef) を初期史 1〜500 年、通常の年越し、死亡後の経過年で共用する。年次処理の終わりに事件 ID と年から独立して抽選する。

`XML/HistoryEventDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <HistoryEventDef>
    <ID>Port.Oath</ID>
    <Site>Town</Site>
    <First>500</First>
    <Chance>100</Chance>
    <ItemID>sword</ItemID>
    <Story>{year}年、{site}の漁師たちが{item}を奉納した。</Story>
    <BlessEvery>24</BlessEvery>
    <Effect>Mana</Effect>
    <Power>2</Power>
  </HistoryEventDef>
  <HistoryEventDef>
    <ID>Port.Race</ID>
    <Site>Village</Site>
    <Chance>20</Chance>
    <First>380</First>
    <Last>650</Last>
    <Interval>8</Interval>
    <Limit>5</Limit>
    <Story>{nation}の漕ぎ手が{site}の舟競べに集まった。</Story>
  </HistoryEventDef>
</Defs>
```

`Site` を省くと現存する集落から選ぶ。Dungeon などの SiteKind、`Polity`、`HistoryEvent_Behavior.Eligible` で候補地を制限できる。対象がなければ記録しない。`Interval` は再発までの年数、`Limit` は世界での上限で標準は 1。事件が起きたら `Occurred` に実際の史実と品物を渡す。初期史の処理中は後から生成される住民・王統が未確定なので `Initial` を確認する。

`ItemID` は武器・防具の ID、`Wonder` は生成済みの奇跡定義 ID の一方だけを指定する。唯一品付きの事件は一回限りで、配置できる場所がない場合や同じ奇跡が既に作られた場合は発生しない。品物は対象地の最終階に置かれ、年表と由来、住民の噂、通常の博物館登録がつながる。

`BlessEvery` の倍数ターンに本人が身に着けた品と直接所持する品を検査する。未鑑定、未払い、停止中、容器の中にある間は発動しない。`CanBless` で条件を足し、`Effect` と `Power` の適用後に `Bless` を呼ぶ。DLL だけで恩恵を作ることもできる。起きた年、発生数、品物の出自と最終発動ターンは保存される。

時間経過を表す `<BlessOn>Tick</BlessOn>` が初期値。奇跡の旅鞄は `<Wonder>Satchel/Mana/Food</Wonder><BlessOn>Store</BlessOn>` のように収納成功時、尽きぬ霊薬は `<Wonder>Flask/Heal/火炎</Wonder><BlessOn>Drink</BlessOn>` のように服用成功時にも設定できる。この二つでは `BlessEvery` が次回までの待ちターン数になる。省略時は 1。元の奇跡の働きに上乗せされる。

## 27　証言と討伐隊

[LawDef](../XML/LawDef) は IDが `Default` の法令 を必須とし、`Town` と `Polity` に最後に一致した追加法令を優先する。

`XML/LawDef/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <LawDef>
    <ID>Port.Watch</ID>
    <Polity>001</Polity>
    <Alert>45</Alert>
    <InitialDelay>8</InitialDelay>
    <DistancePerTurn>800</DistancePerTurn>
    <Expedition>5</Expedition>
    <Broadcast>true</Broadcast>
    <Dispatch>true</Dispatch>
    <Contraband>
      <li>sword</li>
      <li>dagger</li>
    </Contraband>
    <Penalty>4</Penalty>
  </LawDef>
</Defs>
```

`Alert` は衛兵の警戒、伝令の所要ターンは発送元の `InitialDelay` に距離を `DistancePerTurn` で割って切り上げた値を足す。`Justice_Behavior.Delay` で変更できる。王都側の `Dispatch` と `Justice_Behavior.Dispatch` が許可すると討伐隊が出る。`Expedition` は人数上限、`Broadcast` は国内への布告。派遣しなくても現地での証言と拒否反応は残る。

`Contraband` は外部からの買取を禁じるベース品の ID を `li` で一つずつ指定する。判定は `Justice_Behavior.Contraband` で補正できる。一般の店と街にいる行商人は該当品を買い取らず、行商人から店への納入も拒否する。地元での生産・店頭販売と盗賊ギルドは別扱い。鑑定済みなら売却画面に警告を出し、実際に売ろうとした時だけ店主の好感度を `Penalty` だけ下げる。未鑑定の場合は買取を拒否するが、好感度は下げない。

`GameMod.OnJustice` が襲撃 Raid、逃走 WitnessFled、証言到着 Testified、伝令到着 Reported、討伐令 Warrant、世代交代時の解除 Pardon、禁制品の売り込み Contraband を通知する。以前の主人公を識別するため、引数の heroId を使う。

## 28　家族と王位

[FamilyRuleDef](../XML/FamilyRuleDef) の `Gestation` は母親の妊娠期間、`Infancy` と `Youth` は子の出生から各段階が終わるまでの日数。種族別に上書きできる。1 年で 13 歳の規則は共通。

`XML/Patches/`

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>RaceDef</Type>
    <ID>elf</ID>
    <Set>
      <Gestation>60</Gestation>
      <Infancy>18</Infancy>
      <Youth>75</Youth>
    </Set>
  </DefPatch>
  <DefPatch>
    <Type>DynastyDef</Type>
    <ID>default</ID>
    <Set>
      <HeirAge>16</HeirAge>
      <HeirChance>90</HeirChance>
      <BirthOneIn>8</BirthOneIn>
    </Set>
  </DefPatch>
</DefPatches>
```

`Dynasty` は一件で、`MaxResidents` と `MaxChildren` が住民同士の子作りを判定する人数・子ども数の上限、`BirthOneIn` は抽選の分母。`HeirAge` と `HeirChance`、`Dynasty_Behavior.CanInherit` は存命の王位継承候補に適用し、継承できなければ新王を選ぶ。`Friendship` は集落内で性格を反映した友好度を補正する。相互の友好度が変わると `GameMod.OnBondChanged` に変更前後の値を渡す。婚姻・出生・即位は `GameMod.OnMarriage`、`OnBirth`、`OnAccession` で受け取れる。生成時の過去年は引数の year または current.Accession を参照する。

