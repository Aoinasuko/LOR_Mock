using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Rest(Actor? innkeeper)
    {
        bool inn = innkeeper != null;
        if (Here.Aquatic) { g.Log(Loc.T("Log.Commands.Rest.01")); return; }
        int gain = Sim.RestGain(g, P, inn);
        string details = inn || Sim.RestingPlace(g, P) ? "\n" + Loc.T("Rest.Bedding") : "";
        if (inn) details += Loc.T("UI.Commands.Rest.06");
        string Preview(int hours)
        {
            if (P.Tireless) return Loc.T("Rest.Tireless");
            int after = Actor.RestPercentage(P.Rest + hours * Game.TurnsPerHour * gain);
            return Loc.T("Rest.Preview", P.RestPercent, after);
        }
        Open(inn ? Loc.T("UI.Commands.Rest.01", RestService.InnFee) : Loc.T("UI.Commands.Rest.02"), new[] { 1, 3, 6, 8, 12 }.Select(hours =>
            new Row(hours + Loc.T("UI.Commands.Rest.03"), Preview(hours) + details,
                () => Act(() => RestService.Sleep(g, hours, innkeeper), tick: false))));
    }
}
