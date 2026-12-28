namespace Resanagia;

// Register before loading DLLs. Keep the two item groups in their original
// positions so registration and validation errors remain deterministic.
internal static class CoreComponents
{
    static Type[] Events => [typeof(KeepFresh)];
    static Type[] Items => [typeof(Item_Torch), typeof(Item_Hoe)];
    static Type[] Structures => [typeof(Structure_Mountain)];
    static Type[] Faiths => [typeof(Faith_Strife), typeof(Faith_Magic), typeof(Faith_Skill), typeof(Faith_Harvest)];
    static Type[] Requests => [typeof(Request_Courier), typeof(Request_Expedition), typeof(Request_Flasia)];
    static Type[] Tools => [typeof(Item_Expedition), typeof(Item_TreeFurniture), typeof(Item_TreeCoal)];
    static Type[] Effects =>
    [
        typeof(Effect_RestoreParts), typeof(Effect_Enhance), typeof(Effect_Charm),
        typeof(Effect_Hallucination), typeof(Effect_Blind), typeof(Effect_Miasma)
    ];
    static Type[] Actions => [typeof(EnemySkill_CatsEye), typeof(EnemySkill_ShatterHex), typeof(EnemySkill_StealGold)];
    static Type[] Traits => [typeof(Trait_IsFairy)];

    internal static IReadOnlyList<Type> Registered { get; } =
    [
        .. Events, .. Items, .. Structures, .. Faiths, .. Requests,
        .. Tools, .. Effects, .. Actions, .. Traits
    ];
}
