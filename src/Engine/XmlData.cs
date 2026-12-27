using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace Resanagia;

internal static class XmlData
{
    public static string DirectoryPath => Path.Combine(ContentPacks.CorePath(ContentPacks.Root), "XML");

    public static void Load(string language = "Japanese", string? directory = null)
    {
        ContentPacks.Load(directory);
        ModHooks.Load();
        XmlDefinitions.Index();
        Loc.Load(language);
        Vocabulary.Load();
        ItemNames.Load();
        Difficulty.Load();
        DisplayRules.Load();
        CombatVisuals.Load();
        Bgm.Load();

        ShopProfiles.Load();
        BiomeData.Load();
        FixBuild.Load();
        StructureCatalog.Load();
        PrimitiveVillage.Load();
        ElementData.Index();
        MaterialDefinitions.Load();
        ItemDefinitions.Load();
        Wands.Load();
        ToolUses.Load();
        StockRules.Load();
        SharedEffects.Load();
        SpellShapes.Load(XmlData.Root("SpellShapes.xml", "SpellShapes"));
        Traits.Load();
        ElementData.Load();
        AttackMethods.Load();
        CreatureDefinitions.Load();
        Ecology.Load();
        Family.Load();
        Personality.Load();
        SmallTalk.Load();
        Arrows.Load();
        Guilds.Load();
        TownFurniture.Load();
        Speeds.Load();
        Society.LoadRelics();
        SkillDefinitions.Load();
        CreatureDefinitions.ResolveSkills();
        UniqueNPC.LoadResidents();
        Gear.Load();
        MaterialDefinitions.BindEnchantments();
        MartialArts.Load();
        Faiths.Load();
        FaithOrigins.Load();
        Cooking.Load();
        Workshop.Load();
        Construction.Load();
        FixBuild.ValidateAll();
        Mining.Load();
        Flora.Load();
        Exposure.Load();
        Discipline.Load();
        HistoryStories.Load();
        Fishing.Load();
        ActionDefinitions.Load();
        LootData.Load();
        Scenarios.Load();
        StartingKits.Load();
        CombatExtensions.Load();
        SocietyExtensions.Load();
        XmlDefinitions.Finish();
        ModHooks.Ready();
    }

    public static XElement Root(string fileName, string rootName) => XmlDefinitions.Load(fileName, rootName);

    public static XElement ReadFile(string file)
    {
        try
        {
            using var reader = XmlReader.Create(file, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 8_000_000
            });
            return XElement.Load(reader, LoadOptions.SetLineInfo | LoadOptions.SetBaseUri | LoadOptions.PreserveWhitespace);
        }
        catch (XmlException ex) { throw new InvalidDataException(Loc.T("Runtime.XmlData.ReadFile.01", file, ex.LineNumber, ex.Message)); }
    }

    public static InvalidDataException Error(this XElement e, string message, string? attribute = null)
    {
        if (((attribute == null ? null : e.Attribute(attribute)?.Annotation<XmlDefinitions.Origin>()) ??
            e.Annotation<XmlDefinitions.Origin>()) is { } origin)
            return new InvalidDataException(Loc.T("Runtime.XmlData.Error.01", origin.Pack, origin.File, origin.Line, e.Name, message));
        var file = Uri.TryCreate(e.BaseUri, UriKind.Absolute, out var uri) && uri.IsFile ? uri.LocalPath : e.BaseUri;
        return new InvalidDataException(Loc.T("Runtime.XmlData.Error.02", file, ((IXmlLineInfo)e).LineNumber, e.Name, message));
    }

    public static void Only(this XElement e, params string[] attributes)
    {
        if (e.Nodes().OfType<XText>().Any(t => !string.IsNullOrWhiteSpace(t.Value)))
            throw e.Error(Loc.Text("Runtime.XmlData.Only.01"));
        foreach (var a in e.Attributes())
            if (!attributes.Contains(a.Name.ToString())) throw e.Error(Loc.T("Runtime.XmlData.Only.02", a.Name), a.Name.LocalName);
    }

    public static string Required(this XElement e, string name) =>
        e.Attribute(name)?.Value.Trim() is { Length: > 0 } s ? s : throw e.Error(Loc.T("Runtime.XmlData.Required.01", name), name);

    // The same mark must fit a single cell even in the compact world map.
    public static char Glyph(this XElement e, bool terrain = false) =>
        e.Attribute("glyph")?.Value is { Length: 1 } s && (s[0] is >= '!' and <= '~' ||
            terrain && s[0] is '↕' or '○' or '▼' or '≈' or '♣' or '♠' or '·')
            ? s[0] : throw e.Error(Loc.Text("Runtime.XmlData.Glyph.01"), "glyph");

    public static int IntOr(this XElement e, string name, int fallback, int min, int max) =>
        e.Attribute(name) == null ? fallback : e.Number(name, min, max);

    public static int Number(this XElement e, string name, int min, int max) =>
        int.TryParse(e.Required(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) && n >= min && n <= max
        ? n : throw e.Error(Loc.T("Runtime.XmlData.Number.01", name, min, max), name);

    public static bool Flag(this XElement e, string name) => e.Attribute(name) == null ? false :
        bool.TryParse(e.Required(name), out bool flag) ? flag : throw e.Error(Loc.T("Runtime.XmlData.Flag.01", name));

    public static T Choice<T>(this XElement e, string name) where T : struct, Enum
    {
        string text = e.Required(name);
        if (typeof(T) == typeof(Essence) && SharedEffects.TryResolve(text, out var customEffect)) return (T)(object)customEffect;
        return Enum.TryParse<T>(text, out var value) && value.ToString() == text && Enum.IsDefined(value)
            ? value : throw e.Error(Loc.T("Runtime.XmlData.Choice.01", name, text), name);
    }
}
