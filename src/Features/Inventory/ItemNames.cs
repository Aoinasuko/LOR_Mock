using System.Globalization;
using System.Text;

namespace Resanagia;

// The same word IDs reproduce a title in any installed language, independently
// of the world simulation RNG. A form constrains compatible nouns and links.
internal static class ItemNames
{
    sealed record Word(string Text, string Group);
    sealed record Form(string[] Groups, string[] Joins, string Pattern);
    static readonly Dictionary<string, Word> first = [], second = [];
    static readonly Dictionary<string, Form> forms = [];
    static readonly Dictionary<string, string[]> compatible = [];
    static string[] starts = [];
    internal static int FirstCount => first.Count;
    internal static int SecondCount => second.Count;

    public static void Load()
    {
        first.Clear(); second.Clear(); forms.Clear(); compatible.Clear();
        foreach (string lang in new[] { "Japanese", Loc.Language }.Distinct())
            foreach (var pack in ContentPacks.Ordered)
            {
                string file = Path.Combine(pack.LanguagePath(lang), "Strings", "ItemNames.xml");
                if (!File.Exists(file)) continue;
                var root = XmlData.ReadFile(file);
                if (root.Name != "ItemNames") throw root.Error(Loc.Text("Runtime.ItemNames.Load.01"));
                root.Only();
                HashSet<string> seen = [], sections = [];
                foreach (var section in root.Elements())
                {
                    section.Only();
                    if (section.Name.LocalName is not ("Forms" or "First" or "Second") || !sections.Add(section.Name.LocalName))
                        throw section.Error(Loc.Text("Runtime.ItemNames.Load.02"));
                    foreach (var row in section.Elements())
                    {
                        string id = row.Required("id");
                        if (row.Name != "li" || !seen.Add(id)) throw row.Error(Loc.T("Runtime.ItemNames.Load.03", id));
                        if (section.Name == "Forms")
                        {
                            row.Only("id", "pattern");
                            if (row.Element("Groups") is not { } groups || row.Element("Joins") is not { } joins ||
                                row.Elements().Count() != 2)
                                throw row.Error(Loc.Text("Runtime.ItemNames.Load.04"));
                            var pattern = row.Required("pattern");
                            if (CompositeFormat.Parse(pattern).MinimumArgumentCount != 3 ||
                                !pattern.Contains("{0}") || !pattern.Contains("{1}") || !pattern.Contains("{2}"))
                                throw row.Error(Loc.Text("Runtime.ItemNames.Load.05"));
                            forms[id] = new(LanguageList.Values(groups), LanguageList.Values(joins, connectors: true), pattern);
                            continue;
                        }
                        var dict = section.Name == "First" ? first : second;
                        dict[id] = new(LanguageList.Text(row, false, "id", "group"), (string?)row.Attribute("group") ??
                            dict.GetValueOrDefault(id)?.Group ?? throw row.Error(Loc.Text("Runtime.ItemNames.Load.06")));
                    }
                }
            }
        starts = first.Keys.Order(StringComparer.Ordinal).ToArray();
        if (starts.Length == 0) throw new InvalidDataException(Loc.Text("Runtime.ItemNames.Load.07"));
        foreach (string form in first.Values.Select(w => w.Group).Distinct())
        {
            if (!forms.TryGetValue(form, out var rule)) throw new InvalidDataException(Loc.T("Runtime.ItemNames.Load.08", form));
            compatible[form] = second.Keys.Where(k => rule.Groups.Contains(second[k].Group)).Order(StringComparer.Ordinal).ToArray();
            if (compatible[form].Length == 0) throw new InvalidDataException(Loc.T("Runtime.ItemNames.Load.09", form));
        }
    }

    internal static string Compose(string left, string right, int join)
    {
        var a = first[left];
        var form = forms[a.Group];
        var b = second[right];
        if (!form.Groups.Contains(b.Group)) throw new InvalidDataException(Loc.T("Runtime.ItemNames.Compose.01", left, right));
        return string.Format(CultureInfo.InvariantCulture, form.Pattern, a.Text, form.Joins[join % form.Joins.Length], b.Text);
    }

    internal static string Title(Game g, Item item, int variant = 0)
    {
        var rng = new Random(unchecked(g.Seed * 397 ^ item.Id * 1000003 ^ variant * 1777));
        string left = starts[rng.Next(starts.Length)];
        var pool = compatible[first[left].Group];
        return Compose(left, pool[rng.Next(pool.Length)], rng.Next());
    }

    internal static string Named(Game g, Item item, string basis) => Loc.T("Items.Named", Title(g, item), basis);

    internal static string Unique(Game g, Item item, string basis)
    {
        for (int n = 0; n < 32; n++)
        {
            string name = Loc.T("Items.Unique", basis, Title(g, item, n));
            if (!g.Ground.Any(i => i.Name == name) && !g.Rumors.Any(r => r.ItemId != 0 && r.Name == name)) return name;
        }
        return Loc.T("Items.Unique", basis, Title(g, item) + " " + item.Id);
    }
}
