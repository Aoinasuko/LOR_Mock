namespace Resanagia;

internal static class PrimitiveVillage
{
    internal static int Chance { get; private set; }
    internal static char FenceGlyph { get; private set; }
    internal const int WoodColor = 0xdda35d;

    internal static void Load()
    {
        var rule = XmlData.Root("PrimitiveVillage.xml", "PrimitiveVillage");
        rule.Only("chance", "glyph");
        if (rule.HasElements) throw rule.Error(Loc.Text("Runtime.PrimitiveVillage.Load.01"));
        Chance = rule.Number("chance", 0, 100);
        FenceGlyph = rule.Glyph();
    }
}
