namespace Resanagia;

internal static class TownHall
{
    internal const int Fee = 3;
    internal const int Locations = 3;

    internal static bool Survey(Game g, Actor speaker)
    {
        if (!ConversationAccess.CanServe(g, speaker, Facility.Hall)) return false;
        var traveler = g.Player;
        var nearby = g.Sites.Where(s => !s.Discovered && !s.IsTown && s.Kind != SiteKind.Lair)
            .OrderBy(s => traveler.Distance(s.X, s.Y)).Take(Locations).ToArray();
        if (nearby.Length == 0 || traveler.Gold < Fee) return Society.Fail(g, Loc.T("Log.Records.Civic.04"));
        traveler.Gold -= Fee;
        foreach (var site in nearby) site.Discovered = true;
        g.Log(Loc.T("Log.Records.Civic.05") + string.Join("、", nearby.Select(s => s.Name)));
        return true;
    }
}
