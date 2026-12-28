namespace Resanagia;

public static partial class Society
{
    static void Archive(Game g, Item item)
    {
        if (g.Rumors.Find(r => r.ItemId == item.Id) is not { } rumor) return;
        rumor.Obsolete = true;
        rumor.Detail = item.Origin;
        if (item.Identified) rumor.Level = 3;
    }

    internal static bool CanReachGround(Game g, int x, int y, int z)
    {
        var p = g.Player;
        if (p.Distance(x, y, z) > 1 || !g.Inside(x, y, z) || g.At(x, y, z).ClosedDoor) return false;
        return x == p.X || y == p.Y || !g.At(x, p.Y, z).Opaque || !g.At(p.X, y, z).Opaque;
    }

    internal static IEnumerable<Item> GroundStack(Game g, Item item) =>
        Inventory.StackOf(g.Ground.Where(i => i.X == item.X && i.Y == item.Y && i.Z == item.Z), item);

    public static bool Pickup(Game g, Item item) =>
        Pickup(g, item, item.Kind == Kind.Gold && !Markets.Unpaid(item) ? item.Coins : 1);

    internal static bool Pickup(Game g, Item item, int amount)
    {
        Actor p = g.Player;
        if (amount <= 0 || p.Distance(item.X, item.Y, item.Z) != 0 || !g.Ground.Contains(item)) return false;
        if (Detention.Locked(g, item)) return Fail(g, Loc.T("Log.SocietyEquipment.Pickup.01"));
        if (Markets.Unpaid(item) && !g.Actors.Any(a => a.Id == item.ShopId))
            return Fail(g, Loc.T("UI.Containers.GroundActions.08"));
        if (item.Kind == Kind.Gold && !Markets.Unpaid(item))
        {
            if (!Coinage.Move(g, g.Ground, p.Bag, item, amount, Coinage.Matching(p.Bag, item))) return false;
            g.Log(Loc.T("Log.SocietyEquipment.Pickup.03", Loc.T("Gold.Amount", amount)));
            return true;
        }
        // Select and validate the entire batch before changing ownership or logging.
        Item[] batch = amount == 1 ? [item] : GroundStack(g, item).Take(amount).ToArray();
        if (batch.Length != amount) return false;
        if (!CanCarry(p, batch)) return Fail(g, Inventory.Full);
        if (amount == 1) g.Ground.Remove(item);
        else g.Ground.RemoveAll(batch.ToHashSet().Contains);
        foreach (var taken in batch)
        {
            ItemKnowledge.Track(g, taken);
            p.ReceiveItem(taken);
            if (Markets.Unpaid(taken)) continue;
            if (Smithing.IsBench(taken) || TreeFurniture.Of(taken) != null) BaseKnowledge.Learn(p, taken);
            taken.ShopMade = false; // Claimed before a raid ended, even if later dropped in the shop.
            if (taken.Rarity == Rarity.Unique) Archive(g, taken);
        }
        g.Log(Loc.T(Markets.Unpaid(item) ? "Log.SocietyEquipment.Pickup.02" : "Log.SocietyEquipment.Pickup.03",
            amount == 1 ? item.Label : $"{item.Label} ×{amount}"));
        return true;
    }

    public static bool Drop(Game g, Item item, int? coins = null) =>
        DropAmount(g, item, item.Kind == Kind.Gold ? coins ?? item.Coins : 1, byStack: false);

    internal static bool DropAmount(Game g, Item item, int amount, bool byStack = true)
    {
        Actor p = g.Player;
        if (amount <= 0 || !p.Bag.Contains(item)) return false;
        if (item.Kind == Kind.Blood) return Fail(g, Loc.T("Log.SocietyEquipment.Drop.01"));
        if (Markets.Unpaid(item)) return !byStack && Markets.Return(g, item);
        if (item.Kind == Kind.Gold)
        {
            if (!Coinage.Move(g, p.Bag, g.Ground, item, amount, Coinage.Matching(g.Ground, item, p))) return false;
            g.Log(Loc.T("Log.SocietyEquipment.Drop.02", Loc.T("Gold.Amount", amount)));
            return true;
        }
        // Dropping an exact item (e.g. from a mod) keeps its identity. A stack
        // selection can leave the readied bundle in the quiver until last.
        IEnumerable<Item> stack = byStack ? Inventory.StackOf(p.Bag, item) : [item];
        if (byStack && item.Kind == Kind.Arrow) stack = stack.OrderBy(i => i.Id == p.QuiverId);
        var batch = stack.Take(amount).ToArray();
        if (batch.Length != amount) return false;
        foreach (var dropped in batch)
        {
            p.Bag.Remove(dropped);
            Put(g, dropped, p.X, p.Y, p.Z);
        }
        g.Log(Loc.T("Log.SocietyEquipment.Drop.02", amount == 1 ? item.Label : $"{item.Label} ×{amount}"));
        return true;
    }
}
