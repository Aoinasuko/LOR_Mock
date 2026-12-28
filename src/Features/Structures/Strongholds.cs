using System.Xml.Linq;

namespace Resanagia;

public partial class Site
{
    public string StrongholdId = "", ClanId = "";
    public char PackGlyph => Strongholds.Glyph(ClanId);
}

internal static class Strongholds
{
    internal enum Habitat { Cave, Ruin }
    sealed record Clan(string Id, string Name, char Glyph, CreatureDefinition[] Members);
    sealed record Pack(string Id, string Name, Habitat Kind, Clan[] Candidates, int Min, int Max, string Story);
    static readonly Dictionary<string, Clan> clans = [];
    static readonly Dictionary<string, Pack> packs = [];
    static int minCaves, maxCaves, minRuins, maxRuins;
    internal static IEnumerable<string> SaveKeys => packs.Keys.Select(id => "pack/" + id)
        .Concat(clans.Values.Select(c => $"clan/{c.Id}/{c.Glyph}"));
    internal static char Glyph(string id) => id == "" ? '\0' : clans[id].Glyph;

    internal static void Load(XElement root)
    {
        root.Only("minCaves", "maxCaves", "minRuins", "maxRuins");
        minCaves = root.Number("minCaves", 0, StructureCatalog.AspectCount);
        maxCaves = root.Number("maxCaves", minCaves, StructureCatalog.AspectCount);
        if (maxCaves * StructureCatalog.PackForms.Length > 400)
            throw root.Error(Loc.Text("Runtime.Strongholds.Load.01"), "maxCaves");
        minRuins = root.Number("minRuins", 0, 1000);
        maxRuins = root.Number("maxRuins", minRuins, 1000);
        clans.Clear();
        packs.Clear();
        foreach (var e in root.Elements())
        {
            if (e.HasElements || e.Name.LocalName is not ("Clan" or "Pack")) throw e.Error(Loc.Text("Runtime.Strongholds.Load.02"));
            if (e.Name != "Clan") continue;
            e.Only("id", "glyph", "name");
            char symbol = e.Glyph();
            string id = e.Required("id");
            // Never draw a boss, a unique character, or a type managed by a MOD spawn rule.
            var members = CreatureDefinitions.Monsters.Where(m => m.Glyph == symbol && !m.FlasiaOnly && !SpawnRules.Managed.Contains(m)).ToArray();
            if (members.Length == 0) throw e.Error(Loc.T("Runtime.Strongholds.Load.03", symbol), "glyph");
            if (clans.Values.Any(c => c.Glyph == symbol) || !clans.TryAdd(id, new(id, e.Required("name"), symbol, members)))
                throw e.Error(Loc.Text("Runtime.Strongholds.Load.04"));
        }
        foreach (var e in root.Elements("Pack"))
        {
            e.Only("id", "name", "kind", "clans", "min", "max", "story");
            string id = e.Required("id");
            var kind = e.Choice<Habitat>("kind");
            string[] ids = e.Required("clans").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (ids.Length == 0 || ids.Distinct().Count() != ids.Length || ids.Any(key => !clans.ContainsKey(key)))
                throw e.Error(Loc.Text("Runtime.Strongholds.Load.05"), "clans");
            int min = e.Number("min", 2, 12);
            if (!packs.TryAdd(id, new(id, e.Required("name"), kind, ids.Select(key => clans[key]).ToArray(),
                min, e.Number("max", min, 12), e.Required("story")))) throw e.Error(Loc.Text("Runtime.Strongholds.Load.06"), "id");
        }
        if (!StructureCatalog.PackForms.ToHashSet().SetEquals(packs.Values.Where(p => p.Kind == Habitat.Cave).Select(p => p.Id)))
            throw root.Error(Loc.Text("Runtime.Strongholds.Load.07"));
    }

