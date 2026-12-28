namespace Resanagia;

internal static class EnchantDisplay
{
    internal static string Unit(string target) =>
        target is SpellAmplification.Target or "Luck" or "Reflection" ? "%" : "";

    internal static bool Flag(GearEffect e) =>
        e.Kind == AffixKind.Immunity || e is { Kind: AffixKind.Bonus, Target: "Levitation" };

    internal static string Total(Item item, AffixKind kind, string target, string label, int total)
    {
        var value = $"{label} {total:+0;-0;0}{Unit(target)}";
        var innate = MaterialDefinitions.Of(item)?.Innate;
        if (innate == null || innate.Kind != kind || innate.Target != target) return total == 0 ? "" : value;
        return value + (total == innate.Value ? Loc.T("Battle.MaterialOnly") : Loc.T("Battle.MaterialPart", innate.Value));
    }

    internal static string Innate(GearEffect e)
    {
        string name = e is { Kind: AffixKind.Skill, Target: "Status:Intelligence" } ? Loc.T("ItemPage.Intellect") : Gear.EffectLabel(e);
        if (e.Kind == AffixKind.Resist) name = Loc.T("Gear.Resistance", name);
        if (!Flag(e)) name += $" {e.Value:+0;-0}{Unit(e.Target)}";
        return Loc.T("Battle.Innate", name);
    }
}
