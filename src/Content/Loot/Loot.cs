using System.Xml.Linq;

namespace Resanagia;

public enum LootSource { Both, Floor, Chest, Enemy }
public sealed record LootContext(LootSource Source, Site? Site, int Z, int Danger, int Level, Actor? Enemy, Actor? Killer);
public abstract class Loot_Behavior : DefinitionBehavior
{
    public virtual int Weight(Game game, LootContext context, int weight) => weight;
    public virtual void OnGenerated(Game game, LootContext context, Item item) { }
}

internal static class LootData
{
    internal sealed record Drop(string Id, LootSource Source, ItemCategories.Group? Category, ItemCategories.Entry? Item, int Weight, int Count, int Min, int Max,
        int Danger, int MaxDanger, Role? Role, string? Species, SiteKind? Location, Rarity? Grade, Loot_Behavior? Behavior);
    static readonly List<Drop> rows = [];
    internal static int ChestEvery, TradeEvery, EnemyTradeEvery, MonsterEvery, KnownEvery;
    internal static string Chest = "", Provision = "";
    static int bonus, cap;
    static int[] thresholds = [];
    static string? Optional(XElement e, string name) => e.Attribute(name) == null ? null : e.Required(name);

    internal static void Load()
    {
        ItemCategories.Load();
        var root = XmlData.Root("Loot.xml", "Loot");
        root.Only("chestEvery", "tradeEvery", "enemyTradeEvery", "monsterEvery", "knownEvery", "chest", "provision",
            "dangerBonus", "maxDanger", "thresholds");
        ChestEvery = root.Number("chestEvery", 0, 10000);
        TradeEvery = root.Number("tradeEvery", 0, 10000);
        EnemyTradeEvery = root.Number("enemyTradeEvery", 0, 10000);
        MonsterEvery = root.Number("monsterEvery", 0, 10000);
        KnownEvery = root.Number("knownEvery", 0, 10000);
        Chest = root.Required("chest");
        Provision = root.Required("provision");
        if (ItemDefinitions.All.GetValueOrDefault(Chest)?.Kind != Kind.Container ||
            ItemDefinitions.All.GetValueOrDefault(Provision)?.Kind != Kind.Food)
            throw root.Error(Loc.Text("Runtime.Loot.Load.01"));
        bonus = root.Number("dangerBonus", 0, 100);
        cap = root.Number("maxDanger", 0, 1000);
        thresholds = root.Required("thresholds").Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s, out int v) && v >= 0 ? v : throw root.Error(Loc.Text("Runtime.Loot.Load.02"))).ToArray();
        if (thresholds.Length != 4 || !thresholds.SequenceEqual(thresholds.Order()))
            throw root.Error(Loc.Text("Runtime.Loot.Load.03"));
        rows.Clear();
        foreach (var e in root.Elements())
        {
            e.Only("id", "source", "categoryID", "item", "none", "weight", "count", "minDepth", "maxDepth", "minDanger",
                "maxDanger", "role", "species", "site", "rarity", "class");
            var id = e.Required("id");
            string? categoryID = Optional(e, "categoryID"), itemID = Optional(e, "item");
            var category = categoryID != null ? ItemCategories.Find(categoryID) : null;
            var item = itemID != null ? ItemCategories.Item(itemID) : null;
            Rarity? rarity = e.Attribute("rarity") == null ? null : e.Choice<Rarity>("rarity");
            if (e.Name != "Drop" || e.HasElements || rows.Any(r => r.Id == id) ||
                (categoryID == null ? 0 : 1) + (itemID == null ? 0 : 1) + (e.Flag("none") ? 1 : 0) != 1 ||
                categoryID != null && category is not { Drops.Count: > 0 } || rarity == Rarity.Unique ||
                itemID != null && (item == null || item.Definition?.Kind == Kind.Blood))
                throw e.Error(Loc.T("Runtime.Loot.Load.04", id));
            int min = e.IntOr("minDepth", 0, 0, 100), danger = e.IntOr("minDanger", 0, 0, 1000);
            rows.Add(new(id, e.Attribute("source") == null ? LootSource.Both : e.Choice<LootSource>("source"),
                category, item, e.Number("weight", 0, 100000), e.IntOr("count", 1, 1, 32), min, e.IntOr("maxDepth", 100, min, 100),
                danger, e.IntOr("maxDanger", 1000, danger, 1000),
                e.Attribute("role") == null ? null : e.Choice<Role>("role"), Optional(e, "species"),
                e.Attribute("site") == null ? null : e.Choice<SiteKind>("site"), rarity, ModHooks.Bind<Loot_Behavior>(e)));
        }
    }

    internal static int Tier(Game g, int danger)
    {
        int score = g.Roll(100) + Math.Clamp(danger, 0, cap) * bonus;
        return thresholds.Count(t => score >= t);
    }

    internal static Drop? Choose(Game g, LootContext c)
    {
        int total = 0;
        var weights = new int[rows.Count];
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            if (r.Source != LootSource.Both && r.Source != c.Source ||
                Math.Abs(c.Z) < r.Min || Math.Abs(c.Z) > r.Max || c.Danger < r.Danger || c.Danger > r.MaxDanger ||
                r.Role != null && r.Role != c.Enemy?.Role || r.Species != null && r.Species != c.Enemy?.Species ||
                r.Location != null && r.Location != c.Site?.Kind) continue;
            int w = r.Weight;
            if (r.Behavior is { } b && ModHooks.Enabled(b))
            {
                try { w = Math.Clamp(b.Weight(g, c, w), 0, 100000); }
                catch (Exception ex) { ModHooks.Failed(g, b, ex); }
            }
            total = checked(total + (weights[i] = w));
        }
        if (total == 0) return null;
        int roll = g.Roll(total);
        for (int i = 0; i < rows.Count; ++i) if ((roll -= weights[i]) < 0) return rows[i];
        return null;
    }

    internal static bool Chance(Game g, int every) => every > 0 && g.Roll(every) == 0;
}

