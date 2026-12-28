using System.Xml.Linq;

namespace Resanagia;

// The explicit sequence is part of the XML import order. Optional parts
// project rows into the same runtime tables as the primary definitions.
internal sealed partial class ComponentSchemas
{
    internal sealed record Schema(string? Main, string[] Components);
    sealed record Requirement(string Owner, Type Handler, string Part, string Flag);

    readonly Dictionary<string, Schema> schemas = new(StringComparer.Ordinal);
    readonly HashSet<string> projectedParts = new(StringComparer.Ordinal);
    readonly Dictionary<string, Requirement> events = new(StringComparer.Ordinal);
    internal IReadOnlyDictionary<string, Schema> Definitions => schemas;

    internal static ComponentSchemas Core { get; } = new();

    ComponentSchemas()
    {
        RegisterGame();
        RegisterHistory();
        RegisterWorld();
        RegisterStructures();
        RegisterSociety();
        RegisterCreatures();
        RegisterBody();
        RegisterActions();
        RegisterItems();
        RegisterProduction();
    }

    void Add(string owner, string? main, params string[] parts) =>
        schemas.Add(owner, new(main, parts));

    void Require<T>(string owner, string part, string flag) where T : GameComponent
    {
        if (!schemas[owner].Components.Contains(part)) throw new InvalidOperationException(part);
        projectedParts.Add(part);
        var rule = new Requirement(owner, typeof(T), part, flag);
        events.Add(rule.Handler.Name, rule);
        events.Add(rule.Handler.FullName!, rule);
    }

    // Validate the same requirement that controls the derived display flag.
    // The flag belongs to the runtime row, never the source XML passed to DLLs.
    internal string EventType(XElement owner, XElement entry)
    {
        string name = DefinitionCatalog.Value(entry, "Class");
        if (!events.TryGetValue(name, out var rule)) return name;
        if (owner.Name != rule.Owner || !DomainRows.Components(owner).Any(p => DefinitionCatalog.Value(p, "Class") == rule.Part))
            throw entry.Error($"{rule.Handler.Name} requires {rule.Part}");
        return rule.Handler.FullName!;
    }

    internal void ProjectFlags(XElement row, XElement[] parts)
    {
        if (!projectedParts.Contains(row.Name.LocalName)) return;
        foreach (var part in parts)
            if (events.TryGetValue(DefinitionCatalog.Value(part, "Class"), out var rule) && row.Name == rule.Part)
                row.SetElementValue(rule.Flag, "true");
    }
}
