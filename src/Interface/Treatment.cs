using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void ThrowMenu() => SupplyMenu(true);
    void TendMenu() => SupplyMenu(false);
    void SupplyMenu(bool throwing)
    {
        var entries = new List<Row>();
        foreach (var (item, count) in Inventory.Stacks(P.Bag.Where(throwing ? Society.Throwable : Society.CanTend)))
        {
            string label = $"{Symbol(item)} {item.Label}" + (count > 1 ? $"  ×{count}" : "") + ItemSuffix(item);
            void Select()
            {
                if (throwing) AimSpell(Society.Missile(g, item), item, ThrowMenu);
                else TendPart(item, TendMenu);
            }
            entries.Add(new(label, ItemText(item, true), Select, Hue(item), ItemOnly: true, SortItem: item, SortCount: count));
        }
        if (entries.Count == 0) entries.Add(new(Loc.T("Supply.Empty"), "", null, Dim, Placeholder: true));
        Open(Loc.T(throwing ? "Throw.Action" : "Tend.Action"), entries);
    }

    void SelectPart(Actor target, Action<int> select, Action cancel, Item? remedy = null)
    {
        var parts = Enumerable.Range(0, target.Hp.Length).Where(i => remedy == null ? !AnatomyRules.Missing(target, i) : Society.CanTreatPart(g, remedy, i))
            .OrderBy(i => (double)target.Hp[i] / Math.Max(1, target.MaxHp[i]));
        Open(Loc.T("Tend.Part"), parts.Select(i =>
            new Row($"{Loc.Label(Sim.BodyPart(target, i))}   HP {target.Hp[i]}/{target.MaxHp[i]}",
                AnatomyRules.Detail(target, i), () => select(i), PartColor(target, i))), cancel);
    }
    void TendPart(Item item, Action cancel) =>
        SelectPart(P, slot => ConfirmUnidentified(item, () => Act(() => Society.Tend(g, item, slot)), cancel), cancel, item);
}
