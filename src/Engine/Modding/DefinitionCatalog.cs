using System.Xml;
using System.Xml.Linq;

namespace Resanagia;

// Filenames only determine read order. The address of a definition is (type, ID).
internal static class DefinitionCatalog
{
    static readonly Dictionary<string, List<XElement>> resolved = new(StringComparer.Ordinal);
    internal static IReadOnlyList<XElement> Rows(string type) =>
        resolved.TryGetValue(type, out var rows) ? rows : throw new InvalidDataException(Loc.T("Runtime.DefinitionCatalog.Rows.01", type));

    internal static string Value(XElement row, string field) =>
        row.Element(field) is { HasElements: false } e && e.Value.Trim() is { Length: > 0 } s
            ? s : throw row.Error(Loc.T("Runtime.DefinitionCatalog.Value.01", field));

    static void Mark(XElement root, string pack, string path)
    {
        foreach (var e in root.DescendantsAndSelf())
        {
            e.AddAnnotation(new XmlDefinitions.Origin(pack, path, ((IXmlLineInfo)e).LineNumber));
            if (e.Name.Namespace != XNamespace.None || e.HasElements &&
                e.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)))
                throw e.Error(Loc.Text("Runtime.DefinitionCatalog.Mark.01"));
            if (e.HasAttributes && (e.Parent?.Name != "Defs" ||
                e.Attributes().Any(a => a.Name != "AbstractID" && a.Name != "Parents")))
                throw e.Error(Loc.Text("Runtime.DefinitionCatalog.Mark.02"));
        }
    }

    internal static void CopyOrigin(XObject source, XObject target)
    {
        if (source.Annotation<XmlDefinitions.Origin>() is { } origin)
        {
            target.RemoveAnnotations<XmlDefinitions.Origin>();
            target.AddAnnotation(origin);
        }
    }

    internal static XElement Clone(XElement e)
    {
        var result = new XElement(e);
        using var copy = result.DescendantsAndSelf().GetEnumerator();
        foreach (var field in e.DescendantsAndSelf())
        {
            copy.MoveNext();
            CopyOrigin(field, copy.Current);
        }
        return result;
    }

    internal static void UniqueFields(XElement element)
    {
        HashSet<XName> seen = [];
        foreach (var field in element.Elements())
            if (!seen.Add(field.Name)) throw field.Error(Loc.T("Runtime.DefinitionCatalog.UniqueFields.01", field.Name));
    }

    internal static readonly List<XElement> Configuration = [];

    // Lists of records have a local identity. Plain lists replace the inherited value.
    static string KeyName(XElement list, XElement entry) =>
        list.Name == "SkillOffsets" || list.Name == "Skills" && entry.Element("SkillID") != null
            ? "SkillID" : "ID";

    static string EntryKey(XElement list, XElement entry) => Value(entry, KeyName(list, entry));

    static bool Keyed(XElement field) => field.Name == "Components" || field.Name == "SkillOffsets" ||
        field.Element("li") != null && field.Elements("li").All(x => x.Element(KeyName(field, x)) != null);

    // Nested objects inherit individual properties. The caller owns 'result'.
    internal static void Overlay(XElement result, XElement changes, bool patch = false)
    {
        UniqueFields(changes);
        foreach (var field in changes.Elements())
        {
            var previous = result.Element(field.Name);
            if (previous == null && Keyed(field) && field.HasElements)
            {
                previous = new XElement(field.Name);
                CopyOrigin(field,previous);
                result.Add(previous);
            }
            if (previous == null) { result.Add(Clone(field)); continue; }
            if (Keyed(field) && field.HasElements && (!previous.HasElements || Keyed(previous)))
            {
                HashSet<string> ids = new(StringComparer.Ordinal);
                foreach (var entry in DefinitionLists.Entries(field))
                {
                    UniqueFields(entry);
                    string id = EntryKey(field, entry);
                    if (!ids.Add(id)) throw entry.Error($"Duplicate {field.Name} / {id}");
                    var target = previous.Elements("li").SingleOrDefault(e => EntryKey(previous, e) == id);
                    if (entry.Element("Remove") is { } remove)
                    {
                        if (entry.Elements().Count() != 2 || !remove.IsEmpty)
                            throw entry.Error($"Invalid removal {field.Name} / {id}");
                        if (patch && result.AncestorsAndSelf().Any(x => x.Attribute("Parents") != null))
                        {
                            // Keep a tombstone until the abstract parent's entries are available.
                            if (target == null) previous.Add(Clone(entry));
                            else target.ReplaceWith(Clone(entry));
                        }
                        else if (target != null) target.Remove();
                        else throw entry.Error($"Unknown {field.Name} / {id}");
                    }
                    else if (target == null) previous.Add(Clone(entry));
                    else if (target.Element("Remove") != null) target.ReplaceWith(Clone(entry));
                    else Overlay(target, entry, patch);
                }
                continue;
            }
            if (field.HasElements && previous.HasElements && !DefinitionFields.IsList(field) && !DefinitionFields.IsList(previous))
            {
                Overlay(previous, field, patch);
                continue;
            }
            if (patch && !XNode.DeepEquals(previous, field) &&
                previous.Annotation<XmlDefinitions.Origin>() is { Pack: not "Core" } before &&
                field.Annotation<XmlDefinitions.Origin>() is { } after && before.Pack != after.Pack)
                XmlDefinitions.Conflicts.Add($"{before.Pack} ({before.File}:{before.Line}) → {after.Pack} ({after.File}:{after.Line}) <{result.Name}> {result.Element("ID")?.Value} {field.Name}");
            previous.ReplaceWith(Clone(field));
        }
    }

    internal static List<XElement> Expand(string type, IReadOnlyDictionary<string, XElement> rows)
    {
        Dictionary<string, XElement> cache = [];
        List<string> path = [];
        XElement Resolve(string id)
        {
            if (cache.TryGetValue(id, out var existing)) return existing;
            var row = rows[id];
            UniqueFields(row);
            var kid = new XElement(type);
            CopyOrigin(row, kid);
            if (row.Attribute("Parents") is { } parent)
            {
                var key = parent.Value.Trim();
                if (!rows.TryGetValue(key, out var baseRow) || baseRow.Attribute("AbstractID") == null)
                    throw row.Error(Loc.T("Runtime.DefinitionCatalog.Expand.01", key));
                path.Add(id);
                if (path.Contains(key)) throw row.Error(Loc.T("Runtime.DefinitionCatalog.Expand.02", string.Join(" → ", path.Append(key))));
                if (path.Count > 256) throw row.Error(Loc.Text("Runtime.DefinitionCatalog.Expand.03"));
                foreach (var f in Resolve(key).Elements())
                    if (Keyed(f) || row.Element(f.Name) == null || f.HasElements && !DefinitionFields.IsList(f))
                        kid.Add(Clone(f));
                path.RemoveAt(path.Count - 1);
            }
            Overlay(kid, row);
            foreach (var list in kid.Descendants().Where(Keyed))
            {
                HashSet<string> ids = [];
                foreach(var entry in DefinitionLists.Entries(list))
                {
                    string key = EntryKey(list, entry);
                    if (!ids.Add(key)) throw entry.Error($"Duplicate {list.Name} / {key}");
                    if (list.Name == "Components" && row.Attribute("AbstractID") == null) Value(entry, "Class");
                }
            }
            cache.Add(id, kid);
            return kid;
        }
        foreach (string id in rows.Keys) Resolve(id);
        return rows.Where(pair => pair.Value.Attribute("AbstractID") == null).Select(pair => cache[pair.Key]).ToList();
    }

    internal static void ApplyPatch(Dictionary<string, XElement> rows, XElement patch)
    {
        UniqueFields(patch);
        bool isBase = patch.Element("AbstractID") != null;
        if (isBase == (patch.Element("ID") != null) || patch.Elements().Count() != 3)
            throw patch.Error(Loc.Text("Runtime.DefinitionCatalog.ApplyPatch.01"));
        string id = Value(patch, isBase ? "AbstractID" : "ID");
        if (!rows.TryGetValue(id, out var row) || (row.Attribute("AbstractID") != null) != isBase)
            throw patch.Error(Loc.T("Runtime.DefinitionCatalog.ApplyPatch.02", id));
        if (patch.Element("Remove") is { IsEmpty: true }) { rows.Remove(id); return; }
        var op = patch.Element("Set") ?? patch.Element("Append") ?? throw patch.Error(Loc.Text("Runtime.DefinitionCatalog.ApplyPatch.03"));
        if (!op.HasElements || op.Elements().Any(e => e.Name.LocalName is "ID" or "AbstractID" or "Parents"))
            throw op.Error(Loc.Text("Runtime.DefinitionCatalog.ApplyPatch.04"));
        if (op.Name == "Set") { Overlay(row, op, true); return; }
        UniqueFields(op);
        foreach (var additions in op.Elements())
        {
            var list = row.Element(additions.Name);
            if (list == null || !DefinitionFields.IsList(additions) || list.Elements().Any(x => x.Name != "li")
                || (!list.HasElements && !string.IsNullOrWhiteSpace(list.Value)))
                throw additions.Error(Loc.Text("Runtime.DefinitionCatalog.ApplyPatch.05"));
            foreach (var addition in DefinitionLists.Entries(additions))
            {
                if (addition.Element("ID") is { } key && list.Elements().Any(e => e.Element("ID")?.Value == key.Value))
                    throw addition.Error(Loc.T("Runtime.DefinitionCatalog.ApplyPatch.06", key.Value));
                list.Add(Clone(addition));
            }
        }
    }

    public static void Read(IEnumerable<string> types)
    {
        resolved.Clear();
        Configuration.Clear();
        Dictionary<string, Dictionary<string, XElement>> tables = new(StringComparer.Ordinal);
        foreach (var type in types)
            if (!type.EndsWith("Def", StringComparison.Ordinal) || !tables.TryAdd(type, []))
                throw new InvalidDataException(Loc.T("Runtime.DefinitionCatalog.Read.01", type));
        foreach (var pack in ContentPacks.Ordered.Where(p => p.HasDefinitions))
        {
            string directory = Path.Combine(pack.Directory, "XML");
            var patches = new List<XElement>();
            bool music = true, found = false;
            foreach (var path in Directory.EnumerateFiles(directory, "*.xml", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                string folder = Path.GetRelativePath(directory, path).Split(Path.DirectorySeparatorChar)[0];
                var root = XmlData.ReadFile(path);
                Mark(root, pack.Id, path);
                if (folder=="Settings" && root.Name=="Settings")
                {
                    music=false;
                    foreach (var option in root.Elements())
                    {
                        if(!DomainRows.Settings.Contains(option.Name.LocalName)) throw option.Error($"Unknown setting {option.Name}");
                        Configuration.Add(option);
                    }
                    continue;
                }
                if (folder == "Patches" && root.Name == "DefPatches")
                {
                    foreach (var patch in root.Elements())
                    {
                        if (patch.Name != "DefPatch") throw patch.Error(Loc.Text("Runtime.DefinitionCatalog.Read.02"));
                        patches.Add(patch);
                    }
                    continue;
                }
                if (root.Name != "Defs" || !tables.TryGetValue(folder, out var entries))
                    throw root.Error(Loc.Text("Runtime.DefinitionCatalog.Read.03"));
                found = true;
                music &= folder == "BGMDef";
                foreach (var row in root.Elements())
                {
                    if (row.Name != folder) throw row.Error(Loc.T("Runtime.DefinitionCatalog.Read.04", folder));
                    var abs = row.Attribute("AbstractID");
                    if (abs != null && row.Element("ID") != null || row.Element("AbstractID") != null || row.Element("Parents") != null)
                        throw row.Error(Loc.Text("Runtime.DefinitionCatalog.Read.05"));
                    string id = abs == null ? Value(row, "ID") : abs.Value.Trim();
                    if (id.Length == 0 || !entries.TryAdd(id, row)) throw row.Error(Loc.T("Runtime.DefinitionCatalog.Read.06", folder, id));
                }
            }
            foreach (var patch in patches)
            {
                string type = Value(patch, "Type");
                if (!tables.TryGetValue(type, out var rows)) throw patch.Error(Loc.T("Runtime.DefinitionCatalog.Read.07", type));
                found = true;
                music &= type == "BGMDef";
                ApplyPatch(rows, patch);
            }
            pack.MusicOnly = found && music;
        }
        foreach (var (type, rows) in tables) resolved.Add(type, Expand(type, rows));
    }
}
