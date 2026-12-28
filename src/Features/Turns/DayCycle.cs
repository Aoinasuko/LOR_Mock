namespace Resanagia;

// Routine midnight updates. Succession uses its own bulk advancement.
internal static class DayCycle
{
    internal static void Midnight(Game g)
    {
        g.Minute -= Util_GameTime.MinutesPerDay;
        if (++g.Day == 120)
        {
            g.Day = 0;
            WorldGen.AdvanceYear(g);
        }
        Family.Day(g);
        Farming.SpreadDay(g);
        Markets.Day(g);
        Roads.Day(g);
        Guilds.Advance(g);
        Flasias.Renew(g);
        Errands.Refresh(g);
        if (ModHooks.Active) ModHooks.Day(g);
        foreach (long id in g.Regrows.Where(p => p.Value <= g.Turn).Select(p => p.Key).ToArray())
            g.Regrows.Remove(id);
        foreach (long id in g.Campfires.Where(p => p.Value <= g.Turn).Select(p => p.Key).ToArray())
            g.Campfires.Remove(id);
    }
}
