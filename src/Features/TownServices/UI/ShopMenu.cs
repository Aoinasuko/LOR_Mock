using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Shop(Actor a, bool selling = false)
    {
        string tribute = a.CaravanId != 0 ? "" : g.Site(a.SiteId)?.Tribute ?? "";
        var funds = tribute.Length == 0 ? $"{P.Gold} G" : Loc.T("UI.Commands.Shop.01", tribute, P.Bag.Count(i => i.Name == tribute));
        Open($"{a.DisplayName(g)}    /    {(selling ? Loc.T("UI.Commands.Shop.02") : tribute == "" ? Loc.T("UI.Commands.Shop.03") : Loc.T("UI.Commands.Shop.04"))}    /    {funds}", (selling ? P.Bag : a.Bag).Where(i => i.Kind != Kind.Gold).Select(i =>
            new Row(i.Label + ItemSuffix(i) + "    " + (selling ? SaleLabel(a, i) : Society.Cost(g, a, i)), ItemText(i),
                () => Act(() => selling ? Society.Sell(g, a, i) : Society.Buy(g, a, i)), Hue(i), ItemOnly: true,
                SortItem: i, SortPrice: selling ? Society.Sale(i) : Society.QuotedPrice(g, a, i), CompareGear: true)), () => Meet(a), 0,
            tribute == "" ? Loc.T("UI.Commands.Shop.05") : Loc.T("UI.Commands.Shop.06"), tribute == "" ? () => Shop(a, !selling) : null);
    }
    IEnumerable<Item> Appraisable() => P.Bag.Concat(Gear.Equipped(P)).Where(i => !Markets.Unpaid(i) && PlantKnowledge.NeedsAppraisal(g, i));

    void Identify(bool magic, Action cancel)
    {
        Open(magic ? Loc.T("UI.Commands.Identify.01", CastPrice(Talents.Cost(P, "identify"))) : Loc.T("UI.Commands.Identify.02"), Appraisable().Select(i =>
            CarriedItem(i, () => Act(() => Society.Identify(g, i, magic)))), cancel);
    }
}
