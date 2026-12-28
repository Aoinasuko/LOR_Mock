namespace Resanagia;

public enum ActivityCycle { Diurnal, Nocturnal, Tireless }

public partial class Actor
{
    // A point is one world tick of waking time. Keep the remainder across saves.
    public const int MaxRest = 16 * Game.TurnsPerHour;
    public ActivityCycle Cycle
    {
        get => Role == Role.Demon ? ActivityCycle.Tireless : field;
        set;
    }
    public bool Tireless => Cycle == ActivityCycle.Tireless;
    public int Rest
    {
        get => Tireless ? MaxRest : field;
        set => field = Math.Clamp(value, 0, MaxRest);
    } = MaxRest;
    public static int RestPercentage(int ticks) => ticks <= 0 ? 0 :
        ticks >= MaxRest ? 100 : Math.Min(99, (ticks * 100 + MaxRest - 1) / MaxRest);
    public int RestPercent => RestPercentage(Rest);
}

public static partial class Sim
{
    public static bool RestingPlace(Game g, Actor a) => Construction.Bed(g, a) || Item_Expedition.HasBedroll(g, a);
    public static int RestGain(Game g, Actor a, bool inn = false) => inn || RestingPlace(g, a) ? 3 : 2;

    // Runs once per world tick, even for actors with zero or several actions.
    static void UpdateRest(Game g, Actor a, bool inn)
    {
        if (a.Tireless) return;
        if (a.Unconscious || a.Sleep > 0)
        {
            if (a.Rest < Actor.MaxRest) a.Rest += RestGain(g, a, inn);
            return;
        }
        a.Rest--;
        if (a.Rest == 0)
        {
            a.RestSleep = 1;
            if (a == g.Player) g.Log(Loc.T("Fatigue.Collapse"));
            else if (a.Companion && CanSee(g, a)) g.Log(Loc.T("Fatigue.Companion", a.DisplayName(g)));
        }
        else if (a == g.Player && a.Rest is Actor.MaxRest / 4 or Game.TurnsPerHour)
            g.Log(Loc.T("Fatigue.Low"));
    }

    // Action handlers unwind first so a construction task or spell is
    // interrupted at the moment of collapse. Never recurse from Tick.
    internal static void SleepUntilRested(Game g)
    {
        var p = g.Player;
        long start = g.Turn;
        bool ordinary = p.RestSleep > 0;
        while (p.Alive && !p.Unconscious && (p.Timed("Sleep") > 0 || p.RestSleep > 0 && p.Rest < Actor.MaxRest)) Tick(g);
        if (p.Alive && !p.Unconscious)
            g.Log(!ordinary ? Loc.T("Log.SimEnvironment.Sleep.01", (g.Turn - start) * Game.MinutesPerTurn) :
                p.Rest == Actor.MaxRest ? Loc.T("Fatigue.Wake", (g.Turn - start) * Game.MinutesPerTurn) :
                Loc.T("Log.SimEnvironment.Sleep.02"));
        p.RestSleep = 0;
    }
}
