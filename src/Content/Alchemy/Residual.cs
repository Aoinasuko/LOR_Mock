namespace Resanagia;

public sealed partial class Residue
{
    public required Formula Formula { get; init; }
    public int X, Y, Z, Owner, Bonus;
    public int Corrosion;
    public long End;
    internal long SweptAt = -1;
    public bool Armed, Party, Hostile;
    public bool Repeating;
    public Dictionary<int, long> Entered = [];
    public char Symbol => Armed ? '!' : Formula.Form == Shape.Mist ? '%' : Formula.Spell ? '*' : '~';
}

public partial class Game
{
    public List<Residue> Fields = [];
}

internal static partial class Discipline
{
    static bool Within(Game g, Residue field, int x, int y, int z)
    {
        int radius = field.Armed ? 0 : field.Formula.Radius;
        return field.End >= g.Turn && field.Z == z && Math.Max(Math.Abs(x - field.X), Math.Abs(y - field.Y)) <= radius &&
            SpellShapes.Contains(g, field.Formula, x - field.X, y - field.Y) &&
            !g.At(x, y, z).Opaque &&
            Sim.Clear(g, field.X, field.Y, x, y, z);
    }

    public static Residue? At(Game g, int x, int y, int z) =>
        g.Fields.LastOrDefault(field => Within(g, field, x, y, z));

    public static IEnumerable<Residue> Covering(Game g, int x, int y, int z) =>
        g.Fields.Where(field => Within(g, field, x, y, z));

    static bool Affects(Game g, Residue field, Actor target) =>
        target.Alive && Within(g, field, target.X, target.Y, target.Z) &&
        Affects(g, field.Formula, field.Party, field.Hostile, target);

    internal static bool Affects(Game g, Formula f, bool party, bool hostile, Actor target)
    {
        if (!f.Spell) return true;
        bool ally = target == g.Player || target.Companion;
        return (party, f.Offensive) switch
        {
            (true, true) => target.Hostile && !ally,
            (true, false) => ally,
            (false, true) => hostile ? ally || target.Role == Role.Guard && !target.Hostile : target.Hostile && !ally,
            _ => !ally && target.Hostile == hostile
        };
    }

    static Actor? Owner(Game g, Residue field) => g.Player.Id == field.Owner ? g.Player :
        g.Actors.Find(a => a.Id == field.Owner);

    static bool ContactField(Formula f) => !f.Spell || f.Form is Shape.Mist or Shape.Trap;

    // Only unconditional contact fire reaches an empty tile. Effects that
    // need a victim (inhalation, wounds, chance rolls) ignite on application.
    internal static bool ContactFire(Formula f) => f.Effects.Any(d =>
        d.When == Trigger.Contact && d.Chance >= 100 &&
        (d.Effect is Essence.Fire or Essence.Ignite or Essence.Pillar or Essence.Scorch or Essence.BurnPaper ||
         d.Element == "fire"));

    internal static bool BurningField(Residue field) =>
        !field.Armed && ContactField(field.Formula) && ContactFire(field.Formula);

    static void Visit(Game g, Residue field, Actor target, bool thrown = false)
    {
        if (!Affects(g, field, target))
        {
            field.Entered.Remove(target.Id);
            return;
        }
        if (field.Armed)
        {
            field.Armed = false;
            field.End = g.Turn + field.Formula.Duration;
            if (Sim.CanSee(g, field.X, field.Y, field.Z)) g.Log(Loc.T("Log.Residual.Visit.01", Loc.Label(field.Formula.Name)));
            // A trap triggers once, even if several creatures enter in one tick.
            Pulse(g, field);
            return;
        }
        var f = field.Formula;
        using var impact = new ItemGuard.Impact(g);
        bool entering = field.Entered.TryAdd(target.Id, g.Turn);
        if (entering && !f.Spell && f.Form is Shape.Pool or Shape.Splash or Shape.Coat) Sim.Wet(g, target);
        if (entering && field.Corrosion > 0) Sim.Corrode(g, target, field.Corrosion);
        if (field.Repeating)
        {
            if (!entering && field.Entered[target.Id] == g.Turn) return;
            field.Entered[target.Id] = g.Turn;
            entering = true;
        }
        if (entering && !ContactField(f)) return;
        if (!entering)
        {
            long entry = field.Entered[target.Id];
            if (entry < 0 || g.Turn - entry < SpellShapes.Delay(f)) return;
            field.Entered[target.Id] = -1; // already resolved until this actor leaves
        }
        var source = Owner(g, field);
        // A broken vial hits one part once. Entry tracking also covers the
        // direct hit, so the new puddle cannot immediately dose it again.
        int? part = thrown && entering && target.X == field.X && target.Y == field.Y
            ? Sim.HitLocation(g, target) : null;
        foreach (var d in f.Effects)
        {
            if (!target.Alive) return;
            if ((d.When == Trigger.Stay) == entering) continue;
            if (part is int slot
                ? PotionMixing.Apply(g, target, d with { Power = d.Power + field.Bonus }, source, slot)
                : Exposure.Apply(g, target, d, entering ? Encounter.Drift : Encounter.Stay, field.Bonus, source, f.Spell))
            {
                // The effect itself may just have recruited the target.
                if (source == g.Player && target.Alive && target != source && Harmful(d.Effect) && !target.Hostile && !target.Companion)
                    Sim.Provoke(g, target);
                if (target == g.Player) g.Log(Loc.T("Log.Residual.Visit.02", Loc.Label(f.Name), Loc.Label(Flora.Label(d.Effect))));
            }
        }
    }

