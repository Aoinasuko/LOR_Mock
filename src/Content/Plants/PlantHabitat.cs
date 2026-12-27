using System.Xml.Linq;

namespace Resanagia;

public readonly record struct Germination(int Seed, int Day, int X, int Y, Terrain Soil, Biome Biome, int Height);

public abstract class Plant_Behavior : DefinitionBehavior
{
    public virtual bool Suitable(Germination site) => true;
    public virtual void OnRooted(Game game, Plant species, int x, int y, int day) { }
}

internal sealed record PlantHabitat(string[] Seasons, Terrain? Soil, Terrain? Host, int Lifetime, int? Offspring, Plant_Behavior? Behavior)
{
    internal static Dictionary<string, PlantHabitat> All = [];
    static readonly string[] Year = ["Spring", "Summer", "Autumn", "Winter"];

    internal static PlantHabitat? Read(XElement e)
    {
        if (e.Attributes().All(a => a.Name.LocalName is not ("seasons" or "soil" or "host" or "lifetime" or "offspring" or "class")))
            return null;
        var seasons = e.Attribute("seasons") == null ? Year : e.Required("seasons").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (seasons.Any(s => !Year.Contains(s)) || seasons.Length != seasons.Distinct().Count()) throw e.Error(Loc.Text("Runtime.PlantHabitat.Read.01"));
        Terrain? TerrainKey(string name) => e.Attribute(name) == null ? null :
            SurfaceData.TryParse(e.Required(name), out var t) ? t : throw e.Error(Loc.T("Runtime.XmlData.Choice.01", name, e.Required(name)));
        Terrain? soil = TerrainKey("soil");
        if (soil is { } soilKey && !SurfaceData.Of(soilKey).Soil) throw e.Error(Loc.Text("Runtime.PlantHabitat.Read.02"));
        return new(seasons, soil, TerrainKey("host"),
            e.IntOr("lifetime", 12, 1, 120), e.Attribute("offspring") == null ? null : e.Number("offspring", 1, 8),
            ModHooks.Bind<Plant_Behavior>(e));
    }

    internal static bool Accepts(Game game, Plant plant, int x, int y, int day)
    {
        if (All.Count == 0 || !All.TryGetValue(plant.BasePlantId ?? plant.Id, out var rule)) return true;
        Tile tile = game.At(x, y);
        if (!rule.Seasons.Contains(Year[day % 120 / 30]) || rule.Soil != null && rule.Soil != tile.Terrain) return false;
        if (rule.Host != null)
        {
            bool found = false;
            for (int yy = y - 1; !found && yy <= y + 1; yy++)
                for (int xx = x - 1; xx <= x + 1; xx++)
                    if ((xx != x || yy != y) && game.Inside(xx, yy) && game.At(xx, yy).Terrain == rule.Host)
                    { found = true; break; }
            if (!found) return false;
        }
        return rule.Behavior is not { } hook || WorldMod.Try(game, hook, true, () =>
            hook.Suitable(new(game.Seed, day, x, y, tile.Terrain, tile.Biome, tile.Height)));
    }
}
