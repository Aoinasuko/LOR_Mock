# 言語データの一覧

[編集方法](../Localization.md)　｜　[本体定義](Catalog.md)

言語の選択、表示用の翻訳、文章の組み立てには `Language` と `Strings` の専用形式を使う。翻訳の対象は表示項目に限定し、数値や参照先を日本語から翻訳しない。

語彙は `Vocabulary/List/li`、歴史の文章は `Stories/Group/li` にIDと本文を記す。銘は `ItemNames/Forms/li` で `Groups` と `Joins` を `li` の一覧にし、`First/li` と `Second/li` には語のIDとグループID、本文を書く。神の名や武技の語句も `Names/li`、`Prefixes/li`、`Endings/li` を使う。翻訳キーと定義訳はそれぞれ `Text key` と `Def id` の辞書。

## 言語と文章素材

| 用途 | 日本語 | 英語 |
| --- | --- | --- |
| 表示言語 | [Language.xml](../../XML/Language/Japanese/Language.xml) | [Language.xml](../../XML/Language/English/Language.xml) |
| 歴史の文章 | [History.xml](../../XML/Language/Japanese/Strings/History.xml) | [History.xml](../../XML/Language/English/Strings/History.xml) |
| 道具名の部品 | [ItemNames.xml](../../XML/Language/Japanese/Strings/ItemNames.xml) | [ItemNames.xml](../../XML/Language/English/Strings/ItemNames.xml) |
| 人名・地名などの語彙 | [Vocabulary.xml](../../XML/Language/Japanese/Strings/Vocabulary.xml) | [Vocabulary.xml](../../XML/Language/English/Strings/Vocabulary.xml) |

## 英語の項目訳

`CreatureDef.xml` などは型名と具体定義のIDを照合する。部位名、政体、呪文名、歴史上の出来事の文章など、別の表から参照される項目には対応する語彙表のキーを使う。