public static partial class Society
{
    static Item DrawBase(Game g, ItemCategories.Entry entry, int tier, bool known, Rarity? grade, bool fromGroup = false)
    {
        var item = entry.Definition is { Kind: <= Kind.Scroll } def &&
            (fromGroup || grade != null || def.Kind is Kind.Weapon or Kind.Armor)
            ? Design(g, def, (Rarity)tier, g.Year) : ModApi.CreateItem(g, entry.Id);
        if (item.Kind is <= Kind.Scroll or Kind.Wand) item.Identified = known;
        if (grade is { } rarity) item.Rarity = rarity;
        return item;
    }

    static Item DrawCategory(Game g, ItemCategories.Group group, int tier, bool known, Rarity? grade)
    {
        // Keep historical designs and their order. A narrower category may have
        // no local workshop yet, and mixed categories can also supply raw items.
        if (group.WorkshopKeys.Count == group.Drops.Count)
        {
            var patterns = g.Catalog.Where(i => i.Rarity != Rarity.Unique && group.WorkshopKeys.Contains(i.BaseId)).ToArray();
            if (patterns.Length != 0)
            {
                if (grade is not { } exact || patterns.Any(i => i.Rarity == exact))
                    return CopyPattern(g, patterns, tier, known);
                var item = Design(g, ItemDefinitions.All[g.Pick(patterns).BaseId], exact, g.Year);
                item.Identified = known;
                return item;
            }
        }
        return DrawBase(g, g.Pick(group.Drops), tier, known, grade, fromGroup: true);
    }

    internal static List<Item> Treasure(Game g, LootContext context)
    {
        int tier = LootData.Tier(g, context.Danger);
        var r = LootData.Choose(g, context);
        List<Item> result = [];
        if (r == null || r.Category == null && r.Item == null) return result;
        if (r.Grade is { } grade) tier = (int)grade;
        for (int n = 0; n < r.Count; n++)
        {
            bool known = LootData.Chance(g, LootData.KnownEvery);
            Item item = r.Category is { } group ? DrawCategory(g, group, tier, known, r.Grade)
                : DrawBase(g, r.Item!, tier, known, r.Grade);
            ItemLevels.Apply(item, context.Level);
            if (r.Behavior is { } b && ModHooks.Enabled(b))
                try { b.OnGenerated(g, context, item); }
                catch (Exception ex) { ModHooks.Failed(g, b, ex); }
            result.Add(item);
        }
        return result;
    }
}
