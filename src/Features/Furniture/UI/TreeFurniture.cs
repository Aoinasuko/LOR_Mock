using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void TreeFurnitureOptions(Furnishing f, Item_TreeFurniture crown)
    {
        var item = f.StationItem!;
        var use = crown.Use;
        var entries = new List<Row>();
        if (item.FurnitureReady > g.Turn)
            entries.Add(new(Loc.T("Crown.Wait", item.FurnitureReady - g.Turn), f.Description, null, Dim));
        else if (item.FurnitureProduct is { } product)
            entries.Add(new(Loc.T("Crown.Ready", product.Label), ItemText(product), () => Act(() => TreeFurniture.Use(g, f)), Gold));
        else if (TreeFurniture.Production(use))
        {
            string action = Loc.T("Crown.Action." + use);
            var materials = P.Bag.Where(i => TreeFurniture.Suitable(use, i));
            foreach (var (input, count) in Inventory.Stacks(materials))
                entries.Add(new($"{action}    {input.Label}" + (count > 1 ? $" ×{count}" : ""),
                    f.Description + "\n" + ItemText(input), () => Act(() => TreeFurniture.Use(g, f, input)), Hue(input),
                    SortItem: input, SortCount: count));
            if (entries.Count == 0) entries.Add(new(Loc.T("Crown.Empty"), f.Description, null, Dim));
        }
        else if (use != TreeUse.Dummy)
        {
            Action? choose = use switch
            {
                TreeUse.Bed => () => RestOptions(),
                TreeUse.Hearth or TreeUse.Grill => CookingMenu,
                TreeUse.Lamp => null,
                _ => () => Act(() => TreeFurniture.Use(g, f))
            };
            entries.Add(new(Loc.T("Crown.Action." + use), f.Description, choose, choose != null ? Moss : Dim));
        }
        if (f.ShopOwnerId == 0) entries.Add(RecoverStation(f));
        else entries.Add(new(Loc.T("Theft.Name"), Loc.T("Theft.Help"),
            () => TheftMenu(() => TreeFurnitureOptions(f, crown), focus: f), Coral));
        Open($"{f.Glyph}   {f.Name}    /    {Bearing(f.X, f.Y)}", entries, () => BuildAt(f.X, f.Y));
    }
}
