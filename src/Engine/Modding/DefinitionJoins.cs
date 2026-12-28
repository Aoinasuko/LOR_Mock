using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.DefinitionFields;

namespace Resanagia;

// Domain-specific joins. A shared definition has only one editable source,
// even when several stages of world generation need a different subset.
internal static partial class DefinitionTables
{
    static XElement One(string type) => DomainRows.For(type).Count == 1 ? DomainRows.For(type)[0]
        : throw new InvalidDataException(Loc.T("Runtime.DefinitionJoins.One.01", type));

    // Family needs the status bases before skill growth and inheritance are loaded.
    // Resolve each ID once and combine the base and growth rate for the skill table.
    static XElement RaceSkills(XElement def, XElement race)
    {
        var skills = new XElement("Race", new XAttribute("name", race.Required("name")));
        var aptitude = new Dictionary<string, XElement>();
        if (def.Element("Aptitudes") is { } rules)
            foreach (var entry in DefinitionLists.Entries(rules))
            {
                var value = Row(entry, "Aptitude");
                value.Only("skill", "rate");
                var key = value.Required("skill");
                if (!aptitude.TryAdd(key, value))
                    throw entry.Error(Loc.T("Runtime.SkillDefinitions.Load.12", race.Required("name"), key));
            }
        var bases = def.Element("SkillBaseValues") ?? throw def.Error("RaceDef / SkillBaseValues");
        UniqueFields(bases);
        bases.Only();
        var statuses = new XElement("SkillBaseValues");
        CopyOrigin(bases, statuses);
        foreach (var field in bases.Elements())
        {
            var key = DefinitionReferences.QualifiedSkill(field, DomainRows.Key("Skill", field.Name.LocalName));
            var start = DefinitionReferences.Text(field);
            if (!aptitude.TryGetValue(key, out var value))
                aptitude.Add(key, value = new XElement("Aptitude", new XAttribute("skill", key)));
            Set(value, "start", start, field);
            if (key.StartsWith("Status:", StringComparison.Ordinal))
                Set(statuses, field.Name.LocalName, start, field);
        }
        race.Add(statuses);
        skills.Add(aptitude.Values);
        return skills;
    }

