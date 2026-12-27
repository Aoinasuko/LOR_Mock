using System.Xml.Linq;

namespace Resanagia;

public enum PartChange { Lost, Regrown, Prosthetic }
public abstract class Body_Behavior : DefinitionBehavior
{
    public virtual void OnChanged(Game game, Actor actor, int index, PartChange change) { }
}

internal static class PartRules
{
    internal sealed record Rule(int Region, int Weight, bool Lethal, bool Harvest, Body_Behavior? Behavior);
    static Rule[] rules = [];
    static int[] coverage = [];
    static BodySlot[] extraLethal = [];
    internal static int Head, Core, Additional;
    public static Rule Of(Actor actor, int index) => rules[(int)AnatomyRules.Kind(actor, index)];
    internal static bool Covers(WearSlot slot, int region) => (uint)slot < (uint)coverage.Length && (coverage[(int)slot] & (1 << region)) != 0;

    public static void Load() => Read(XmlData.Root("Anatomy.xml", "Anatomy"));
    internal static void Read(XElement root)
    {
        root.Only("head", "core", "additional");
        int head = root.Number("head", 0, 100);
        int core = root.Number("core", 0, 100 - head);
        int additional = root.Number("additional", 0, 100);
        var parts = new Rule[Enum.GetValues<BodySlot>().Length];
        var armor = new int[Enum.GetValues<WearSlot>().Length];
        List<BodySlot> fatal = [];
        foreach (var e in root.Elements())
        {
            if (e.HasElements) throw e.Error(Loc.Text("Runtime.PartRules.Read.01"));
            if (e.Name == "Cover")
            {
                e.Only("id", "regions");
                int i = (int)e.Choice<WearSlot>("id");
                if (armor[i] != 0) throw e.Error(Loc.Text("Runtime.PartRules.Read.02"));
                foreach (var word in e.Required("regions").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!int.TryParse(word, out int n) || n is < 0 or > 5 || (armor[i] & (1 << n)) != 0)
                        throw e.Error(Loc.Text("Runtime.PartRules.Read.03"));
                    armor[i] |= 1 << n;
                }
                continue;
            }
            if (e.Name != "Part") throw e.Error(Loc.Text("Runtime.PartRules.Read.04"));
            e.Only("id", "region", "weight", "lethal", "harvest", "class");
            var slot = e.Choice<BodySlot>("id");
            int index = (int)slot;
            if (parts[index] != null) throw e.Error(Loc.Text("Runtime.PartRules.Read.05"));
            bool lethal = e.Flag("lethal");
            if (slot is BodySlot.Head or BodySlot.Core or BodySlot.Brain or BodySlot.Neck)
            {
                if (!lethal) throw e.Error(Loc.Text("Runtime.PartRules.Read.06"));
            }
            else if (lethal) fatal.Add(slot);
            int region = e.Number("region", 0, 5);
            if (index < 6 && region != index) throw e.Error(Loc.Text("Runtime.PartRules.Read.07"));
            parts[index] = new(region, e.Number("weight", 0, 1000), lethal, e.Flag("harvest"), ModHooks.Bind<Body_Behavior>(e));
        }
        if (parts.Any(p => p == null) || armor.Contains(0)) throw root.Error(Loc.Text("Runtime.PartRules.Read.08"));
        (rules, coverage, extraLethal) = (parts, armor, fatal.ToArray());
        (Head, Core, Additional) = (head, core, additional);
    }

    public static bool Survives(Actor a)
    {
        foreach (var slot in extraLethal)
            if (AnatomyRules.Lost(a, slot)) return false;
        return true;
    }

    public static void Changed(Game? g, Actor a, int i, PartChange change)
    {
        if (g != null && Of(a, i).Behavior is { } handler)
            WorldMod.Notify(g, handler, () => handler.OnChanged(g, a, i, change));
    }
}
