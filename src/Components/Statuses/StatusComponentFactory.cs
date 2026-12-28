using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.StatusXml;

namespace Resanagia;

internal static class StatusComponentFactory
{
    internal static (StatusComponent[] Parts, int SpreadRadius, int SpreadDivisor) Read(XElement row, string owner)
    {
        int radius = 0, spreadDivisor = 0;
        var used = new HashSet<string>();
        var list = new List<(int Priority, StatusComponent Part)>();
        foreach (var entry in DomainRows.Components(row))
        {
            string key = Value(entry, "ID"), type = Value(entry, "Class");
            if (!used.Add(key)) throw entry.Error(owner + " / " + key);
            StatusComponent part;
            switch (type)
            {
                case "Messages":
                    part = new StatusMessages(Value(entry, "BeginKey"), Value(entry, "EndKey"));
                    break;
                case "ElementScale":
                    var id = Value(entry, "ElementID");
                    if (!Rows("ElementDef").Any(e => Value(e, "ID") == id)) throw entry.Error(id);
                    part = new ElementScale(DomainRows.Key("Element", id), Number(entry, "Percent", 100, 0, 1000));
                    break;
                case "PoisonDamage" when owner == "Poison":
                    part = new PoisonDamage(Number(entry, "PowerDivisor", 1, 1));
                    break;
                case "MiasmaDamage" when owner == "Miasma":
                    part = new MiasmaDamage(Number(entry, "PowerDivisor", 6, 1));
                    break;
                case "MiasmaSpread" when owner == "Miasma":
                    if (radius != 0) throw entry.Error(type);
                    radius = Number(entry, "Radius", 2, 1, 20);
                    spreadDivisor = Number(entry, "PowerDivisor", 2, 2);
                    part = new MiasmaSpread(spreadDivisor);
                    break;
                default:
                    var binding = new XElement("Status", new XAttribute("class", type), new XAttribute("id", key));
                    CopyOrigin(entry, binding);
                    binding.AddAnnotation(new ModHooks.Source(entry));
                    part = ModHooks.Bind<StatusComponent>(binding)!;
                    break;
            }
            // External Configure runs with the component ID before assigning its owner.
            part.Id = owner;
            part.ComponentID = key;
            list.Add((Number(entry, "Priority", 0, -100000), part));
        }
        return (list.OrderBy(x => x.Priority).Select(x => x.Part).ToArray(), radius, spreadDivisor);
    }
}
