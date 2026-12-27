using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace Resanagia;

// Display values never replace identifiers, names used for lookups, or simulation inputs.
public static class Loc
{
    public static string Language { get; private set; } = "Japanese";
    static readonly Dictionary<string, string> languages = new(StringComparer.Ordinal);
    static readonly Dictionary<string, string> texts = new(StringComparer.Ordinal);
    static readonly Dictionary<(string Table, string Id, string Field), string> labels = [];
    static readonly Dictionary<(string Table, string Id, string Field), string[]> labelLists = [];
    static readonly Dictionary<string, string> words = new(StringComparer.Ordinal);
    internal static IReadOnlyDictionary<string, string> Keys => texts;
    public static string DisplayName(string id) => languages.GetValueOrDefault(id ?? "") ?? id ?? Language;
    internal static string[] Languages => languages.Keys.OrderBy(id => id, StringComparer.Ordinal).ToArray();

    internal static void Load(string language)
    {
        languages.Clear();
        languages.Add("Japanese", Loc.Text("Runtime.Loc.Load.01"));
        foreach (var pack in ContentPacks.Ordered)
        {
            string root = Path.Combine(pack.Directory, "Language");
            if (!Directory.Exists(root)) continue;
            foreach (string path in Directory.EnumerateDirectories(root).Order(StringComparer.Ordinal))
            {
                string id = Path.GetFileName(path);
                string info = Path.Combine(path, "Language.xml");
                if (File.Exists(info))
                {
                    var header = XmlData.ReadFile(info);
                    if (header.Name != "Language") throw header.Error(Loc.Text("Runtime.Loc.Load.02"));
                    languages[id] = header.Required("name");
                }
                else languages.TryAdd(id, id);
            }
        }
        Language = language != null && languages.ContainsKey(language) ? language : "Japanese";
        texts.Clear();
        labels.Clear();
        labelLists.Clear();
        words.Clear();
        // Simulation code looks up some labels by role, recipe or species. Build
        // these aliases from the resolved rows, never from translated words.
        var bindings = new Dictionary<(string Type, string ID), HashSet<(string Table,string Key)>>();
        void Bind((string,string) reference,(string,string) name)
        {
            if (!bindings.TryGetValue(reference,out var group)) bindings[reference]=group=[];
            group.Add(name);
        }
        foreach (var (table, row, def) in XmlDefinitions.LabelSources())
        {
            string type = def.Name.LocalName;
            string id = DefinitionCatalog.Value(def, "ID");
            string field = table == "Creatures" && row.Name.LocalName is not ("Boss" or "Resident")
                ? "name" : "id";
            string key = (string?)row.Attribute(field) ?? (string?)row.Attribute("name") ?? id;
            var owner = DomainRows.Definition(def);
            var address = (owner.Name.LocalName,DefinitionCatalog.Value(owner,"ID"));
            Bind(address,(table == "Creatures" && row.Name.LocalName is "Boss" or "Resident" ? "UniqueNPC" : table, key));
            Bind(address,(type,id));
        }
        foreach (string lang in Language == "Japanese" ? new[] { "Japanese" } : ["Japanese", Language])
            foreach (var pack in ContentPacks.Ordered)
            {
                string root = pack.LanguagePath(lang);
                ReadKeys(Path.Combine(root, "Keys"));
                ReadLabels(Path.Combine(root, "XML"), bindings);
            }
        foreach (var (key, value) in texts)
            if (key.StartsWith("Data.", StringComparison.Ordinal)) words[key[5..]] = value;
        // Keep simulation keys stable even when labels are translated or edited.
        foreach (var (table, row, def) in XmlDefinitions.LabelSources())
        {
            if (def.Name.LocalName is not ("Formula" or "Ability" or "Skill" or "Element" or "ElementAttack")
                || def.Element("Label") is not { } label) continue;
            string id = DefinitionCatalog.Value(def, "ID");
            string key = def.Name.LocalName switch
            {
                "Formula" => DefinitionReferences.Formula(def),
                "Skill" => DefinitionReferences.Resolve(def, "Skill", id),
                _ => id
            };
            words[key] = Xml(def.Name.LocalName, id, "name", Xml(table, key, "name", label.Value));
            if (table == "Elements") labels[(table, key, "name")] = words[key];
        }
        // Resolve exact labels at the display boundary only. Use the qualified
        // API for ambiguous labels. Never search-and-replace parts of a sentence.
        if (labels.Count > 0)
        {
            var ambiguous = new HashSet<string>();
            void Record(string original, string value)
            {
                if (!words.TryAdd(original, value) && words[original] != value) ambiguous.Add(original);
            }
            // A slot can have different names on different bodies.
            foreach (var body in DomainRows.For("Body"))
            foreach (var part in body.Element("Parts")?.Elements("li") ?? [])
            {
                string key = $"Body.{body.Element("ID")?.Value}.{part.Element("Slot")?.Value}";
                if (part.Element("Label") is { } label && labels.TryGetValue(("Bodies", key, "name"), out var translated))
                    Record(label.Value, translated);
            }
            foreach (var limb in DomainRows.For("BeastLimb"))
            {
                string key = $"BeastLimb.{limb.Element("ID")?.Value}";
                if (limb.Element("Label") is { } label && labels.TryGetValue(("Bodies", key, "name"), out var translated))
                    Record(label.Value, translated);
            }
            foreach (var table in labels.Keys.Select(k => k.Table).Distinct())
            {
                var root = XmlDefinitions.Table(table == "UniqueNPC" ? "Creatures" : table);
                if (root == null) continue;
                foreach (var e in root.Descendants())
                {
                    var id = (table == "Creatures" ? (string?)e.Attribute("name") : null) ??
                        (string?)e.Attribute("id") ?? (string?)e.Attribute("name") ?? (string?)e.Attribute("slot");
                    if (id == null) continue;
                    if (e.Attribute("name") == null && labels.TryGetValue((table, id, "name"), out var display))
                        Record(id, display);
                    foreach (var a in e.Attributes())
                        if (a.Name.LocalName != "itemName" && labels.TryGetValue((table, id, a.Name.LocalName), out var translated))
                            Record(a.Value, translated);
                }
            }
            foreach (string s in ambiguous) words.Remove(s);
        }
    }

