namespace Resanagia;

internal static partial class Wonders
{
    internal static bool InfiniteWand(Item item) => item.Kind == Kind.Wand && Of(item)?.Tool?.Source == "InfiniteWand";
    internal static bool EternalLamp(Item item) => Of(item)?.Tool?.Source is "EternalTorch" or "EternalLantern";

    internal static bool UseEternal(Game g, Item item) =>
        InfiniteWand(item) && item.Formula is { Spell: true } spell &&
            Arcana.Cast(g, g.Player, Arcana.Nearest(g, spell), spell, item);

    internal static string DescribeEternal(Item item)
    {
        if (InfiniteWand(item) && item.Formula is { } spell) return Wands.Describe(item, spell);
        return Loc.T(Of(item)?.Tool?.Source == "EternalTorch" ? "Eternal.Sun" : "Eternal.Moon", LightRadius(item));
    }

    internal static int LightRadius(Item item) => Of(item)?.Tool?.Source switch
    {
        "EternalLantern" => Math.Min(20, 16 + item.Enhancement),
        "EternalTorch" => Math.Min(20, 12 + item.Enhancement),
        _ => 0
    };
}
