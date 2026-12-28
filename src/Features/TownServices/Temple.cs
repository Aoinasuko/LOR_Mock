namespace Resanagia;

internal static class Temple
{
    internal const int Fee = 12;

    internal static bool Heal(Game g, Actor speaker)
    {
        if (!ConversationAccess.CanServe(g, speaker, Facility.Temple)) return false;
        var patient = g.Player;
        if (patient.Gold < Fee) return Society.Fail(g, Loc.T("Log.Records.Civic.02"));
        patient.Gold -= Fee;
        Sim.Detox(g, patient, 10000);
        Sim.Heal(g, patient, 10000);
        g.Log(Loc.T("Log.Records.Civic.03"));
        return true;
    }
}
