using System.Globalization;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Resanagia;

public partial class Item
{
    // Keep the production deadline with the object, including during transport.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public long FurnitureReady;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Item? FurnitureProduct;
}

internal enum TreeUse { Counter, Seat, Herb, Bed, Lamp, Scope, Nectar, Dummy, Chime, Aging, Hearth, Grill, Ration, Well, Kiln }

public sealed class Item_TreeFurniture : Item_Behavior
{
    internal TreeUse Use { get; private set; }
    internal BuildingPlan Plan { get; private set; } = null!;
    internal string Description { get; private set; } = "";

    public override void Configure(XElement definition)
    {
        if (definition.Name != "Tool" || definition.Element("ModSettings") is not { } settings)
            throw definition.Error("樹上家具には Tool と ModSettings が必要です。");
        settings.Only("use", "glyph", "color", "light", "turns");
        Use = settings.Choice<TreeUse>("use");
        string rgb = settings.Required("color");
        if (rgb.Length != 6 || !int.TryParse(rgb, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int color))
            throw settings.Error("color に6桁のRGBを指定してください。");
        var kind = Use == TreeUse.Bed ? BuildingKind.Bed : BuildingKind.Ornament;
        Plan = new(Id, Loc.Xml("Items", Id, "name", definition.Required("name")), kind,
            settings.Glyph(), color, [], 0, [], [], definition.Number("power", 1, 99), settings.IntOr("turns", 0, 0, 34560))
            { Light = settings.IntOr("light", 0, 0, 24) };
        Description = Loc.Xml("Items", Id, "effect", definition.Required("effect"));
    }
}

public sealed class Item_TreeCoal : Item_Usable
{
    public override UseResult OnUse(Game game, Actor user, Item item) =>
        user == game.Player && item.Rarity != Rarity.Unique && !Sim.Immobilized(user) &&
        Cooking.Light(game, item.EffectivePower) ? UseResult.Consume : UseResult.Cancel;
}

internal static class TreeFurniture
{
    internal static Item_TreeFurniture? Of(Item? item) =>
        item?.Kind == Kind.Tool ? ItemDefinitions.Behavior(item) as Item_TreeFurniture : null;

    // Allocate the first display piece after ordinary world generation. Its ID
    // must not shift the IDs used for subsequent merchants, families or spawns.
    internal static void InitialStock(Game g)
    {
        foreach (var merchant in g.Actors.Where(Markets.Fixed)) Deliver(g, merchant);
    }

    internal static void Deliver(Game g, Actor merchant)
    {
        if (merchant is not { Alive: true, Detained: false, Facility: Facility.Market, HomeZ: 0, Shop.Z: 0 } ||
            !Markets.Fixed(merchant) || g.Site(merchant.SiteId) is not { TreeCity: true, IsTown: true } ||
            g.At(merchant.HomeX, merchant.HomeY) is not { Facility: Facility.Market, StockProfile: null } ||
            Markets.Stock(g, merchant).Any(i => i.ShopMade && Of(i) != null)) return;
        var selection = ItemDefinitions.All.Values
            .Where(d => d.Behavior is Item_TreeFurniture { Use: not TreeUse.Counter })
            .Select(d => d.Id).Order(StringComparer.Ordinal).ToArray();
        if (selection.Length == 0) return;
        var random = ModApi.RandomFor(g, "Core.TreeFurniture.Stock", merchant.Id, Markets.Date(g));
        var item = ItemDefinitions.Supply(g, selection[random.Next(selection.Length)]);
        item.ShopMade = true;
        Markets.Display(g, merchant, item);
    }

    internal static bool Place(Game g, Site city, int x, int y, int z, string id)
    {
        x += city.X;
        y += city.Y;
        if (ItemDefinitions.All.GetValueOrDefault(id)?.Behavior is not Item_TreeFurniture ||
            !g.Inside(x, y, z) || g.At(x, y, z) is not { Terrain: Terrain.Floor, Up: false, Down: false, Lift: false,
                BoardId: 0, ShelfId: 0, Pillar: null, FaithAltar: null, Flood: null } tile || tile.SiteId != city.Id ||
            Heritage.At(g, x, y, z) != null || Construction.At(g, x, y, z) != null ||
            g.Ground.Any(i => i.X == x && i.Y == y && i.Z == z)) return false;
        // IDs are world-wide. The city owns these fixtures even before the first merchant arrives.
        Workstations.Install(g, ItemDefinitions.Supply(g, id), x, y, z, 0, city.Id);
        return true;
    }

    internal static bool Nearby(Game g, Actor a, bool grill = false)
    {
        if (g.Furnishings.Count == 0) return false;
        for (int y = a.Y - 1; y <= a.Y + 1; y++)
            for (int x = a.X - 1; x <= a.X + 1; x++)
            {
                var use = Of(Construction.At(g, x, y, a.Z)?.StationItem)?.Use;
                if (use == TreeUse.Hearth || grill && use == TreeUse.Grill) return true;
            }
        return false;
    }

    internal static bool Production(TreeUse use) => use is TreeUse.Aging or TreeUse.Nectar or TreeUse.Ration or TreeUse.Kiln;

    internal static IEnumerable<Furnishing> Wells(Game g)
    {
        var p = g.Player;
        for (int y = p.Y - 1; y <= p.Y + 1; y++)
            for (int x = p.X - 1; x <= p.X + 1; x++)
                if (Construction.At(g, x, y, p.Z) is { } f && Of(f.StationItem)?.Use == TreeUse.Well &&
                    Sim.CanSee(g, x, y, p.Z)) yield return f;
    }

