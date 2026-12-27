# BGM の追加と選曲条件

[本体の BGMDef](../XML/BGMDef/Bgm.xml) ・ [MOD の設定](Modding.md) ・ [DLL の導入](ModHooks.md)

## XML で曲を追加する

例として `Mods/Wayfarer/Mod.xml` に `<Mod id="Wayfarer" name="旅の音楽" version="1"/>` と書く。自分で用意した曲を `Mods/Wayfarer/Sound/dawn.mid` と `Mods/Wayfarer/Sound/caves/deep.mid` に置く。[MOD の導入と切り替え](Modding.md)も参照。

朝の曲を 1 曲増やすには `Mods/Wayfarer/XML/Patches/Dawn.xml` で既存の `Morning` に曲を追加する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<DefPatches>
  <DefPatch>
    <Type>BGMDef</Type>
    <ID>Morning</ID>
    <Append>
      <Tracks>
        <li>
          <ID>WayfarerDawn</ID>
          <File>dawn.mid</File>
        </li>
      </Tracks>
    </Append>
  </DefPatch>
</DefPatches>
```

地下 2 階以深で時間帯の曲より洞窟の曲を優先するには `Mods/Wayfarer/XML/BGMDef/Cave.xml` に新しい選曲条件を書く。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <BGMDef>
    <ID>WayfarerCave</ID>
    <Scenes>
      <li>World</li>
    </Scenes>
    <MaxZ>-2</MaxZ>
    <Priority>30</Priority>
    <Tracks>
      <li>
        <ID>WayfarerDeep</ID>
        <File>caves/deep.mid</File>
      </li>
    </Tracks>
  </BGMDef>
</Defs>
```

- `File` はその曲を定義した MOD 自身の `Sound` からの相対パス。絶対パスや `..` は使用不可。既存のリストに曲を追加しても元の曲の検索先は変わらない。
- `BGMDef` の `ID` は全体で、`Tracks/li/ID` はリスト内で一意にする。各 `li` には1曲分の `ID` と `File` を書く。既存リストの曲を差し替えるときは `Set` に同じ ID を持つ `Tracks/li` と変更後のファイル名を書く。リストごと削除するには `<Remove/>` を使う。
- `Scenes` には `Title`、`Creation`、`World`、`GameOver` から有効な場面を選び、1場面につき1つの `li` を書く。時間・階層・交戦条件は通常 `World` で使う。
- `StartHour` は開始時刻を含み、`EndHour` は終了時刻を含まない。例として `<StartHour>18</StartHour>` と `<EndHour>6</EndHour>` は夜間。両方を省略すると終日。
- `MinZ` と `MaxZ` は両端を含む。地上は 0、地下は負の数。範囲は −100～100。 `Combat` は `true` で戦闘時、`false` で非戦闘時、省略で両方。
- 条件を全て満たし、再生候補のあるリストで最大の `Priority` を採用。同順位なら候補を合わせる。標準は戦闘 100、それ以外 0。設定範囲は −10000～10000。
- `BGMDef` の `Default` の `AudioRule` 部品にある `FadeMs` はフェード片側の長さを 0～5000 ミリ秒で指定する。全リスト共通。
- DLL を使わず定義と差分が `BGMDef` に限られる MOD は、世界の保存に必要な MOD 一覧に含めない。

## DLL で条件を追加する

[DLL MOD の構成](ModHooks.md)に従い、公開クラスを `Bgm_Behavior` から派生させる。次の例では、XML の時間条件に加えて DLL が階層を判定する。

```xml
<?xml version="1.0" encoding="utf-8"?>
<Defs>
  <BGMDef>
    <ID>WayfarerDeepDay</ID>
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
        <ID>WayfarerDay</ID>
        <File>caves/deep.mid</File>
      </li>
    </Tracks>
  </BGMDef>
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
