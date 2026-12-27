using System.Xml.Linq;

namespace Resanagia;

public abstract class Stock_Behavior : DefinitionBehavior
{
    public virtual int Quantity(Game game, Actor merchant, string itemId, int count) => count;
}

internal static class StockRules
{
    sealed record Entry(string Id, string Item, string? Material, Rarity Grade, int Count, int Chance,
        SiteKind? Town, string? Polity, int MinYear, int MinLevel, Kind? Tech, int Stage, Stock_Behavior? Handler);
    static readonly Dictionary<ShopProfile, (Entry[] Stock, Entry[] Extras)> entries = [];

    internal static int Interval(Random rng, Actor merchant, ShopProfile shop) =>
        Math.Clamp(rng.Next(shop.MinDays, shop.MaxDays + 1) + Personality.Change(merchant, TraitEffect.Restock),
            shop.MinDays, shop.MaxDays);

    internal static void Load()
    {
        entries.Clear();
        foreach (var shop in ShopProfiles.All)
        {
            var stock = shop.Entries("StockEntries").Select(Read).ToArray();
            var extras = shop.Entries("Extras").Select(Read).ToArray();
            if (stock.Select(e => e.Id).Intersect(extras.Select(e => e.Id)).Any())
                throw shop.Source.Error(Loc.Text("Runtime.StockRules.Load.01"));
            entries.Add(shop, (stock, extras));
        }
    }

    static Entry Read(XElement e)
    {
        e.Only("id", "item", "materialID", "count", "chance", "class", "townKind", "polity",
            "minYear", "minMerchantLevel", "technologyKind", "minStage", "rarity");
        string id = e.Required("id"), item = e.Required("item");
        string? material = e.IfPresent("materialID");
        var tech = e.Optional<Kind>("technologyKind");
        var grade = e.Optional<Rarity>("rarity") ?? Rarity.Common;
        if (grade == Rarity.Unique) throw e.Error(Loc.Text("Runtime.StockRules.Read.01"));
        if (tech is not (null or Kind.Potion or Kind.Armor) || tech == null && e.Attribute("minStage") != null)
            throw e.Error(Loc.Text("Runtime.StockRules.Read.02"));
        if (!ItemDefinitions.All.TryGetValue(item, out var def) || def.Kind is Kind.Blood or Kind.Gold ||
            material != null && !def.Materials.Any(m => m.Id == material))
            throw e.Error(Loc.T("Runtime.StockRules.Read.03", id));
        return new(id, item, material, grade, e.Number("count", 1, 99), e.IntOr("chance", 100, 0, 100),
            e.Optional<SiteKind>("townKind"), e.IfPresent("polity"), e.IntOr("minYear", 0, 0, 1000000),
            e.IntOr("minMerchantLevel", 0, 0, ItemLevels.MaxLevel), tech, e.IntOr("minStage", 1, 1, 10000),
            ModHooks.Bind<Stock_Behavior>(e));
    }

    internal static void Stock(Game g, Actor merchant, int day) =>
        Supply(g, merchant, day, entries[ShopProfiles.For(g, merchant)].Stock);

    internal static void Finish(Game g, Actor merchant, int day, ShopProfile shop)
    {
        if (shop.Keep.Count != 0)
            merchant.Bag.RemoveAll(i => !shop.Keep.Contains(i.Kind) && i.Rarity != Rarity.Unique && i.DiscoveryId == 0);
        Supply(g, merchant, day, entries[shop].Extras);
    }

    static void Supply(Game g, Actor merchant, int day, Entry[] rows)
    {
        foreach (var r in rows)
        {
            if (merchant.Level < r.MinLevel || g.Year < r.MinYear ||
                r.Town != null && g.Site(merchant.SiteId)?.Kind != r.Town ||
                r.Tech != null && !g.Discoveries.Any(d => d.Product.Kind == r.Tech && d.Stage >= r.Stage &&
                    d.Learned.TryGetValue(merchant.SiteId, out int year) && year <= g.Year) ||
                r.Polity != null && r.Polity != SocietyExtensions.Polity(g, g.Site(merchant.SiteId)) || r.Chance < 100 &&
                ModApi.RandomFor(g, "Stock." + r.Id, merchant.Id, day).Next(100) >= r.Chance) continue;
            int n = r.Count;
            if (r.Handler is { } handler && ModHooks.Enabled(handler))
            {
                try { n = Math.Clamp(handler.Quantity(g, merchant, r.Item, n), 0, 99); }
                catch (Exception ex) { ModHooks.Failed(g, handler, ex); }
            }
            for (int i = 0; i < n; i++)
            {
                var product = ModApi.CreateItem(g, r.Item, r.Material);
                if (r.Grade != Rarity.Common)
                {
                    product.Rarity = r.Grade;
                    product.Price *= 1 << (int)r.Grade;
                }
                merchant.Bag.Add(product);
            }
        }
    }

    // Workshop components are registered after items. Resolve references only
    // when all bench IDs and the material-specific parts are known.
    internal static void LoadWorkshop()
    {
        foreach (var shop in ShopProfiles.All)
        {
            shop.Supplies.Clear();
            shop.Rotation.Clear();
            var fixedParts = new HashSet<WorkshopPart>();
            foreach (var row in shop.Entries("WorkshopEntries"))
            {
                row.Only("id", "benchID", "part", "count");
                bool bench = row.Attribute("benchID") != null;
                if (bench == (row.Attribute("part") != null) ||
                    !(bench ? Workshop.Benches : Workshop.Parts).TryGetValue(row.Required(bench ? "benchID" : "part"), out var part)
                    || !fixedParts.Add(part)) throw row.Error(Loc.Text("Runtime.StockRules.LoadWorkshop.01"));
                shop.Supplies.Add(new(part, row.Number("count", 1, 99)));
            }
            var groups = new HashSet<string>();
            foreach (var row in shop.Entries("Rotations"))
            {
                row.Only("id", "materialGroup", "count");
                var group = row.Required("materialGroup");
                var pool = Workshop.Parts.Values.Where(p => p.Bench != "" && p.Material.Group == group).ToArray();
                if (pool.Length == 0 || !groups.Add(group)) throw row.Error(Loc.Text("Runtime.StockRules.LoadWorkshop.02"));
                int count = row.Number("count", 1, 99);
                var choices = pool.Where(p => !fixedParts.Contains(p)).ToArray();
                if (choices.Length > 0) shop.Rotation.Add((choices, count));
            }
        }
    }
}