| 翻訳元 | 件数 | 項目 |
| --- | ---: | --- |
| [AbilityDef.xml](../../XML/Language/English/XML/AbilityDef.xml) | 44 | name |
| [AncientRelicDef.xml](../../XML/Language/English/XML/AncientRelicDef.xml) | 37 | origin |
| [ArmorDef.xml](../../XML/Language/English/XML/ArmorDef.xml) | 37 | name |
| [AttackMethodDef.xml](../../XML/Language/English/XML/AttackMethodDef.xml) | 86 | active、name、passive |
| [BiomeDef.xml](../../XML/Language/English/XML/BiomeDef.xml) | 10 | name |
| [Bodies.xml](../../XML/Language/English/XML/Bodies.xml) | 163 | name |
| [BuildingPlanDef.xml](../../XML/Language/English/XML/BuildingPlanDef.xml) | 17 | name |
| [ClanDef.xml](../../XML/Language/English/XML/ClanDef.xml) | 15 | name |
| [ContainerDef.xml](../../XML/Language/English/XML/ContainerDef.xml) | 5 | name |
| [CookingRecipeDef.xml](../../XML/Language/English/XML/CookingRecipeDef.xml) | 5 | name |
| [CreatureDef.xml](../../XML/Language/English/XML/CreatureDef.xml) | 133 | background、description、gift、greeting、name、title |
| [DialogueLineDef.xml](../../XML/Language/English/XML/DialogueLineDef.xml) | 220 | text |
| [EffectDef.xml](../../XML/Language/English/XML/EffectDef.xml) | 245 | description、itemName、name |
| [Elements.xml](../../XML/Language/English/XML/Elements.xml) | 25 | name |
| [EnchantmentDef.xml](../../XML/Language/English/XML/EnchantmentDef.xml) | 76 | itemName |
| [FaithDef.xml](../../XML/Language/English/XML/FaithDef.xml) | 4 | Names/li、description、name |
| [FoodDef.xml](../../XML/Language/English/XML/FoodDef.xml) | 9 | name |
| [FurnitureDesignDef.xml](../../XML/Language/English/XML/FurnitureDesignDef.xml) | 4 | name |
| [Guilds.xml](../../XML/Language/English/XML/Guilds.xml) | 28 | name |
| [ItemDef.xml](../../XML/Language/English/XML/ItemDef.xml) | 96 | name |
| [MartialArts.xml](../../XML/Language/English/XML/MartialArts.xml) | 9 | Endings/li、Prefixes/li |
| [MaterialDef.xml](../../XML/Language/English/XML/MaterialDef.xml) | 50 | name |
| [PackDef.xml](../../XML/Language/English/XML/PackDef.xml) | 10 | name、story |
| [Polities.xml](../../XML/Language/English/XML/Polities.xml) | 7 | ruler |
| [RaceDef.xml](../../XML/Language/English/XML/RaceDef.xml) | 59 | heritage、name |
| [RelicIncidents.xml](../../XML/Language/English/XML/RelicIncidents.xml) | 10 | origin |
| [RelicOriginDef.xml](../../XML/Language/English/XML/RelicOriginDef.xml) | 630 | origin |
| [RequestDef.xml](../../XML/Language/English/XML/RequestDef.xml) | 3 | brief、goal |
| [ScenarioDef.xml](../../XML/Language/English/XML/ScenarioDef.xml) | 1 | name |
| [SecretDef.xml](../../XML/Language/English/XML/SecretDef.xml) | 50 | text、title |
| [SettlementDef.xml](../../XML/Language/English/XML/SettlementDef.xml) | 1 | description、name |
| [ShopDef.xml](../../XML/Language/English/XML/ShopDef.xml) | 9 | name |
| [SkillDef.xml](../../XML/Language/English/XML/SkillDef.xml) | 55 | name |
| [ToolDef.xml](../../XML/Language/English/XML/ToolDef.xml) | 71 | appearance、description、name |
| [TraitDef.xml](../../XML/Language/English/XML/TraitDef.xml) | 78 | desc、effectDesc、name |
| [TrapDef.xml](../../XML/Language/English/XML/TrapDef.xml) | 7 | info、name |
| [UniqueToolDef.xml](../../XML/Language/English/XML/UniqueToolDef.xml) | 101 | ancientOrigin、fallOrigin、name、siteOrigin |
| [WeaponDef.xml](../../XML/Language/English/XML/WeaponDef.xml) | 21 | name |
| [WorkbenchDef.xml](../../XML/Language/English/XML/WorkbenchDef.xml) | 5 | name |

## UIとログの翻訳キー

日本語 5,382件、英語 2,502件。英語にないキーは日本語の値を用いる。

