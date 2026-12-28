using System.Xml.Linq;

namespace Resanagia;

// Reusable tools, consumables and limited-use kits share the normal item
// behavior path, including payment, item knowledge and OnItemUsed.
public sealed class Item_Expedition : Item_Usable
{
    enum Action
    {
        Lantern, Rope, Tinderbox, Compass, Spyglass, Bandage, Splint, Whetstone, SewingKit, Waterskin,
        Bedroll, Handbell, AirBladder, SmellingSalts, LampOil, CharcoalTablets, HandLens, TrailChalk,
        HandWarmer, BaitNet
    }

    Action use;
    public override void Configure(XElement definition)
    {
        if (definition.Name != "Tool") throw definition.Error(Loc.Text("Runtime.ExpeditionTools.Configure.01"));
        var settings = definition.Element("ModSettings") ?? throw definition.Error(Loc.Text("Runtime.ExpeditionTools.Configure.02"));
        settings.Only("use");
        use = settings.Choice<Action>("use");
    }

    internal bool IsLantern => use == Action.Lantern;
    internal bool Dressing => use is Action.Bandage or Action.Splint;
    internal bool Bandage => use == Action.Bandage;
    internal bool IsRope => use == Action.Rope;
    internal int Strength(Item item) => use switch
    {
        Action.Spyglass => Math.Min(10, item.EffectivePower),
        Action.Bedroll => Math.Min(24, item.EffectivePower),
        Action.BaitNet => Math.Min(20, item.EffectivePower),
        _ => item.EffectivePower
    };

    internal int Wear => use switch
    {
        Action.Whetstone or Action.SewingKit or Action.Tinderbox or Action.BaitNet => 20,
        Action.TrailChalk => 10,
        _ => 0
    };

    static bool Owned(Item i, Action action) => i.Kind == Kind.Tool && i.Rarity != Rarity.Unique &&
        i.Identified && !Markets.Unpaid(i) && ItemDefinitions.Behavior(i) is Item_Expedition tool && tool.use == action;

    internal static bool HasBedroll(Game g, Actor a) => a == g.Player &&
        Dry(g.At(a.X, a.Y, a.Z)) && a.Bag.Any(i => Owned(i, Action.Bedroll) && i.Durability > 0);

    internal static bool LampOil(Item item) => Owned(item, Action.LampOil) && item.Durability > 0;
    internal static bool Waterskin(Item item) => Owned(item, Action.Waterskin) && item.Durability > 0;

    internal static bool DrinkWater(Game game, Item item)
    {
        if (!Waterskin(item)) return false;
        item.DrinkingWater = true;
        try { return Society.Use(game, item); }
        finally { item.DrinkingWater = false; }
    }

    internal static bool Dry(Tile tile) => tile.Walkable && tile.Terrain is not
        (Terrain.Sea or Terrain.Water or Terrain.Oasis or Terrain.Lava);

