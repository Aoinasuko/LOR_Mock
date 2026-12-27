using System.Text.Json.Serialization;

namespace Resanagia;

public partial class Tile
{
    // A floor may carry furniture. Each staircase is one edge, recorded
    // at both ends. A landing can serve flights of two different materials.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? FloorMaterial;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? StairAbove;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? StairBelow;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public Terrain UnderFloor;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public Terrain UnderStairs;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public bool Sturdy, Lift;
    internal bool BuiltSteps => StairAbove != null || StairBelow != null;
    internal bool BuiltLevel => FloorMaterial != null || BuiltSteps;
}

public partial class Game
{
    // Surface column -> highest surviving player floor. Keep 0 for exposed
    // air left by demolition so future sites cannot overwrite a modified level.
    public Dictionary<long, int> BuiltHeight = [];
}

internal static class Storeys
{
    static string Material(string id) => MaterialDefinitions.All[id].Name;
    public static string Name(Tile t) => t.Lift ? Construction.Plans["lift"].Name :
        t.StairAbove is { } up ? Material(up) + Loc.Text("Runtime.Storeys.Name.01") :
        t.StairBelow == null && t.Sturdy ? Construction.Plans["sturdyFloor"].Name :
        t.StairBelow is { } down ? Material(down) + Loc.Text("Runtime.Storeys.Name.02") : Material(t.FloorMaterial!) + Loc.Text("Runtime.Storeys.Name.03");

    public static string Description(Tile t)
    {
        if (t.Lift) return Loc.T("Storeys.LiftUse");
        if (t.Sturdy && !t.BuiltSteps) return Loc.T("Storeys.Sturdy", Stability.SturdySpan);
        List<string> lines = [];
        if (t.StairAbove is { } up) lines.Add(Loc.T("Runtime.Storeys.Description.01", Material(up)));
        if (t.StairBelow is { } down) lines.Add(Loc.T("Runtime.Storeys.Description.02", Material(down)));
        if (t.FloorMaterial is { } floor) lines.Add(Loc.T("Runtime.Storeys.Description.03", Material(floor)));
        if (t.BuiltSteps)
            lines.Add(Loc.Text("Runtime.Storeys.Description.04"));
        else lines.Add(Loc.Text("Runtime.Storeys.Description.05"));
        return string.Join("\n", lines);
    }

    static bool Hole(Terrain t) => t is Terrain.Chasm or Terrain.Cliff;

    static string Clear(Game g, int x, int y, int z)
    {
        if (!g.Inside(x, y, z)) return z > 0 ? "" : Loc.T("Text.Storeys.Clear.01");
        var t = g.At(x, y, z);
        if (t.Flood != null || t.Aquatic || t.Terrain is Terrain.Lava or Terrain.Oasis or Terrain.Fall or Terrain.Water)
            return Loc.T("Text.Storeys.Clear.02");
        if (z == 0 && g.Camps.Any(c => !c.Destroyed && Math.Max(Math.Abs(c.X - x), Math.Abs(c.Y - y)) <= 4))
            return Loc.T("Text.Storeys.Clear.03");
        if (t.Pillar != null || t.FaithAltar != null || Construction.At(g, x, y, z) != null || Heritage.At(g, x, y, z) != null)
            return Loc.T("Text.Storeys.Clear.04");
        if (t.BandId != 0 || t.BoardId != 0 || t.ShelfId != 0 || t.Facility != Facility.None ||
            t.SiteId != 0 && !t.Open && !t.BuiltLevel && g.Site(t.SiteId) is not { PlayerFounded: true })
            return Loc.T("Text.Storeys.Clear.05");
        long k = Game.Index(x, y, z);
        if (g.Occupant(x, y, z) != null || g.Ground.Any(i => (i.X, i.Y, i.Z) == (x, y, z)) ||
            Cooking.Burning(g, x, y, z) || Discipline.At(g, x, y, z) != null)
            return Loc.T("Text.Storeys.Clear.06");
        if (Farming.At(g, x, y, z) != null || g.Plots.ContainsKey(k) || g.Colonies.ContainsKey(k))
            return Loc.T("Text.Storeys.Clear.07");
        if (t.Rope != null || t.Terrain == Terrain.Stairs && !t.BuiltSteps) return Loc.T("Text.Storeys.Clear.08");
        return t.Open || t.Terrain is Terrain.Ground or Terrain.Grass or Terrain.Floor or Terrain.Stairs or Terrain.Bridge
            ? "" : Loc.T("Text.Storeys.Clear.09");
    }