    // Roll once per design. Shuffle the expanded list so each design has a
    // fair chance at an early discovery or one of a limited number of ruins.
    static string[] Draw(Game g, Habitat kind, int min, int max)
    {
        var ids = packs.Values.Where(p => p.Kind == kind).Select(p => p.Id).Order(StringComparer.Ordinal);
        var choices = ids.SelectMany(id => Enumerable.Repeat(id,
            g.StructureCount(ModApi.RandomFor(g, "Core.PackCount." + id, 0, 0).Next(min, max + 1)))).ToArray();
        ModApi.RandomFor(g, "Core.PackOrder." + kind, 0, 0).Shuffle(choices);
        return choices;
    }

    internal static string[] Caves(Game g) => Draw(g, Habitat.Cave, minCaves, maxCaves);
    internal static string[] Ruins(Game g) => Draw(g, Habitat.Ruin, minRuins, maxRuins);

    // Settle only after the last wars. Ruined towns retain their original names,
    // buildings, dates, and salvage. One clan controls every floor of a cave.
    internal static void Settle(Game g)
    {
        var rng = ModApi.RandomFor(g, "Core.Strongholds", 0, 0);
        var ruins = g.Sites.Where(s => s.Kind == SiteKind.Ruin).ToArray();
        var designs = Ruins(g);
        rng.Shuffle(ruins);
        if (ruins.Length < designs.Length) throw new InvalidDataException(Loc.Text("Runtime.Strongholds.Settle.01"));
        for (int i = 0; i < designs.Length; ++i)
            ruins[i].StrongholdId = designs[i];

        var taken = new HashSet<string>();
        foreach (var site in g.Sites.Where(s => s.StrongholdId != "").OrderBy(s => Math.Max(s.Founded, s.Ruined)))
        {
            var pack = packs[site.StrongholdId];
            var biome = WorldGen.Natural(g, site.X, site.Y).Biome;
            var eligible = pack.Candidates.Where(c => c.Members.Any(m => m.Inhabits(biome, false))).ToArray();
            if (eligible.Length == 0) eligible = pack.Candidates;
            var candidates = eligible.Where(c => !taken.Contains(c.Id)).ToArray();
            if (candidates.Length == 0) candidates = eligible;
            var clan = candidates[rng.Next(candidates.Length)];
            site.ClanId = clan.Id;
            taken.Add(clan.Id);
            int start = Math.Max(site.Ruined, site.Founded);
            int year = rng.Next(Math.Min(start + 1, g.Year - 1), g.Year);
            g.History.Add(new(year, Loc.T("Stronghold.Claim", site.Name, Loc.Label(clan.Name),
                Loc.Xml("Strongholds", pack.Id, "story", pack.Story)), site.Id));
        }
    }

    internal static string Note(Site site)
    {
        if (site.ClanId == "") return "";
        var pack = packs[site.StrongholdId];
        var clan = clans[site.ClanId];
        return Loc.T("Stronghold.Note", Loc.Label(pack.Name), clan.Glyph, Loc.Label(clan.Name)) + "\n";
    }

    internal static CreatureDefinition[] Group(Game g, Site site, int tier, int z)
    {
        var pack = packs[site.StrongholdId];
        var members = clans[site.ClanId].Members;
        var natives = members.Where(m => m.Inhabits(g.At(site.X, site.Y).Biome, false)).ToArray();
        if (natives.Length != 0) members = natives;
        var rng = ModApi.RandomFor(g, "Core.Pack", site.Id, z);
        var result = new CreatureDefinition[rng.Next(pack.Min, pack.Max + 1)];
        // Start with a leader close to the target tier, then vary the ranks.
        // A small roster can repeat, but only after every suitable type had a turn.
        var pool = new List<CreatureDefinition>();
        for (int i = 0; i < result.Length; ++i)
        {
            if (pool.Count == 0) pool.AddRange(members);
            int target = Math.Max(1, tier - (i == 0 ? 0 : rng.Next(2)));
            int gap = pool.Min(m => Math.Abs(m.Tier - target));
            var closest = pool.Where(m => Math.Abs(m.Tier - target) == gap).ToArray();
            result[i] = closest[rng.Next(closest.Length)];
            pool.Remove(result[i]);
        }
        return result;
    }
}
