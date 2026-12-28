using System.Xml.Linq;

namespace Resanagia;

public enum MountainDen { None, Cave, Goblin, Bandit }
public enum FlasiaKind { None, Cave, Ruin, Tower, Fort }
internal enum Layout { Keep, Tower, Hall, Cave, Maze, Mine, Court, Palace }
internal enum Feature { Rubble, Flood, Roots, Rift, Fire }

internal sealed record DepthBand(int Weight, int Min, int Max);
internal sealed record FixedSettlement(string Id, string Name, string Description, Biome Biome, string FixBuild, string? Residents,
    int Priority, Structure_Behavior? Behavior);
internal sealed record Carving(string Op, int X = 0, int Y = 0, int W = 0, int H = 0)
{
    internal Carving_Behavior? Behavior { get; init; }
    internal IReadOnlyList<int> Arguments { get; init; } = [];

    internal Carving[] Generate(Game g, Site site, int level, int z)
    {
        if (Behavior == null) return [];
        return WorldMod.Try<Carving[]>(g, Behavior, [], () =>
        {
            var brush = new FloorBrush();
            Behavior.Generate(new(g.Seed, site.Id, level, z, site.DesignId), Arguments, brush);
            return brush.Steps.ToArray();
        });
    }
}
internal sealed record Design(string Id, string Name, Layout Layout, int Motif, SiteKind Kind, string Generator,
    string Depth, int Min, int Max, HashSet<Biome>? Biomes, bool Wizard, bool Memorial)
{
    internal string? FixBuild { get; init; }
    internal string[] Guards { get; init; } = [];
    internal MountainDen Mountainside { get; init; }
    internal FlasiaKind Flasia { get; init; }
    internal bool Small { get; init; }
    internal int MinCount { get; init; }
    internal int MaxCount { get; init; }
    internal string Pack { get; init; } = "";
    internal int Priority { get; init; }
    internal Structure_Behavior? Behavior { get; init; }
    public bool Allows(Biome b) => Biomes == null || Biomes.Contains(b);
    public bool Allows(Game g, int x, int y, Tile ground) =>
        Allows(ground.Biome) && (Behavior?.Accepts(g, x, y, ground) ?? true);
}
public readonly record struct StructurePlan(string Title, int Layout, int Motif, int Hazard, int Severity, int Difficulty);

public partial class Site
{
    public FlasiaKind FlasiaType => DesignId.Length == 0 ? FlasiaKind.None : StructureCatalog.Definition(Type).Flasia;
    public bool IsFlasia => FlasiaType != FlasiaKind.None;
    public int FlasiaGuardianId;
    public MountainDen Mountainside => Kind == SiteKind.Dungeon && DesignId.Length > 0
        ? StructureCatalog.Definition(Type).Mountainside : MountainDen.None;
    public string DesignId = "", Generator = "";
    public int MinLevel = 1, MaxLevel = 200;
    public bool Wizard;
    public int BoundLevel(int level) => Math.Clamp(level, MinLevel, MaxLevel);
}

public static class StructureCatalog
{
    static readonly Dictionary<string, Carving[][]> scripts = [];
    static readonly Dictionary<string, DepthBand[]> bands = [];
    static readonly List<Design> forms = [];
    static readonly List<FixedSettlement> settlements = [];
    static readonly List<(string Name, Feature Feature, int Severity, string Hint)> aspects = [];
    static readonly Dictionary<Project, (int Type, Design Design)> reserved = [];
    static readonly Dictionary<int, Design> specials = [];
    static int[][] families = [];
    static int[] memorials = [];
    internal static string[] PackForms { get; private set; } = [];
    internal static int Quota, RuinMin, RuinMax, RuinDanger, WallSurvival;
    internal static int DungeonDoorChance, LockedDoorChance;
    internal static int FlasiaRolls, FlasiaChance;
    internal static int[] FlasiaForms { get; private set; } = [];
    internal static int MinRemnants, MaxRemnants;
    internal static IEnumerable<string> SaveKeys => forms.Select(f => f.FixBuild == null ? $"form/{f.Id}" : $"form/{f.Id}/{f.FixBuild}")
        .Concat(settlements.Select(s => $"settlement/{s.Id}/{s.FixBuild}"))
        .Concat(aspects.Select(a => "aspect/" + a.Name));
    public static int Count => forms.Count * aspects.Count;
    internal static IReadOnlyList<Design> Forms => forms;
    internal static IReadOnlyList<FixedSettlement> Settlements => settlements;
    internal static IEnumerable<int> Variants(int index) => Enumerable.Range(0, aspects.Count)
        .Select(a => a * forms.Count + index).Where(k => !specials.ContainsKey(k));
    internal static int AspectCount => aspects.Count;

