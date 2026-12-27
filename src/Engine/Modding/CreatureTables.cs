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
        if (row.Attribute(key) != null) throw definition.Error($"{key} は ID に指定してください。");
        row.SetAttributeValue(key, Value(definition, "ID"));
        return row;
    }

    internal static void Build(Dictionary<string, XElement> tables)
    {
        var creatures = tables["Creatures.xml"] = new XElement("Creatures");
        var speeds = tables["Speeds.xml"] = new XElement("Speeds");
        foreach (var job in Rows("JobDef")) creatures.Add(Keyed(job, "Job", "role"));
        foreach (var role in Rows("RoleSpeedDef")) speeds.Add(Keyed(role, "Role", "role"));
        foreach (var rule in Rows("CreatureMutationDef"))
            creatures.Add(DefinitionFields.Row(rule, "Mutation", "ID"));

        var habitats = Rows("WildlifeDef").ToDictionary(e => Value(e, "ID"), e => Keyed(e, "Wildlife", "biome"));
        foreach (var habitat in habitats.Values) creatures.Add(habitat);
        var catalog = Rows("CreatureDef").ToDictionary(e => Value(e, "ID"));
        var raceTraits = Rows("RaceDef").Where(r => r.Element("Traits") != null)
            .ToDictionary(r => Value(r, "ID"), r => DefinitionLists.Entries(r.Element("Traits")!)
                .Select(t => DefinitionReferences.Resolve(t, "TraitDef")).ToArray());
        foreach (var (id, def) in catalog)
        {
            var role = Value(def, "Role");
            string tag = role switch
            {
                "Player" => "People",
                "Animal" or "Monster" or "Boss" or "Resident" => role,
                "Beast" or "Giant" or "Demon" => "Unique",
                _ => throw def.Error($"CreatureDef の Role「{role}」は未定義です。")
            };
            var row = DefinitionFields.Row(def, tag, "Role", "Speed", "Abilities", "PersonalityValues", "CreatureID", "WildlifeID", "ElementDef", "Biomes");
            if (def.Element("ElementDef") is { } elements)
            {
                UniqueFields(elements);
                if (row.Attribute("affinity") != null || !elements.HasElements) throw elements.Error("ElementDef に属性IDと耐性値を指定してください。");
                row.SetAttributeValue("affinity", string.Join(' ', elements.Elements().Select(field =>
                    DefinitionReferences.Resolve(field, "ElementDef", field.Name.LocalName) + ":" + DefinitionReferences.Text(field))));
            }
            string[] biomes = def.Element("Biomes") is { } areas ? DefinitionLists.Entries(areas)
                .Select(x => DefinitionReferences.Resolve(x, "BiomeDef")).ToArray() : [];
            if (biomes.Length > 0)
            {
                if (biomes.Distinct().Count() != biomes.Length || def.Element("WildlifeID") != null)
                    throw def.Error("Biomes の重複と WildlifeID の併記を確認してください。");
                row.SetAttributeValue("biomes", string.Join(' ', biomes));
            }
            if (def.Element("Lineage") is { } race && raceTraits.TryGetValue(race.Value.Trim(), out var inherited))
            {
                var own = ((string?)row.Attribute("traits") ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (own.Distinct().Count() != own.Length || inherited.Distinct().Count() != inherited.Length)
                    throw def.Error("同じフィートが重複しています。");
                row.SetAttributeValue("traits", string.Join(' ', inherited.Union(own)));
            }
            var unique = row.Flag("isUnique");
            if (id == "random") throw def.Error("random は予約語です。");
            if (tag is "Resident" or "Boss" && !unique)
                throw def.Error($"{role} には IsUnique=true が必要です。");
            if (tag is "People" or "Unique" && unique)
                throw def.Error($"{role} は種族や生成のひな型です。固有個体には Resident、Monster、Animal、Boss を指定してください。");
            if (tag == "Unique") row.SetAttributeValue("role", role);
            if (tag == "Resident")
            {
                string parent = Value(def, "CreatureID");
                if (!catalog.TryGetValue(parent, out var species) || Value(species, "Role") != "Player")
                    throw def.Error($"固有住民の CreatureID「{parent}」に対応する住民種族がありません。");
                if (row.Attribute("species") != null) throw def.Error("固有住民の種族は CreatureID に指定してください。");
                row.SetAttributeValue("species", Value(species, "Label"));
                if (def.Element("PersonalityValues") is { } personalityValues)
                    row.SetAttributeValue("personalityValues", string.Join(' ', DefinitionLists.Entries(personalityValues).Select(AxisEntry)));
            }
            else if (def.Element("CreatureID") != null || def.Element("PersonalityValues") != null)
                throw def.Error("CreatureID と PersonalityValues は Role が Resident のときだけ指定できます。");
            if (tag == "Boss")
            {
                if (row.Attribute("title") != null) throw def.Error("討伐対象の固有名は Label に指定してください。");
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
                if (tag is not ("Animal" or "Monster")) throw speed.Error("Speed は動物・通常敵に指定できます。");
                var range = DefinitionFields.Row(speed, "Species");
                range.Only("min", "max");
                if (range.HasElements) throw speed.Error("Speed に Min と Max を指定してください。");
                range.SetAttributeValue("name", row.Required("name"));
                speeds.Add(range);
            }
            if (tag == "Animal")
            {
                if (biomes.Length == 0) biomes = [Value(def, "WildlifeID")];
                foreach (var habitat in biomes)
                {
                    if (!habitats.TryGetValue(habitat, out var area))
                        throw def.Error($"「{habitat}」に対応する WildlifeDef がありません。");
                    area.Add(row);
                }
            }
            else
            {
                if (def.Element("WildlifeID") != null) throw def.Error("WildlifeID は Animal 専用です。");
                creatures.Add(row);
            }
        }
    }

    static string AxisEntry(XElement row)
    {
        UniqueFields(row);
        if (row.Elements().Count() != 2) throw row.Error("AxisEntry に AxisID と Value を指定してください。");
        return Value(row, "AxisID") + ":" + Value(row, "Value");
    }
}
