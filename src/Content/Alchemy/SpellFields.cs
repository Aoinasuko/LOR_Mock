namespace Resanagia;

public partial class Game
{
    internal bool SpendingAction;
    internal Residue[] ContactFields = [];
    internal readonly Dictionary<long,List<Residue>> EndFields = [];
    internal int IndexedFields = -1;
}

public sealed partial class Residue
{
    public bool OnAction;
    public long Created;
    public char GlyphAt(int x, int y) => !OnAction || Formula.Form != Shape.Sigil ? Symbol :
        (y - Y) switch { -1 => "/-\\"[x - X + 1], 1 => "\\-/"[x - X + 1], _ => x == X ? '*' : '|' };
}

internal static partial class Discipline
{
    internal static int FieldDuration(Shape form, int strength)
    {
        int power = Math.Clamp(strength - 1, 0, 34);
        return form == Shape.Sigil ? 10 + power * 20 / 34 : 50 + power * 50 / 34;
    }

    internal static void Spread(Game g, Formula f, int bonus, Actor? source, int x, int y, int z)
    {
        bool circle = f.Form == Shape.Sigil;
        int power = f.Effects.Max(d => d.Power) + bonus;
        int life = FieldDuration(f.Form, power);
        var hit = Arcana.Impact(f, bonus, 0) with { Radius = circle ? 1 : 0, Duration = life };
        void Add(int cx, int cy)
        {
            int ticks = circle ? life : 2 * (life - g.Roll(6));
            g.Fields.Add(new()
            {
                X = cx, Y = cy, Z = z, Created = g.Turn, End = g.Turn + ticks,
                Owner = source?.Id ?? 0, Party = source != null && (source == g.Player || source.Companion),
                Hostile = source?.Hostile == true, Formula = hit, OnAction = true
            });
            if (ContactFire(hit))
                for (int dx = -hit.Radius; dx <= hit.Radius; dx++)
                for (int dy = -hit.Radius; dy <= hit.Radius; dy++)
                    if (Sim.Clear(g, cx, cy, cx + dx, cy + dy, z))
                        Sim.IgniteFormula(g, cx + dx, cy + dy, z, source, hit);
        }
        Add(x,y);
        if (!circle)
            for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if ((dx != 0 || dy != 0) && g.Inside(x+dx,y+dy,z) && !g.At(x+dx,y+dy,z).Opaque &&
                    Sim.Clear(g,x,y,x+dx,y+dy,z) && g.Roll(100) < 30) Add(x+dx,y+dy);
        g.IndexedFields = -1;
    }

    static void Drift(Game g, Residue field)
    {
        if (field.Formula.Form != Shape.Mist || (g.Turn - field.Created) % 2 != 0 || g.Roll(4) != 0) return;
        int direction = g.Roll(8);
        int code = direction < 4 ? direction : direction + 1;
        int x = field.X + code % 3 - 1, y = field.Y + code / 3 - 1;
        if (!g.Inside(x,y,field.Z) || g.At(x,y,field.Z).Opaque) return;
        (field.X,field.Y) = (x,y);
        if (ContactFire(field.Formula)) Sim.IgniteFormula(g, x, y, field.Z, Owner(g, field), field.Formula);
        g.IndexedFields = -1;
    }

    // Rebuild lazily after a drift, expiry or load. Fields can be far away from every active actor.
    static void Index(Game g)
    {
        g.EndFields.Clear();
        g.ContactFields = g.Fields.Where(f => !f.OnAction).ToArray();
        foreach (var field in g.Fields)
        {
            if (!field.OnAction) continue;
            int r = field.Formula.Radius;
            for (int y = field.Y-r; y <= field.Y+r; y++)
            for (int x = field.X-r; x <= field.X+r; x++)
            {
                long cell = Game.Index(x,y,field.Z);
                if (!g.EndFields.TryGetValue(cell, out var list)) g.EndFields.Add(cell, list = []);
                list.Add(field);
            }
        }
        g.IndexedFields = g.Fields.Count;
    }

    internal static void EndAction(Game g, Actor a)
    {
        if (!a.Alive) return;
        if (a.Poison > 0) Sim.PoisonAction(g, a);
        if (a.Alive && a.BodyClock is { Miasmas.Count: > 0 } clock) Sim.TickMiasma(g, a, clock);
        if (a.Alive && Auras.Power(a, Essence.Shutter) is > 0 and var power)
            Auras.StrikeAdjacent(g, a, power);
        if (!a.Alive || g.Fields.Count == 0) return;
        if (g.IndexedFields != g.Fields.Count) Index(g);
        if (!g.EndFields.TryGetValue(Game.Index(a.X,a.Y,a.Z), out var fields)) return;
        foreach (var field in fields)
        {
            if (!a.Alive || !Within(g, field, a.X,a.Y,a.Z) ||
                field.Formula.Form == Shape.Sigil && Sim.CanFly(a)) continue;
            var owner = Owner(g,field);
            foreach (var dose in field.Formula.Effects)
            {
                if (!a.Alive) return;
                if (dose.When == Trigger.Inhaled && a.HasTrait("Breathless")) continue;
                if (Exposure.Apply(g, a, dose, Encounter.Drift, source: owner, magic: field.Formula.Spell,
                    hitSlot: dose.When == Trigger.Inhaled ? null : Sim.HitLocation(g, a), reflectable: false)
                    && owner == g.Player && a != owner && !a.Companion && !a.Hostile && Harmful(dose.Effect))
                    Sim.Provoke(g,a);
            }
        }
    }
}
