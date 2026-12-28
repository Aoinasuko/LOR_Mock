namespace Resanagia;

public partial class Game
{
    public bool AwaitingHeir;
    public bool Retired;
    public int MarkX = -1, MarkY = -1;
    public string MarkName = "";
}

internal static class TravelerSuccession
{
    internal static void Advance(Game g, string location, Action<GenerationProgress>? report)
    {
        if (g.Retired)
        {
            foreach (var item in g.Player.Bag.Where(Markets.Unpaid).ToArray()) Markets.Return(g, item);
            g.History.Add(new(g.Year, Loc.T("Retire.History", g.Player.Name, location)));
        }
        else
        {
            Family.OnDeath(g, g.Player);
            g.History.Add(new(g.Year, Loc.T("Runtime.Adventure.NextGeneration.01", g.Player.Name, location)));
        }
        foreach (var a in g.Actors.Where(a => a.Companion)) { a.Companion = false; a.HomeX = a.X; a.HomeY = a.Y; a.HomeZ = a.Z; }
        Detention.Succession(g);
        Justice.Succession(g);
        g.Generation++; g.AwaitingHeir = true; g.MarkX = -1;
        g.BattleUntil = 0;
        g.StudyNotes.Clear();
        Freshness.Advance(g, 2 * Game.TurnsPerYear / Game.TurnsPerHour);
        for (int n = 0; n < 2; n++)
        {
            WorldGen.AdvanceYear(g);
            report?.Invoke(new("History", n + 1, 2));
        }
        report?.Invoke(new("Succession", 0, 4));
        Markets.Day(g);
        Guilds.Advance(g);
        g.Turn += 2L * Game.TurnsPerYear;
        Sim.ExpireFloods(g);
        g.Fires.Clear();
        for (int day = 0; day < 240 && g.Ash.Count > 0; day++)
        {
            int count = g.Ash.Count;
            Sim.RegrowGrass(g);
            if (count == g.Ash.Count) break;
        }
        Farming.CatchUp(g);
        report?.Invoke(new("Succession", 1, 4));
        Flasias.Renew(g, silent: true);
        report?.Invoke(new("Succession", 2, 4));
        Errands.Refresh(g);
        Discipline.Tick(g);
        foreach (var a in g.Actors.Where(a => a.Alive))
        {
            // A guard remembers the fallen adventurer's crime, not a stranger's.
            a.Rest = Actor.MaxRest;
            StatusDefinitions.Wake(g, a);
            if (a.IsBoss || a.BandId != 0 || a.Role is Role.Monster or Role.Boss or Role.Demon or Role.Giant) continue;
            a.Hostile = false; a.Alert = 0;
            a.Affinity = a.Role is Role.Animal or Role.Beast ? 0 : Personality.FirstContact(a, g.Roll(-5, 16));
        }
        g.Messages.Clear(); g.Log(Loc.T("Log.Adventure.NextGeneration.01", g.Year));
        report?.Invoke(new("Succession", 3, 4));
    }
}
