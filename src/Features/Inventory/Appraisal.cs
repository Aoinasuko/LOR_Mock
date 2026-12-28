namespace Resanagia;

public static partial class Society
{
    internal static bool Reveal(Game g, Item item)
    {
        item.Identified = true;
        PlantKnowledge.Learn(g, item, appraisal: true);
        ItemKnowledge.Learn(g, item);
        if (item.Rarity == Rarity.Unique) Archive(g, item);
        g.Log(Loc.T("Log.SocietyEquipment.Reveal.01", item.Label), LogTone.Notice);
        return true;
    }

    public static bool Identify(Game g, Item item, bool magic)
    {
        Actor p = g.Player;
        if ((!p.Bag.Contains(item) && !Equipped(p).Contains(item)) || Markets.Unpaid(item)) return false;
        if (!PlantKnowledge.NeedsAppraisal(g, item)) return Fail(g, Loc.T("Log.SocietyEquipment.Identify.01"));
        if (magic)
        {
            if (!p.Skills.Contains("identify")) return Fail(g, Loc.T("Log.SocietyEquipment.Identify.02"));
            return Discipline.Spell(g, "identify") is { } spell &&
                Arcana.CastAt(g, p, spell, p.X, p.Y, appraisal: item);
        }
        else
        {
            if (!g.Actors.Any(a => a.Alive && a.Role == Role.Merchant && !a.Hostile && a.Sleep <= 0 && !a.Unconscious && !Justice.Refuses(g, a)
                && !Doors.ShopClosed(g, a) && a.Distance(p) <= 1)) return Fail(g, Loc.T("Log.SocietyEquipment.Identify.04"));
            if (p.Gold < 8) return Fail(g, Loc.T("Log.SocietyEquipment.Identify.05"));
            p.Gold -= 8;
        }
        return Reveal(g, item);
    }
}
