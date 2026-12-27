using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// Join the creature catalog once, after inheritance. The simulation loads
// anatomy before races, then resolves the town profiles after skills exist.
internal static class CreatureTables
{
    static XElement Keyed(XElement definition, string tag, string key)
    {
        var row = DefinitionFields.Row(definition, tag, "ID");
        if (row.Attribute(key) != null) throw definition.Error(Loc.T("Runtime.CreatureTables.Keyed.01", key));
        row.SetAttributeValue(key, Value(definition, "ID"));
        return row;
    }

    internal static void Build(Dictionary<string, XElement> tables)
    {
        var creatures = tables["Creatures.xml"] = new XElement("Creatures");
        var speeds = tables["Speeds.xml"] = new XElement("Speeds");
        foreach (var job in DomainRows.For("Job")) creatures.Add(Keyed(job, "Job", "role"));
        foreach (var role in DomainRows.For("RoleSpeed")) speeds.Add(Keyed(role, "Role", "role"));
        foreach (var rule in DomainRows.For("CreatureMutation"))
            creatures.Add(DefinitionFields.Row(rule, "Mutation", "ID"));

        var habitats = DomainRows.For("Wildlife").ToDictionary(e => Value(e, "ID"), e => Keyed(e, "Wildlife", "biome"));
        foreach (var habitat in habitats.Values) creatures.Add(habitat);
        var catalog = DomainRows.For("Creature").ToDictionary(e => Value(e, "ID"));
        var raceTraits = DomainRows.For("Race").Where(r => r.Element("Traits") != null)
            .ToDictionary(r => Value(r, "ID"), r => DefinitionLists.Entries(r.Element("Traits")!)
                .Select(t => DefinitionReferences.Resolve(t, "Trait")).ToArray());
        foreach (var (id, def) in catalog)
        {
            var role = Value(def, "Role");
            bool random = false;
            if (DomainRows.Definition(def).Element("IsRandomNPC") is { } flag && !bool.TryParse(flag.Value, out random))
                throw flag.Error(Loc.T("Runtime.XmlData.Flag.01", "IsRandomNPC"));
            string tag = role switch
            {
                "Player" => "People",
                "Animal" or "Monster" or "Boss" or "Resident" => role,
                "Beast" or "Giant" or "Demon" => "Unique",
                _ => throw def.Error(Loc.T("Runtime.CreatureTables.Build.01", role))
            };
            var row = DefinitionFields.Row(def, tag, "Role", "Speed", "Abilities", "PersonalityValues", "CreatureID", "WildlifeID", "ElementDef", "Biomes");
            if (def.Element("ElementDef") is { } elements)
            {
                UniqueFields(elements);
                if (row.Attribute("affinity") != null || !elements.HasElements) throw elements.Error(Loc.Text("Runtime.CreatureTables.Build.02"));
                row.SetAttributeValue("affinity", string.Join(' ', elements.Elements().Select(field =>
                    DefinitionReferences.Resolve(field, "Element", field.Name.LocalName) + ":" + DefinitionReferences.Text(field))));
            }
            string[] biomes = def.Element("Biomes") is { } areas ? DefinitionLists.Entries(areas)
                .Select(x => DefinitionReferences.Resolve(x, "Biome")).ToArray() : [];
            if (biomes.Length > 0)
            {
                if (biomes.Distinct().Count() != biomes.Length || def.Element("WildlifeID") != null)
                    throw def.Error(Loc.Text("Runtime.CreatureTables.Build.03"));
                row.SetAttributeValue("biomes", string.Join(' ', biomes));
            }
            var own = ((string?)row.Attribute("traits") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var inherited = raceTraits.GetValueOrDefault(def.Element("Lineage")?.Value.Trim() ?? "", []);
            if (own.Distinct().Count() != own.Length || inherited.Distinct().Count() != inherited.Length)
                throw def.Error(Loc.Text("Runtime.CreatureTables.Build.04"));
            var traits = inherited.Union(own).ToList();
            bool unique = row.Flag("isUnique");
            if (tag is "Animal" or "Monster")
            {
                if (traits.Contains("IsUnique"))
                {
                    unique = true;
                    row.SetAttributeValue("isUnique", true);
                }
                // One named individual is born in history. The rest of the species stays ordinary.
                if (traits.Remove("RandomUnique")) row.SetAttributeValue("boss", true);
            }
            if (unique && !traits.Contains("IsUnique")) traits.Add("IsUnique");
            if (random)
            {
                if (unique || tag is not ("Animal" or "Monster" or "Unique"))
                    throw def.Error($"NPCDef / {id} / IsRandomNPC / {role}");
                row.SetAttributeValue("isRandomNPC", true);
            }
            if (traits.Contains("IsUnique") != unique || traits.Contains("RandomUnique") && tag != "Unique")
                throw def.Error(Loc.T("Runtime.CreatureTables.Build.07", role));
            row.SetAttributeValue("traits", traits.Count == 0 ? null : string.Join(' ', traits));
            if (id == "random") throw def.Error(Loc.Text("Runtime.CreatureTables.Build.05"));
            if (tag is "Resident" or "Boss" && !unique)
                throw def.Error(Loc.T("Runtime.CreatureTables.Build.06", role));
            if (tag is "People" or "Unique" && unique)
                throw def.Error(Loc.T("Runtime.CreatureTables.Build.07", role));
            if (tag == "Unique") row.SetAttributeValue("role", role);
            if (tag == "Resident")
            {
                string parent = Value(def, "CreatureID");
                if (!catalog.TryGetValue(parent, out var species) || Value(species, "Role") != "Player")
                    throw def.Error(Loc.T("Runtime.CreatureTables.Build.08", parent));
                if (row.Attribute("species") != null) throw def.Error(Loc.Text("Runtime.CreatureTables.Build.09"));
                row.SetAttributeValue("species", Value(species, "Label"));
                if (def.Element("PersonalityValues") is { } personalityValues)
                    row.SetAttributeValue("personalityValues", string.Join(' ', DefinitionLists.Entries(personalityValues).Select(AxisEntry)));
            }
            else if (def.Element("CreatureID") != null || def.Element("PersonalityValues") != null)
                throw def.Error(Loc.Text("Runtime.CreatureTables.Build.10"));
            if (tag == "Boss")
            {
                if (row.Attribute("title") != null) throw def.Error(Loc.Text("Runtime.CreatureTables.Build.11"));
                row.SetAttributeValue("title", Value(def, "Label"));
                row.SetAttributeValue("name", row.Required("species"));
                row.Attribute("species")!.Remove();
            }
            if (def.Element("Abilities") is { } abilities)
            {
                var skills = DefinitionLists.Entries(abilities).Select(e => DefinitionReferences.Technique(e));
                if (tag == "Resident") row.SetAttributeValue("skills", string.Join(' ', skills));
                else foreach (string skill in skills) row.Add(new XElement("Ability", new XAttribute("id", skill)));
            }
            if (def.Element("Speed") is { } speed)
            {
                if (tag is not ("Animal" or "Monster")) throw speed.Error(Loc.Text("Runtime.CreatureTables.Build.12"));
                var range = DefinitionFields.Row(speed, "Species");
                range.Only("min", "max");
                if (range.HasElements) throw speed.Error(Loc.Text("Runtime.CreatureTables.Build.13"));
                range.SetAttributeValue("name", row.Required("name"));
                speeds.Add(range);
            }
            if (tag == "Animal")
            {
                if (biomes.Length == 0) biomes = [Value(def, "WildlifeID")];
                foreach (var habitat in biomes)
                {
                    if (!habitats.TryGetValue(habitat, out var area))
                        throw def.Error(Loc.T("Runtime.CreatureTables.Build.14", habitat));
                    area.Add(row);
                }
            }
            else
            {
                if (def.Element("WildlifeID") != null) throw def.Error(Loc.Text("Runtime.CreatureTables.Build.15"));
                creatures.Add(row);
            }
        }
    }

    static string AxisEntry(XElement row)
    {
        UniqueFields(row);
        if (row.Elements().Count() != 2) throw row.Error(Loc.Text("Runtime.CreatureTables.AxisEntry.01"));
        return Value(row, "AxisID") + ":" + Value(row, "Value");
    }
}
