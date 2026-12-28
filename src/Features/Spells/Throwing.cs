namespace Resanagia;

public static partial class Society
{
    internal static bool Throwable(Item item) => !Markets.Unpaid(item) && item.Kind != Kind.Blood;
    internal static bool Shatters(Item item) => item.Kind == Kind.Potion && item.Rarity != Rarity.Unique && !Wonders.IsArtifact(item);
    internal static int PuddleTurns(Formula? formula) => formula is { Duration: > 0 } ? formula.Duration : 3;

    internal static Formula Missile(Game g, Item item)
    {
        bool shatters = Shatters(item);
        if (shatters && item.Formula is { Spell: false } f)
            return f with { Form = Shape.Pool, Duration = PuddleTurns(f) };
        Dose[] doses = shatters ? PotionMixing.FixedDoses(item).ToArray() : [];
        return new("throw-" + item.Id, item.Label, g.Year, 0, "", "", doses, "", false,
            !shatters || doses.Any(d => Discipline.Harmful(d.Effect)), 0, 5, 0,
            shatters ? Shape.Pool : Shape.Splash, shatters ? PuddleTurns(null) : 0);
    }

    internal static bool Hurl(Game g, Item item, int x, int y)
    {
        var p = g.Player;
        if (!p.Bag.Contains(item) || !Throwable(item)) return false;
        var f = Missile(g, item);
        if (!Discipline.CanThrow(g, f, x, y) || p.Distance(x, y) == 0 && item.Kind != Kind.Potion) return false;
        p.Bag.Remove(item);
        CombatVisuals.Flight(g, p, Sim.Line(p.X, p.Y, x, y), false, Ink.Gold);
        if (Shatters(item))
        {
            g.Log(Loc.T("Throw.Shatter", item.Label));
            ItemKnowledge.Learn(g, item);
            Discipline.Place(g, f, item.Formula == null ? 0 : Discipline.Bonus(item), p, x, y, p.Z, thrown: true);
            ModHooks.Used(g, p, item);
        }
        else
        {
            g.Log(Loc.T("Log.Residual.Throw.01", item.Label));
            Put(g, item, x, y, p.Z);
            if (g.Occupant(x, y, p.Z) is { Alive: true } victim)
            {
                Sim.Provoke(g, victim);
                int part = Sim.HitLocation(g, victim);
                int power = Protection.Absorb(g, victim, part, Math.Clamp(1 + item.Weight / 400, 1, 15));
                Sim.WoundHit(g, p, victim, part, power,
                    "physical", "Bruise", item.Label);
            }
        }
        return true;
    }
}
