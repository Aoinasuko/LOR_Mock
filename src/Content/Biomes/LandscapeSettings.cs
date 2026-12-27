using System.Xml.Linq;

namespace Resanagia;

public readonly record struct TerrainContext(int Seed, int X, int Y, string Biome, int Landmass);
public readonly record struct TerrainProfile(Terrain Cover, int Height);

public abstract class Terrain_Behavior : DefinitionBehavior
{
    // Shared by map sampling and live cells. A query may run zero or many times.
    public abstract TerrainProfile Sample(TerrainContext context, TerrainProfile original);
}

internal sealed record LandscapeSettings(
    int Islands, int MinRadius, int MaxRadius, int Pairs, int Spacing, int CentralWidth, int OuterWidth,
    int Depth, int FallPeriod, int SeaSlope, int MinTowns, int MaxTowns, int MinSurvivingTowns,
    int MaxSurvivingTowns, int MinSeaWidth, int MaxSeaWidth, int MinLakeRadius, int MaxLakeRadius,
    int LakeSpacing, bool CrossRiver, Terrain_Behavior? Handler)
{
    internal static LandscapeSettings Current { get; private set; } = null!;

    internal static void Read(XElement root)
    {
        root.Only();
        if (root.Elements().Count() != 1 || root.Element("Land") is not { } e || e.HasElements ||
            !string.IsNullOrWhiteSpace(e.Value) || e.Required("id") != "world")
            throw root.Error(Loc.Text("Runtime.LandscapeSettings.Read.01"));
        e.Only("id", "islands", "minRadius", "maxRadius", "riverPairs", "spacing", "centralWidth",
            "outerWidth", "depth", "fallPeriod", "seaSlope", "minTowns", "maxTowns", "minSurvivingTowns", "maxSurvivingTowns", "class",
            "minSeaWidth", "maxSeaWidth", "minLakeRadius", "maxLakeRadius", "lakeSpacing", "crossRiver");
        int min = e.Number("minRadius", 1000, 2400);
        int towns = e.IntOr("minTowns", 50, 8, 120);
        int foundingMax = e.IntOr("maxTowns", Math.Max(towns, 70), towns, 120);
        // Leave room for a missing village, slum, tribal settlement and island port.
        int survivors = e.IntOr("minSurvivingTowns", Math.Max(120, foundingMax + 4), foundingMax + 4, 300);
        int sea = e.IntOr("minSeaWidth", 300, 1, 2000);
        int lake = e.IntOr("minLakeRadius", 100, 10, 1000);
        int maxLake = e.IntOr("maxLakeRadius", Math.Max(200, lake), lake, 1000);
        Current = new(e.Number("islands", 2, 20), min, e.Number("maxRadius", min, 5000),
            e.Number("riverPairs", 0, 4), e.Number("spacing", 6500, 9000), e.Number("centralWidth", 4, 30),
            e.Number("outerWidth", 4, 30), e.Number("depth", 1, 25), e.Number("fallPeriod", 5, 5000),
            e.Number("seaSlope", 1, 100), towns, foundingMax,
            survivors, e.IntOr("maxSurvivingTowns", Math.Max(survivors, 150), survivors, 300),
            sea, e.IntOr("maxSeaWidth", Math.Max(700, sea), sea, 2000),
            lake, maxLake, e.IntOr("lakeSpacing", 2100, maxLake * 2 + 64, 20000),
            e.Attribute("crossRiver") == null || e.Flag("crossRiver"),
            ModHooks.Bind<Terrain_Behavior>(e));
    }

    internal static int Basin(int offset) => (int)Math.Round(offset / (double)Current.Spacing);

    internal static void Sample(Game game, TerrainContext where, ref Terrain cover, ref int height)
    {
        if (Current.Handler is not { } handler || !ModHooks.Enabled(handler)) return;
        try
        {
            var result = handler.Sample(where, new(cover, height));
            if (!SurfaceData.CanGenerate(result.Cover) || result.Height is < 0 or > Game.MaxZ)
                throw new InvalidDataException(Loc.Text("Runtime.LandscapeSettings.Sample.01"));
            (cover, height) = result;
        }
        catch (Exception ex) { ModHooks.Failed(game, handler, ex); }
    }
}
