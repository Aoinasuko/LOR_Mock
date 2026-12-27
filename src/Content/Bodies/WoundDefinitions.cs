using System.Xml.Linq;

namespace Resanagia;

internal sealed record WoundRule(string Id, string Label, string[] Elements, int VitalDamage, int PartDamage, int Pain,
    int Penetration, int InternalDamage, int ScarChance, int MinHealing, int MaxHealing, int Bleeding)
{
    internal string Trait { get; } = WoundDefinitions.TraitId(Id);

    internal static int Scale(int amount, int percent) =>
        amount <= 0 || percent <= 0 ? 0 : Math.Max(1, (amount * percent + 50) / 100);

    internal int HealingRate(int depth, int max) => MaxHealing -
        (MaxHealing - MinHealing) * Math.Clamp(depth - 1, 0, Math.Max(1, max - 2)) / Math.Max(1, max - 2);
}

internal static class WoundDefinitions
{
    static readonly Dictionary<string, WoundRule> rules = [];
    static readonly Dictionary<string, string[]> byElement = [];

    internal static string TraitId(string id) => id == "Puncture" ? "WoundDef_Poke" : "WoundDef_" + id;

    internal static void Load()
    {
        rules.Clear();
        byElement.Clear();
        XElement root = XmlData.Root("Wounds.xml", "Wounds");
        foreach (var e in root.Elements())
        {
            if (e.Name != "Wound" || e.HasElements) throw e.Error(Loc.Text("Runtime.WoundDefinitions.Load.01"));
            e.Only("id", "name", "elements", "vitalDamage", "partDamage", "pain", "penetration", "internalDamage",
                "scarChance", "minHealing", "maxHealing", "bleeding");
            string id = e.Required("id");
            int min = e.Number("minHealing", -1000, 1000);
            var elements = ((string?)e.Attribute("elements") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            WoundRule rule = new(id, e.Required("name"), elements, e.Number("vitalDamage", 0, 1000),
                e.Number("partDamage", 1, 1000), e.Number("pain", 0, 1000), e.Number("penetration", 0, 100),
                e.Number("internalDamage", 0, 1000), e.Number("scarChance", 0, 100), min, e.Number("maxHealing", min, 1000),
                e.Number("bleeding", 0, 1000));
            if (!rules.TryAdd(id, rule)) throw e.Error(Loc.T("Runtime.WoundDefinitions.Load.02", id));
        }
        foreach (var id in new[] { "Cut", "Puncture", "Bruise", "Burn", "Frost", "Phantom", "Acid", "Chaos", "Soul" })
            if (!rules.ContainsKey(id)) throw root.Error(Loc.T("Runtime.WoundDefinitions.Load.03", id));
        foreach (var e in DefinitionCatalog.Rows("ElementDef"))
        {
            string id = e.Element("ID")!.Value, label = e.Element("Label")!.Value;
            var ids = rules.Values.Where(r => r.Elements.Contains(id)).Select(r => r.Id).ToArray();
            if (ids.Length == 0 || !ids.Contains((string?)e.Element("Wound")))
                throw e.Error(Loc.T("Runtime.WoundDefinitions.Load.04", id));
            byElement[id] = byElement[label] = ids;
        }
    }

    internal static string ForElement(string element, int seed) =>
        byElement.TryGetValue(element, out var ids) ? ids[(uint)seed % ids.Length] : "Bruise";

    internal static WoundRule Get(string key) => rules.TryGetValue(key, out var rule) ? rule :
        rules.Values.FirstOrDefault(r => r.Label == key) ?? rules["Bruise"];
}
