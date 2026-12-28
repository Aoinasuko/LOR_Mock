using System.Xml.Linq;

namespace Resanagia;

public static partial class ModApi
{
    // Keep randomness inside the first occupied ring. The caller supplies only
    // eligible sites, so an empty nearby town never masks a deliverable route.
    public static Site[] NearbyRequestTargets(Site origin, IEnumerable<Site> candidates)
    {
        int nearest = int.MaxValue;
        List<Site> sites = [];
        foreach (var site in candidates)
        {
            if (site.Id == origin.Id) continue;
            int radius = RequestRules.Range(Util_Grid.Chebyshev(site.X, site.Y, origin.X, origin.Y));
            if (radius > nearest) continue;
            if (radius < nearest) { sites.Clear(); nearest = radius; }
            sites.Add(site);
        }
        return sites.ToArray();
    }
}
