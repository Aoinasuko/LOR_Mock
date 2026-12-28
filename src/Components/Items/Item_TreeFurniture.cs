using System.Xml.Linq;

namespace Resanagia;

public sealed class Item_TreeFurniture : Item_Behavior
{
    internal TreeUse Use { get; private set; }
    internal BuildingPlan Plan { get; private set; } = null!;
    internal string Description { get; private set; } = "";

    public override void Configure(XElement definition)
    {
        if (definition.Name != "Tool" || definition.Element("ModSettings") is not { } settings)
            throw definition.Error(Loc.Text("Runtime.TreeFurniture.Configure.01"));
        settings.Only("use", "glyph", "color", "light", "turns");
        Use = settings.Choice<TreeUse>("use");
        string rgb = settings.Required("color");
        if (!Util_Color.TryParseRgb(rgb, out int color, allowWhitespace: true))
            throw settings.Error(Loc.Text("Runtime.TreeFurniture.Configure.02"));
        var kind = Use == TreeUse.Bed ? BuildingKind.Bed : BuildingKind.Ornament;
        Plan = new(Id, Loc.Xml("Items", Id, "name", definition.Required("name")), kind,
            settings.Glyph(), color, [], 0, [], [], definition.Number("power", 1, 99), settings.IntOr("turns", 0, 0, 34560))
            { Light = settings.IntOr("light", 0, 0, 24) };
        Description = Loc.Xml("Items", Id, "description", definition.Required("description"));
    }
}
