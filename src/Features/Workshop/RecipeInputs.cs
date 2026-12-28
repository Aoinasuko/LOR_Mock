using System.Globalization;
using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.DefinitionReferences;

namespace Resanagia;

// Consume the inherited li nodes directly. Keep the original source location
// even for a choice inside a material group or a row added by a mod patch.
internal static class RecipeInputs
{
    public static Facility[] Facilities(XElement owner, string key = "Teachers")
    {
        var list = owner.Element(key) ?? throw owner.Error(key);
        List<Facility> result = [];
        foreach (var li in DefinitionLists.Entries(list))
        {
            string name = Text(li);
            if (!Enum.TryParse<Facility>(name, out var shop) || shop.ToString() != name ||
                shop is not (Facility.Smith or Facility.Market or Facility.Magic) || result.Contains(shop))
                throw li.Error(Loc.T("Runtime.Workshop.Shops.01", name));
            result.Add(shop);
        }
        return result.Count > 0 ? [.. result] : throw list.Error(key);
    }

    public static PartCost[] Costs(XElement owner, IEnumerable<WorkshopPart>? main = null)
    {
        if (owner.Element("Parts") is not { } parts)
            return main != null ? [] : throw owner.Error("Parts");

        List<PartCost> costs = [];
        HashSet<string> used = main == null ? [] : main.Select(p => p.Id).ToHashSet(StringComparer.Ordinal);
        foreach (var li in DefinitionLists.Entries(parts))
        {
            UniqueFields(li);
            if (li.Elements().Count() != 2 || li.Element("Count") is not { } amount ||
                (li.Element("ID") == null && li.Element("Choices") == null))
                throw li.Error(Loc.Text("Runtime.DefinitionLists.Part.01"));
            if (!int.TryParse(Text(amount), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ||
                count is < 1 or > 99)
                throw amount.Error(Loc.T("Runtime.Workshop.Costs.01", amount.Value));

            List<WorkshopPart> choices = [];
            IEnumerable<XElement> sources = li.Element("Choices") is { } alternatives
                ? DefinitionLists.Entries(alternatives) : [li.Element("ID")!];
            foreach (var source in sources)
            {
                string id = Text(source);
                int before = choices.Count;
                if (id.StartsWith('#'))
                {
                    if (owner.Name != "Recipe") throw source.Error(Loc.Text("Runtime.Workshop.Costs.03"));
                    choices.AddRange(Workshop.Parts.Values.Where(p => p.Material.Matches(id)));
                }
                else if (Workshop.Parts.TryGetValue(MaterialKey(source), out var part)) choices.Add(part);
                if (before == choices.Count || choices.Skip(before).Any(p => !used.Add(p.Id)))
                    throw source.Error(Loc.T("Runtime.Workshop.Costs.02", id));
            }
            if (choices.Count == 0 || owner.Name != "Recipe" && choices.Count != 1)
                throw li.Error(Loc.Text("Runtime.Workshop.Costs.03"));
            costs.Add(new(choices[0], count) { Alternatives = [.. choices.Skip(1)] });
        }
        return costs.Count > 0 ? [.. costs] : throw parts.Error("Parts/li");
    }
}