    static void Join(Dictionary<string, XElement> tables)
    {
        XElement Table(string name) => tables[name + ".xml"];
        static string Id(XElement e) => Value(e, "ID");

        void Options(string type, params (string Name,string Table,string Key)[] fields)
        {
            var def = One(type);
            foreach (var value in def.Elements())
                if (value.Name != "ID" && !fields.Any(f => f.Name == value.Name))
                    throw value.Error(Loc.T("Runtime.DefinitionJoins.Join.01", value.Name));
            foreach (var (name, table, key) in fields)
                Set(Table(table), key, Value(def,name), def.Element(name)!);
        }
        Options("GameDefaults", ("DifficultyID","Difficulty","active"),
            ("StartingKitID","StartingKits","default"), ("ScenarioID","Scenarios","default"));
        Options("RelicRule", ("AncientMin","Relics","ancientMin"), ("AncientMax","Relics","ancientMax"),
            ("GenericToolChance","ToolOrigins","chance"), ("AncientWonderChance","AncientWonders","chance"),
            ("AncientExclusiveChance","UniqueTools","ancientChance"), ("FaithRelicChance","FaithOrigins","relicChance"),
            ("FaithWorkshopChance","FaithOrigins","workshopChance"), ("FaithSharedChance","FaithOrigins","sharedChance"));
        foreach (var def in DomainRows.For("BuildingPlan"))
        {
            var plan = Row(def, "Plan", "SupportRadius", "SturdySpan");
            if (def.Element("SupportRadius") is { } radius)
            {
                if (plan.Required("kind") != "Floor") throw radius.Error(Loc.Text("Runtime.DefinitionJoins.Join.02"));
                Set(Table("Furniture"), "supportRadius", Value(def,"SupportRadius"), radius);
            }
            if (def.Element("SturdySpan") is { } span)
            {
                if (plan.Required("kind") != "SturdyFloor") throw span.Error(Loc.Text("Runtime.DefinitionJoins.Join.03"));
                Set(Table("Furniture"), "sturdySpan", Value(def,"SturdySpan"), span);
            }
            Table("Furniture").Add(plan);
        }
        foreach (var def in DomainRows.For("Guild"))
            Table("Guilds").Add(Row(def, "Guild"));

        foreach (var def in DomainRows.For("Facility"))
        {
            Table("Display").Add(Row(def, "Facility", "Availability"));
            if (def.Element("Availability") is { } rules)
            {
                var lot = Row(rules, "Lot");
                Set(lot, "id", Id(def), def);
                Table("Services").Add(lot);
            }
        }
        foreach (var def in DomainRows.For("Rarity"))
        {
            Table("Display").Add(Row(def, "Rarity", "Enchantments"));
            var counts = Row(def.Element("Enchantments") ?? throw def.Error(Loc.Text("Runtime.DefinitionJoins.Join.04")), "Count");
            Set(counts, "rarity", Id(def), def);
            Table("Enchantments").Add(counts);
        }
        var candidates = new XElement("Candidates");
        foreach (var def in DomainRows.For("Enchantment"))
            candidates.Add(Row(def, Value(def, "Kind"), "Kind"));
        Table("Enchantments").Add(candidates);

        foreach (var def in DomainRows.For("BeastLimb"))
            Table("Bodies").Add(Row(def, Value(def, "Side"), "ID", "Side"));
        var elements = DomainRows.For("Element").ToDictionary(Id, e => Row(e, "Element", "ID"));
        foreach (var attack in DomainRows.For("ElementAttack"))
        {
            if (!elements.TryGetValue(Value(attack,"ElementID"), out var element))
                throw attack.Error(Loc.Text("Runtime.DefinitionJoins.Join.06"));
            element.Add(Row(attack, "Attack", "ElementID", "ID"));
        }
        Table("Elements").Add(elements.Values);
        foreach (var def in DomainRows.For("Skill"))
            Table("Skills").Add(Row(def, Value(def, "Kind"), "Kind"));
        foreach (var def in DomainRows.For("Race"))
        {
            var race = Row(def, "Race", "ID", "Aptitudes", "Traits", "SkillBaseValues");
            Table("Skills").Add(RaceSkills(def, race));
            Table("Races").Add(race);
        }

        var martial = One("TechniqueGeneration");
        foreach (string key in new[] { "Names", "Effects" })
            Table("MartialArts").Add(Row(martial.Element(key) ?? throw martial.Error(Loc.T("Runtime.DefinitionJoins.Join.07", key)), key));
        foreach (var def in DomainRows.For("Plant"))
        {
            Table("Plants").Add(Row(def, "Plant", "Exposure"));
            if (def.Element("Exposure") is not { } exposure) continue;
            var reaction = Row(exposure, "Fixed");
            Set(reaction, "plant", Id(def), def);
            Table("Reactions").Add(reaction);
        }
        var fishing = One("FishingRule");
        foreach (string tag in new[] { "Rod", "Bait" })
            Table("Fishing").Add(new XElement(tag, new XAttribute("id", Value(fishing, tag+"ID"))));
        foreach (var def in DomainRows.For("Request"))
        {
            if ((bool?)def.Element("FishingDelivery") == true)
                Table("Fishing").Add(Row(def, "Delivery", "ID", "FishingDelivery"));
            else
                Table("Requests").Add(Row(def, (bool?)def.Element("BuiltIn") == true ? "Type" : "Request", "BuiltIn", "FishingDelivery"));
        }
        Set(Table("WorldSecrets"), "fee", Value(One("Informant"), "SecretFee"), One("Informant"));

        foreach (var def in DomainRows.For("Item"))
        {
            string kind = Value(def, "Kind");
            if (kind is "Tool" or "Food" or "Container")
                throw def.Error(Loc.T("Runtime.DefinitionJoins.Join.08", kind, kind));
            Table("Items").Add(Row(def, kind, "Kind"));
        }
        foreach (var def in DomainRows.For("Container")) Table("Items").Add(Row(def,"Container"));
        foreach (var def in DomainRows.For("Tool"))
        {
            Table("Items").Add(Row(def, "Tool", "UseRule"));
            if (def.Element("UseRule") is not { } uses) continue;
            var rule = Row(uses, "Tool");
            Set(rule, "id", Id(def), def);
            Table("ToolUses").Add(rule);
        }
        foreach (var def in DomainRows.For("Food"))
        {
            Table("Items").Add(Row(def, "Food", "Cooking"));
            if (def.Element("Cooking") is not { } cooking) continue;
            var recipe = Row(cooking, "Food");
            Set(recipe, "base", Id(def), def);
            Table("Cooking").Add(recipe);
        }
        foreach (var def in DomainRows.For("FoodSource"))
            Table("Cooking").Add(Row(def, Value(def,"Kind"), "ID","Kind"));
        foreach (var def in DomainRows.For("Recipe"))
        {
            var row = Row(def, (bool?)def.Element("Binding") == true ? "Binding" : "Recipe", "Binding","ID");
            if (row.Name == "Recipe") Set(row, "id", Id(def), def);
            Table("Workshop").Add(row);
        }
        foreach (var def in DomainRows.For("Wonder")) Table("Wonders").Add(Row(def, Id(def), "ID"));
        foreach (var def in DomainRows.For("RelicOrigin"))
        {
            var target = Value(def, "Category") switch
            {
                "AncientTool" => "AncientToolOrigins", "AncientWonder" => "AncientWonders",
                "Tool" => "ToolOrigins", "Faith" => "FaithOrigins",
                _ => throw def.Error(Loc.Text("Runtime.DefinitionJoins.Join.09"))
            };
            Table(target).Add(Row(def, "Origin", "Category"));
        }

        foreach (var def in DomainRows.For("Stratum")) Table("Geology").Add(Row(def, "Layer","ID"));
        foreach (var def in DomainRows.For("ResourceDeposit"))
            Table("Geology").Add(Row(def, Value(def, "Kind"), "ID","Kind"));
        var terrain = One("WorldTerrain");
        Set(Table("Biomes"),"patchSize",Value(terrain,"PatchSize"),terrain);
        Set(Table("Geology"),"span",Value(terrain,"StratumSpan"),terrain);
        var land = Row(terrain, "Land", "PatchSize","StratumSpan");
        var towns = Row(One("SettlementRule"), "Land", "ID");
        land.Add(towns.Attributes());
        Table("WorldTerrain").Add(land);
        foreach (var def in DomainRows.For("Structure"))
        {
            var form = Row(def, "Form");
            var family = new XElement("Family");
            CopyOrigin(def, family);
            foreach (string key in new[] { "kind","layout","minLevel","maxLevel","biomes","generator","depth" })
            {
                if (form.Attribute(key) is not { } attr) continue;
                attr.Remove();
                family.Add(attr);
            }
            family.Add(form);
            Table("Structures").Add(family);
        }
    }
}
