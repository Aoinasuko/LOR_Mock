namespace Resanagia;

public sealed record Wildfire(int X, int Y, int Z, int? Source, Dose[] Contact, bool Magic,
    long Start, long End, int Depth);

public sealed record AshBed(int X, int Y, int Z, long Since);

public partial class Game
{
    public Dictionary<long, Wildfire> Fires = [];
    public Dictionary<long, AshBed> Ash = [];
    internal bool FireContact;
}

public partial class Actor
{
    // Two fast steps can share a world tick, even if the game was saved between steps.
    public long LastFlame = -1;
}

public static partial class Sim
{
    internal static bool Ablaze(Game g, int x, int y, int z) =>
        g.Fires.Count != 0 && g.Fires.ContainsKey(Game.Index(x, y, z));

    static bool Vegetation(Game g, Tile tile, int x, int y, int z) =>
        tile.Terrain is Terrain.Tree or Terrain.Grass or Terrain.Berry ||
        tile.Terrain == Terrain.Ground && Farming.At(g, x, y, z) != null;

    static bool Tinder(Item i) => i.Rarity != Rarity.Unique && MaterialDefinitions.Of(i)?.Burns == true;
    internal static bool Fuel(Game g, int x, int y, int z, HashSet<long>? loose = null)
    {
        Tile tile = g.At(x, y, z);
        if (tile.Aquatic || tile.Open && tile.Rope == null || tile.Terrain is Terrain.Water or Terrain.Sea or Terrain.Fall or Terrain.Oasis or Terrain.Lava)
            return false;
        long key = Game.Index(x, y, z);
        if (Vegetation(g, tile, x, y, z) || tile.Rope != null || tile.WoodFence) return true;
        bool Burns(string? id) => id != null && MaterialDefinitions.All.GetValueOrDefault(id)?.Burns == true;
        if (Burns(tile.BridgeMaterial) || Burns(tile.FloorMaterial) || Burns(tile.Pillar) ||
            g.Furnishings.TryGetValue(key, out var work) && Burns(work.MaterialId)) return true;
        return loose?.Contains(key) ?? g.Ground.Any(i => i.X == x && i.Y == y && i.Z == z && Tinder(i));
    }

    internal static void Ignite(Game g, int x, int y, int z, Actor? source, Dose[] contact, bool magic = false)
    {
        if (!g.Inside(x, y, z) || g.FireContact) return;
        long key = Game.Index(x, y, z);
        if (g.Fires.TryGetValue(key, out var existing))
        {
            // The impact of a compound spell supplies all doses after the individual hit.
            if (existing.Depth == 0 && existing.Start == g.Turn && contact.Length > 0)
                g.Fires[key] = existing with { Contact = contact, Magic = magic, Source = source?.Id };
            return;
        }
        if (!Fuel(g, x, y, z)) return;
        if (contact.Length == 0) contact = [new(Essence.Damage, 3, 100) { Element = "fire", Wound = "Burn" }];
        Kindle(g, x, y, z, source?.Id, contact, magic, 0);
    }

    static void Kindle(Game g, int x, int y, int z, int? owner, Dose[] contact, bool magic, int depth)
    {
        long key = Game.Index(x, y, z);
        Tile t = g.At(x, y, z);
        if (Vegetation(g, t, x, y, z))
        {
            bool plant = t.Terrain is Terrain.Tree or Terrain.Berry || Farming.At(g, x, y, z) != null;
            if (z == 0) t = g.Pin(x, y);
            t.Terrain = plant ? Terrain.BurntPlant : Terrain.BurntGround;
            t.VillageCrop = null;
            g.Plots.Remove(key);
            g.Colonies.Remove(key);
            g.Regrows.Remove(key);
            g.Ash[key] = new(x, y, z, g.Turn);
        }
        g.Fires[key] = new(x, y, z, owner, contact, magic, g.Turn, g.Turn + 5 + EffectRoll(g, 6), depth);
        FlameContact(g, x, y, z);
    }

