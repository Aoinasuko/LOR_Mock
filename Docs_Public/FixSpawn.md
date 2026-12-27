# 固定マップへの生物配置

[固定図面](../XML/StructurePartsDef/FixBuild.xml)の `StructurePartsDef` で `FixBuild` コンポーネントの中に `Spawns` を置き、1体ごとに `li` を分けて配置を書く。建物の定義から図面を参照すると、その建物が生まれたときに生物も現れる。

## 指定例

[鷹の星見やぐら](../SampleMods/StarLoft/XML/StructurePartsDef/FixBuild.xml)の地上階にウサギとエルフの住民を追加する。`StarLoft` を前提 MOD に指定し、`XML/Patches/LoftResidents.xml` に置く。2階にいるタカの配置は残る。

```xml
<DefPatches>
  <DefPatch>
    <Type>StructurePartsDef</Type>
    <ID>StarLoftLoft</ID>
    <Set>
      <Components>
        <li>
          <ID>FixBuild</ID>
          <Spawns>
            <li>
              <ID>Rabbit</ID>
              <X>-2</X><Y>-1</Y><Z>0</Z>
              <CreatureID>Rabbit</CreatureID>
            </li>
            <li>
              <ID>Neighbor</ID>
              <X>2</X><Y>1</Y><Z>0</Z>
              <ResidentID>Random</ResidentID>
              <Species>Elf</Species>
            </li>
          </Spawns>
        </li>
      </Components>
    </Set>
  </DefPatch>
</DefPatches>
```

[スペクウィングの図面](../XML/StructurePartsDef/FixBuild.xml)では、固有住民の指定に `<ResidentID>FairyNanasu</ResidentID>`、一般住民には `<ResidentID>Random</ResidentID>` と `<Species>Fairy</Species>` を使う。

| 子要素 | 意味 |
| --- | --- |
| `ID` | 図面内の配置ID。家具、区画なども含めて重複を避ける。 |
| `X`、`Y`、`Z` | 図面中央を原点として東と南が正方向。地上は0、上階は正、地下は負。 |
| `CreatureID` | [動物](../XML/NPCDef/Animals.xml)または[モンスター](../XML/NPCDef/Creatures.xml)の `NPCDef` の ID。出現先のレベル範囲が適用される。 |
| `ResidentID` | `Random` で一般住民。それ以外は[固有住民](../XML/NPCDef/Uniques.xml#固有住民の設定)のID。 |
| `Species` | `ResidentID` が `Random` のときだけ指定できる。[住民の生物原型](../XML/NPCDef/Humans.xml)にある `Role` が `Player` の `NPCDef` と同名の種族 ID。省略時は集落の種族設定を使う。 |

`CreatureID` と `ResidentID` はどちらか一方だけ指定する。竜の住処に現れる `<Role>Boss</Role>` のIDは `Spawns/li` に使えない。

## 場所と人数

- 床 `.`、頑丈な床 `=`、土 `g`、草地 `,`、道 `R` に配置できる。同じ階の同じマスを複数回指定したり、壁や扉、階段、昇降機、畑、固定家具や装飾と重ねたりすると、読み込み時にエラーになる。
- `ResidentID` の指定がある階では、民家の住民をすべて `Spawns/li` で指定する。別の階の民家や店主などの施設担当者は引き続き自動配置される。動物やモンスターだけを指定した階でも民家の自動配置は続く。
- 初期位置はその生物の持ち場にもなる。ゲーム中は通常どおり歩き、眠り、戦う。建物が冒険中に現れ、指定マスにプレイヤーや別の生物がすでにいるときは、その配置を見送る。

## 図面の再利用

1か所の建物について配置を行うのは最初の1回。移動したり倒されたりしても、保存・再開や世代交代で補充されない。同じ図面から別の建物が生まれると、通常の動物、モンスター、一般住民はそれぞれの建物に新たに現れる。

`<IsUnique>true</IsUnique>` の生物はIDごとに世界で1体。最初に配置された建物を去った後や死亡後も、同じ個体が別の建物に再び生まれることはない。同じ図面の中では1つの固有IDを1回だけ指定する。
