namespace Resanagia;

public static partial class Society
{
    public static bool Use(Game g, Item item) => Use(g, item, null);

    internal static bool Use(Game g, Item item, Item? appraisal)
    {
        Actor p = g.Player;
        if (!p.Alive || p.Unconscious || !p.Bag.Contains(item)) return false;
        if (Markets.Unpaid(item)) return Fail(g, Loc.T("Log.SocietyEquipment.Use.01"));
        if (!TryUse(g, p, item, appraisal)) return false;
        ItemKnowledge.Learn(g, item);
        if (ModHooks.Active) ModHooks.Used(g, p, item);
        return true;
    }

    static bool TryUse(Game g, Actor p, Item item, Item? appraisal)
    {
        if (Journals.IsPage(item)) return Journals.Read(g, item);
        if (item.WonderId.Length > 0) return Wonders.Use(g, item);
        if (item.Effect == "Blank") return Fail(g, Loc.T("Log.SocietyEquipment.TryUse.01"));
        if (ItemDefinitions.Behavior(item) is Item_Usable handler)
            return ModHooks.Use(g, p, item, handler);
        switch (item.Kind)
        {
            case Kind.Wand when item.Formula is { Spell: true } bound:
                return Arcana.Cast(g, p, Arcana.Nearest(g, bound), bound, item);
            case Kind.Scroll when item.Effect == Recall.Spell:
                return Fail(g, Loc.T("Recall.Select"));
            case Kind.Scroll when item.Effect == Wands.ChargeSpell:
                return p.Bag.Find(Wands.NeedsCharge) is { } wand ? Wands.Recharge(g, p, wand, item) :
                    Fail(g, item.Identified ? Loc.T("Log.SocietyEquipment.TryUse.02") : NoScrollTarget);
            case Kind.Weapon:
            case Kind.Armor:
                return Equip(g, item);
            case Kind.Food:
                if (p.Hunger >= 100) return Fail(g, Loc.T("Log.SocietyEquipment.TryUse.03"));
                p.Bag.Remove(item);
                Nutrition.Eat(g, p, item, source: p);
                break;
            case Kind.Potion:
                if (PotionMixing.Failed(item)) { g.Log(Loc.T("Mix.Inert")); break; }
                bool coating = item.Formula is { Spell: false } dose && Effect_Enhance.Targeted(dose);
                if (coating && Effect_Enhance.Resolve(p, item) == null) return Fail(g, Loc.T("Infusion.Empty"));
                p.Bag.Remove(item);
                g.Log(Loc.T(coating ? "Infusion.Coated" : "Log.SocietyEquipment.TryUse.04", item.Label));
                Sim.Drink(g, item, p);
                return true;
            case Kind.Manual:
                return MartialArts.Read(g, item);
            case Kind.Book:
                return Reading.Read(g, item);
            case Kind.Scroll:
                if (item.Formula is { Spell: true } spell)
                    return Arcana.CastAt(g, p, spell, p.X, p.Y, item, appraisal: appraisal);
                if (item.Effect is not ("light" or "ward" or "heal") || !Invoke(g, item.Effect, item.EffectivePower, true)) return false;
                break;
            default: return Fail(g, Describe(item));
        }
        p.Bag.Remove(item);
        return true;
    }
}