    static IEnumerable<(string Table, XElement Row)> Rows(string directory)
    {
        if (!Directory.Exists(directory)) yield break;
        foreach (var file in Directory.EnumerateFiles(directory, "*.xml", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            var root = XmlData.ReadFile(file);
            if (root.Name != "Language") throw root.Error(Loc.Text("Runtime.Loc.Rows.01"));
            foreach (var row in root.Elements()) yield return (Path.GetFileNameWithoutExtension(file), row);
        }
    }

    static void ReadKeys(string directory)
    {
        HashSet<string> seen = [];
        foreach (var (_, row) in Rows(directory))
        {
            if (row.Name != "Text" || row.HasElements) throw row.Error(Loc.Text("Runtime.Loc.ReadKeys.01"));
            string key = row.Required("key");
            if (string.IsNullOrWhiteSpace(row.Value)) throw row.Error(Loc.T("Runtime.Loc.ReadKeys.02", key));
            if (!seen.Add(key)) throw row.Error(Loc.T("Runtime.Loc.ReadKeys.03", key));
            try
            {
                var format = CompositeFormat.Parse(row.Value);
                if (texts.TryGetValue(key, out var fallback) && CompositeFormat.Parse(fallback).MinimumArgumentCount != format.MinimumArgumentCount)
                    throw row.Error(Loc.T("Runtime.Loc.ReadKeys.04", key));
            }
            catch (FormatException ex) { throw row.Error(Loc.T("Runtime.Loc.ReadKeys.05", key, ex.Message)); }
            texts[key] = row.Value;
        }
    }

    static void ReadLabels(string directory, Dictionary<(string Type,string ID), HashSet<(string Table,string Key)>> bindings)
    {
        HashSet<(string, string, string)> seen = [];
        foreach (var (table, row) in Rows(directory))
        {
            if (row.Name != "Def" || row.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)))
                throw row.Error(Loc.Text("Runtime.Loc.ReadLabels.01"));
            string id = row.Required("id");
            foreach (var attr in row.Attributes().Where(a => a.Name != "id"))
            {
                var tuple = (table, id, attr.Name.LocalName);
                if (attr.Name.LocalName is "names" or "prefixes" or "endings")
                    throw row.Error(Loc.T("Runtime.Loc.ReadLabels.02", attr.Name));
                if (attr.Name == "glyph" || !seen.Add(tuple)) throw row.Error(Loc.T("Runtime.Loc.ReadLabels.03", tuple));
                labels[tuple] = attr.Value;
                foreach (var binding in bindings.GetValueOrDefault((table,id)) ?? [])
                    labels[(binding.Table,binding.Key,attr.Name.LocalName)] = attr.Value;
            }
            foreach (var field in row.Elements())
            {
                var name = field.Name.LocalName;
                string key = char.ToLowerInvariant(name[0]) + name[1..];
                if (key is "glyph" or "id" || !seen.Add((table, id, key)))
                    throw field.Error(Loc.T("Runtime.Loc.ReadLabels.04", table, id, name));
                var values = LanguageList.Values(field);
                labelLists[(table, id, key)] = values;
                foreach (var binding in bindings.GetValueOrDefault((table,id)) ?? [])
                    labelLists[(binding.Table, binding.Key, key)] = values;
            }
        }
    }

    // Startup and XML errors may occur before the language packs are loaded.
    static readonly Lazy<Dictionary<string, string>> defaults = new(() =>
    {
        using var stream = typeof(Loc).Assembly.GetManifestResourceStream("Resanagia.RuntimeText.xml")!;
        return XElement.Load(stream).Elements("Text").ToDictionary(t => (string)t.Attribute("key")!, t => t.Value);
    });

    internal static string Text(string key) => texts.GetValueOrDefault(key)
        ?? (key.StartsWith("Runtime.", StringComparison.Ordinal) ? defaults.Value.GetValueOrDefault(key) : null)
        ?? "[" + key + "]";

    public static string T(string key, params object?[] args)
    {
        string format = Text(key);
        if (args.Length == 0 && !format.Contains('{') && !format.Contains('}')) return format;
        // A name typed by the player can coincide with an XML label. Only translate
        // labels at explicitly marked call sites, never arbitrary arguments.
        for (int i = 0; i < args.Length; i++)
            if (args[i] is Shape or Delivery or Trigger or Stat or Talent or DecorKind or Intellect or SexRule)
                args[i] = Label(args[i]!.ToString()!);
        try { return string.Format(CultureInfo.CurrentCulture, format, args); }
        catch (FormatException) { return "[" + key + "]"; }
    }

    public static string Xml(string table, string id, string field, string fallback) =>
        labels.GetValueOrDefault((table, id, field)) ?? fallback;
    public static string[] XmlList(string table, string id, string field, string[] fallback) =>
        labelLists.TryGetValue((table, id, field), out var values) ? [..values] : fallback;
    public static string Label(string value) => words.GetValueOrDefault(value) ?? value;

}
