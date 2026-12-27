using System.Xml.Linq;

namespace Resanagia;

public abstract partial class GameMod
{
    public virtual void RegisterDefinitions(ModRegistry registry) { }
    public virtual void OnYearStarted(Game game, bool initial) { }
    public virtual void OnYearEnded(Game game, bool initial) { }
    public virtual void OnToolUsed(Game game, Actor user, Item tool, string task, int x, int y, int z) { }
    public virtual void OnDelivery(Game game, Actor merchant, bool opening) { }
}

public sealed class ModRegistry
{
    readonly string owner;
    internal ModRegistry(string id) => owner = id;
    internal bool Closed;
    public void Table(string type, Action<IReadOnlyList<XElement>> read)
    {
        ArgumentNullException.ThrowIfNull(read);
        if (Closed) throw new InvalidOperationException(Loc.Text("Runtime.ModExtensions.Table.01"));
        if (string.IsNullOrEmpty(type) || type.Length <= 3 || !type.EndsWith("Def", StringComparison.Ordinal) ||
            !char.IsAsciiLetter(type[0]) || !type.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.'))
            throw new InvalidDataException(Loc.T("Runtime.ModExtensions.Table.02", type));
        ModHooks.RegisterTable(owner, type, read);
    }
}

internal static partial class ModHooks
{
    sealed record CustomTable(string Owner, Action<IReadOnlyList<XElement>> Read);
    static readonly Dictionary<string, CustomTable> tables = new(StringComparer.OrdinalIgnoreCase);
    internal static IEnumerable<string> RegisteredTypes => tables.Keys;

    internal static void RegisterTable(string owner, string type, Action<IReadOnlyList<XElement>> read)
    {
        if (DefinitionTables.Types.Contains(type, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException(Loc.T("Runtime.ModExtensions.RegisterTable.01", type));
        if (!tables.TryAdd(type, new(owner, read)))
            throw new InvalidDataException(Loc.T("Runtime.ModExtensions.RegisterTable.02", type, tables[type].Owner));
    }

    internal static void RegisterTables()
    {
        tables.Clear();
        foreach (var mod in mods)
        {
            var registry = new ModRegistry(mod.Id);
            try { mod.RegisterDefinitions(registry); }
            catch (Exception ex) { throw new InvalidDataException($"MOD {mod.Id} / {ex.GetBaseException().Message}"); }
            finally { registry.Closed = true; }
        }
    }

    internal static void FinishTables()
    {
        foreach (var (type, table) in tables)
        {
            try { table.Read(ModApi.ReadDefinitions(type)); }
            catch (Exception ex) { throw new InvalidDataException($"MOD {table.Owner} / {type} / {ex.GetBaseException().Message}"); }
        }
    }

    public static void Year(Game game, bool initial, bool start) =>
        Notify(game, (m, g) => { if (start) m.OnYearStarted(g, initial); else m.OnYearEnded(g, initial); });

    public static void ToolUsed(Game game, Item tool, string task, int x, int y, int z) =>
        Notify(game, (m, g) => m.OnToolUsed(g, g.Player, tool, task, x, y, z));

    public static void Delivery(Game game, Actor merchant, bool opening) =>
        Notify(game, (m, g) => m.OnDelivery(g, merchant, opening));
}

public static partial class ModApi
{
    // Separate streams prevent content changes in one mod from disturbing other rolls.
    public static Random RandomFor(Game game, string key, int subjectId, long occurrence)
    {
        uint hash = 2166136261;
        void Add(uint n) => hash = unchecked((hash ^ n) * 16777619);
        Add((uint)game.Seed);
        foreach (char c in key) Add(c);
        Add((uint)subjectId);
        Add((uint)occurrence);
        Add((uint)(occurrence >> 32));
        return new Random((int)hash);
    }

    // Callers own their copies. A plug-in cannot edit another reader's input.
    public static IReadOnlyList<XElement> ReadDefinitions(string type) =>
        DefinitionCatalog.Rows(type).Select(row => new XElement(row)).ToArray();
}

public partial class Game
{
    public string[] NumericDefinitions = [];
    internal static string[] CurrentDefinitions() => BiomeData.All.Select(b => "biome/" + b.Id)
        .Concat(StructureCatalog.SaveKeys).Concat(Strongholds.SaveKeys).ToArray();
}
