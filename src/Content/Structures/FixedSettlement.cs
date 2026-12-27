namespace Resanagia;

public static partial class WorldGen
{
    static void FoundFixedTowns(Game g)
    {
        foreach (var town in StructureCatalog.Settlements.OrderByDescending(s => s.Priority))
        {
            var plan = FixBuild.Get(town.FixBuild);
            var rng = ModApi.RandomFor(g, "Core.FixedTown." + town.Id, 0, 0);
            var (x, y) = Find(town, rng);
            var neighbor = g.Sites.Where(s => s.IsTown && IsMainland(g, s.X, s.Y))
                .MinBy(s => Math.Abs(x - s.X) + Math.Abs(y - s.Y))!;
            var site = new Site
            {
                Id = g.Id(), X = x, Y = y, RadiusX = plan.RadiusX, RadiusY = plan.RadiusY,
                MinZ = plan.MinZ, MaxZ = plan.MaxZ, FixedPlanId = plan.Id, NationId = neighbor.NationId,
                Kind = SiteKind.Town, Founded = g.Year, TreeCity = town.Residents == "fairy",
                Name = town.Name, Description = town.Description
            };
            site.Governments.Add(new(g.Year, site.NationId));
            g.Sites.Add(site);
            Record(g, "", Loc.T(site.TreeCity ? "TreeCity.Founding" : "FixedTown.Founding", site.Name, neighbor.Name), site.Id);
            plan.Build(g, site, town.Biome, Heritage.Found(g, site, Owner(g, site)));
            OpenTownGate(g, site);
        }

        (int X, int Y) Find(FixedSettlement town, Random rng)
        {
            for (int trial = 0; trial < 8192; trial++)
            {
                int x = rng.Next(TownX + 2, Game.W - TownX - 2);
                int y = rng.Next(TownY + 2, Game.H - TownY - 2);
                if (!IsMainland(g, x, y) || Climate(g, x, y) != town.Biome ||
                    !Vacant(g, x, y, true, plan: FixBuild.Get(town.FixBuild)) ||
                    town.Behavior?.Accepts(g, x, y, Natural(g, x, y)) == false) continue;
                if (Directions.All(d => Climate(g, x + d.Item1 * TownX, y + d.Item2 * TownY) == town.Biome) &&
                    Road(g, g.Sites[0], new Site { Id = -1, X = x, Y = y }, surveyOnly: true))
                    return (x, y);
            }
            throw new InvalidDataException(Loc.T("Runtime.FixedSettlement.FoundFixedTowns.01", town.Id, town.Biome));
        }
    }
}
