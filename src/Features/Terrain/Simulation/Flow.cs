using System.Text.Json.Serialization;

namespace Resanagia;

// Keep the original opening even after water covers it. A flooded gallery
// still has a solid floor, whereas a flooded shaft can keep flowing down.
public sealed record Flood(Terrain Bed, int? Owner)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int BedDepth { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public long EvaporatesAt { get; init; }
}
public readonly record struct FlowHead(int X, int Y, int Z, int? Owner)
{
    internal long Key => Game.Index(X, Y, Z);
}

public partial class Tile
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Flood? Flood;
}

public partial class Game
{
    public Dictionary<long, FlowHead> FlowFront = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SortedDictionary<long, List<FlowHead>>? Evaporation;
}

public partial class Actor
{
    internal long SweptAt;
}

public static partial class Sim
{
    static bool Liquid(Tile t) => t.BridgeMaterial == null &&
        t.Terrain is Terrain.Water or Terrain.Sea or Terrain.Oasis or Terrain.Fall or Terrain.Lava;

    static bool Drain(Tile t) => t.BridgeMaterial == null &&
        (t.Down || t.Open || t.Flood?.Bed is Terrain.Chasm or Terrain.Cliff);

    static bool Space(Tile t) => t.BridgeMaterial == null && t.Facility == Facility.None &&
        t.Terrain is Terrain.Chasm or Terrain.Cliff or Terrain.Stairs or Terrain.Floor or Terrain.Ground or Terrain.Grass or Terrain.Berry;

    // The world has ordinary solid floors as well as open air. Only unlined
    // pools over a newly exposed cavity, ladders and holes drain vertically.
    static FlowHead? Outlet(Game g, FlowHead from)
    {
        var (x, y, z, owner) = from;
        var here = g.At(x, y, z);
        if (!Liquid(here)) return null;
        if (z > Game.MinZ)
        {
            var below = g.At(x, y, z - 1);
            if (Space(below) && (Drain(here) || here.Flood == null &&
                (below.Mine || below.Open || below.Up || here.SiteId == 0)))
                return new(x, y, z - 1, owner);
        }
        // A lower outlet takes priority over spreading along a tunnel.
        FlowHead? gallery = null;
        foreach (var (dx, dy) in Cardinal)
        {
            int nx = x + dx, ny = y + dy;
            var edge = g.At(nx, ny, z);
            if (!Space(edge)) continue;
            if (Drain(edge) && (edge.Open || edge.Rope?.Hanging == true || edge.Mine || edge.SiteId == 0) &&
                z > Game.MinZ && Space(g.At(nx, ny, z - 1)))
                return new(nx, ny, z, owner);
            if (z < 0 && edge.Mine && !edge.Open) gallery ??= new(nx, ny, z, owner);
        }
        return gallery;
    }

    static void QueueFlow(Game g, FlowHead head)
    {
        if (!g.FlowFront.ContainsKey(head.Key) && Outlet(g, head) != null)
            g.FlowFront.Add(head.Key, head);
    }

    internal static string FlowHint(Game g, int x, int y, int z)
    {
        if (!g.FlowFront.TryGetValue(Game.Index(x, y, z), out var head) || Outlet(g, head) is not { } to) return "";
        string way = to.Z < z ? Loc.T("Text.Flow.FlowHint.01") : to.X > x ? Loc.T("Text.Flow.FlowHint.02") : to.X < x ? Loc.T("Text.Flow.FlowHint.03") : to.Y > y ? Loc.T("Text.Flow.FlowHint.04") : Loc.T("Text.Flow.FlowHint.05");
        return Loc.T("Text.Flow.FlowHint.08", (g.At(x, y, z).Terrain == Terrain.Lava ? Loc.T("Text.Flow.FlowHint.06") : Loc.T("Text.Flow.FlowHint.07")), way);
    }

    // Carving an opening can expose an adjacent pool or the bed of one
    // directly overhead. No other generated tiles need to be visited.
    internal static void OpeningGenerated(Game g, int x, int y, int z)
    {
        if (Liquid(g.At(x, y, z + 1))) QueueFlow(g, new(x, y, z + 1, null));
        foreach (var (dx, dy) in Cardinal)
            if (Liquid(g.At(x + dx, y + dy, z))) QueueFlow(g, new(x + dx, y + dy, z, null));
    }

    // Producers notify only changed cells. This also catches a shaft opened
    // beside the river above a newly dug layer, without sampling distant land.
    public static void FlowChanged(Game g, int x, int y, int z, Actor? cause = null)
    {
        void Check(int cx, int cy, int cz)
        {
            var t = g.At(cx, cy, cz);
            if (Liquid(t)) QueueFlow(g, new(cx, cy, cz, cause?.Id ?? t.Flood?.Owner));
        }
        for (int level = z; level <= Math.Min(z + 1, Game.MaxZ); level++)
        {
            Check(x, y, level);
            foreach (var (dx, dy) in Cardinal) Check(x + dx, y + dy, level);
        }
    }

