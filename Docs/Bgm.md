# BGM の再生と追加

タイトルまたは Esc の **オプション → サウンド** に進む。**C** で BGM のオン・オフ、**D** で 10% 刻みの音量を選べる。初期設定はオン、60%。通知音と Windows 全体の音量は変わらない。

## 標準の選曲

| 場面 | 条件 | 曲数 |
| --- | --- | ---: |
| タイトル・キャラクター作成 | タイトルから作成に移っても同じ曲を続ける。後継者の選択も含む | 1 |
| 朝 | 6 時から正午まで | 10 |
| 昼 | 正午から 18 時まで | 10 |
| 夜 | 18 時から翌朝 6 時まで | 10 |
| 戦闘 | 戦える敵が視界内の 8 マス以内にいるか、直近に交戦した | 5 |
| ゲームオーバー | 旅人が死亡してから世代を交代するまで | 1 |

味方とそれ以外の生物が攻撃を交わすと、敵が見えなくなっても攻撃から 4 ターンは戦闘曲が優先される。近接や弓は外れたときも数える。死亡時は戦闘曲から専用曲へ切り替える。メニューを開いたり閉じたりしても同じ場面なら曲を続ける。

曲順は世界生成や戦闘に使う乱数とは独立している。同じ候補が続く間はシャッフルした曲を一巡してから再抽選する。曲が複数あるときは一巡の境目でも同じ曲を連続させない。標準で 350 ミリ秒かけて音量を下げ、次の曲を 350 ミリ秒かけて立ち上げる。

## 配布ファイルと出典

```text
LegendsOfResanagia.exe
credits.txt
CoreData/
  XML/PlaylistDef/Bgm.xml
  XML/AudioRuleDef/Bgm.xml
  Language/
  Sound/Bach/85.mid
Mods/
  ModList.xml
```

