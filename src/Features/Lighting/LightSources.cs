namespace Resanagia;

public partial class Item
{
    // Measured in world turns. Durability tracks damage, independently of fuel.
    public int FuelSpent;
}

internal static class LightSources
{
    internal static bool Lantern(Item item) => item.Kind == Kind.Tool &&
        ItemDefinitions.Behavior(item) is Item_Expedition { IsLantern: true };

    internal static bool IsSource(Item item) => item.WonderId.Length == 0
        ? item.Kind == Kind.Torch || Lantern(item) : Wonders.EternalLamp(item);

    const int TankMeasures = 5;
    internal static int Capacity(Item item) => Math.Max(1, item.Power) * (Lantern(item) ? TankMeasures : 1);
    internal static int Remaining(Item item) => Math.Max(0, Capacity(item) - item.FuelSpent);
    internal static Item? Equipped(Actor actor) => actor.OtherGear.GetValueOrDefault(WearSlot.LightSource);

    internal static int Radius(Actor actor)
    {
        if (Equipped(actor) is not { Durability: > 0 } lamp || Markets.Unpaid(lamp)) return 0;
        if (Wonders.EternalLamp(lamp)) return Wonders.LightRadius(lamp);
        return Remaining(lamp) > 0 ? 12 : 0;
    }

    internal static string Description(Item item) => Wonders.EternalLamp(item)
        ? Wonders.DescribeEternal(item)
        : Remaining(item) == 0 ? Loc.T("Light.Empty")
        : Loc.T("Light.Duration", Remaining(item), Capacity(item));

    internal static void Tick(Game game, Actor wearer)
    {
        if (Equipped(wearer) is not { Durability: > 0 } lamp || Markets.Unpaid(lamp) ||
            Wonders.EternalLamp(lamp) || Remaining(lamp) == 0) return;
        lamp.FuelSpent++;
        if (Remaining(lamp) > 0) return;
        bool refillable = Lantern(lamp);
        if (!refillable)
        {
            Gear.Set(wearer, WearSlot.LightSource, null);
            ModHooks.Equipment(game, wearer, lamp, WearSlot.LightSource, false);
        }
        if (wearer == game.Player)
            game.Log(Loc.T(refillable ? "Light.OutOfOil" : "Light.BurnedOut", lamp.Label));
    }

    // One flask fills one of five measures. Prefer the lamp in use.
    internal static bool Refuel(Actor actor)
    {
        static bool NeedsOil(Item? item) => item is { Durability: > 0, FuelSpent: > 0 } &&
            Lantern(item) && !Markets.Unpaid(item) && !Wonders.EternalLamp(item);
        var lamp = Equipped(actor);
        if (!NeedsOil(lamp)) lamp = actor.Bag.Where(NeedsOil).MaxBy(i => i.FuelSpent);
        if (lamp == null) return false;
        int amount = lamp.Power;
        lamp.FuelSpent = Math.Max(0, Math.Min(lamp.FuelSpent, Capacity(lamp)) - amount);
        return true;
    }
}