    internal static bool Suitable(TreeUse use, Item item)
    {
        if (Markets.Unpaid(item) || item.Rarity == Rarity.Unique || !item.Identified || item.Spoiled ||
            item.Egg != null || item.Contents.Count > 0) return false;
        if (use == TreeUse.Kiln) return item.Kind == Kind.Resource && item.BaseId == "stock-" + item.MaterialId &&
            MaterialDefinitions.Of(item)?.Group == "wood";
        if (Cooking.Food(item) is not { } food) return false;
        return use switch
        {
            TreeUse.Nectar => food.Type is "木の実" or "野菜",
            TreeUse.Aging => food.Type is "肉" or "魚",
            TreeUse.Ration => food.Type is "パン" or "野菜" or "木の実" or "卵",
            _ => false
        };
    }

    static Item Prepare(Game g, TreeUse use, Item input, int power)
    {
        if (use == TreeUse.Kiln) return ItemDefinitions.Supply(g, "crownCoal");
        var food = Cooking.Food(input)!;
        string name = Loc.T("Crown.Product." + use, input.Label);
        var doses = food.Doses;
        if (use == TreeUse.Nectar)
            doses = [.. doses ?? [], new(Essence.Mana, power)];
        var plants = PlantKnowledge.Species(input).ToArray();
        return ItemKnowledge.Track(g, new Item
        {
            Id = g.Id(), Name = name, Appearance = name, Identified = true, Kind = Kind.Food,
            BaseId = "kitchen-" + use, Recipe = input.Label, Year = g.Year,
            Power = Math.Min(100, input.Power + power), Price = input.Price + 5,
            Weight = Math.Max(1, input.Weight * 2 / 3), Material = input.Material, MaterialId = input.MaterialId,
            PlantIngredients = plants.Length > 0 ? plants : null,
            Serving = food with { Type = "料理", Raw = false, Doses = doses,
                Nutrition = Cooking.Values(Nutrition.Of(input).Select(n => n with { Xp = Math.Min(100, n.Xp + 4) })) }
        });
    }

    internal static bool Use(Game g, Furnishing f, Item? input = null, bool drink = false)
    {
        var p = g.Player;
        if (f.StationItem is not { Durability: > 0 } item || Of(item) is not { } furniture ||
            !p.Alive || p.Distance(f.X, f.Y, f.Z) > 1 || Construction.At(g, f.X, f.Y, f.Z) != f ||
            item.FurnitureReady > g.Turn) return false;
        int power = f.Plan.Power;
        var use = furniture.Use;
        if (drink && use != TreeUse.Well || input != null && !Production(use)) return false;
        if (use == TreeUse.Seat && p.Rest == Actor.MaxRest ||
            use == TreeUse.Herb && p.Poison == 0 && p.HiddenPoison == 0 && p.NervePoison == 0 ||
            use == TreeUse.Chime && p.Protection >= power * 4)
        {
            g.Log(Loc.T("Daily.Unneeded"));
            return false;
        }
        if (Production(use))
        {
            if (item.FurnitureProduct is { } product)
            {
                if (input != null) return false;
                if (!Society.CanCarry(p, [product])) { g.Log(Inventory.Full); return false; }
                item.FurnitureProduct = null;
                p.ReceiveItem(ItemKnowledge.Track(g, product));
                Talents.Train(g, p, use == TreeUse.Kiln ? Talent.道具製作 : Talent.料理);
                g.Log(Loc.T("Crown.Take", product.Label));
                return true;
            }
            if (input == null || !p.Bag.Contains(input) || !Suitable(use, input)) return false;
            var result = Prepare(g, use, input, power);
            result.Stolen = input.Stolen;
            p.Bag.Remove(input);
            item.FurnitureProduct = result;
            item.FurnitureReady = g.Turn + f.Plan.Interval;
            g.Log(Loc.T("Crown.Begin", input.Label, f.Name));
            return true;
        }
        switch (use)
        {
            case TreeUse.Counter:
                var owner = g.Actors.Find(a => a.Alive && Markets.Fixed(a) && Markets.InsideShop(g, a, f.X, f.Y, f.Z));
                if (owner != null) return Society.PayAtCounter(g, owner, f.X, f.Y, f.Z);
                g.Log(Loc.T("Crown.Unstaffed"));
                return false;
            case TreeUse.Seat:
                p.Rest += power;
                g.Log(Loc.T("Crown.Rest"));
                break;
            case TreeUse.Dummy:
                if (p.Weapon is { Durability: > 0 } weapon) Society.Practice(g, p, weapon);
                else Talents.Train(g, p, Talent.格闘);
                g.Log(Loc.T("Crown.Practice"));
                break;
            case TreeUse.Scope:
                if (AnatomyRules.Sight(p) <= 1 || p.Z < 0) { g.Log(Loc.T("Daily.NoView")); return false; }
                int before = g.ChartedCount;
                g.ChartSurroundings(Math.Min(10, power + p.Z / 2));
                g.Log(before == g.ChartedCount ? Loc.T("Daily.ChartKnown") : Loc.T("Daily.Chart", g.ChartedCount - before));
                break;
            case TreeUse.Well:
                if (!drink && p.Burning > 0) Sim.Extinguish(g, p);
                if (Sim.ThermalStress(g, p).Heat > 0) p.Exposure = Math.Max(0, p.Exposure - power);
                g.Log(Loc.T(drink ? "Crown.Drink" : "Crown.Water"));
                break;
            case TreeUse.Herb:
                Flora.Apply(g, p, Essence.Antidote, power);
                break;
            case TreeUse.Chime:
                Flora.Apply(g, p, Essence.Ward, power);
                break;
            default: return false;
        }
        item.FurnitureReady = g.Turn + f.Plan.Interval;
        return true;
    }
}