[Mutopia Project](https://www.mutopiaproject.org/collections.html) が Public Domain と表示するバッハの MIDI を 37 曲収録。底本は [Bach-Gesellschaft Ausgabe](https://imslp.org/wiki/Bach-Gesellschaft_Ausgabe_(Bach,_Johann_Sebastian)) の第 III 巻、第 XIII 巻第 2 部、第 XIV 巻。曲名、BWV 番号、担当者と各曲の参照先は [credits.txt](../credits.txt) に記載した。[配布元の利用条件](https://www.mutopiaproject.org/legal.html#publicdomain)

開発時はリポジトリ直下で `./Tools/Get-Soundtrack.ps1` を実行すると、配布に使ったファイルを `Ref/Sound/Bach` に取得する。ファイルのハッシュを照合し、一致しない既存ファイルは上書きしない。外部素材を置く `Ref` は Git 管理外。ビルド時に [選曲条件](../XML/PlaylistDef/Bgm.xml)・[共通設定](../XML/AudioRuleDef/Bgm.xml) と音源をそれぞれ `CoreData/XML` と `CoreData/Sound` にコピーする。配布版では取得作業もネット接続も不要。

## XML で曲を追加する

例として `Mods/Wayfarer/Mod.xml` に `<Mod id="Wayfarer" name="旅の音楽" version="1"/>` と書く。自分で用意した曲を `Mods/Wayfarer/Sound/dawn.mid` と `Mods/Wayfarer/Sound/caves/deep.mid` に置く。[MOD の導入と切り替え](Modding.md)も参照。

朝の曲を 1 曲増やすには `Mods/Wayfarer/XML/Patches/Dawn.xml` で既存の `Morning` に曲を追加する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>PlaylistDef</Type>
    <ID>Morning</ID>
    <Append>
      <Tracks>
        <li>
          <ID>Wayfarer.Dawn</ID>
          <File>dawn.mid</File>
        </li>
      </Tracks>
    </Append>
  </DefPatch>
</DefPatches>
```

地下 2 階以深で時間帯の曲より洞窟の曲を優先するには `Mods/Wayfarer/XML/PlaylistDef/Cave.xml` に新しい選曲条件を書く。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <PlaylistDef>
    <ID>Wayfarer.Cave</ID>
    <Scenes>
      <li>World</li>
    </Scenes>
    <MaxZ>-2</MaxZ>
    <Priority>30</Priority>
    <Tracks>
      <li>
        <ID>Wayfarer.Deep</ID>
        <File>caves/deep.mid</File>
      </li>
    </Tracks>
  </PlaylistDef>
</Defs>
```

- `File` はその曲を定義した MOD 自身の `Sound` からの相対パス。絶対パスや `..` は使用不可。既存のリストに曲を追加しても元の曲の検索先は変わらない。
- `PlaylistDef` の `ID` は全体で、`Tracks/li/ID` はリスト内で一意にする。各 `li` には1曲分の `ID` と `File` を書く。既存リストの曲を差し替えるときは `Set` に変更後の `Tracks` を全曲分書く。リストごと削除するには `<Remove/>` を使う。
- `Scenes` には `Title`、`Creation`、`World`、`GameOver` から有効な場面を選び、1場面につき1つの `li` を書く。時間・階層・交戦条件は通常 `World` で使う。
- `StartHour` は開始時刻を含み、`EndHour` は終了時刻を含まない。例として `<StartHour>18</StartHour>` と `<EndHour>6</EndHour>` は夜間。両方を省略すると終日。
- `MinZ` と `MaxZ` は両端を含む。地上は 0、地下は負の数。範囲は −100～100。 `Combat` は `true` で戦闘時、`false` で非戦闘時、省略で両方。
- 条件を全て満たし、再生候補のあるリストで最大の `Priority` を採用。同順位なら候補を合わせる。標準は戦闘 100、それ以外 0。設定範囲は −10000～10000。
- `AudioRuleDef` の `default` にある `FadeMs` はフェード片側の長さを 0～5000 ミリ秒で指定する。全リスト共通。
- DLL を使わず定義と差分が `PlaylistDef` と `AudioRuleDef` に限られる MOD は、世界の保存に必要な MOD 一覧に含めない。

## DLL で条件を追加する

[DLL MOD の構成](ModHooks.md)に従い、公開クラスを `Bgm_Behavior` から派生させる。次の例では、XML の時間条件に加えて DLL が階層を判定する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <PlaylistDef>
    <ID>Wayfarer.DeepDay</ID>
    <Scenes>
      <li>World</li>
    </Scenes>
    <StartHour>6</StartHour>
    <EndHour>18</EndHour>
    <Priority>30</Priority>
    <Class>Example.Music_Deep</Class>
    <ModSettings>
      <Depth>2</Depth>
    </ModSettings>
    <Tracks>
      <li>
        <ID>Wayfarer.Day</ID>
        <File>caves/deep.mid</File>
      </li>
    </Tracks>
  </PlaylistDef>
</Defs>
```

```csharp
using Resanagia;
using System.Xml.Linq;

namespace Example;

public sealed class Music_Deep : Bgm_Behavior
{
    int depth;

    public override void Configure(XElement definition)
    {
        depth = (int?)definition.Element("ModSettings")?.Element("Depth") ?? 2;
    }

    public override bool CanPlay(BgmContext context) => context.Z <= -depth;
}
```

`CanPlay` は描画更新や曲の終了時にも呼ばれる。状態を読み取るだけにし、ゲームの乱数やターンを進めない。引数から `Scene`、`World`、`Hour`、`Z`、`InCombat` を参照できる。タイトルと作成時は `World` が null。例外を投げた条件はその起動中は無効になる。DLL を使う場合は通常の [許可と保存構成](Modding.md) が適用される。

## 再生方式と検証

[再生条件](../src/Engine/Audio/Bgm.cs) と [選曲処理](../src/Engine/Audio/Soundtrack.cs) はゲーム側で実行する。[MIDI の解析](../src/Engine/Audio/MidiSequence.cs) と [WinMM への送信](../src/Engine/Audio/MidiPlayer.cs) は専用スレッドで行う。標準 MIDI ファイル形式 0・1、拡張子 `.mid`・`.midi`、最大 8 MiB。システムエクスクルーシブは送信しない。

見つからない曲や読み込めない曲は候補から外す。Windows に MIDI 出力機器がない場合も無音でプレイできる。音源を追加したら再起動する。検証用ソースのある環境では `dotnet run --project src -c Release -- --check-bgm` で全曲の長さ、WinMM への無音出力、場面・時刻・戦闘・死亡と世代交代、曲の探索範囲を検証できる。
