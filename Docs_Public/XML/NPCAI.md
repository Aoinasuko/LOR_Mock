# NPCの行動

[行動ツリー](../../XML/NPCAITreeDef/Trees.xml) は [仕事](../../XML/NPCAIJobDef/Jobs.xml) を試す順序を決める。各個体は `NPCDef.AITreeID`、`ProfessionDef.AITreeID`、`Standard` の順に参照する。行動できるたびに上から条件を調べ、最初に実行できた仕事でその手番を終える。

`XML/NPCAIJobDef/RestHere.xml`

```xml
<Defs>
  <NPCAIJobDef>
    <ID>RestHere</ID>
    <JobClass>Wait</JobClass>
  </NPCAIJobDef>
</Defs>
```

`XML/NPCAITreeDef/DayWorker.xml`

```xml
<Defs>
  <NPCAITreeDef>
    <ID>DayWorker</ID>
    <CombatTreeID>Combat</CombatTreeID>
    <Nodes>
      <li><ID>Priority</ID><TreeID>Shared</TreeID></li>
      <li><ID>Rest</ID><Condition>Night</Condition><JobID>RestHere</JobID></li>
      <li><ID>Duty</ID><TreeID>Occupation</TreeID></li>
    </Nodes>
  </NPCAITreeDef>
</Defs>
```

- 各行の `ID` はツリー内で一意にし、`JobID` か `TreeID` を一つ指定する。下位ツリーが行動しなければ親の次の行を試す。循環参照は不可。
- `Role` は現在の役割を指定する。`Condition` は `Always`（既定）、`Companion`、`Hostile`、`Wildlife`、`Free`（捕虜以外）、`Hungry`、`Hurt`、`Alert`、`Day`、`Night`。両方を指定したら両方の一致が必要。
- 戦闘時は入口の `CombatTreeID` が指すツリーを使う。省略時は `Combat`。戦闘用ツリーとその下位ツリーには `<Combat>true</Combat>` を設定する。戦闘専用の仕事と平時専用の仕事は混在させられない。

## DLL の仕事

`JobClass` に `NpcJob_Behavior` 派生型の完全名を指定する。対象は平時に `null`、戦闘時に相手の `Actor` になる。

1. `Eligible` が偽なら次の行へ進む。
2. 開始時だけ `OnStart`、手番ごとに `Perform` を呼ぶ。戻り値が真なら完了、偽なら次の手番に継続できる。
3. 完了時に `OnEnd` を呼ぶ。仕事・対象の変更や死亡などによる中断では `interrupted` が真になる。

仕事と対象の ID はセーブに残る。DLL インスタンスは同じ仕事を使う個体間で共有されるため、個体別の進捗は `Actor.ModData` に記録する。
