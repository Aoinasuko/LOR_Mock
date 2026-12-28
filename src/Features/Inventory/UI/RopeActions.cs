namespace Resanagia;

internal sealed partial class Adventure
{
    void RopeActions(Item item, List<Row> actions, string details)
    {
        bool Descend(int x, int y)
        {
            item.RopeAim = (x, y);
            try { return Society.Use(g, item); }
            finally { item.RopeAim = null; }
        }

        string label = Loc.T("Local.Lower");
        actions.Add(new(label, details, () => ChooseSquare(label, (x, y) =>
            Act(() => Descend(x, y))), Ink.Aqua));
    }
}
