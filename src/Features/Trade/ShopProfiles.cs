using System.Xml.Linq;

namespace Resanagia;

// These are generators for goods whose designs depend on the history, site or keeper.
// Ordinary items and supplies belong to Stock, Extras and Workshop instead.
internal enum ShopProduct
{
    Tributes, Healing, Antidote, Torch, Containers, Foods, RandomPotion, MagicPotion, MutationPotion,
    Equipment, SpellCatalog, Arrows, FieldGoods, Cooking, SpellSchool, Seeds, Research, Wands, Prosthesis, Manual
}

internal sealed class ShopProfile
{
    internal readonly XElement Source;
    internal readonly string Id, Label;
    internal readonly Facility Facility;
    internal readonly int Open, Close, MinDays, MaxDays, Unknown, TreeFurniture;
    internal readonly bool Default, Tower;
    internal readonly Rarity? OpeningBook;
    internal readonly HashSet<Kind> Keep = [];
    internal readonly Dictionary<ShopProduct, int> Products = [];
    internal readonly List<PartCost> Supplies = [];
    internal readonly List<(WorkshopPart[] Pool, int Count)> Rotation = [];

    internal ShopProfile(XElement row)
    {
        Source = row;
        var h = DefinitionFields.Row(row, "Shop", "Generators", "KeepKinds", "StockEntries", "Extras", "WorkshopEntries", "Rotations");
        if (h.HasElements) throw row.Error(Loc.Text("Runtime.ShopProfiles.Init.01"));
        h.Only("id", "name", "facilityID", "default", "wizardTower", "openMinute", "closeMinute",
            "minDays", "maxDays", "unidentifiedPercent", "treeFurniture", "openingBook");
        Id = h.Required("id");
        Label = Loc.Xml("ShopDef", Id, "name", h.Required("name"));
        Facility = h.Choice<Facility>("facilityID");
        Default = h.Flag("default");
        Tower = h.Flag("wizardTower");
        Open = h.Number("openMinute", 0, 1439);
        Close = h.Number("closeMinute", 1, Util_GameTime.MinutesPerDay);
        MinDays = h.Number("minDays", 1, 365);
        MaxDays = h.Number("maxDays", MinDays, 365);
        Unknown = h.Number("unidentifiedPercent", 0, 100);
        TreeFurniture = h.IntOr("treeFurniture", 0, 0, 99);
        OpeningBook = h.Optional<Rarity>("openingBook");
        if (Open == Close || OpeningBook == Rarity.Unique || Tower && (Default || Facility != Facility.Magic))
            throw row.Error(Loc.Text("Runtime.ShopProfiles.Init.02"));

        foreach (var entry in Entries("Generators"))
        {
            var id = entry.Choice<ShopProduct>("id");
            bool odds = id is ShopProduct.Prosthesis or ShopProduct.SpellSchool;
            int value;
            if (odds)
            {
                entry.Only("id", "chance");
                value = entry.Number("chance", 0, 100);
            }
            else if (id is ShopProduct.Wands or ShopProduct.Torch or ShopProduct.Equipment)
            {
                entry.Only("id", "count");
                value = entry.Number("count", 1, id == ShopProduct.Equipment ? 5 : 99);
            }
            else { entry.Only("id"); value = 1; }
            if (!Products.TryAdd(id, value)) throw entry.Error(Loc.T("Runtime.ShopProfiles.Init.03", id));
        }
        if (row.Element("KeepKinds") is { } kinds)
        {
            kinds.Only();
            foreach (var e in DefinitionLists.Entries(kinds))
                if (e.HasElements || !Enum.TryParse<Kind>(e.Value.Trim(), out var kind)
                    || !Enum.IsDefined(kind) || kind.ToString() != e.Value.Trim() || !Keep.Add(kind))
                    throw e.Error(Loc.Text("Runtime.ShopProfiles.Init.04"));
        }
    }

