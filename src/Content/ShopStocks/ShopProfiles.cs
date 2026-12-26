namespace Resanagia;

// Profiles narrow a particular lot's scheduled deliveries, without changing
// which facilities teach skills or accepting/rejecting a player's resale.
internal static class ShopProfiles
{
    sealed record Profile(string Name, HashSet<Kind> Keep, List<(string Id, int Count)> Supplies);
    static readonly Dictionary<string, Profile> profiles = [];

    internal static void Load()
    {
        var root = XmlData.Root("ShopProfiles.xml", "ShopProfiles");
        root.Only();
        profiles.Clear();
        foreach (var row in root.Elements())
        {
            row.Only("id", "name", "keep");
            string id = row.Required("id");
            var profile = new Profile(Loc.Xml("ShopProfiles", id, "name", row.Required("name")), [], []);
            if (row.Name != "Profile" || !profiles.TryAdd(id, profile))
                throw row.Error($"品揃え「{id}」の定義が重複しているか不正です。");
            if (row.Attribute("keep") != null)
                foreach (var word in row.Required("keep").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!Enum.TryParse<Kind>(word, out var kind) || !Enum.IsDefined(kind) ||
                        kind.ToString() != word || !profile.Keep.Add(kind))
                        throw row.Error($"商品分類「{word}」が重複しているか不正です。");
                }
            foreach (var entry in row.Elements())
            {
                entry.Only("item", "count");
                string key = entry.Required("item");
                if (entry.Name != "Supply" || entry.HasElements || !ItemDefinitions.All.TryGetValue(key, out var item)
                    || item.Kind is Kind.Blood or Kind.Gold || item.Materials.Length != 1)
                    throw entry.Error($"商品「{key}」には単一の材質の一般品を指定してください。");
                profile.Supplies.Add((key, entry.Number("count", 1, 99)));
            }
            if (profile.Supplies.Count == 0 && profile.Keep.Count == 0) throw row.Error("品揃えが空です。");
        }
        foreach (var lot in FixBuild.Plans.SelectMany(f => f.Lots))
            if (lot.Stock != null && (!profiles.ContainsKey(lot.Stock) ||
                lot.Facility is not (Facility.Market or Facility.Magic or Facility.Smith or Facility.Tavern)))
                throw root.Error($"FixBuild.xml の店舗と品揃え「{lot.Stock}」を確認してください。");
    }

    internal static string Name(Tile tile) =>
        tile.StockProfile is { } id && profiles.TryGetValue(id, out var profile) ? profile.Name : "";

    internal static void Deliver(Game g, Actor keeper)
    {
        if (g.At(keeper.HomeX, keeper.HomeY, keeper.HomeZ).StockProfile is not { } id) return;
        if (!profiles.TryGetValue(id, out var p)) throw new InvalidDataException($"未定義の品揃え「{id}」です。");
        keeper.Bag.RemoveAll(i => !p.Keep.Contains(i.Kind) && i.Rarity != Rarity.Unique && i.DiscoveryId == 0);
        foreach (var (item, count) in p.Supplies)
            for (int i = 0; i < count; i++)
                keeper.Bag.Add(ItemDefinitions.Supply(g, item));
    }
}
