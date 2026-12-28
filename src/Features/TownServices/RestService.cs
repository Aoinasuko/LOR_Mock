namespace Resanagia;

internal static class RestService
{
    internal const int InnFee = 5;

    internal static bool Sleep(Game g, int hours, Actor? innkeeper, Actor? spouse = null)
    {
        var player = g.Player;
        if (hours <= 0 || !player.Alive || player.Unconscious) return false;
        if (g.At(player.X, player.Y, player.Z).Aquatic)
            return Society.Fail(g, Loc.T("Log.Commands.Rest.01"));
        if (innkeeper != null)
        {
            if (!ConversationAccess.CanServe(g, innkeeper, Facility.Inn)) return false;
            if (player.Gold < InnFee) return Society.Fail(g, Loc.T("Log.Commands.Rest.02"));
        }
        if (spouse != null && !Family.Together(g, spouse)) return false;
        if (innkeeper != null)
        {
            player.Gold -= InnFee;
            player.Hunger = 100;
        }
        Sim.Sleep(g, hours, innkeeper != null);
        return true;
    }
}