    static string Time(int minute) => $"{minute / 60:00}:{minute % 60:00}";
    internal string Hours => Loc.T("ShopHours.Hours", Time(Open), Time(Close));
    internal bool IsClosed(int minute) => Open < Close
        ? minute < Open || minute >= Close : minute >= Close && minute < Open;
    internal bool Has(ShopProduct id) => Products.ContainsKey(id);
    internal int Value(ShopProduct id) => Products.GetValueOrDefault(id);

    internal IEnumerable<XElement> Entries(string name)
    {
        if (Source.Element(name) is not { } list) yield break;
        list.Only();
        var seen = new HashSet<string>();
        string entryName = name == "Generators" ? "Generator" : "Entry";
        foreach (var row in DefinitionLists.Entries(list))
        {
            if (row.HasAttributes || !seen.Add(row.Element("ID")?.Value.Trim() ?? ""))
                throw row.Error(Loc.T("Runtime.ShopProfiles.Entries.01", name));
            var entry = DefinitionFields.Row(row, entryName);
            if (entry.Elements().Any(e => e.Name != "ModSettings")) throw row.Error(Loc.Text("Runtime.ShopProfiles.Entries.02"));
            if (entry.Attribute("id") == null || row.Element("ModSettings") != null && entry.Attribute("class") == null)
                throw row.Error(Loc.Text("Runtime.ShopProfiles.Entries.03"));
            entry.Required("id");
            yield return entry;
        }
    }
}

internal static class ShopProfiles
{
    static readonly Dictionary<string, ShopProfile> profiles = [];
    static readonly Dictionary<Facility, ShopProfile> defaults = [];
    static ShopProfile tower = null!;
    internal static IEnumerable<ShopProfile> All => profiles.Values;

    internal static void Load()
    {
        profiles.Clear();
        defaults.Clear();
        ShopProfile? wizard = null;
        foreach (var row in DomainRows.For("Shop"))
        {
            var shop = new ShopProfile(row);
            if (shop.Facility is not (Facility.Market or Facility.Magic or Facility.Smith or Facility.Tavern))
                throw row.Error(Loc.T("Runtime.ShopProfiles.Load.01", shop.Facility));
            if (!profiles.TryAdd(shop.Id, shop) || shop.Default && !defaults.TryAdd(shop.Facility, shop)
                || shop.Tower && wizard != null)
                throw row.Error(Loc.T("Runtime.ShopProfiles.Load.02", shop.Id));
            if (shop.Tower) wizard = shop;
        }
        foreach (var f in new[] { Facility.Market, Facility.Magic, Facility.Smith, Facility.Tavern })
            if (!defaults.ContainsKey(f)) throw new InvalidDataException(Loc.T("Runtime.ShopProfiles.Load.03", f));
        tower = wizard ?? defaults[Facility.Magic];
    }

    internal static ShopProfile Default(Facility facility) => defaults[facility];

    internal static Facility Resolve(XElement lot, string id) =>
        profiles.TryGetValue(id, out var shop) ? shop.Facility : throw lot.Error(Loc.T("Runtime.ShopProfiles.Resolve.01", id));

    internal static ShopProfile For(Game g, Actor merchant)
    {
        if (merchant.Shop?.DefinitionId is { Length: > 0 } known) return profiles[known];
        if (merchant.Facility == Facility.Magic && g.Site(merchant.SiteId)?.Kind == SiteKind.Tower) return tower;
        if (g.At(merchant.HomeX, merchant.HomeY, merchant.HomeZ).StockProfile is { } id) return profiles[id];
        // A scripted or displaced trader can own a shelf before being assigned
        // a facility. Such a stall follows the general store's rules.
        return merchant.Facility == Facility.None ? Default(Facility.Market) : Default(merchant.Facility);
    }

    internal static string Name(Tile tile) => tile.StockProfile is { } id
        ? profiles[id].Label : defaults.GetValueOrDefault(tile.Facility)?.Label ?? "";

    internal static bool HoursChanged(int previousMinute, int now) =>
        previousMinute < 0 || profiles.Values.Any(p => p.IsClosed(previousMinute) != p.IsClosed(now));
}