    static void Carry(Game g, FlowHead from, FlowHead to, bool lava, FlowRule rule)
    {
        var p = g.Player;
        var a = p.Distance(from.X, from.Y, from.Z) == 0 ? p : g.Occupant(from.X, from.Y, from.Z);
        if (a == null || !a.Alive || a.SweptAt == g.Turn || CanFly(a) && !Immobilized(a) && a.Z >= 0 ||
            p.Distance(to.X, to.Y, to.Z) == 0 || g.Occupant(to.X, to.Y, to.Z) != null ||
            !rule.Carries(g, from, to, a)) return;
        bool visible = Witnessed(g, null, a);
        (a.X, a.Y, a.Z) = (to.X, to.Y, to.Z);
        a.SweptAt = g.Turn;
        StatusDefinitions.Wake(g, a);
        if (a.Z < 0) a.Boat = false;
        if (!lava) Extinguish(g, a);
        if (a == p && to.Z != from.Z) WitnessTransition(g, from.X, from.Y, from.Z);
        if (visible || Witnessed(g, null, a))
            g.Log(Loc.T("Log.Flow.Carry.03", Who(g, a), (lava ? Loc.T("Log.Flow.Carry.01") : Loc.T("Log.Flow.Carry.02")), Game.LevelName(a.Z)));
        Arrive(g, a);
        if (a == p && p.Alive) EnterTile(g);
    }

    // Resolve a contact once at the newly flooded cell. Each pair of different
    // liquids reacts when the later one arrives, never on every stable tick.
    static void FlowReaction(Game g, FlowHead from, FlowHead to, bool lava, FlowRule rule)
    {
        void Apply(FlowHead cell, Essence effect, int power)
        {
            var a = g.Player.Distance(cell.X, cell.Y, cell.Z) == 0 ? g.Player : g.Occupant(cell.X, cell.Y, cell.Z);
            if (a is { Alive: true }) Flora.Apply(g, a, effect, power, Originator(g, from.Owner),
                contactSlot: effect == Essence.Heal ? HealingContact(g, a) : null);
        }
        if (rule.Contact is { } effect) Apply(to, effect, rule.Power);
        if (rule.Handler is { } handler) WorldMod.Notify(g, handler, () => handler.OnAdvanced(g, from, to));
        if (rule.Mix == null && rule.Handler == null) return;
        foreach (var (dx, dy) in Cardinal)
        {
            var t = g.At(to.X + dx, to.Y + dy, to.Z);
            if (!Liquid(t) || (t.Terrain == Terrain.Lava) == lava) continue;
            FlowHead other = new(to.X + dx, to.Y + dy, to.Z, t.Flood?.Owner);
            if (rule.Mix is { } mix)
            {
                Apply(to, mix, rule.MixPower);
                Apply(other, mix, rule.MixPower);
            }
            if (rule.Handler is { } h) WorldMod.Notify(g, h, () => h.OnMixed(g, to, other));
        }
    }

    internal static void AdvanceFlow(Game g)
    {
        if (g.FlowFront.Count > 0) SpreadFlow(g);
        ExpireFloods(g);
    }

