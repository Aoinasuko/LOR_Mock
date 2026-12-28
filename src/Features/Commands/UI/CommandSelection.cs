namespace Resanagia;

internal sealed partial class Adventure
{
    void RunAction(ActionDefinitions.Entry row)
    {
        string reason = row.Reason(g);
        if (reason.Length != 0) { g.Log(reason); return; }
        void Choose(Actor? target)
        {
            void Perform() => Act(() => row.Execute(g, target), row.Cost > 0, row.Cost);
            if (row.Confirm) Confirm(Loc.T("Action.Confirm", row.Name), row.Info, Perform);
            else Perform();
        }
        if (row.Target == ActionDefinitions.Selection.Self) Choose(null);
        else Open(Loc.T("Action.Target"), row.Candidates(g).Select(a =>
            new Row(a.DisplayName(g) + "  " + Bearing(a.X, a.Y), row.Info, () => Choose(a))).ToList());
    }

    void AddActions(List<Choice> choices, bool nearby)
    {
        foreach (var row in ActionDefinitions.All)
        {
            if (nearby && !row.Nearby) continue;
            string why = row.Reason(g);
            if (nearby && why != "") continue;
            string key = row.Key == Keys.None || Settings.Bindings.ContainsValue(row.Key) ? "" : Shortcuts.Label(row.Key);
            choices.Add(new("action:" + row.Id, (int)row.Category, row.Name, key, row.Info,
                () => RunAction(row), why));
        }
    }
}