    internal static Design Definition(int key) => specials.TryGetValue(key, out var d) ? d : forms[key % forms.Count];
    internal static string Hint(int key) => aspects[key / forms.Count].Hint;
    public static StructurePlan At(int key)
    {
        if ((uint)key >= Count) throw new ArgumentOutOfRangeException(nameof(key));
        var form = Definition(key);
        var aspect = aspects[key / forms.Count];
        int danger = 1 + (aspect.Severity + (int)aspect.Feature + form.Motif) / 3;
        return new(aspect.Name + form.Name, (int)form.Layout, form.Motif, (int)aspect.Feature, aspect.Severity, danger);
    }

    static Carving[] Compile(XElement e, Dictionary<string, CarvingCommand>? commands)
    {
        bool fragment = commands == null;
        if (e.HasElements || !string.IsNullOrWhiteSpace(e.Value) || !fragment && e.Name != "Floor")
            throw e.Error(Loc.Text("Runtime.StructureCatalog.Compile.01"));
        if (!fragment) e.Only("code");
        var list = new List<Carving>();
        foreach (string command in e.Required("code").Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var args = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (!fragment && list.Count == 0 && args.Length == 1 && args[0] is "Tower" or "Maze" or "DenseMaze" or "Cavern")
                list.Add(new(args[0]));
            else if ((fragment || list.Count > 0) && (args is ["Join", _, _] or ["Room", _, _, _, _]) &&
                int.TryParse(args[1], out int x) && x is >= -5 and <= 5 &&
                int.TryParse(args[2], out int y) && y is >= -4 and <= 4)
            {
                if (args[0] == "Join") list.Add(new("Join", x, y));
                else if (int.TryParse(args[3], out int w) && w is >= 1 and <= 5 &&
                    int.TryParse(args[4], out int h) && h is >= 1 and <= 4)
                    list.Add(new("Room", x, y, w, h));
                else throw e.Error(Loc.T("Runtime.StructureCatalog.Compile.02", command));
            }
            else if (list.Count > 0 && commands != null && commands.TryGetValue(args[0], out var custom))
                custom.Expand(e, args, list);
            else throw e.Error(Loc.T("Runtime.StructureCatalog.Compile.03", command));
            if (list.Count > 64) throw e.Error(Loc.Text("Runtime.StructureCatalog.Compile.04"));
        }
        if (list.Count == 0) throw e.Error(Loc.Text("Runtime.StructureCatalog.Compile.05"));
        return list.ToArray();
    }