    public static string Obstruction(Game g, BuildingPlan plan, int x, int y)
    {
        int z = g.Player.Z;
        bool air = !g.Inside(x, y, z);
        string blocked = Clear(g, x, y, z);
        if (blocked != "") return blocked;
        var t = g.At(x, y, z);
        if (plan.IsFloor)
        {
            if (!air && (t.BuiltLevel || t.BridgeMaterial != null || t.Terrain == Terrain.Floor))
                return Loc.T("Text.Storeys.Obstruction.01");
            bool sturdy = plan.Kind == BuildingKind.SturdyFloor;
            int span = sturdy ? Stability.SturdySpan : Stability.Radius - 1;
            if (air && !sturdy && !g.Inside(x, y, z - 1)) return Loc.T("Text.Storeys.Obstruction.02");
            if ((air || t.Open) && Stability.Distance(g, x, y, z - 1, span: span) > span)
                return Loc.T("Text.Storeys.Obstruction.03", span);
            return "";
        }
        if (air) return Loc.T("Text.Storeys.Obstruction.04");
        int low = t.Open ? z - 1 : z;
        if (low < Game.MinZ || low >= Game.MaxZ) return Loc.T("Text.Storeys.Obstruction.05");
        int high = low + 1;
        blocked = Clear(g, x, y, z == low ? high : low);
        if (blocked != "") return blocked;
        var foot = g.At(x, y, low);
        var head = g.At(x, y, high);
        if (foot.Open || !foot.Walkable) return Loc.T("Text.Storeys.Obstruction.06");
        if (foot.Up || head.Down) return Loc.T("Text.Storeys.Obstruction.07");
        bool lift = plan.Kind == BuildingKind.Lift;
        if (foot.BuiltSteps && foot.Lift != lift || head.BuiltSteps && head.Lift != lift)
            return Loc.T("Storeys.Mixed");
        if (high <= 0 && !head.Open && head.FloorMaterial == null && !head.BuiltSteps)
            return Loc.T("Text.Storeys.Obstruction.08");
        return "";
    }

    static Tile Edit(Game g, int x, int y, int z)
    {
        if (z == 0) return g.Pin(x, y);
        var key = Game.Index(x, y, z);
        if (g.Levels.TryGetValue(key, out var t)) return t;
        if (z < 0) throw new InvalidOperationException(Loc.Text("Runtime.Storeys.Edit.01"));
        // Overhanging reinforced floors need a real column of air underneath
        // them, so a collapse can fall through to the next solid surface.
        var below = g.Inside(x, y, z - 1) ? g.At(x, y, z - 1) : Edit(g, x, y, z - 1);
        return g.Levels[key] = new Tile { Terrain = Terrain.Chasm, Biome = below.Biome, Height = g.At(g.Player.X, g.Player.Y, g.Player.Z).Height + 4 * (z - g.Player.Z) };
    }

    static void Floor(Game g, int x, int y, int z, Tile tile, string id, bool sturdy = false, bool generated = false)
    {
        tile.UnderFloor = tile.Terrain;
        tile.Terrain = Terrain.Floor;
        tile.FloorMaterial = id;
        tile.Sturdy = sturdy;
        long column = Game.Index(x, y, 0);
        if (!generated && z >= 0) g.BuiltHeight[column] = Math.Max(z, g.BuiltHeight.GetValueOrDefault(column));
    }

    public static void Build(Game g, BuildingPlan plan, WorkshopPart part, int x, int y)
    {
        int z = g.Player.Z;
        var t = Edit(g, x, y, z);
        if (plan.IsFloor)
        {
            bool sturdy = plan.Kind == BuildingKind.SturdyFloor;
            Floor(g, x, y, z, t, part.Id, sturdy);
            g.Log(Loc.T(sturdy ? "Storeys.SturdyBuilt" : "Log.Storeys.Build.01", part.Material.Name));
            Stability.Changed(g, x, y, z);
            return;
        }
        int low = t.Open ? z - 1 : z;
        bool lift = plan.Kind == BuildingKind.Lift;
        Link(g, x, y, low, part.Id, lift);
        g.Log(Loc.T(lift ? "Storeys.LiftBuilt" : "Log.Storeys.Build.02", part.Material.Name, Game.LevelName(low), Game.LevelName(low + 1)));
        Stability.Changed(g, x, y, low);
        Sim.FlowChanged(g, x, y, low + 1, g.Player);
    }

    static void Link(Game g, int x, int y, int low, string material, bool lift, bool generated = false)
    {
        var bottom = Edit(g, x, y, low);
        var top = Edit(g, x, y, low + 1);
        if (top.Open) Floor(g, x, y, low + 1, top, material, generated: generated);
        if (!bottom.BuiltSteps) bottom.UnderStairs = bottom.Terrain;
        if (!top.BuiltSteps) top.UnderStairs = top.Terrain;
        bottom.Terrain = top.Terrain = Terrain.Stairs;
        bottom.StairAbove = top.StairBelow = material;
        bottom.Lift = top.Lift = lift;
        bottom.Up = top.Down = true;
    }

