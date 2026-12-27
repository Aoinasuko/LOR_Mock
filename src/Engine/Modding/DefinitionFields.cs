using System.Xml.Linq;

namespace Resanagia;

// Project validated, inherited values into the small attribute tables consumed by
// the simulation. These tables are never read from or written to disk.
internal static class DefinitionFields
{
    static readonly Dictionary<string, string> Lists = new()
    {
        ["Prices"]="Price", ["Tracks"]="Track", ["Parts"]="Part", ["Floors"]="Floor",
        ["Houses"]="House", ["Stalls"]="Stall", ["Fields"]="Field", ["Spawns"]="Spawn",
        ["Stairs"]="Stair", ["Lifts"]="Lift", ["Fixtures"]="Fixture", ["Decorations"]="Decor",
        ["Equipment"]="Equip", ["Supplies"]="Supply", ["Skills"]="Skill", ["Stats"]="Stat",
        ["Doses"]="Dose", ["FishList"]="Fish", ["Relics"]="Relic",
        ["Origins"]="Origin", ["Aptitudes"]="Aptitude", ["Touches"]="Touch", ["Inhales"]="Inhale",
        ["Shafts"]="Shaft", ["Strikes"]="Strike", ["Products"]="Product", ["Conditions"]="When",
        ["BoonList"]="Boon", ["CargoList"]="Cargo", ["Attacks"]="Attack", ["Abilities"]="AbilityID",
        ["Stock"]="Entry", ["Extras"]="Entry",
        ["KeepKinds"]="Kind", ["Generators"]="Generator", ["Workshop"]="Entry", ["Rotation"]="Entry"
    };

    internal static bool IsList(XElement field) => field.Elements("li").Any();

    internal static string Attribute(string name) => name switch
    {
        "ID" => "id", "Label" or "FishID" => "name", "HP" => "hp", "MP" => "mp", "HPRateFix" => "hpRateFix",
        "HPRate" => "hpRate", "MPRate" => "mpRate",
        "MaxHP" => "maxHp", "MaxMP" => "maxMp", "BaseAttack" => "attack",
        "AttackSetID" => "attacks", "MethodID" => "method", "PartID" => "part", "BodyID" => "body",
        "ItemID" => "item", "GeneratorID" => "generator", "DepthBandID" => "depth",
        "CreatureID" => "creature", "ResidentID" => "resident", "FixBuildID" => "fixBuild",
        _ => char.ToLowerInvariant(name[0]) + name[1..]
    };

    internal static void Set(XElement row, string key, string value, XElement source)
    {
        if (row.Attribute(key) != null) throw source.Error(Loc.T("Runtime.DefinitionFields.Set.01", key));
        var attr = new XAttribute(key, value);
        DefinitionCatalog.CopyOrigin(source, attr);
        row.Add(attr);
    }

    internal static XElement Row(XElement def, string tag, params string[] omit)
    {
        var row = new XElement(tag);
        row.AddAnnotation(new ModHooks.Source(def));
        DefinitionCatalog.CopyOrigin(def, row);
        DefinitionCatalog.UniqueFields(def);
        foreach (var field in def.Elements())
        {
            string name = field.Name.LocalName;
            if (omit.Contains(name) || DefinitionReferences.Skip(def,name)) continue;
            if (name == "Map" && tag == "Floor")
            {
                if (field.HasElements) throw field.Error(Loc.Text("Runtime.DefinitionFields.Row.01"));
                row.Add(new XText(field.Value));
            }
            else if (def.Name == "TraitDef" && name is "StatusFix" or "ElementDefFix")
            {
                DefinitionCatalog.UniqueFields(field);
                var map = new XElement(name);
                foreach (var part in field.Elements())
                {
                    string key = part.Name.LocalName;
                    if (name == "ElementDefFix") key = DefinitionReferences.Resolve(part, "ElementDef", key);
                    Set(map, key, DefinitionReferences.Text(part), part);
                }
                row.Add(map);
            }
            else if (def.Name == "TraitDef" && name is "TraitClass" or "label")
            {
                Set(row, name == "TraitClass" ? "class" : "name", DefinitionReferences.Text(field), field);
            }
            else if (name == "ModSettings")
            {
                row.Add(Row(field, name));
            }
            else if (DefinitionLists.Encode(def, field) is { } encoded)
            {
                Set(row, Attribute(name), encoded, field);
            }
            else if (Lists.TryGetValue(name, out var entry) && !(name is "Stock" or "Workshop" && def.Name != "ShopDef"))
            {
                foreach (var child in DefinitionLists.Entries(field))
                    row.Add(Row(child, entry));
            }
            else
            {
                Set(row, Attribute(name), DefinitionReferences.Scalar(def,field), field);
            }
        }
        return row;
    }
}
