using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// The public address is always (type, ID). Domain readers operate on the
// resolved capabilities of a definition; no second catalog of XML types is loaded.
internal static class DomainRows
{
    internal sealed record Source(XElement Definition);
    internal static IReadOnlyDictionary<string, ComponentSchemas.Schema> Schemas => ComponentSchemas.Core.Definitions;

    static readonly Dictionary<string,List<XElement>> data = new(StringComparer.Ordinal);
    internal static IEnumerable<string> Domains => data.Keys;
    internal static IReadOnlyList<XElement> For(string domain) => data[domain];
    internal static XElement Definition(XElement row) => row.Annotation<Source>()?.Definition ?? row;
    internal static readonly HashSet<string> Settings = ["GameDefaults","HUD","CombatDisplay","Rarity","Option","Panel","CombatRule"];

    internal static string Key(string domain, string id) => DefinitionReferences.Key(domain, id);

    static XElement Emit(string domain, XElement owner, XElement source, bool label)
    {
        string id = Value(owner,"ID");
        var row=new XElement(domain,new XElement("ID",Key(domain,id)));
        CopyOrigin(owner,row);
        row.AddAnnotation(new Source(owner));
        if (label && owner.Element("Label") is {} name && source.Element("Label")==null) row.Add(Clone(name));
        foreach(var field in source.Elements())
        {
            string key=field.Name.LocalName;
            if(key is "ID" or "Components" || source!=owner && key=="Class") continue;
            if (source == owner && domain != "LootDrop" &&
                (key is "CategoryID" or "ParentCategoryID" or "Layer" or "AITreeID" or "IsRandomNPC" or "IsCrop" ||
                 key == "IsBase" && domain != "Plant")) continue;
            var value=Clone(field);
            if(source!=owner && key=="Handler") value.Name="Class";
            row.Add(value);
        }
        if(domain=="Plant" && (bool?)owner.Element("IsCrop")==true)
            row.SetElementValue("Type","Crop");
        data[domain].Add(row);
        return row;
    }

    internal static IEnumerable<XElement> Components(XElement def) =>
        def.Element("Components") is {} list ? DefinitionLists.Entries(list) : [];
    internal static void Build()
    {
        data.Clear();
        foreach (var kind in Settings) data.Add(kind,[]);
        foreach (var e in DefinitionCatalog.Configuration) data[e.Name.LocalName].Add(e);
        foreach(var schema in Schemas.Values)
        {
            if(schema.Main!=null) data.Add(schema.Main,[]);
            foreach(string component in schema.Components) data.Add(component,[]);
        }
        foreach(var (type,schema) in Schemas)
        foreach(var def in Rows(type))
        {
            if (type is "StatusDef" or "NPCAITreeDef" || type=="NPCAIJobDef" && def.Element("JobClass")!=null) continue;
            var parts=Components(def).ToArray();
            bool main = schema.Main!=null && (parts.Length==0 || def.Elements().Any(f=>
                f.Name.LocalName is not ("Components" or "ID" or "Label" or "CategoryID" or "IsBase" or "Layer" or "AITreeID")));
            if (type=="ItemCategoryDef" && def.Element("Glyph")==null) main=false;
            if (main) Emit(schema.Main!,def,def,false);
            foreach(var part in parts)
            {
                string cls=Value(part,"Class");
                if (schema.Components.Contains(cls))
                    ComponentSchemas.Core.ProjectFlags(Emit(cls, def, part, !main && cls != "CombatStyle"), parts);
                else
                    ComponentSystem.Bind(def, part);
            }
        }
        DefinitionReferences.Bind();
    }
}
