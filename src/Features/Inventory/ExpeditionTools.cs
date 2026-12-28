namespace Resanagia;

public partial class Item
{
    internal bool DrinkingWater;
}

public static partial class Sim
{
    internal static bool NearFishingSpot(Game g, Actor a) =>
        Steps.Any(d => Fishing.Spot(g, a.X + d.X, a.Y + d.Y) != null);

    internal static bool DressWound(Game g, Actor a, bool splint, int amount)
    {
        if (!splint && a.CareSlot >= 0 && (a.OpenStumps & 1UL << a.CareSlot) != 0)
        {
            Regenerate(a, a.CareSlot, 1);
            g.Log(Loc.T("Daily.Treat", Loc.Label(BodyPart(a, a.CareSlot))));
            return true;
        }
        var injury = a.Wounds.Where(w => (a.CareSlot < 0 || w.Slot == a.CareSlot) && !w.Permanent && !AnatomyRules.Missing(a, w.Slot) &&
            (splint ? w.Slot is >= 2 and <= 5 : w.Id is "Cut" or "Puncture" || w.Bleeding)).MaxBy(w => w.Loss);
        if (injury == null) return false;
        injury.Staunched = true;
        int old = a.Hp[injury.Slot];
        Treat(a, injury.Slot, amount, natural: true, injury);
        int restored = a.Hp[injury.Slot] - old;
        if (restored <= 0) return false;
        g.Log(Loc.T(splint ? "Daily.Splint" : "Daily.Treat", Loc.Label(BodyPart(a, injury.Slot))));
        return true;
    }
}
