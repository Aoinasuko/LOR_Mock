using System.Xml.Linq;

namespace Resanagia;

internal static class XmlDefinitions
{
    internal sealed record Origin(string Pack, string File, int Line);
    sealed record Settings(XElement Element);
    internal static readonly HashSet<string> Conflicts = [];
    static readonly Dictionary<string, XElement> tables = new(StringComparer.Ordinal);

    public static void Index()
    {
        tables.Clear();
        Conflicts.Clear();
        ModHooks.RegisterTables();
        DefinitionCatalog.Read(DefinitionTables.Types.Concat(ModHooks.RegisteredTypes));
        ComponentSystem.Reset();
        DomainRows.Build();
        DefinitionReferences.Index();
        ComponentSystem.IndexActions();
        DefinitionTables.Build(tables);
        CreatureTables.Build(tables);
        foreach (var root in tables.Values)
            foreach (var settings in root.Descendants("ModSettings").ToArray())
            {
                var row = settings.Parent!;
                if (row.Attribute("class") == null || row.Annotation<Settings>() != null)
                    throw settings.Error(Loc.Text("Runtime.XmlDefinitions.Index.01"));
                settings.Remove();
                row.AddAnnotation(new Settings(settings));
            }
    }

    public static void Finish() => ModHooks.FinishTables();

    public static XElement WithSettings(XElement row)
    {
        var clone = new XElement(row);
        if (row.Annotation<Settings>() is { } settings) clone.Add(new XElement(settings.Element));
        return clone;
    }

    internal static IEnumerable<(string Table, XElement Row, XElement Def)> LabelSources()
    {
        foreach (var (file, root) in tables)
        foreach (var e in root.Descendants())
            if (e.Annotation<ModHooks.Source>() is { } source && source.Definition.Element("ID") != null)
                yield return (Path.GetFileNameWithoutExtension(file), e, source.Definition);
    }

    internal static XElement? Table(string name) => tables.GetValueOrDefault(name + ".xml");

    // Each consumer gets a private tree, including provenance and DLL metadata.
    public static XElement Load(string name, string expected)
    {
        if (!tables.TryGetValue(name, out var root) || root.Name != expected)
            throw new InvalidDataException(Loc.T("Runtime.XmlDefinitions.Load.01", expected));
        var copy = DefinitionCatalog.Clone(root);
        using var nodes = copy.DescendantsAndSelf().GetEnumerator();
        foreach (var e in root.DescendantsAndSelf())
        {
            nodes.MoveNext();
            var target = nodes.Current;
            if (e.Annotation<Settings>() is { } settings) target.AddAnnotation(settings);
            if (e.Annotation<ModHooks.Source>() is { } source) target.AddAnnotation(source);
            foreach (var a in e.Attributes()) DefinitionCatalog.CopyOrigin(a, target.Attribute(a.Name)!);
        }
        return copy;
    }
}
