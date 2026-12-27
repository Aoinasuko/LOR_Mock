using System.Xml;
using System.Xml.Linq;

namespace Resanagia;

// Filenames only determine read order. The address of a definition is (type, ID).
internal static class DefinitionCatalog
{
    static readonly Dictionary<string, List<XElement>> resolved = new(StringComparer.Ordinal);
    internal static IReadOnlyList<XElement> Rows(string type) =>
        resolved.TryGetValue(type, out var rows) ? rows : throw new InvalidDataException($"未登録の定義型 {type}");
    internal static bool Registered(string type) => resolved.ContainsKey(type);

    internal static string Value(XElement row, string field) =>
        row.Element(field) is { HasElements: false } e && e.Value.Trim() is { Length: > 0 } s
            ? s : throw row.Error($"{field} が必要です。");

    static void Mark(XElement root, string pack, string path)
    {
        foreach (var e in root.DescendantsAndSelf())
        {
            e.AddAnnotation(new XmlDefinitions.Origin(pack, path, ((IXmlLineInfo)e).LineNumber));
            if (e.Name.Namespace != XNamespace.None || e.HasElements &&
                e.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)))
                throw e.Error("定義に名前空間や要素と混在する本文は指定できません。");
            if (e.HasAttributes && (e.Parent?.Name != "Defs" ||
                e.Attributes().Any(a => a.Name != "AbstractID" && a.Name != "Parents")))
                throw e.Error("定義の属性は AbstractID と Parents だけです。ほかの値は子要素で指定してください。");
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
            if (!seen.Add(field.Name)) throw field.Error($"{field.Name} が重複しています。");
    }

    // A list, including an explicitly empty one, replaces the inherited list.
    // Nested objects inherit individual properties. The caller owns 'result'.
    internal static void Overlay(XElement result, XElement changes, bool patch = false)
    {
        UniqueFields(changes);
        foreach (var field in changes.Elements())
        {
            var previous = result.Element(field.Name);
            if (previous == null) { result.Add(Clone(field)); continue; }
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
                    throw row.Error($"同じ型の抽象親 {key} が見つかりません。");
                path.Add(id);
                if (path.Contains(key)) throw row.Error($"継承が循環しています。{string.Join(" → ", path.Append(key))}");
                if (path.Count > 256) throw row.Error("継承が深すぎます。");
                foreach (var f in Resolve(key).Elements())
                    if (row.Element(f.Name) == null || f.HasElements && !DefinitionFields.IsList(f))
                        kid.Add(Clone(f));
                path.RemoveAt(path.Count - 1);
            }
            Overlay(kid, row);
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
            throw patch.Error("Type、ID または AbstractID、操作を1つずつ指定してください。");
        string id = Value(patch, isBase ? "AbstractID" : "ID");
        if (!rows.TryGetValue(id, out var row) || (row.Attribute("AbstractID") != null) != isBase)
            throw patch.Error($"変更先の {id} が見つかりません。");
        if (patch.Element("Remove") is { IsEmpty: true }) { rows.Remove(id); return; }
        var op = patch.Element("Set") ?? patch.Element("Append") ?? throw patch.Error("操作は Set、Append、Remove のどれかです。");
        if (!op.HasElements || op.Elements().Any(e => e.Name.LocalName is "ID" or "AbstractID" or "Parents"))
            throw op.Error("IDと継承指定は変更できません。変更する項目を指定してください。");
        if (op.Name == "Set") { Overlay(row, op, true); return; }
        UniqueFields(op);
        foreach (var additions in op.Elements())
        {
            var list = row.Element(additions.Name);
            if (list == null || !DefinitionFields.IsList(additions) || list.Elements().Any(x => x.Name != "li")
                || (!list.HasElements && !string.IsNullOrWhiteSpace(list.Value)))
                throw additions.Error("直接定義した一覧を指定してください。");
            foreach (var addition in DefinitionLists.Entries(additions))
            {
                if (addition.Element("ID") is { } key && list.Elements().Any(e => e.Element("ID")?.Value == key.Value))
                    throw addition.Error($"追加する行のID {key.Value} が重複しています。");
                list.Add(Clone(addition));
            }
        }
    }

    public static void Read(IEnumerable<string> types)
    {
        resolved.Clear();
        Dictionary<string, Dictionary<string, XElement>> tables = new(StringComparer.Ordinal);
        foreach (var type in types)
            if (!type.EndsWith("Def", StringComparison.Ordinal) || !tables.TryAdd(type, []))
                throw new InvalidDataException($"定義型が不正または重複しています。{type}");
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
                if (folder == "Patches" && root.Name == "DefPatches")
                {
                    foreach (var patch in root.Elements())
                    {
                        if (patch.Name != "DefPatch") throw patch.Error("DefPatch を指定してください。");
                        patches.Add(patch);
                    }
                    continue;
                }
                if (root.Name != "Defs" || !tables.TryGetValue(folder, out var entries))
                    throw root.Error("XML/定義型/ の下に、Defs をルートとするファイルを配置してください。");
                found = true;
                music &= folder is "AudioRuleDef" or "PlaylistDef";
                foreach (var row in root.Elements())
                {
                    if (row.Name != folder) throw row.Error($"このフォルダの定義型は {folder} です。");
                    var abs = row.Attribute("AbstractID");
                    if (abs != null && row.Element("ID") != null || row.Element("AbstractID") != null || row.Element("Parents") != null)
                        throw row.Error("具体定義には ID 要素、抽象定義には AbstractID 属性を指定してください。");
                    string id = abs == null ? Value(row, "ID") : abs.Value.Trim();
                    if (id.Length == 0 || !entries.TryAdd(id, row)) throw row.Error($"{folder} の ID が空または重複しています。{id}");
                }
            }
            foreach (var patch in patches)
            {
                string type = Value(patch, "Type");
                if (!tables.TryGetValue(type, out var rows)) throw patch.Error($"未登録の定義型 {type}");
                found = true;
                music &= type is "AudioRuleDef" or "PlaylistDef";
                ApplyPatch(rows, patch);
            }
            pack.MusicOnly = found && music;
        }
        foreach (var (type, rows) in tables) resolved.Add(type, Expand(type, rows));
    }
}