    static HashSet<Biome>? Habitats(XElement e)
    {
        var names = e.Required("biomes");
        if (names == "*") return null;
        var result = new HashSet<Biome>();
        foreach (string name in names.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            if (!BiomeData.TryParse(name, out var key) || key == Biome.Ocean || !result.Add(key))
                throw e.Error(Loc.T("Runtime.StructureCatalog.Habitats.01", name));
        return result;
    }
    static int Level(XElement e, string attr, int fallback) => e.Attribute(attr) == null ? fallback : e.Number(attr, 1, 200);

    static FixBuild FixedPlan(XElement e, string id)
    {
        try { return FixBuild.Get(id); }
        catch (InvalidDataException ex) { throw e.Error(ex.Message, "fixBuild"); }
    }

    static void Settlement(XElement e)
    {
        e.Only("id", "name", "description", "biome", "fixBuild", "residents", "priority", "class");
        string id = e.Required("id"), planId = e.Required("fixBuild");
        string Label(string field) => Loc.Xml("Structures", id, field, e.Required(field));
        string name = Label("name");
        if (settlements.Any(s => s.Id == id || s.Name == name))
            throw e.Error(Loc.Text("Runtime.StructureCatalog.Settlement.01"));
        if (!BiomeData.TryParse(e.Required("biome"), out var biome) || biome == Biome.Ocean)
            throw e.Error(Loc.Text("Runtime.StructureCatalog.Settlement.02"), "biome");
        string? residents = (string?)e.Attribute("residents");
        if (residents is not (null or "fairy"))
            throw e.Error(Loc.Text("Runtime.StructureCatalog.Settlement.03"), "residents");
        FixedPlan(e, planId);
        settlements.Add(new(id, name, Label("description"), biome, planId, residents,
            e.IntOr("priority", 0, -10000, 10000), ModHooks.Bind<Structure_Behavior>(e)));
    }

    static void Validate(XElement e, Design d)
    {
        if (d.FixBuild is { } id)
        {
            if (e.Name == "Landmark" || d.Wizard || d.Memorial || d.Mountainside != MountainDen.None ||
                d.Pack != "" || d.Flasia != FlasiaKind.None)
                throw e.Error(Loc.Text("Runtime.StructureCatalog.Validate.01"), "fixBuild");
            var plan = FixedPlan(e, id);
            if (plan.UsesTownDecor || plan.MinZ < -WorldGen.MaxDungeonDepth || d.Min > d.Max ||
                d.Kind == SiteKind.Tower && (plan.MinZ != 0 || plan.MaxZ <= 0) ||
                d.Kind == SiteKind.Dungeon && (plan.MaxZ != 0 || plan.MinZ >= 0))
                throw e.Error(Loc.T("Runtime.StructureCatalog.Validate.02", id), "fixBuild");
            return;
        }
        if (!scripts.ContainsKey(d.Generator) || !bands.TryGetValue(d.Depth, out var depths) ||
            d.Min > d.Max || depths.Any(b => b.Max > (d.Kind == SiteKind.Tower ? Game.MaxZ : WorldGen.MaxDungeonDepth)) ||
            d.Wizard && d.Kind != SiteKind.Tower || d.Memorial && d.Kind != SiteKind.Dungeon)
            throw e.Error(Loc.T("Runtime.StructureCatalog.Validate.03", d.Id));
    }
    public static void Load() => Read(XmlData.Root("Structures.xml", "Structures"));
    internal static void Read(XElement root)
    {
        root.Only("quota", "dungeonMin", "dungeonMax", "dungeonDoorChance", "lockedDoorChance", "flasiaRolls", "flasiaChance");
        FlasiaRolls = root.IntOr("flasiaRolls", 100, 0, 100);
        FlasiaChance = root.IntOr("flasiaChance", 60, 0, 100);
        DungeonDoorChance = root.IntOr("dungeonDoorChance", 60, 0, 100);
        LockedDoorChance = root.IntOr("lockedDoorChance", 25, 0, 100);
        int dungeonMin = root.IntOr("dungeonMin", 10, 0, 1000);
        int dungeonMax = root.IntOr("dungeonMax", 20, dungeonMin, 1000);
        Quota = root.Number("quota", 10, 1000);
        forms.Clear(); settlements.Clear(); aspects.Clear(); scripts.Clear(); bands.Clear(); reserved.Clear(); specials.Clear();
        foreach (var e in root.Elements())
            if (e.Name.LocalName is not ("Settlement" or "Command" or "Depth" or "Family" or "Aspect" or "Generator" or "Landmark" or "Ruin") ||
                e.HasElements && e.Name.LocalName is not ("Generator" or "Family")) throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.01"));
        foreach (var e in root.Elements("Settlement")) Settlement(e);
        var commands = new Dictionary<string, CarvingCommand>();
        foreach (var e in root.Elements("Command"))
        {
            e.Only("id", "class", "code");
            string id = e.Required("id");
            if (id is "Join" or "Room" or "Maze" or "DenseMaze" or "Cavern" or "Tower" ||
                id.Any(c => char.IsWhiteSpace(c) || c == ';') || commands.ContainsKey(id) ||
                !string.IsNullOrWhiteSpace(e.Value) || (e.Attribute("class") == null) == (e.Attribute("code") == null))
                throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.02"));
            var handler = ModHooks.Bind<Carving_Behavior>(e);
            commands.Add(id, new(handler == null ? Compile(e, null) : null, handler));
        }
        foreach (var e in root.Elements("Generator"))
        {
            e.Only("id");
            if (!e.HasElements || !scripts.TryAdd(e.Required("id"), e.Elements().Select(floor => Compile(floor, commands)).ToArray()))
                throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.03"));
        }
        foreach (var e in root.Elements("Depth"))
        {
            e.Only("id", "bands");
            var list = new List<DepthBand>();
            foreach (string part in e.Required("bands").Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var t = part.Split(':', '-');
                if (t.Length != 3 || !int.TryParse(t[0], out int weight) || weight is < 1 or > 10000 ||
                    !int.TryParse(t[1], out int min) || !int.TryParse(t[2], out int max) || min < 2 || max < min || max > Game.MaxZ)
                    throw e.Error(Loc.T("Runtime.StructureCatalog.Read.04", part));
                list.Add(new(weight, min, max));
            }
            if (!bands.TryAdd(e.Required("id"), list.ToArray())) throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.05"));
        }
        foreach (var e in root.Elements("Family"))
        {
            e.Only("layout", "kind", "generator", "depth", "minLevel", "maxLevel", "biomes");
            var layout = e.Choice<Layout>("layout");
            var kind = e.Choice<SiteKind>("kind");
            if (kind is not (SiteKind.Tower or SiteKind.Fort or SiteKind.Dungeon) ||
                (layout == Layout.Keep) != (kind == SiteKind.Fort) || (layout == Layout.Tower) != (kind == SiteKind.Tower))
                throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.06"));
            var biomes = Habitats(e);
            foreach (var f in e.Elements())
            {
                if (f.Name != "Form" || f.HasElements) throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.07"));
                f.Only("id", "name", "motif", "wizard", "memorial", "generator", "depth", "minLevel", "maxLevel", "biomes", "pack", "small", "minCount", "maxCount", "mountainside", "guards", "flasia", "fixBuild", "priority", "class");
                string? fixBuild = f.Attribute("fixBuild") == null ? null : f.Required("fixBuild");
                var flasia = f.Attribute("flasia") == null ? FlasiaKind.None : f.Choice<FlasiaKind>("flasia");
                bool dungeon = kind == SiteKind.Dungeon && f.Attribute("pack") == null && flasia == FlasiaKind.None;
                if ((f.Attribute("minCount") == null) != (f.Attribute("maxCount") == null) ||
                    f.Attribute("pack") != null && f.Attribute("minCount") != null)
                    throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.08"));
                int min = f.IntOr("minCount", dungeon ? dungeonMin : 0, 0, 1000);
                var d = new Design(f.Required("id"), f.Required("name"), layout, f.Number("motif", 0, 4), kind,
                    fixBuild != null ? "" : (string?)f.Attribute("generator") ?? e.Required("generator"),
                    fixBuild != null ? "" : (string?)f.Attribute("depth") ?? e.Required("depth"),
                    Level(f, "minLevel", e.Number("minLevel", 1, 200)), Level(f, "maxLevel", e.Number("maxLevel", 1, 200)),
                    f.Attribute("biomes") == null ? biomes : Habitats(f), f.Flag("wizard"), f.Flag("memorial"))
                    {
                        FixBuild = fixBuild,
                        Priority = f.IntOr("priority", 0, -10000, 10000),
                        Behavior = ModHooks.Bind<Structure_Behavior>(f),
                        Guards = ((string?)f.Attribute("guards") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries),
                        Flasia = flasia,
                        Mountainside = f.Attribute("mountainside") == null ? MountainDen.None : f.Choice<MountainDen>("mountainside"),
                        Pack = f.Attribute("pack") == null ? "" : f.Required("pack"),
                        Small = f.Flag("small"), MinCount = min, MaxCount = f.IntOr("maxCount", dungeon ? dungeonMax : 0, min, 1000)
                    };
                if (flasia != FlasiaKind.None && (d.Small || d.Memorial || d.Wizard || d.Mountainside != MountainDen.None ||
                    d.Pack != "" || f.Attribute("minCount") != null || flasia != (layout switch
                    {
                        Layout.Cave => FlasiaKind.Cave, Layout.Tower => FlasiaKind.Tower,
                        Layout.Keep => FlasiaKind.Fort, _ => FlasiaKind.Ruin
                    })))
                    throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.09"), "flasia");
                if ((d.Guards.Length > 0) != (d.Mountainside is MountainDen.Goblin or MountainDen.Bandit))
                    throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.10"));
                if (d.Mountainside != MountainDen.None && (layout != Layout.Cave || d.Pack != "" || d.Small || d.Memorial ||
                    d.Biomes == null || d.Biomes.Any(b => !BiomeData.Of(b).Steep)))
                    throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.11"), "mountainside");
                if (d.Pack != "" && (layout != Layout.Cave || d.Memorial || forms.Any(t => t.Pack == d.Pack)))
                    throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.12"),"pack");
                if (forms.Any(t => t.Id == d.Id || t.Name == d.Name)) throw f.Error(Loc.Text("Runtime.StructureCatalog.Read.13"));
                Validate(f, d);
                forms.Add(d);
            }
        }
        foreach (var e in root.Elements("Aspect"))
        {
            e.Only("hazard", "hint", "names");
            int rank = 0;
            foreach (string name in e.Required("names").Split('|', StringSplitOptions.RemoveEmptyEntries))
                aspects.Add((name, e.Choice<Feature>("hazard"), Math.Min(4, rank++), e.Required("hint")));
        }
        PackForms = forms.Where(d => d.Pack != "").Select(d => d.Pack).ToArray();
        FlasiaForms = Enumerable.Range(0, forms.Count).Where(i => forms[i].Flasia != FlasiaKind.None).ToArray();
        if (Count - (PackForms.Length + FlasiaForms.Length) * AspectCount < Quota || Enumerable.Range(0, Count).Select(i => At(i).Title).Distinct().Count() != Count)
            throw root.Error(Loc.Text("Runtime.StructureCatalog.Read.14"));
        foreach (var e in root.Elements("Landmark"))
        {
            e.Only("project", "form", "aspect", "depth", "minLevel", "maxLevel", "generator", "biomes");
            var project = e.Choice<Project>("project");
            int i = forms.FindIndex(d => d.Id == e.Required("form"));
            if (i < 0) throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.15"));
            var template = forms[i];
            int type = i + forms.Count * e.Number("aspect", 0, aspects.Count - 1);
            var d = template with
            {
                Depth = e.Required("depth"),
                Min = Level(e, "minLevel", template.Min),
                Max = Level(e, "maxLevel", template.Max),
                Generator = (string?)e.Attribute("generator") ?? template.Generator,
                Biomes = e.Attribute("biomes") == null ? template.Biomes : Habitats(e)
            };
            Validate(e, d);
            bool valid = project switch
            {
                Project.Tower => d.Wizard,
                Project.Observatory => d.Kind == SiteKind.Tower && !d.Wizard,
                Project.Refuge => d.Kind == SiteKind.Dungeon && d.Min <= 50 && d.Max >= 50,
                Project.Labyrinth => d.Kind == SiteKind.Dungeon,
                _ => false
            };
            if (!valid || d.Pack != "" || d.Mountainside != MountainDen.None || d.Flasia != FlasiaKind.None ||
                !reserved.TryAdd(project, (type, d)) || !specials.TryAdd(type, d))
                throw e.Error(Loc.Text("Runtime.StructureCatalog.Read.16"));
        }
        for (int i = 0; i < forms.Count; i++)
            if (forms[i].MaxCount > Variants(i).Count())
                throw root.Error(Loc.T("Runtime.StructureCatalog.Read.17", forms[i].Id));
        int[] Pool(Func<Design, bool> test) => Enumerable.Range(0, Count)
            .Where(i => forms[i % forms.Count].Flasia == FlasiaKind.None && test(forms[i % forms.Count])).ToArray();
        families = Enum.GetValues<Layout>().Select(layout => Pool(d => d.Layout == layout && d.Pack == "" && !d.Small && d.Mountainside == MountainDen.None)).ToArray();
        memorials = Pool(d => d.Memorial);
        if (reserved.Count != 4 || families.Any(p => p.Length == 0) || memorials.Length == 0 ||
            families[(int)Layout.Cave].Length < 7) throw root.Error(Loc.Text("Runtime.StructureCatalog.Read.18"));
        if (root.Elements("Ruin").Count() != 1) throw root.Error(Loc.Text("Runtime.StructureCatalog.Read.19"));
        var ruin = root.Element("Ruin")!;
        ruin.Only("minLevel", "maxLevel", "difficulty", "wallSurvival", "minRemnants", "maxRemnants");
        RuinMin = ruin.Number("minLevel", 1, 200); RuinMax = ruin.Number("maxLevel", RuinMin, 200);
        RuinDanger = ruin.Number("difficulty", 1, 5); WallSurvival = ruin.Number("wallSurvival", 1, 100);
        MinRemnants = ruin.IntOr("minRemnants", 1, 0, 32);
        MaxRemnants = ruin.IntOr("maxRemnants", Math.Max(MinRemnants, 3), MinRemnants, 32);
    }

    // At double density the target can exceed the number of XML aspects. Use
    // every distinct plan first, then allow a second independently carved site.
    internal static IEnumerable<int> Available(Game g, IEnumerable<int> pool, IEnumerable<int> existing)
    {
        if (g.StructurePercent <= 100) return pool.Except(existing);
        var uses = existing.CountBy(type => type).ToDictionary();
        var unused = pool.Where(k => !uses.ContainsKey(k)).ToArray();
        return unused.Length > 0 ? unused : pool.Where(k => uses.GetValueOrDefault(k) == 1);
    }

    internal static int Pick(Game g, Project project, int family, ref int x, ref int y,
        Func<Design, (int X, int Y)?> relocate, string pack = "")
    {
        var ground = g.At(x, y);
        if (reserved.TryGetValue(project, out var special))
        {
            if (!special.Design.Allows(g, x, y, ground))
            {
                if (relocate(special.Design) is not { } place) return -1;
                (x, y) = place;
            }
            return special.Type;
        }
        int[] pool = pack != "" ? Enumerable.Range(0, Count).Where(i => Definition(i).Pack == pack).ToArray() :
            project == Project.Memorial ? memorials : families[family];
        int start = g.Roll(pool.Length);
        var candidates = pool.Skip(start).Concat(pool.Take(start)).Where(k => !specials.ContainsKey(k));
        var existing = g.Sites.Where(s => !s.IsTown && s.Kind != SiteKind.Ruin).Select(s => s.Type);
        foreach (int key in Available(g, candidates, existing).OrderByDescending(k => Definition(k).Priority))
        {
            var d = Definition(key);
            if (g.Year <= g.HistoryYears && d.MaxCount > 0 &&
                g.Sites.Count(s => s.DesignId == d.Id && s.Kind == d.Kind) >= g.StructureCount(d.MaxCount)) continue;
            // The preliminary lot was checked for a standard keep. A fixed
            // plan needs a new clearance check over its actual footprint.
            if (d.FixBuild != null || !d.Allows(g, x, y, ground))
            {
                if (relocate(d) is not { } place) continue;
                (x, y) = place;
            }
            return key;
        }
        return -1;
    }

    internal static Carving[] Program(Site s, int level)
    {
        var rows = scripts[s.Generator.Length == 0 ? Definition(s.Type).Generator : s.Generator];
        return rows[(level - 1) % rows.Length];
    }

    internal static int Storeys(Game g, Site s)
    {
        var options = bands[Definition(s.Type).Depth];
        int pick = options.Length == 1 ? 0 : g.Roll(options.Sum(b => b.Weight));
        foreach (var range in options)
            if ((pick -= range.Weight) < 0) return range.Min == range.Max ? range.Min : g.Roll(range.Min, range.Max + 1);
        throw new InvalidOperationException();
    }
}