    public override UseResult OnUse(Game game, Actor user, Item item)
    {
        if (user != game.Player || item.Rarity == Rarity.Unique || Sim.Immobilized(user)) return UseResult.Cancel;
        var tile = game.At(user.X, user.Y, user.Z);
        int power = Strength(item);

        UseResult Cannot(string key = "Daily.Unneeded")
        {
            game.Log(Loc.T(key));
            return UseResult.Cancel;
        }
        UseResult Used(string key)
        {
            game.Log(Loc.T(key, item.Label));
            return UseResult.Consume;
        }

        switch (use)
        {
            case Action.Rope:
                return Sim.DescendRope(game, item) ? UseResult.Consume : UseResult.Cancel;
            case Action.Lantern:
                return Society.Equip(game, item) ? UseResult.Keep : UseResult.Cancel;
            case Action.LampOil:
                if (!LightSources.Refuel(user)) return Cannot("Daily.NoLamp");
                game.Log(Loc.T("Daily.Refuel"));
                return UseResult.Consume;
            case Action.Tinderbox:
                if (!Cooking.Light(game, power)) return UseResult.Cancel;
                break;
            case Action.Compass:
                if (user.Z != 0) return Cannot("Daily.Surface");
                var town = game.Sites.Where(s => s.IsTown && s.Id != tile.SiteId &&
                    (s.Discovered || game.ChartedAt(s.X, s.Y))).MinBy(s => user.Distance(s.X, s.Y));
                if (town == null) return Cannot("Daily.NoTown");
                game.Log(Loc.T("Daily.Bearing", town.Name, Game.BearingFrom(user.X, user.Y, town.X, town.Y)));
                break;
            case Action.Spyglass:
                if (game.Minute is < 360 or >= 1080 || user.Z < 0 || user.Z == 0 && tile.Height < 6 ||
                    AnatomyRules.Sight(user) <= 1 || !Dry(tile)) return Cannot("Daily.NoView");
                int before = game.ChartedCount;
                game.ChartSurroundings(power);
                int added = game.ChartedCount - before;
                game.Log(added == 0 ? Loc.T("Daily.ChartKnown") : Loc.T("Daily.Chart", added));
                break;
            case Action.TrailChalk:
                if (user.Z != 0 || !Dry(tile)) return Cannot("Daily.Surface");
                game.MarkX = user.X;
                game.MarkY = user.Y;
                game.MarkName = Loc.T("Daily.MarkName");
                game.MarkGuided = false;
                game.Log(Loc.T("Daily.Mark"));
                break;
            case Action.HandLens:
                return Traps.Search(game, power) ? UseResult.Keep : UseResult.Cancel;
            case Action.Bandage:
            case Action.Splint:
                if (!Sim.DressWound(game, user, use == Action.Splint, power)) return Cannot("Daily.NoWound");
                return UseResult.Consume;
            case Action.Whetstone:
            case Action.SewingKit:
                var worn = Society.Equipped(user).Where(i => !Markets.Unpaid(i) && i.Durability < 100 &&
                    (use == Action.Whetstone ? i.Kind == Kind.Weapon :
                        i.Kind == Kind.Armor && MaterialDefinitions.Of(i)?.Group is "cloth" or "hide"))
                    .MinBy(i => i.Durability);
                if (worn == null) return Cannot("Daily.NoWear");
                worn.Durability = Math.Min(100, worn.Durability + power);
                Stats.Refresh(user);
                game.Log(Loc.T("Daily.Repaired", worn.Label, worn.Durability));
                break;
            case Action.Waterskin:
                if (!item.DrinkingWater && user.Burning == 0) return Cannot();
                if (!item.DrinkingWater) Sim.Extinguish(game, user);
                if (item.DrinkingWater)
                {
                    game.Log(Loc.T("Drink.Skin"));
                    return UseResult.Consume;
                }
                return Used("Daily.Splash");
            case Action.HandWarmer:
                if (user.WetTurns <= 0) return Cannot();
                StatusDefinitions.Wet.Shorten(game, user, power);
                return Used("Daily.Warm");
            case Action.CharcoalTablets:
                if (user.Poison + user.NervePoison + user.HiddenPoison <= 0) return Cannot();
                Sim.Detox(game, user, power);
                return Used("Daily.Charcoal");
            case Action.SmellingSalts:
                if (user.Drowsy + user.Dizziness <= 0) return Cannot();
                user.Drowsy = Math.Max(0, user.Drowsy - power);
                user.Dizziness = Math.Max(0, user.Dizziness - power);
                return Used("Daily.Salts");
            case Action.AirBladder:
                int breath = Talents.Breath(user);
                if (!tile.Aquatic || user.Air >= breath) return Cannot();
                user.Air = Math.Min(breath, user.Air + power);
                return Used("Daily.Air");
            case Action.Bedroll:
                if (!Dry(tile)) return Cannot("Daily.Wet");
                Sim.Sleep(game, power);
                break;
            case Action.Handbell:
                foreach (var a in game.Actors)
                    if (a.Alive && a.Distance(user) <= power && a.Sleep > 0) StatusDefinitions.Wake(game, a);
                game.Log(Loc.T("Daily.Ring"));
                break;
            case Action.BaitNet:
                if (!Sim.NearFishingSpot(game, user))
                    return Cannot("Daily.NoFish");
                var bait = ItemDefinitions.All["fishingBait"];
                if (!Society.CanCarry(user, [bait.Create(0, bait.Materials.Single())],
                    item.Enhancement == 0 && item.Durability <= Wear ? [item] : null)) return Cannot("Daily.Full");
                int caught = power;
                for (int i = 0; i < caught; i++) user.ReceiveItem(ItemDefinitions.Supply(game, bait.Id));
                game.Log(Loc.T("Daily.Bait", caught));
                break;
            default: return UseResult.Cancel;
        }
        ItemGuard.Damage(game, user, item, Wear);
        return item.Durability == 0 ? UseResult.Consume : UseResult.Keep;
    }
}
