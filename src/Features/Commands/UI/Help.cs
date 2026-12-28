using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    string ControlGuide()
    {
        string Entry(int i)
        {
            if (i >= Shortcuts.Actions.Length) return "";
            var (name, command) = Shortcuts.Actions[i];
            string key = Shortcuts.Label(Settings.Bindings.GetValueOrDefault(command, Shortcuts.Default(command)));
            return $"{key,-8} {name}";
        }
        var lines = new List<string>
        {
            Loc.T("UI.Records.ControlGuide.01")
        };
        int half = (Shortcuts.Actions.Length + 1) / 2;
        for (int i = 0; i < half; i++)
        {
            string left = Entry(i);
            lines.Add(left + new string(' ', Math.Max(1, 28 - Grid.Width(left))) + Entry(i + half));
        }
        lines.Add(Loc.T(Settings.Bindings.Count == 0 ? "UI.Records.ControlGuide.03" : "UI.Records.ControlGuide.04"));
        return string.Join('\n', lines);
    }
    void Help()
    {
        var prior = page; int selected = cursor;
        Open(Loc.T("UI.Records.Help.01"), [
            new(Loc.T("UI.Records.Help.02"), ControlGuide(), null, Aqua),
            new(Loc.T("UI.Records.Help.03"), Loc.T("UI.Records.Help.04")),
            new(Loc.T("UI.Records.Help.05"), Loc.T("UI.Records.Help.06") + SearchHint + Loc.T("UI.Records.Help.07")),
            new(Loc.T("UI.Records.Help.08"), Loc.T("UI.Records.Help.09")),
            new(Loc.T("UI.Records.Help.10"), Loc.T("UI.Records.Help.11")),
            new(Loc.T("UI.Records.Help.12"),Loc.T("UI.Records.Help.13", Loc.T("UI.Victory")),null,Gold),
            new(Loc.T("UI.Records.Help.14"),Loc.T("UI.Records.Help.15")),
            new(Loc.T("UI.Records.Help.16"),Loc.T("UI.Records.Help.17")),
            new(Loc.T("UI.Records.Help.18"),Loc.T("UI.Records.Help.19")),
            new(Loc.T("UI.Records.Help.20"),Loc.T("UI.Records.Help.21")),
            new(Loc.T("UI.Records.Help.22"), Loc.T("Rest.Help") + "\n\n" + Loc.T("UI.Records.Help.23")),
            new(Loc.T("UI.Records.Help.24"),
                Loc.T("UI.Records.Help.25") +
                Loc.T("UI.Records.Help.26") +
                Loc.T("UI.Records.Help.27") +
                Loc.T("UI.Records.Help.28") +
                PlantSymbols.PlantLegend("UI.Records.Help.29") +
                Loc.T("UI.Records.Help.30") +
                Loc.T("UI.Records.Help.31", Heritage.HouseplantGlyph) +
                Loc.T("UI.Records.Help.32") +
                Loc.T("UI.Records.Help.33", DisplayRules.Symbols[Kind.Weapon], DisplayRules.Symbols[Kind.Armor], DisplayRules.Symbols[Kind.Potion], DisplayRules.Symbols[Kind.Book], DisplayRules.Symbols[Kind.Wand], DisplayRules.Symbols[Kind.Scroll], DisplayRules.Symbols[Kind.Food], DisplayRules.Symbols[Kind.Torch], DisplayRules.Symbols[Kind.Material], DisplayRules.Symbols[Kind.Arrow]) +
                Loc.T("UI.Records.Help.34", DisplayRules.Symbols[Kind.Corpse], DisplayRules.Symbols[Kind.Ingredient], DisplayRules.Symbols[Kind.Resource], DisplayRules.Symbols[Kind.Seed], DisplayRules.Symbols[Kind.Tool], DisplayRules.Symbols[Kind.Container], DisplayRules.Symbols[Kind.Sign], DisplayRules.Symbols[Kind.Cage]) +
                Loc.T("Manual.Legend", DisplayRules.Symbols[Kind.Manual]) +
                Loc.T("Gold.Legend", DisplayRules.Symbols[Kind.Gold], DisplayRules.Symbols[Kind.Journal]) +
                Loc.T("UI.Records.Help.35") +
                Loc.T("UI.Records.Help.36")),
            new(Loc.T("UI.Records.Help.37"),Loc.T("UI.Records.Help.38")),
            new(Loc.T("UI.Records.Help.39"),Loc.T("UI.Records.Help.40")),
            new(Loc.T("UI.Records.Help.41"),Loc.T("UI.Records.Help.42")),
            new(Loc.T("UI.Records.Help.43"),Loc.T("UI.Records.Help.44")),
            new(Loc.T("UI.Records.Help.45"),Loc.T("UI.Records.Help.46")),
            new(Loc.T("UI.Records.Help.47"),Loc.T("UI.Records.Help.48", Inventory.Limit, Inventory.Kg(Sim.FreeLoad))),
            new(Loc.T("UI.Records.Help.49"),Loc.T("UI.Records.Help.50")),
            new(Loc.T("UI.Records.Help.51"),Loc.T("UI.Records.Help.52")),
            new(Loc.T("UI.Records.Help.53"),Loc.T("UI.Records.Help.54")),
            new(Loc.T("UI.Records.Help.55"),Loc.T("UI.Records.Help.56")),
            new(Loc.T("UI.Records.Help.57"),Loc.T("UI.Records.Help.58")),
            new(Loc.T("UI.Records.Help.59"),Loc.T("UI.Records.Help.60")),
            new(Loc.T("UI.Records.Help.61"),Loc.T("UI.Records.Help.62")),
            new(Loc.T("UI.Records.Help.63"),Loc.T("UI.Records.Help.64")),
            new(Loc.T("Faith.Action"), Loc.T("Faith.Help") + "\n" + Loc.T("Faith.Warning", Faiths.WrathDuration)),
            new(Loc.T("UI.Records.Help.65"),Loc.T("UI.Records.Help.66")),
            new(Loc.T("UI.Records.Help.67"),Loc.T("UI.Records.Help.68")),
            new(Loc.T("UI.Records.Help.69"),Loc.T("UI.Records.Help.70")),
            new(Loc.T("UI.Records.Help.71"),Loc.T("UI.Records.Help.72")),
            new(Loc.T("UI.Records.Help.73"), Loc.T("UI.Records.Help.74")),
            new(Loc.T("UI.Records.Help.75"), Loc.T("UI.Records.Help.76")),
            new(Loc.T("UI.Records.Help.77"), Loc.T("UI.Records.Help.78")),
            new(Loc.T("UI.Records.Help.79"), Loc.T("UI.Records.Help.80")),
            new(Loc.T("UI.Records.Help.81"), Loc.T("UI.Records.Help.82")),
            new(Loc.T("UI.Records.Help.83"), Loc.T("UI.Records.Help.84")),
            new(Loc.T("UI.Records.Help.85"), Loc.T("UI.Records.Help.86")),
            new(Loc.T("UI.Records.Help.87"), Loc.T("UI.Records.Help.88")),
            new(Loc.T("UI.Records.Help.89"), Loc.T("UI.Records.Help.90")),
            new(Loc.T("UI.Records.Help.91"), Loc.T("UI.Records.Help.92")),
            new(Loc.T("UI.Records.Help.93"), Loc.T("UI.Records.Help.94")),
            new(Loc.T("UI.Records.Help.95"), Loc.T("UI.Records.Help.96")),
            new(Loc.T("UI.Records.Help.97"), Loc.T("UI.Records.Help.98")),
            new(Loc.T("UI.Records.Help.99"), Loc.T("UI.Records.Help.100")),
            new(Loc.T("UI.Records.Help.101"), Loc.T("UI.Records.Help.102")),
            new(Loc.T("UI.Records.Help.103"), Loc.T("UI.Records.Help.104")),
            new(Loc.T("UI.Records.Help.105"), Loc.T("UI.Records.Help.106")),
            new(Loc.T("UI.Records.Help.107"), Loc.T("UI.Records.Help.108")),
            new(Loc.T("UI.Records.Help.109"), Loc.T("UI.Records.Help.110", Stability.Radius)),
            new(Loc.T("UI.Records.Help.111"), Loc.T("UI.Records.Help.112")),
            new(Loc.T("UI.Records.Help.113"), Loc.T("UI.Records.Help.114")),
            new(Loc.T("Guide.Legacy"), Loc.T("Guide.Legacy.Text")),
            new(Loc.T("Guide.Design"), Loc.T("Guide.Design.Text"))
        ], () => { page = prior; cursor = selected; });
    }
}
