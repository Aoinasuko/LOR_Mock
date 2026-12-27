namespace Resanagia;

public partial class Game
{
    public int LastShopMinute = -1;
    public HashSet<int> PendingShopLocks = [];
}

internal static partial class Doors
{
    internal static bool AfterHours(Game g) => ShopProfiles.All.All(s => s.IsClosed(g.Minute));
    internal static bool ShopClosed(Game g, Actor merchant) =>
        Markets.Fixed(merchant) && ShopProfiles.For(g, merchant).IsClosed(g.Minute);

    internal static void RegisterShop(Game g, Actor owner)
    {
        if (owner.Shop is not { DoorX: >= 0 } shop) return;
        var tile = g.At(shop.DoorX, shop.DoorY, shop.Z);
        tile.DoorShopId = owner.Id;
        tile.DoorOpen = true;
        tile.DoorLocked = false;
        if (ShopClosed(g, owner)) g.PendingShopLocks.Add(owner.Id);
    }

    internal static void TransferShop(Game g, Actor owner, int successor)
    {
        if (owner.Shop is not { DoorX: >= 0 } shop) return;
        g.PendingShopLocks.Remove(owner.Id);
        var tile = g.At(shop.DoorX, shop.DoorY, shop.Z);
        if (tile.DoorShopId != owner.Id) return;
        tile.DoorShopId = successor;
        if (successor == 0) tile.DoorLocked = false;
        else if (!tile.DoorLocked) RequestLock(g, tile);
    }

    internal static void RequestLock(Game g, Tile tile, Actor? opener = null)
    {
        if (tile.DoorShopId == 0 || g.Actors.Find(a => a.Id == tile.DoorShopId) is not { } owner || !ShopClosed(g, owner)) return;
        g.PendingShopLocks.Add(tile.DoorShopId);
        // Opening a door costs an NPC one action. Allow its next movement attempt.
        if (opener != null && opener != g.Player && owner.Shop is { } shop)
            shop.DoorHoldUntil = Math.Max(shop.DoorHoldUntil, g.Turn + 1 + 99 / Sim.Speed(opener));
    }

    static void SetShopDoor(Game g, Actor owner, bool close, HashSet<long>? occupied = null)
    {
        if (owner.Shop is not { DoorX: >= 0 } shop || !owner.Alive) return;
        int x = shop.DoorX, y = shop.DoorY, z = shop.Z;
        var tile = g.At(x, y, z);
        if (tile.Terrain != Terrain.Door || tile.DoorShopId != owner.Id) return;
        if (close && (shop.DoorHoldUntil > g.Turn && tile.DoorOpen || g.Player.Distance(x, y, z) == 0 ||
            tile.DoorOpen && g.Player.Distance(x, y, z) == 1 && Markets.InsideShop(g, owner) ||
            (occupied?.Contains(Game.Index(x, y, z)) ?? g.Occupant(x, y, z) != null)))
        {
            g.PendingShopLocks.Add(owner.Id);
            return;
        }
        tile.DoorLocked = close;
        tile.DoorOpen = !close;
    }

    internal static void StoreHours(Game g)
    {
        // Revisit only stores whose opening hours have changed. A shop whose
        // threshold is blocked stays pending even while a different shop opens.
        int previous = g.LastShopMinute;
        g.LastShopMinute = g.Minute;
        if (ShopProfiles.HoursChanged(previous, g.Minute))
        {
            HashSet<long>? occupied = null;
            foreach (var owner in g.Actors)
            {
                if (!Markets.Fixed(owner) || owner.Shop is not { DoorX: >= 0 }) continue;
                var shop = ShopProfiles.For(g, owner);
                bool close = shop.IsClosed(g.Minute);
                if (previous >= 0 && shop.IsClosed(previous) == close && !g.PendingShopLocks.Contains(owner.Id)) continue;
                if (close) occupied ??= g.Actors.Where(a => a.Alive).Select(a => Game.Index(a.X, a.Y, a.Z)).ToHashSet();
                g.PendingShopLocks.Remove(owner.Id);
                SetShopDoor(g, owner, close, occupied);
            }
        }
        else if (g.PendingShopLocks.Count != 0)
        {
            foreach (int id in g.PendingShopLocks.ToArray())
            {
                g.PendingShopLocks.Remove(id);
                if (g.Actors.Find(a => a.Id == id) is { } owner) SetShopDoor(g, owner, ShopClosed(g, owner));
            }
        }
    }
}
