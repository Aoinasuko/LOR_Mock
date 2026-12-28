using static Resanagia.DefinitionCatalog;

namespace Resanagia;

public static partial class ModApi
{
    // Return canonical ItemDef IDs, including those from descendant categories.
    public static IEnumerable<string> ItemsInCategory(string categoryID) =>
        ItemCategories.Find(categoryID)?.Bases.Select(x => x.Id)
            ?? throw new ArgumentException(categoryID, nameof(categoryID));
}

internal static class ItemCategories
{
    // Ingredients have their own creation path, even if a prepared food has the same runtime key.
    internal sealed record Entry(string Id, ItemDef? Definition)
    {
        internal bool Workshop => Definition is { Kind: <= Kind.Scroll };
        internal bool CanDrop => Definition is not { Kind: Kind.Blood } and not { WildOnly: true };
    }

    internal sealed class Group(string id, string? label)
    {
        internal readonly string Id = id;
        internal string? Label => label == null ? null : Loc.Xml("ItemCategoryDef", Id, "name", label);
        internal readonly List<Entry> Bases = [];
        internal readonly List<Entry> Drops = [];
        internal readonly HashSet<string> WorkshopKeys = new(StringComparer.Ordinal);

        internal void Add(Entry entry)
        {
            Bases.Add(entry);
            if (!entry.CanDrop) return;
            Drops.Add(entry);
            if (entry.Workshop) WorkshopKeys.Add(entry.Definition!.Id);
        }
    }

    static readonly Dictionary<string, Group> groups = new(StringComparer.Ordinal);
    // Look up the resolved definition by the key carried by the instance.
    // Generated items without a matching ItemDef still have a runtime kind.
    static readonly Dictionary<string, Group[]> categories = new(StringComparer.Ordinal);
    static readonly Dictionary<string, Group[]> paths = new(StringComparer.Ordinal);

    static string? CategoryLabel(string key, string fallback)
    {
        if (categories.TryGetValue(key, out var path) || paths.TryGetValue(fallback, out path))
            foreach (var group in path)
                if (group.Label is { } name) return name;
        return null;
    }

    internal static string DisplayName(Item item) =>
        CategoryLabel(item.BaseId, item.Kind.ToString()) ?? ItemPrefixes.KindName(item.Kind);

    internal static string Describe(BuildingPlan plan, string description)
    {
        if (plan.IsTerrain || CategoryLabel(plan.Id, "Furniture") is not { } name) return description;
        return Loc.T("ItemPage.Type", name) + "\n" + description;
    }

    static readonly Dictionary<string, Entry> items = new(StringComparer.Ordinal);
    static readonly Dictionary<string, (string Key, string Name)> ingredients = new(StringComparer.Ordinal);
    internal static Group? Find(string id) => groups.GetValueOrDefault(id);
    internal static Entry? Item(string id) => items.GetValueOrDefault(id);
    internal static string Name(string id) => ingredients.TryGetValue(id, out var ingredient)
        ? ingredient.Name : ItemDefinitions.All[ModApi.ItemKey(id)].Name;
    internal static bool TryIngredient(string id, out string key)
    {
        bool found = ingredients.TryGetValue(id, out var ingredient);
        key = ingredient.Key;
        return found;
    }

    internal static void Load()
    {
        groups.Clear();
        categories.Clear();
        items.Clear();
        ingredients.Clear();
        var rows = Rows("ItemCategoryDef").ToDictionary(e => Value(e, "ID"), StringComparer.Ordinal);
        foreach (var (id, row) in rows)
            groups.Add(id, new(id, row.Element("Label") == null ? null : Value(row, "Label")));
        paths.Clear();
        foreach (string id in rows.Keys)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var path = new List<Group>();
            string current = id;
            while (true)
            {
                if (!seen.Add(current)) throw rows[id].Error($"ParentCategoryID / {id} / {current}");
                path.Add(groups[current]);
                var row = rows[current];
                if (row.Element("ParentCategoryID") is not { } parent) break;
                current = Value(row, "ParentCategoryID");
                if (!rows.ContainsKey(current)) throw parent.Error($"ParentCategoryID / {current}");
            }
            paths.Add(id, path.ToArray());
        }

        foreach (var row in Rows("ItemDef"))
        {
            string id = Value(row, "ID");
            bool isBase = false;
            if (row.Element("IsBase") is { } flag && !bool.TryParse(flag.Value, out isBase))
                throw flag.Error(Loc.T("Runtime.XmlData.Flag.01", "IsBase"));
            Group[] path = [];
            if (isBase || row.Element("CategoryID") != null)
            {
                string category = Value(row, "CategoryID");
                if (!paths.TryGetValue(category, out path!)) throw row.Error($"CategoryID / {id} / {category}");
            }

            var components = DomainRows.Components(row).Select(p => Value(p, "Class")).ToArray();
            if (components.Contains("BuildingPlan") || components.Contains("FurnitureDesign"))
            {
                string domain = components.Contains("BuildingPlan") ? "BuildingPlan" : "FurnitureDesign";
                categories[DomainRows.Key(domain, id)] = path;
            }

            ItemDef? def = null;
            if (components.Contains("Ingredient"))
            {
                var key = DomainRows.Key("Ingredient", id);
                ingredients.Add(id, (key, Value(row, "Label")));
                categories[Cooking.Prefix + key] = path;
            }
            else if (!ItemDefinitions.All.TryGetValue(ModApi.ItemKey(id), out def))
            {
                if (isBase) throw row.Error($"ItemDef / {id} / IsBase");
                if (components.Contains("Workbench"))
                    categories["bench-" + DomainRows.Key("Workbench", id)] = path;
                continue;
            }

            if (def != null) categories[def.Id] = path;
            var entry = new Entry(id, def);
            items.Add(id, entry);
            if (isBase)
                foreach (var group in path) group.Add(entry);
        }
    }
}
