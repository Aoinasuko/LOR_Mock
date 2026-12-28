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
        ["EquipmentItems"]="Equip", ["Supplies"]="Supply", ["SkillOffsets"]="SkillOffset", ["Skills"]="Skill",
        ["Doses"]="Dose", ["FishEntries"]="Fish", ["Relics"]="Relic",
        ["Origins"]="Origin", ["Aptitudes"]="Aptitude", ["Touches"]="Touch", ["Inhales"]="Inhale",
        ["Shafts"]="Shaft", ["Strikes"]="Strike", ["Products"]="Product", ["Conditions"]="When",
        ["Boons"]="Boon", ["CargoItems"]="Cargo", ["Methods"]="Attack", ["Abilities"]="AbilityID",
        ["StockEntries"]="Entry", ["Extras"]="Entry",
        ["KeepKinds"]="Kind", ["Generators"]="Generator", ["WorkshopEntries"]="Entry", ["Rotations"]="Entry"
    };

    internal static bool IsList(XElement field) => field.Elements("li").Any();

    internal static string Attribute(string name) => name switch
    {
        "Commands" => "code", "Covers" => "cover", "EquipmentItems" => "equipment",
        "MixedRaces" => "spawnHalf", "PowerSources" => "source", "Nutrients" => "nutrition",
        "BreathEffects" => "breath", "UseEffects" => "use", "HitEffects" => "hit",
        "ID" => "id", "Label" or "FishID" => "name", "HP" => "hp", "MP" => "mp", "HPRateFix" => "hpRateFix",
        "HPRate" => "hpRate", "MPRate" => "mpRate",
        "MaxHP" => "maxHp", "MaxMP" => "maxMp",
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
            else if (def.Name == "Item" && DefinitionReferences.IsItemReference(name))
            {
                if (row.Attribute("effect") != null)
                    throw field.Error(Loc.T("Runtime.DefinitionFields.Set.01", name));
                Set(row, "effect", DefinitionReferences.ItemEffect(def, field), field);
            }
            else if (def.Name == "Trait" && name is "StatusFix" or "ElementDefFix")
            {
                DefinitionCatalog.UniqueFields(field);
                var map = new XElement(name);
                foreach (var part in field.Elements())
                {
                    string key = part.Name.LocalName;
                    if (name == "ElementDefFix") key = DefinitionReferences.Resolve(part, "Element", key);
                    Set(map, key, DefinitionReferences.Text(part), part);
                }
                row.Add(map);
            }
            else if (def.Name == "Trait" && name is "TraitClass" or "label")
            {
                Set(row, name == "TraitClass" ? "class" : "name", DefinitionReferences.Text(field), field);
            }
            else if (name == "ModSettings")
            {
                row.Add(Row(field, name));
            }
            else if ((def.Name.LocalName, name) is ("Recipe" or "BuildingPlan", "Parts" or "Teachers") or
                ("Workbench", "Parts" or "Shops"))
            {
                // Keep choices, counts and line information until all materials are loaded.
                row.Add(DefinitionCatalog.Clone(field));
            }
            else if (DefinitionLists.Encode(def, field) is { } encoded)
            {
                Set(row, Attribute(name), encoded, field);
            }
            else if (Lists.TryGetValue(name, out var entry) && !(name is "StockEntries" or "WorkshopEntries" && def.Name != "Shop"))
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