| Keysのファイル | 日本語 | 英語 | 日本語だけ | 英語だけ |
| --- | ---: | ---: | ---: | ---: |
| Altars.xml | [3件](../../XML/Language/Japanese/Keys/Altars.xml) | [3件](../../XML/Language/English/Keys/Altars.xml) | 0 | 0 |
| ArcPage.xml | [86件](../../XML/Language/Japanese/Keys/ArcPage.xml) | [86件](../../XML/Language/English/Keys/ArcPage.xml) | 0 | 0 |
| Artifacts.xml | [13件](../../XML/Language/Japanese/Keys/Artifacts.xml) | [13件](../../XML/Language/English/Keys/Artifacts.xml) | 0 | 0 |
| BattleLog.xml | [64件](../../XML/Language/Japanese/Keys/BattleLog.xml) | [64件](../../XML/Language/English/Keys/BattleLog.xml) | 0 | 0 |
| BeastSpecies.xml | [13件](../../XML/Language/Japanese/Keys/BeastSpecies.xml) | [13件](../../XML/Language/English/Keys/BeastSpecies.xml) | 0 | 0 |
| Beds.xml | [3件](../../XML/Language/Japanese/Keys/Beds.xml) | [3件](../../XML/Language/English/Keys/Beds.xml) | 0 | 0 |
| Bestiary.xml | [8件](../../XML/Language/Japanese/Keys/Bestiary.xml) | [8件](../../XML/Language/English/Keys/Bestiary.xml) | 0 | 0 |
| Blind.xml | [3件](../../XML/Language/Japanese/Keys/Blind.xml) | [3件](../../XML/Language/English/Keys/Blind.xml) | 0 | 0 |
| BossRequests.xml | [4件](../../XML/Language/Japanese/Keys/BossRequests.xml) | [4件](../../XML/Language/English/Keys/BossRequests.xml) | 0 | 0 |
| Bosses.xml | [8件](../../XML/Language/Japanese/Keys/Bosses.xml) | [8件](../../XML/Language/English/Keys/Bosses.xml) | 0 | 0 |
| Calendar.xml | [4件](../../XML/Language/Japanese/Keys/Calendar.xml) | [4件](../../XML/Language/English/Keys/Calendar.xml) | 0 | 0 |
| Caravan.xml | [1件](../../XML/Language/Japanese/Keys/Caravan.xml) | [1件](../../XML/Language/English/Keys/Caravan.xml) | 0 | 0 |
| Charm.xml | [6件](../../XML/Language/Japanese/Keys/Charm.xml) | [6件](../../XML/Language/English/Keys/Charm.xml) | 0 | 0 |
| CombatExtensions.xml | [6件](../../XML/Language/Japanese/Keys/CombatExtensions.xml) | [6件](../../XML/Language/English/Keys/CombatExtensions.xml) | 0 | 0 |
| CombatRatings.xml | [12件](../../XML/Language/Japanese/Keys/CombatRatings.xml) | [12件](../../XML/Language/English/Keys/CombatRatings.xml) | 0 | 0 |
| CompareList.xml | [41件](../../XML/Language/Japanese/Keys/CompareList.xml) | [41件](../../XML/Language/English/Keys/CompareList.xml) | 0 | 0 |
| Content.xml | [33件](../../XML/Language/Japanese/Keys/Content.xml) | [33件](../../XML/Language/English/Keys/Content.xml) | 0 | 0 |
| CoreLog.xml | [470件](../../XML/Language/Japanese/Keys/CoreLog.xml) | [72件](../../XML/Language/English/Keys/CoreLog.xml) | 398 | 0 |
| CoreText.xml | [492件](../../XML/Language/Japanese/Keys/CoreText.xml) | [112件](../../XML/Language/English/Keys/CoreText.xml) | 380 | 0 |
| CoreUI.xml | [1896件](../../XML/Language/Japanese/Keys/CoreUI.xml) | [779件](../../XML/Language/English/Keys/CoreUI.xml) | 1118 | 1 |
| Corpses.xml | [3件](../../XML/Language/Japanese/Keys/Corpses.xml) | [3件](../../XML/Language/English/Keys/Corpses.xml) | 0 | 0 |
| Creations.xml | [16件](../../XML/Language/Japanese/Keys/Creations.xml) | [16件](../../XML/Language/English/Keys/Creations.xml) | 0 | 0 |
| CreatureNames.xml | [2件](../../XML/Language/Japanese/Keys/CreatureNames.xml) | [22件](../../XML/Language/English/Keys/CreatureNames.xml) | 0 | 20 |
| CursedGear.xml | [7件](../../XML/Language/Japanese/Keys/CursedGear.xml) | [7件](../../XML/Language/English/Keys/CursedGear.xml) | 0 | 0 |
| DailyTools.xml | [43件](../../XML/Language/Japanese/Keys/DailyTools.xml) | [43件](../../XML/Language/English/Keys/DailyTools.xml) | 0 | 0 |
| DataTerms.xml | [119件](../../XML/Language/Japanese/Keys/DataTerms.xml) | [119件](../../XML/Language/English/Keys/DataTerms.xml) | 0 | 0 |
| Dip.xml | [17件](../../XML/Language/Japanese/Keys/Dip.xml) | [20件](../../XML/Language/English/Keys/Dip.xml) | 0 | 3 |
| DoorState.xml | [12件](../../XML/Language/Japanese/Keys/DoorState.xml) | [12件](../../XML/Language/English/Keys/DoorState.xml) | 0 | 0 |
| Ecology.xml | [8件](../../XML/Language/Japanese/Keys/Ecology.xml) | [8件](../../XML/Language/English/Keys/Ecology.xml) | 0 | 0 |
| Eggs.xml | [4件](../../XML/Language/Japanese/Keys/Eggs.xml) | [4件](../../XML/Language/English/Keys/Eggs.xml) | 0 | 0 |
| ErrandRecord.xml | [4件](../../XML/Language/Japanese/Keys/ErrandRecord.xml) | [4件](../../XML/Language/English/Keys/ErrandRecord.xml) | 0 | 0 |
| EternalTools.xml | [12件](../../XML/Language/Japanese/Keys/EternalTools.xml) | [12件](../../XML/Language/English/Keys/EternalTools.xml) | 0 | 0 |
| Extensions.xml | [6件](../../XML/Language/Japanese/Keys/Extensions.xml) | [6件](../../XML/Language/English/Keys/Extensions.xml) | 0 | 0 |
| Faiths.xml | [35件](../../XML/Language/Japanese/Keys/Faiths.xml) | [35件](../../XML/Language/English/Keys/Faiths.xml) | 0 | 0 |
| Fatigue.xml | [5件](../../XML/Language/Japanese/Keys/Fatigue.xml) | [7件](../../XML/Language/English/Keys/Fatigue.xml) | 0 | 2 |
| Fields.xml | [10件](../../XML/Language/Japanese/Keys/Fields.xml) | [10件](../../XML/Language/English/Keys/Fields.xml) | 0 | 0 |
| Fishing.xml | [18件](../../XML/Language/Japanese/Keys/Fishing.xml) | [18件](../../XML/Language/English/Keys/Fishing.xml) | 0 | 0 |
| FlasiaCycle.xml | [8件](../../XML/Language/Japanese/Keys/FlasiaCycle.xml) | [8件](../../XML/Language/English/Keys/FlasiaCycle.xml) | 0 | 0 |
| FlasiaLeads.xml | [10件](../../XML/Language/Japanese/Keys/FlasiaLeads.xml) | [10件](../../XML/Language/English/Keys/FlasiaLeads.xml) | 0 | 0 |
| FlasiaRequests.xml | [9件](../../XML/Language/Japanese/Keys/FlasiaRequests.xml) | [9件](../../XML/Language/English/Keys/FlasiaRequests.xml) | 0 | 0 |
| FlasiaStructures.xml | [3件](../../XML/Language/Japanese/Keys/FlasiaStructures.xml) | [3件](../../XML/Language/English/Keys/FlasiaStructures.xml) | 0 | 0 |
| FormulaSummary.xml | [1件](../../XML/Language/Japanese/Keys/FormulaSummary.xml) | [1件](../../XML/Language/English/Keys/FormulaSummary.xml) | 0 | 0 |
| Freshness.xml | [8件](../../XML/Language/Japanese/Keys/Freshness.xml) | [8件](../../XML/Language/English/Keys/Freshness.xml) | 0 | 0 |
| GearComparison.xml | [6件](../../XML/Language/Japanese/Keys/GearComparison.xml) | [6件](../../XML/Language/English/Keys/GearComparison.xml) | 0 | 0 |
| GearPrefixes.xml | [24件](../../XML/Language/Japanese/Keys/GearPrefixes.xml) | [24件](../../XML/Language/English/Keys/GearPrefixes.xml) | 0 | 0 |
| Generation.xml | [21件](../../XML/Language/Japanese/Keys/Generation.xml) | [21件](../../XML/Language/English/Keys/Generation.xml) | 0 | 0 |
| Gold.xml | [9件](../../XML/Language/Japanese/Keys/Gold.xml) | [9件](../../XML/Language/English/Keys/Gold.xml) | 0 | 0 |
| GossipKnowledge.xml | [8件](../../XML/Language/Japanese/Keys/GossipKnowledge.xml) | [8件](../../XML/Language/English/Keys/GossipKnowledge.xml) | 0 | 0 |
| Ground.xml | [13件](../../XML/Language/Japanese/Keys/Ground.xml) | [13件](../../XML/Language/English/Keys/Ground.xml) | 0 | 0 |
| Hallucination.xml | [5件](../../XML/Language/Japanese/Keys/Hallucination.xml) | [5件](../../XML/Language/English/Keys/Hallucination.xml) | 0 | 0 |
| Harvest.xml | [2件](../../XML/Language/Japanese/Keys/Harvest.xml) | [2件](../../XML/Language/English/Keys/Harvest.xml) | 0 | 0 |
| HitSpells.xml | [4件](../../XML/Language/Japanese/Keys/HitSpells.xml) | [4件](../../XML/Language/English/Keys/HitSpells.xml) | 0 | 0 |
| Infusion.xml | [8件](../../XML/Language/Japanese/Keys/Infusion.xml) | [8件](../../XML/Language/English/Keys/Infusion.xml) | 0 | 0 |
| Interaction.xml | [7件](../../XML/Language/Japanese/Keys/Interaction.xml) | [22件](../../XML/Language/English/Keys/Interaction.xml) | 0 | 15 |
| ItemGuard.xml | [1件](../../XML/Language/Japanese/Keys/ItemGuard.xml) | [1件](../../XML/Language/English/Keys/ItemGuard.xml) | 0 | 0 |
| ItemNames.xml | [26件](../../XML/Language/Japanese/Keys/ItemNames.xml) | [26件](../../XML/Language/English/Keys/ItemNames.xml) | 0 | 0 |
| ItemNavigation.xml | [2件](../../XML/Language/Japanese/Keys/ItemNavigation.xml) | [2件](../../XML/Language/English/Keys/ItemNavigation.xml) | 0 | 0 |
| ItemPages.xml | [76件](../../XML/Language/Japanese/Keys/ItemPages.xml) | [101件](../../XML/Language/English/Keys/ItemPages.xml) | 0 | 25 |
| Journals.xml | [33件](../../XML/Language/Japanese/Keys/Journals.xml) | [33件](../../XML/Language/English/Keys/Journals.xml) | 0 | 0 |
| Journey.xml | [9件](../../XML/Language/Japanese/Keys/Journey.xml) | [9件](../../XML/Language/English/Keys/Journey.xml) | 0 | 0 |
| Lava.xml | [2件](../../XML/Language/Japanese/Keys/Lava.xml) | [2件](../../XML/Language/English/Keys/Lava.xml) | 0 | 0 |
| ListLayout.xml | [45件](../../XML/Language/Japanese/Keys/ListLayout.xml) | [45件](../../XML/Language/English/Keys/ListLayout.xml) | 0 | 0 |
| LocationRumors.xml | [8件](../../XML/Language/Japanese/Keys/LocationRumors.xml) | [12件](../../XML/Language/English/Keys/LocationRumors.xml) | 0 | 4 |
| MartialCombat.xml | [36件](../../XML/Language/Japanese/Keys/MartialCombat.xml) | [36件](../../XML/Language/English/Keys/MartialCombat.xml) | 0 | 0 |
| MartialHistory.xml | [8件](../../XML/Language/Japanese/Keys/MartialHistory.xml) | [8件](../../XML/Language/English/Keys/MartialHistory.xml) | 0 | 0 |
| MartialManuals.xml | [7件](../../XML/Language/Japanese/Keys/MartialManuals.xml) | [7件](../../XML/Language/English/Keys/MartialManuals.xml) | 0 | 0 |
| Menus.xml | [13件](../../XML/Language/Japanese/Keys/Menus.xml) | [13件](../../XML/Language/English/Keys/Menus.xml) | 0 | 0 |
| Miasma.xml | [2件](../../XML/Language/Japanese/Keys/Miasma.xml) | [2件](../../XML/Language/English/Keys/Miasma.xml) | 0 | 0 |
| ModRuntime.xml | [4件](../../XML/Language/Japanese/Keys/ModRuntime.xml) | [4件](../../XML/Language/English/Keys/ModRuntime.xml) | 0 | 0 |
| Mods.xml | [38件](../../XML/Language/Japanese/Keys/Mods.xml) | [38件](../../XML/Language/English/Keys/Mods.xml) | 0 | 0 |
| MountainDens.xml | [4件](../../XML/Language/Japanese/Keys/MountainDens.xml) | [4件](../../XML/Language/English/Keys/MountainDens.xml) | 0 | 0 |
| NewSystems.xml | [41件](../../XML/Language/Japanese/Keys/NewSystems.xml) | [83件](../../XML/Language/English/Keys/NewSystems.xml) | 0 | 42 |
| Palisade.xml | [10件](../../XML/Language/Japanese/Keys/Palisade.xml) | [10件](../../XML/Language/English/Keys/Palisade.xml) | 0 | 0 |
| PlantKnowledge.xml | [8件](../../XML/Language/Japanese/Keys/PlantKnowledge.xml) | [8件](../../XML/Language/English/Keys/PlantKnowledge.xml) | 0 | 0 |
| PotionMixing.xml | [5件](../../XML/Language/Japanese/Keys/PotionMixing.xml) | [5件](../../XML/Language/English/Keys/PotionMixing.xml) | 0 | 0 |
| PrimitiveResidents.xml | [8件](../../XML/Language/Japanese/Keys/PrimitiveResidents.xml) | [8件](../../XML/Language/English/Keys/PrimitiveResidents.xml) | 0 | 0 |
| Prompts.xml | [11件](../../XML/Language/Japanese/Keys/Prompts.xml) | [11件](../../XML/Language/English/Keys/Prompts.xml) | 0 | 0 |
| Recall.xml | [13件](../../XML/Language/Japanese/Keys/Recall.xml) | [13件](../../XML/Language/English/Keys/Recall.xml) | 0 | 0 |
| Rest.xml | [8件](../../XML/Language/Japanese/Keys/Rest.xml) | [14件](../../XML/Language/English/Keys/Rest.xml) | 0 | 6 |
| RetireSuccession.xml | [4件](../../XML/Language/Japanese/Keys/RetireSuccession.xml) | [4件](../../XML/Language/English/Keys/RetireSuccession.xml) | 0 | 0 |
| RuntimeText.xml | [1109件](../../XML/Language/Japanese/Keys/RuntimeText.xml) | — | 1109 | 0 |
| Services.xml | [11件](../../XML/Language/Japanese/Keys/Services.xml) | [11件](../../XML/Language/English/Keys/Services.xml) | 0 | 0 |
| ShopHours.xml | [2件](../../XML/Language/Japanese/Keys/ShopHours.xml) | [2件](../../XML/Language/English/Keys/ShopHours.xml) | 0 | 0 |
| ShopProfiles.xml | [1件](../../XML/Language/Japanese/Keys/ShopProfiles.xml) | [1件](../../XML/Language/English/Keys/ShopProfiles.xml) | 0 | 0 |
| SmithRepair.xml | [11件](../../XML/Language/Japanese/Keys/SmithRepair.xml) | [12件](../../XML/Language/English/Keys/SmithRepair.xml) | 0 | 1 |
| SquareSelection.xml | [5件](../../XML/Language/Japanese/Keys/SquareSelection.xml) | [5件](../../XML/Language/English/Keys/SquareSelection.xml) | 0 | 0 |
| StationTheft.xml | [2件](../../XML/Language/Japanese/Keys/StationTheft.xml) | [2件](../../XML/Language/English/Keys/StationTheft.xml) | 0 | 0 |
| Stats.xml | [6件](../../XML/Language/Japanese/Keys/Stats.xml) | [6件](../../XML/Language/English/Keys/Stats.xml) | 0 | 0 |
| Storeys.xml | [17件](../../XML/Language/Japanese/Keys/Storeys.xml) | [17件](../../XML/Language/English/Keys/Storeys.xml) | 0 | 0 |
| Strongholds.xml | [2件](../../XML/Language/Japanese/Keys/Strongholds.xml) | [2件](../../XML/Language/English/Keys/Strongholds.xml) | 0 | 0 |
| Survey.xml | [14件](../../XML/Language/Japanese/Keys/Survey.xml) | [14件](../../XML/Language/English/Keys/Survey.xml) | 0 | 0 |
| Targeting.xml | [11件](../../XML/Language/Japanese/Keys/Targeting.xml) | [11件](../../XML/Language/English/Keys/Targeting.xml) | 0 | 0 |
| Tempering.xml | [1件](../../XML/Language/Japanese/Keys/Tempering.xml) | [1件](../../XML/Language/English/Keys/Tempering.xml) | 0 | 0 |
| Theft.xml | [20件](../../XML/Language/Japanese/Keys/Theft.xml) | [20件](../../XML/Language/English/Keys/Theft.xml) | 0 | 0 |
| TownTalk.xml | [9件](../../XML/Language/Japanese/Keys/TownTalk.xml) | [10件](../../XML/Language/English/Keys/TownTalk.xml) | 0 | 1 |
| TrapMechanisms.xml | [11件](../../XML/Language/Japanese/Keys/TrapMechanisms.xml) | [11件](../../XML/Language/English/Keys/TrapMechanisms.xml) | 0 | 0 |
| TravelRequests.xml | [16件](../../XML/Language/Japanese/Keys/TravelRequests.xml) | [16件](../../XML/Language/English/Keys/TravelRequests.xml) | 0 | 0 |
| TreeCity.xml | [2件](../../XML/Language/Japanese/Keys/TreeCity.xml) | [2件](../../XML/Language/English/Keys/TreeCity.xml) | 0 | 0 |
| TreeFurniture.xml | [31件](../../XML/Language/Japanese/Keys/TreeFurniture.xml) | [31件](../../XML/Language/English/Keys/TreeFurniture.xml) | 0 | 0 |
| WaterExposure.xml | [4件](../../XML/Language/Japanese/Keys/WaterExposure.xml) | [4件](../../XML/Language/English/Keys/WaterExposure.xml) | 0 | 0 |
| WeaponCoating.xml | [12件](../../XML/Language/Japanese/Keys/WeaponCoating.xml) | [13件](../../XML/Language/English/Keys/WeaponCoating.xml) | 0 | 1 |
| Wildfire.xml | [6件](../../XML/Language/Japanese/Keys/Wildfire.xml) | [6件](../../XML/Language/English/Keys/Wildfire.xml) | 0 | 0 |
| Workstations.xml | [8件](../../XML/Language/Japanese/Keys/Workstations.xml) | [8件](../../XML/Language/English/Keys/Workstations.xml) | 0 | 0 |
| WorldExtensions.xml | [4件](../../XML/Language/Japanese/Keys/WorldExtensions.xml) | [4件](../../XML/Language/English/Keys/WorldExtensions.xml) | 0 | 0 |
| WorldSecrets.xml | [6件](../../XML/Language/Japanese/Keys/WorldSecrets.xml) | [10件](../../XML/Language/English/Keys/WorldSecrets.xml) | 0 | 4 |
| Wounds.xml | [6件](../../XML/Language/Japanese/Keys/Wounds.xml) | [6件](../../XML/Language/English/Keys/Wounds.xml) | 0 | 0 |