    static void Pulse(Game g, Residue field, bool thrown = false)
    {
        for (int i = 0, count = g.Actors.Count; i <= count; i++)
        {
            var actor = i == count ? g.Player : g.Actors[i];
            bool wasArmed = field.Armed;
            Visit(g, field, actor, thrown);
            if (wasArmed && !field.Armed) return;
        }
        if (!BurningField(field)) return;
        int radius = field.Formula.Radius;
        for (int y = field.Y - radius; y <= field.Y + radius; y++)
            for (int x = field.X - radius; x <= field.X + radius; x++)
                if (Within(g, field, x, y, field.Z))
                    Sim.IgniteFormula(g, x, y, field.Z, Owner(g, field), field.Formula, field.Bonus);
    }

    // An entry may happen between ticks (a fast actor can leave again before
    // the next tick). Only this path records contact, never a dwell pulse.
    public static void Cross(Game g, Actor actor)
    {
        if (g.Fields.Count == 0) return;
        if (g.IndexedFields != g.Fields.Count) Index(g);
        foreach (var field in g.ContactFields)
            if (field.Armed || !field.Entered.ContainsKey(actor.Id) || !Affects(g, field, actor))
                Visit(g, field, actor);
    }

    public static void Tick(Game g)
    {
        if (g.Fields.Count == 0) return;
        if (g.Fields.RemoveAll(f => f.OnAction ? f.End <= g.Turn : f.End < g.Turn) > 0) g.IndexedFields = -1;
        foreach (var field in g.Fields.ToArray())
        {
            if (field.End < g.Turn) continue;
            if (field.OnAction) { Drift(g,field); continue; }
            Sim.DrainPotion(g, field);
            Pulse(g, field);
        }
    }

    public static void Place(Game g, Formula f, int bonus, Actor source, int x, int y, int z, bool thrown = false)
    {
        if (f.Spell && f.Form is Shape.Mist or Shape.Spore or Shape.Sigil) { Spread(g,f,bonus,source,x,y,z); return; }
        bool trap = f.Spell && f.Form == Shape.Trap;
        var field = new Residue
        {
            Formula = f,
            X = x,
            Y = y,
            Z = z,
            Owner = source.Id,
            Bonus = bonus,
            End = g.Turn + (trap ? 72 : f.Duration),
            Armed = trap,
            Party = source == g.Player || source.Companion,
            Hostile = source.Hostile
        };
        Sim.DrainPotion(g, field);
        if (f.Duration > 0)
        {
            g.Fields.RemoveAll(r => r.X == x && r.Y == y && r.Z == field.Z && r.Formula.Id == f.Id && r.Owner == source.Id);
            g.Fields.Add(field);
            g.IndexedFields = -1;
        }
        Pulse(g, field, thrown);
    }

    public static bool CanThrow(Game g, Formula f, int x, int y)
    {
        var p = g.Player;
        return !f.Spell && p.Distance(x, y) <= f.Range && g.Inside(x, y, p.Z) &&
            g.At(x, y, p.Z) is { Passable: true } or { Open: true } &&
            Sim.CanSee(g, x, y, p.Z) && Sim.Clear(g, p.X, p.Y, x, y, p.Z);
    }
}
