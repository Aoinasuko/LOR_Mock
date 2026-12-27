using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.DefinitionReferences;

namespace Resanagia;

// XML always exposes li entries. Convert a list into the domain reader's
// compact representation only when building its private simulation table.
internal static class DefinitionLists
{
    internal static IEnumerable<XElement> Entries(XElement field)
    {
        if (field.Nodes().OfType<XText>().Any(x => !string.IsNullOrWhiteSpace(x.Value)))
            throw field.Error(Loc.T("Runtime.DefinitionLists.Entries.01", field.Name));
        foreach (var child in field.Elements())
            yield return child.Name == "li" ? child : throw child.Error(Loc.T("Runtime.DefinitionLists.Entries.02", field.Name));
    }

    static string Token(XElement node)
    {
        string text = Text(node);
        if (text.Any(char.IsWhiteSpace)) throw node.Error(Loc.Text("Runtime.DefinitionLists.Token.01"));
        return text;
    }

    static string Pair(XElement row, string key, string second, string? reference = null)
    {
        UniqueFields(row);
        if (row.Elements().Count() != 2) throw row.Error(Loc.T("Runtime.DefinitionLists.Pair.01", key, second));
        string left = Value(row,key);
        if (reference != null) left = Resolve(row.Element(key)!, reference, left);
        return left + ":" + Value(row,second);
    }

    static string Part(XElement row)
    {
        if (row.Element("Choices") is not { } choices) return Pair(row, "ID", "Count");
        if (row.Elements().Count() != 2) throw row.Error(Loc.Text("Runtime.DefinitionLists.Part.01"));
        return string.Join('|', Entries(choices).Select(Token)) + ":" + Value(row,"Count");
    }

    static string Command(XElement row)
    {
        UniqueFields(row);
        if (row.Elements().Any(f => f.Name != "Args" && f.Name != "Command"))
            throw row.Error(Loc.Text("Runtime.DefinitionLists.Command.01"));
        var command = Value(row,"Command");
        if (command.Any(char.IsWhiteSpace) || command.Contains(';')) throw row.Error(Loc.Text("Runtime.DefinitionLists.Command.02"));
        var args = row.Element("Args") is { } values ? Entries(values).Select(Token) : [];
        return string.Join(' ', args.Prepend(command));
    }

    static string Source(XElement li)
    {
        if (!li.HasElements) return Token(li);
        UniqueFields(li);
        string key = Value(li, "WonderID");
        Find(li, "Wonder", key);
        return key switch
        {
            "Flask" => key + "/" + Value(li,"Boon") + "/" + Resolve(li,"Element",Value(li,"ElementID")),
            "Parchment" => key + "/" + Value(li,"Condition") + "/" + Value(li,"ItemID"),
            "Satchel" => key + "/" + Value(li,"Boon") + "/" + Value(li,"Kind"),
            "Journal" => key + "/" + Value(li,"Mode"),
            _ => throw li.Error(Loc.Text("Runtime.DefinitionLists.Source.01"))
        };
    }

    static string Material(XElement li)
    {
        if (li.Elements().Count() != 1) throw li.Error(Loc.Text("Runtime.DefinitionLists.Material.01"));
        var elem = li.Elements().Single();
        if (elem.Name == "MaterialID") Find(elem,"Material",Token(elem));
        else if (elem.Name != "Group") throw elem.Error(Loc.Text("Runtime.DefinitionLists.Material.02"));
        return Token(elem);
    }

    static string PlainText(XElement li)
    {
        var text = Text(li);
        if (text.Contains('|')) throw li.Error(Loc.Text("Runtime.DefinitionLists.PlainText.01"));
        return text;
    }

    // A field name can belong to multiple domains. For example Body.Parts is
    // a record collection, but Recipe.Parts specifies component quantities.
    internal static string? Encode(XElement owner, XElement field)
    {
        string Join(Func<XElement,string> encode, string sep = " ") =>
            string.Join(sep, Entries(field).Select(encode));
        string Refs(string type) => Join(x => Resolve(x,type));
        string parent = owner.Name == "li" ? owner.Parent!.Name.LocalName : owner.Name.LocalName;
        return (parent,field.Name.LocalName) switch
        {
            ("Effect", "Elements") => Refs("Element"),
            ("Wound", "Elements") => Join(x => { Find(x, "Element", Token(x)); return Token(x); }),
            ("AlchemyRule", "Spells" or "Potions") => Join(Token),
            ("Creature", "Affinity") => Join(x => Pair(x,"ElementID","Value","Element")),
            ("Creature", "Traits") => Refs("Trait"),
            ("Creature" or "Job", "MixedRaces") => Join(x => Pair(x,"RaceID","Chance","Race")),
            ("Creature" or "Job", "Proficiencies") => Join(x => Technique(x, "Level") + ":" + Value(x,"Level")),
            ("CreatureMutation","FormMethods") => Refs("AttackMethod"),
            ("CreatureMutation","Wards") => Refs("Element"),
            ("CreatureMutation","Skills") or ("Effects","HitEffects" or "UseEffects" or "BreathEffects") => Join(x => Technique(x)),
            ("Structure","Guards") => Refs("Creature"),
            ("Job","Races") or ("Ecology","Partners") or ("Dynasty","Species") => Refs("Race"),
            ("AttackSet","Methods") => Join(x => Pair(x,"MethodID","Weight","AttackMethod")),
            ("Biome","Covers") => Join(x => Pair(x,"Terrain","Chance")),
            ("DepthBand","Bands") => Join(x => Value(x,"Weight") + ":" + Value(x,"Min") + "-" + Value(x,"Max")),
            ("Food" or "Ingredient", "Nutrients") => Join(x => Pair(x,"Stat","Value")),
            ("BuildingPlan" or "Workbench" or "Recipe","Parts") => Join(Part),
            ("Item" or "Armor" or "Weapon","Materials") => Join(Material),
            ("Floors" or "GeneratorCommand","Commands") => Join(Command, "; "),
            ("UniqueTool","PowerSources") => Join(Source),
            ("Playlist","Scenes") => Join(Token,","),
            ("FoodSource","Names") when (string?)owner.Element("Kind") == "Inedible" => Refs("Creature"),
            ("FoodSource","Names") when (string?)owner.Element("Type") == "Fish" => Join(x => Value(x,"Label"),"|"),
            ("FoodSource","Names") or ("CreatureMutation","Forms" or "Hides") or ("StructureVariant","Names")
                or ("Faith","Names") or ("Names","Prefixes") or ("TechniqueStyle","Endings") => Join(PlainText,"|"),
            ("ArmorCoverage","Regions") or ("BuildingPlan","Groups" or "Teachers") or
            ("CookingRecipe","Types") or ("Creature","StatOffsets") or
            ("Effect","Sources") or ("ExposurePath","Triggers") or ("Faith","Likes" or "Items") or
            ("FurniturePlacement","Items" or "Rooms") or ("Job","Colors" or "Stats") or
            ("Law","Contraband") or ("LiquidSource","Effects") or ("LootTable","Thresholds") or
            ("Material","Tags") or ("Pack","Clans") or ("Plant","Seasons") or
            ("Plant" or "Pond" or "ResourceDeposit" or "Structure" or "Landmark","Biomes") or
            ("Recipe","Teachers") or ("RequestBoard","Distances") or
            ("TechniqueStyle","EquipmentItems") or ("UseRule","Targets" or "Uses") or ("Workbench","Shops") => Join(Token),
            ("ModSettings",_) when field.HasElements && field.Elements().All(e => e.Name == "li" && !e.HasElements) => Join(Token),
            _ => null
        };
    }
}
