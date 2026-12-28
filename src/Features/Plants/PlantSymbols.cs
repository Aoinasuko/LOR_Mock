using static Resanagia.Ink;

namespace Resanagia;

internal static class PlantSymbols
{
    const char CropGlyph = '≡', HerbGlyph = '†', MushroomGlyph = '∩', SproutGlyph = '∴', HarvestGlyph = '◎';
    internal static string PlantLegend(string key) => Loc.T(key, CropGlyph, HerbGlyph, MushroomGlyph, SproutGlyph, HarvestGlyph);

    static readonly int[] plantInks = [Moss, Coral, Aqua, Sky, Lilac, White, Gold, Sun, 0xf38aca, 0x88a4ff];
    internal static int PlantTint(Game g, Plant species, int fallback)
    {
        int index = species.TintIndex(g, plantInks.Length);
        return index < 0 ? fallback : plantInks[index];
    }

    internal static (char Glyph, int Tint) PlantGlyph(Game g, Farming.Stand stand)
    {
        if (!stand.Mature(g)) return (SproutGlyph, stand.Plot?.Watered == true ? Aqua : Moss);
        var (glyph, tint) = stand.Plot != null ? (HarvestGlyph, Gold) : stand.Species.Type switch
        {
            "Mushroom" => (MushroomGlyph, Lilac),
            "Herb" => (HerbGlyph, Aqua),
            _ => (CropGlyph, Sun)
        };
        return (glyph, PlantTint(g, stand.Species, tint));
    }
}