    // Only cells actually filled by a flow are scheduled. Natural seas, rivers,
    // lakes and lava sources never enter the queue, even on distant maps.
    internal static void ExpireFloods(Game g)
    {
        if (g.Evaporation is not { } schedule) return;
        List<FlowHead>? openings = null;
        while (schedule.Count > 0)
        {
            var (due, cells) = schedule.First();
            if (due > g.Turn) break;
            schedule.Remove(due);
            foreach (var head in cells)
            {
                var tiles = head.Z == 0 ? g.Surface : g.Levels;
                if (!tiles.TryGetValue(head.Key, out var tile) ||
                    tile.Flood is not { } flood || flood.EvaporatesAt != due) continue;
                tile.Flood = null;
                if (tile.Channel is not (Terrain.Water or Terrain.Lava)) continue;
                var rule = tile.Channel == Terrain.Lava ? FlowRules.Lava : FlowRules.Water;
                g.FlowFront.Remove(head.Key);
                tile.Depth = flood.BedDepth;
                if (tile.BridgeMaterial == null) tile.Terrain = flood.Bed;
                else tile.UnderBridge = flood.Bed;
                if (rule.Handler is { } handler)
                    WorldMod.Notify(g, handler, () => handler.OnEvaporated(g, head));
                if (tile.Open) (openings ??= []).Add(head);
            }
        }
        if (schedule.Count == 0) g.Evaporation = null;
        if (openings == null) return;

        // Uncover the entire shaft before testing landings. Resolve the lowest
        // occupants first so an upper swimmer cannot displace a lower one.
        var bottom = new Dictionary<long, int>();
        foreach (var head in openings)
            bottom[head.Key] = head.Z - g.DropDepth(head.X, head.Y, head.Z);
        foreach (var item in g.Ground)
            if (bottom.TryGetValue(Game.Index(item.X, item.Y, item.Z), out int z)) item.Z = z;
        for (int i = 0; i < g.Corpses.Count; i++)
        {
            var body = g.Corpses[i];
            if (bottom.TryGetValue(Game.Index(body.X, body.Y, body.Z), out int z))
                g.Corpses[i] = body with { Z = z };
        }
        foreach (var a in g.Actors.Append(g.Player)
            .Where(a => a.Alive && bottom.ContainsKey(Game.Index(a.X, a.Y, a.Z))).OrderBy(a => a.Z))
        {
            if (!a.Alive || CanFly(a) || !bottom.TryGetValue(Game.Index(a.X, a.Y, a.Z), out int z)) continue;
            int origin = a.Z;
            FindFallLanding(g, a, z, origin);
            LandFall(g, a, origin - a.Z);
        }
    }

    static void SpreadFlow(Game g)
    {
        var active = g.FlowFront;
        g.FlowFront = [];
        // Each source fills one cell per tick. Newly filled cells cannot
        // advance again this tick. Stable pools cost nothing on later turns.
        foreach (var from in active.Values)
        {
            if (Outlet(g, from) is not { } to) continue;
            var source = g.At(from.X, from.Y, from.Z);
            bool lava = source.Terrain == Terrain.Lava;
            var rule = lava ? FlowRules.Lava : FlowRules.Water;
            if (g.Turn % rule.Interval != 0)
            {
                g.FlowFront.TryAdd(from.Key, from);
                continue;
            }
            var t = to.Z == 0 ? g.Pin(to.X, to.Y) : g.At(to.X, to.Y, to.Z);
            long due = rule.EvaporationTurns == 0 ? 0 : g.Turn + rule.EvaporationTurns;
            t.Flood = new(t.Terrain, from.Owner) { BedDepth = t.Depth, EvaporatesAt = due };
            if (due != 0)
            {
                var schedule = g.Evaporation ??= [];
                if (!schedule.TryGetValue(due, out var cells)) schedule.Add(due, cells = []);
                cells.Add(to);
            }
            t.Terrain = lava ? Terrain.Lava : Terrain.Water;
            t.Depth = lava || to.Z > 0 ? 0 : Math.Max(1, -to.Z);
            g.Campfires.Remove(to.Key);
            if (CanSee(g, to.X, to.Y, to.Z))
                g.Log(lava ? Loc.T("Log.Flow.AdvanceFlow.01") : Loc.T("Log.Flow.AdvanceFlow.02"));
            foreach (var field in g.Fields)
            {
                if (field.Formula.Spell || field.X != from.X || field.Y != from.Y || field.Z != from.Z) continue;
                (field.X, field.Y, field.Z) = (to.X, to.Y, to.Z);
                field.SweptAt = g.Turn;
            }
            Carry(g, from, to, lava, rule);
            var occupant = g.Player.Distance(to.X, to.Y, to.Z) == 0 ? g.Player : g.Occupant(to.X, to.Y, to.Z);
            if (lava)
            {
                // Contact also affects an occupant already at the outlet, even
                // if a burning rope sends them to another floor immediately.
                if (occupant is { Alive: true }) LavaContact(g, occupant, t);
                BurnRope(g, to.X, to.Y, to.Z);
            }
            else if (occupant is { Alive: true }) WaterContact(g, occupant, t);
            if (rule.Handler != null || rule.Contact != null || rule.Mix != null)
                FlowReaction(g, from, to, lava, rule);
            QueueFlow(g, to);
            QueueFlow(g, from);
        }
    }

    // A vial is too small to flood a cell or sweep a creature away. Its
    // contents fall to the next landing without changing its dose or expiry.
    internal static void DrainPotion(Game g, Residue field)
    {
        if (field.Formula.Spell || field.SweptAt == g.Turn) return;
        int original = field.Z;
        while (field.Z > Game.MinZ && Drain(g.At(field.X, field.Y, field.Z)))
        {
            var below = g.At(field.X, field.Y, field.Z - 1);
            if (!below.Open && !below.Passable) break;
            field.Z--;
        }
        if (field.Z != original) field.Entered.Clear();
    }
}
