using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    // Form feeds separate logical pages. Keep contextual information such as
    // a stack's mass on the overview, ahead of effects and provenance.
    string ItemText(Item item, bool carried = false, string extra = "")
    {
        return OnOverview(ItemPages(item, carried), extra);
    }

    static string OnOverview(string pages, string extra)
    {
        if (string.IsNullOrWhiteSpace(extra)) return pages;
        int split = pages.IndexOf('\f');
        return pages.Insert(split < 0 ? pages.Length : split, "\n" + extra.Trim());
    }
    void Pack(int index = 0)
    {
        var gear = Gear.Equipped(P).Select(i => (Item: i, Count: 1));
        var entries = gear.Concat(Inventory.Stacks(P.Bag)).Select((entry, j) =>
        {
            var item = entry.Item;
            string marker = P.Bag.Contains(item) ? "" : "E";
            string label = Symbol(item) + " " + item.Label + (entry.Count > 1 ? $"  ×{entry.Count}" : "");
            string note = !P.Bag.Contains(item) ? Gear.SlotLabel(P, item) : "";
            if (item.Kind == Kind.Arrow && P.QuiverId == item.Id) note += Loc.T("UI.Commands.Pack.03");
            if (entry.Count > 1) note += Loc.T("UI.Commands.Pack.04", Inventory.Kg(entry.Count * item.Weight));
            return new Row(label + ItemSuffix(item), ItemText(item, true, note), () => ItemMenu(item, j), Hue(item), ItemOnly: true, Section: Ui("Pack"), Marker: marker,
                SortItem: item, SortCount: entry.Count, CompareGear: true);
        });
        Open(Ui("Bag") + "  " + Loc.T("ListUI.Money", Society.StackCount(P), Inventory.Kg(Society.LoadGrams(P)), Sim.Speed(P), P.Gold, Inventory.Limit, Inventory.Kg(Sim.FreeLoad)),
            entries, null, index);
    }
    void ItemMenu(Item i, int index)
    {
        bool useOnly = index == FromUseList;
        if (useOnly && (!P.Bag.Contains(i) || !UsableItem(i, true))) { UseItems(); return; }
        if (Markets.Unpaid(i)) { ReturnMerchandise(i, index); return; }
        var actions = new List<Row>();
        string details = ItemText(i, true);
        if (ReadingKind(i.Kind))
        {
            if (Readable(i))
                actions.Add(new(Loc.T(Journals.IsPage(i) ? "Page.Open" : "UI.UseItems.UseVerb.01"), details,
                    () => ReadItem(i, () => ItemMenu(i, index)), Aqua));
        }
        else if (Gear.CanWear(i)) AddEquipActions(actions, i, index);
        else if (Wonders.IsUrn(i))
            actions.Add(new(Loc.T(i.NameKnown ? "Artifact.Choose" : "UI.Commands.ItemMenu.01"), details,
                () => ConfirmUnidentified(i, () => AlchemyUrn(i, index), ResumeItemMenu()), i.NameKnown ? Gold : Paper));
        else if (i.Kind == Kind.Wand) WandChargeAction(i, index, actions);
        else if (Wonders.IsArtifact(i))
        {
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.01"), details, () => TryItem(i, () => Society.Use(g, i))));
        }
        else if (Journals.IsPage(i))
            actions.Add(new(Loc.T("Page.Open"), details, () => JournalMenu(i, () => ItemMenu(i, index)), Aqua));
        else if (i.Identified && i.Rarity != Rarity.Unique && ItemDefinitions.Behavior(i) is Item_Expedition { IsRope: true })
            RopeActions(i, actions, details);
        else if (ItemDefinitions.Behavior(i) is Item_Expedition { Dressing: true })
            actions.Add(new(Loc.T("Tend.Action"), details, () => TendPart(i, () => ItemMenu(i, index))));
        else if (ItemDefinitions.Behavior(i) is Item_Usable)
            actions.Add(new(UseVerb(i.Kind) ?? Loc.T("UI.Commands.ItemMenu.01"), details, () => TryItem(i, () => Society.Use(g, i))));
        else if (i.Kind == Kind.Container)
        {
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.02"), details, () => OpenContainer(i, () => ItemMenu(i, index))));
            if (Sharing.Owned(g, i)) actions.Add(SharingRow(i.Shared, () => Sharing.Toggle(g, i)));
        }
        else if (!i.Identified)
        {
            // Target pickers and healing previews would reveal the effect.
            // Let the simulation choose the target just as for automatic use.
            if (UseVerb(i.Kind) is { } verb)
                actions.Add(new(verb, details, () => TryItem(i, () => Society.Use(g, i))));
        }
        else if (i.Kind == Kind.Potion && i.Formula is { Spell: false } coating && Effect_Enhance.Targeted(coating))
            actions.Add(new(Loc.T("Infusion.Coat"), details, () => Infuse(coating, i, () => ItemMenu(i, index)), Aqua));
        else if (i.Kind == Kind.Seed)
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.04"), details, () => ItemSubmenu(() => PlantSeedMenu(i)), Moss));
        else if (i.Kind == Kind.Arrow)
            actions.Add(new(Loc.T("UI.FieldTools.AddArrowOptions.01"), details, () => ReadyArrows(i), Aqua));
        else if (Smithing.IsBench(i) || TreeFurniture.Of(i) != null)
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.05"), details, () => Act(() => Workstations.Place(g, i, P.X, P.Y)), Gold));
        else if (i.Kind == Kind.Resource)
        {
            if (Discipline.Contents(g, i) is { } liquid)
                actions.Add(new(Loc.T("UI.Commands.ItemMenu.07"), OnOverview(details, Flora.Amount(liquid.Effect, liquid.Power)),
                    () => Act(() => Discipline.Drink(g, i)), Aqua));
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.08"), details, () => ItemSubmenu(CraftMenu), Gold));
        }
        else if (Fishing.IsTackle(i) && !i.Spoiled)
            actions.Add(new(Loc.T("Action.Angle"), details, () => ItemSubmenu(() => FishingMenu(i)), Aqua));
        else if (Mining.IsTool(i)) actions.Add(new(Loc.T("UI.Commands.ItemMenu.09"), details, StartDig, Gold));
        else if (Restoration.IsProsthesis(i)) ProsthesisActions(i, actions, details);
        else if (Cooking.Knife(i))
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.10"), details, Cooking.ReadyKnife(i) ?
                () => KnifeMenu(i, ResumeItemMenu()) : null, Cooking.ReadyKnife(i) ? Coral : Dim));
        else if (i.Kind == Kind.Corpse)
        {
            if (!i.Spoiled && i.Serving != null) ButcherAction(i, actions);
        }
        else if (i.Kind is Kind.Tool or Kind.Ingredient)
        {
            if (!i.Spoiled) actions.Add(new(Loc.T("UI.Commands.ItemMenu.11"), details, () => ItemSubmenu(CookingMenu), Gold));
        }
        else if (i.Kind == Kind.Sign) SignActions(i, actions);
        else if (i.Kind == Kind.Cage) actions.Add(new(Loc.T("UI.Commands.ItemMenu.05"), details, () => Act(() => Society.Drop(g, i)), Gold));
        else if (i.Kind is not (Kind.Blood or Kind.Material or Kind.Gold) && i.Effect != "Blank")
            actions.Add(new(UseVerb(i.Kind) ?? Loc.T("UI.Commands.ItemMenu.01"), details,
                () => UseWithRisk(i, () => ItemMenu(i, index)), Hue(i)));
        if (i.Identified && Society.Shatters(i) && Society.Throwable(i))
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.13"), details, () => AimPotion(i, index), Aqua));
        if (useOnly)
        {
            if (actions.Count == 1 && ItemDefinitions.Behavior(i) is Item_Expedition { IsRope: true } && actions[0].Choose is { } lower)
            {
                lower();
                return;
            }
            Open(i.Label, actions, () => UseItems(i));
            return;
        }
        if (PlantKnowledge.NeedsAppraisal(g, i))
        {
            if (KnowsSpell("identify"))
            {
                int cost = Talents.Cost(P, "identify");
                int loss = Mana.VitalCost(g, P, cost);
                bool ready = CanCast("identify");
                string warning = loss > 0 && ready ? CastWarning(cost) + "\n\n" : "";
                actions.Add(new(Loc.T("UI.Commands.ItemMenu.18", StockLabel("identify"), CastPrice(cost)), StockNotes("identify") + warning + details,
                    !ready ? null : () => ConfirmCastCost("identify", () => Act(() => Society.Identify(g, i, true)), ResumeItemMenu()),
                    !ready ? Dim : loss == 0 ? Paper : Coral));
            }
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.19"), details, () => Act(() => Society.Identify(g, i, false))));
        }
        if (i.Identified && !Wonders.InfiniteWand(i) && i.Formula is { } research &&
            !research.Id.StartsWith("fixed-", StringComparison.Ordinal))
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.20"), ResearchNotes(research), () => ResearchLine(research, () => ItemMenu(i, index)), Aqua));
        if (i.Identified && i.Rarity == Rarity.Unique)
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.21"), details,
                () => RegisterItem(i), Aqua));
        if (P.Bag.Contains(i) && CanDrop(i))
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.23"), details,
                () => DropItem(i, ResumeItemMenu()), i.Kind == Kind.Gold ? Gold : Dim));
        if (i.Origin.Length > 0)
            actions.Add(new(Loc.T("UI.Commands.ItemMenu.24"), details,
                () => History(itemId: i.Id, cancel: () => ItemMenu(i, index)), Gold));
        Open(i.Label, actions, () => Pack(index));
    }
}
