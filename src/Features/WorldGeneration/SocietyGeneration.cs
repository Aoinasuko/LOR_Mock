namespace Resanagia;

public static partial class Society
{
    public static void Generate(Game g) => Generate(g, postRequests: true);

    internal static void Generate(Game g, bool postRequests, Action<GenerationProgress>? report = null)
    {
        int done = 0, total = g.Sites.Count + 3;
        report?.Invoke(new("Settlements", done, total));
        Workshops(g);
        Technology.Generate(g);
        Cooking.Generate(g);
        report?.Invoke(new("Settlements", ++done, total));
        List<Site> ruins = [];
        foreach (Site site in g.Sites)
        {
            if (site.IsTown) PopulateTown(g, site);
            else if (site.Kind != SiteKind.Lair)
            {
                if (site.EndZ != 0) ruins.Add(site);
                PopulateLandmark(g, site);
            }
            report?.Invoke(new("Settlements", ++done, total));
        }
        // Every legendary recipe has a surviving exemplar, including on worlds
        // where all the random drops happen to be lower grades.
        foreach (var pattern in g.Catalog.Where(i => i.Rarity == Rarity.Legendary && ruins.Count > 0))
        {
            var site = g.Pick(ruins);
            var item = pattern.MakeCopy(g, g.Roll(4) == 0);
            Gear.Enchant(g, item);
            Cache(g, item, site, site.EndZ);
        }
        Markets.Generate(g);
        Family.Generate(g);
        report?.Invoke(new("Settlements", ++done, total));
        Roads.Generate(g);
        Guilds.Generate(g);
        foreach (var town in g.Sites.Where(s => s.IsTown)) SeatInformant(g, town);
        if (postRequests) Errands.Refresh(g);
        g.History = g.History.OrderBy(e => e.Year).ToList();
        report?.Invoke(new("Settlements", total, total));
    }
}
