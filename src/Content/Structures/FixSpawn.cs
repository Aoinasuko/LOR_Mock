using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Resanagia;

public partial class Site
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool FixedSpawnsPlaced;
}

public partial class Game
{
    // Named residents belong to the world, even after their site or corpse is gone.
    public HashSet<string> SpawnedUniqueNpcs = [];
}

internal sealed partial class FixBuild
{
    sealed record Spawn(int X, int Y, int Z, string? Creature, string? Resident, string? Species, XElement Source);
    readonly List<Spawn> spawns = [];
    readonly HashSet<(int X, int Y, int Z)> spawnCells = [];
    readonly HashSet<int> populatedFloors = [];

    internal bool HasSpawn(int x, int y, int z) => spawnCells.Contains((x, y, z));
    internal bool HasResidents(int z) => populatedFloors.Contains(z);

    internal void ReadSpawn(XElement row)
    {
        row.Only("id", "x", "y", "z", "creature", "resident", "species");
        string? Optional(string name) => row.Attribute(name) == null ? null : row.Required(name);
        string? creature = Optional("creature"), resident = Optional("resident"), species = Optional("species");
        if ((creature == null) == (resident == null) || species != null && resident != "random")
            throw row.Error("creature と resident は片方だけ指定し、species は resident=\"random\" にだけ指定できます。");
        int x = row.Number("x", -RadiusX, RadiusX), y = row.Number("y", -RadiusY, RadiusY);
        int z = row.Number("z", MinZ, MaxZ);
        if (!spawnCells.Add((x, y, z)))
            throw row.Error($"「{Id}」の ({x},{y},{z}) に複数の生物を置けません。");
        if (resident != null) populatedFloors.Add(z);
        spawns.Add(new(x, y, z, creature, resident, species, row));
    }

    // Resolve references after the entire CreatureDef catalog has been built.
    internal void ValidateSpawns()
    {
        HashSet<string> named = [];
        foreach (var s in spawns)
        {
            if (Floors[s.Z][s.Y + RadiusY][s.X + RadiusX] is not ('.' or '=' or 'g' or ',' or 'R') ||
                IsReserved(s.X, s.Y, s.Z) || Lots.Any(l => l.Z == s.Z && !l.Open && Rim(l.Plot, s.X, s.Y)))
                throw s.Source.Error($"「{Id}」の ({s.X},{s.Y},{s.Z}) に生物を置けません。地形と設備を確認してください。");
            if (s.Creature != null)
            {
                var type = CreatureDefinitions.Reference(s.Creature);
                if (type?.Role is not (Role.Monster or Role.Animal))
                    throw s.Source.Error($"Creature には Animal または Monster の ID を指定してください。「{s.Creature}」", "creature");
                if (type.IsUnique && !named.Add(type.Id))
                    throw s.Source.Error($"固有個体「{type.Id}」は図面内で1回だけ指定できます。", "creature");
            }
            if (s.Species != null && CreatureDefinitions.Reference(s.Species)?.Role != Role.Player)
                throw s.Source.Error($"Species には Player の ID を指定してください。「{s.Species}」", "species");
            if (s.Resident is not (null or "random") && (UniqueNPC.Find(s.Resident) == null || !named.Add(s.Resident)))
                throw s.Source.Error($"固有住民「{s.Resident}」が未定義か同じ図面で重複しています。", "resident");
        }
    }

    internal static void SpawnAll(Game g, Site site)
    {
        if (site.FixedSpawnsPlaced || site.Ruined != 0 || site.FixedPlan is not { } plan) return;
        site.FixedSpawnsPlaced = true;
        foreach (var s in plan.spawns)
        {
            int x = site.X + s.X, y = site.Y + s.Y;
            var tile = g.At(x, y, s.Z);
            // A player or a wandering creature can already occupy the site
            // of a structure built during play. Never displace or overlap them.
            if (tile.SiteId != site.Id || !tile.Passable || tile.Up || tile.Down ||
                g.Occupant(x, y, s.Z) != null || g.Player.Distance(x, y, s.Z) == 0) continue;
            if (s.Creature != null)
            {
                var type = CreatureDefinitions.Reference(s.Creature)!;
                if (!type.IsUnique || !g.SpawnedUniqueNpcs.Contains(type.Id))
                    Sim.Create(g, type, x, y, site.Id, s.Z);
                continue;
            }
            var profile = s.Resident == "random" ? null : UniqueNPC.Find(s.Resident!);
            if (profile != null && !g.SpawnedUniqueNpcs.Add(profile.Id)) continue;
            var species = s.Species == null ? null : CreatureDefinitions.Reference(s.Species);
            Society.Person(g, site, x, y, Role.Resident, tile.Facility, s.Z, profile, species);
        }
    }
}