    // World generation installs the same removable supports and landings as
    // player construction, without consuming materials or advancing time.
    static void GreatTree(Game g, int x, int y, int z, string planId)
    {
        var t = Edit(g, x, y, z);
        var work = new Furnishing { PlanId = planId, MaterialId = "oak", X = x, Y = y, Z = z, Original = t.Terrain };
        g.Furnishings.Add(Game.Index(x, y, z), work);
        t.Terrain = work.Plan.Kind == BuildingKind.Wall ? Terrain.Wall : Terrain.Floor;
    }

    internal static void TreeWall(Game g, int x, int y, int z) => GreatTree(g, x, y, z, "treeWall");
    internal static void TreePillar(Game g, int x, int y, int z) => GreatTree(g, x, y, z, "treePillar");
    internal static void SturdyFloor(Game g, int x, int y, int z) => Floor(g, x, y, z, Edit(g, x, y, z), "oak", true, generated: true);

    internal static void Lift(Game g, int x, int y, int low, int high)
    {
        if (low < Game.MinZ || high > Game.MaxZ || low >= high) throw new ArgumentOutOfRangeException(nameof(high));
        for (int z = low; z < high; z++) Link(g, x, y, z, "iron", true, generated: true);
    }

    // Every segment must still be present. A broken or flooded landing splits
    // the shaft so neither a distant nor a stale selection can cross the gap.
    internal static IEnumerable<int> Stops(Game g, int x, int y, int z, int direction)
    {
        if (direction is not (1 or -1)) yield break;
        var here = g.At(x, y, z);
        while (here.Lift && here.Terrain == Terrain.Stairs)
        {
            var there = g.At(x, y, z + direction);
            if (!there.Lift || there.Terrain != Terrain.Stairs) yield break;
            if (direction > 0 ? !here.Up || !there.Down : !here.Down || !there.Up) yield break;
            z += direction;
            yield return z;
            here = there;
        }
    }

    static void Restore(Tile tile)
    {
        if (tile.BuiltSteps) return;
        tile.Lift = false;
        if (tile.Flood is { } flood) tile.Flood = flood with { Bed = tile.UnderStairs };
        else tile.Terrain = tile.UnderStairs;
        tile.UnderStairs = default;
    }

    static void Unlink(Game g, int x, int y, int low)
    {
        var bottom = Edit(g, x, y, low);
        var top = Edit(g, x, y, low + 1);
        if (top.Rope != null) Sim.DetachRope(g, x, y, low + 1);
        bottom.Up = top.Down = false;
        bottom.StairAbove = top.StairBelow = null;
        Restore(bottom);
        Restore(top);
    }

    // When a bridge or a storey fails, clear both halves of each affected
    // flight. The landing above will itself be tested for support.
    public static void Detach(Game g, int x, int y, int z)
    {
        var t = g.At(x, y, z);
        if (t.Rope != null) Sim.DetachRope(g, x, y, z);
        if (t.StairAbove != null) Unlink(g, x, y, z);
        if (t.StairBelow != null) Unlink(g, x, y, z - 1);
        if (t.FloorMaterial == null) return;
        t.FloorMaterial = null;
        t.Sturdy = false;
        t.Terrain = t.UnderFloor;
        t.UnderFloor = default;
        long column = Game.Index(x, y, 0);
        if (z < 0 || g.BuiltHeight.GetValueOrDefault(column) != z) return;
        if (z == 0)
        {
            if (!g.Inside(x, y, 1)) g.BuiltHeight.Remove(column);
            return;
        }
        while (--z > 0 && g.At(x, y, z).FloorMaterial == null) { }
        g.BuiltHeight[column] = z;
    }

    public static bool Remove(Game g, int x, int y, int z)
    {
        var p = g.Player;
        if (!p.Alive || p.Distance(x, y, z) > 1 || !g.Inside(x, y, z)) return false;
        var t = g.At(x, y, z);
        if (!t.BuiltLevel) return false;
        string name = Name(t);
        if (t.BuiltSteps)
        {
            int low = t.StairAbove != null ? z : z - 1;
            Unlink(g, x, y, low);
            g.Log(Loc.T("Log.Storeys.Remove.01", name));
            Stability.Changed(g, x, y, low);
            Sim.FlowChanged(g, x, y, low + 1, p);
            return true;
        }
        string blocked = Clear(g, x, y, z);
        if (blocked != "") { g.Log(blocked); return false; }
        if (Hole(t.UnderFloor) && p.Distance(x, y, z) == 0)
        {
            g.Log(Loc.T("Log.Storeys.Remove.02"));
            return false;
        }
        Detach(g, x, y, z);
        g.Log(Loc.T("Log.Storeys.Remove.01", name));
        Stability.Changed(g, x, y, z);
        return true;
    }
}