    internal static void IgniteFormula(Game g, int x, int y, int z, Actor? source, Formula f, int bonus = 0)
    {
        if (!Discipline.ContactFire(f)) return;
        var doses = f.Effects.Where(d => d.When == Trigger.Contact)
            .Select(d => d with { Power = Math.Clamp(d.Power + bonus, 1, 35) }).ToArray();
        Ignite(g, x, y, z, source, doses, f.Spell);
    }

    internal static void TouchFire(Game g, Actor a)
    {
        if (g.Fires.Count == 0 || !a.Alive || g.FireContact || a.LastFlame == g.Turn ||
            !g.Fires.TryGetValue(Game.Index(a.X, a.Y, a.Z), out var fire)) return;
        a.LastFlame = g.Turn;
        var source = fire.Source == g.Player.Id ? g.Player :
            fire.Source is int id ? g.Actors.Find(actor => actor.Id == id) : null;
        g.FireContact = true;
        try
        {
            using var impact = new ItemGuard.Impact(g);
            foreach (var dose in fire.Contact)
            {
                if (!a.Alive) break;
                Exposure.Apply(g, a, dose, Encounter.Drift, source: source, magic: fire.Magic, reflectable: false);
            }
        }
        finally { g.FireContact = false; }
    }

    internal static void AdvanceFire(Game g)
    {
        if (g.Ash.Count > 0 && g.Turn % Game.TurnsPerDay == 0) RegrowGrass(g);
        if (g.Fires.Count == 0) return;
        // One fuel index per tick. New fronts only advance on the next world tick.
        var loose = g.Ground.Where(Tinder).Select(i => Game.Index(i.X, i.Y, i.Z)).ToHashSet();
        var active = g.Fires.ToArray();
        foreach (var (key, fire) in active)
        {
            var t = g.At(fire.X, fire.Y, fire.Z);
            if (fire.End < g.Turn || t.Aquatic || t.Terrain is Terrain.Water or Terrain.Sea or Terrain.Oasis or Terrain.Fall)
            {
                g.Fires.Remove(key);
                continue;
            }
            if (fire.Depth >= 5 || fire.Start >= g.Turn) continue;
            foreach (var (dx, dy) in Steps)
            {
                int x = fire.X + dx, y = fire.Y + dy, z = fire.Z;
                if (!g.Inside(x, y, z) || Ablaze(g, x, y, z) || !Fuel(g, x, y, z, loose) || EffectRoll(g, 100) >= 40) continue;
                Kindle(g, x, y, z, fire.Source, fire.Contact, fire.Magic, fire.Depth + 1);
            }
        }
        // Off-screen actors and other floors burn at the same world rate.
        TouchFire(g, g.Player);
        for (int i = g.Actors.Count - 1; i >= 0; --i) TouchFire(g, g.Actors[i]);
        foreach (var (key, fire) in active)
            if (fire.End <= g.Turn) g.Fires.Remove(key);
    }

    internal static void RegrowGrass(Game g)
    {
        List<long> restore = [];
        foreach (var (key, ash) in g.Ash)
        {
            if (g.Fires.ContainsKey(key)) continue;
            Tile t = g.At(ash.X, ash.Y, ash.Z);
            if (t.Terrain is not (Terrain.BurntPlant or Terrain.BurntGround)) { restore.Add(key); continue; }
            if (g.Turn - ash.Since < Game.TurnsPerDay) continue;
            if (t.Tilled || Steps.Any(d => g.Inside(ash.X + d.X, ash.Y + d.Y, ash.Z) &&
                g.At(ash.X + d.X, ash.Y + d.Y, ash.Z) is { Terrain: Terrain.Grass, Tilled: false } &&
                !Ablaze(g, ash.X + d.X, ash.Y + d.Y, ash.Z))) restore.Add(key);
        }
        foreach (long key in restore)
        {
            var ash = g.Ash[key];
            var t = g.At(ash.X, ash.Y, ash.Z);
            if (t.Terrain is Terrain.BurntPlant or Terrain.BurntGround)
                t.Terrain = t.Tilled ? Terrain.Ground : Terrain.Grass;
            g.Ash.Remove(key);
        }
    }
}
