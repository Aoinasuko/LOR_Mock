using System.Xml.Linq;

namespace Resanagia;

internal static class SmallTalk
{
    static readonly Dictionary<(string Axis, int Sign), List<string>> lines = [];

    public static void Load()
    {
        var root = XmlData.Root("SmallTalk.xml", "SmallTalk");
        root.Only();
        lines.Clear();
        HashSet<string> ids = [];
        foreach (var e in root.Elements())
        {
            if (e.Name != "Line" || e.HasElements) throw e.Error(Loc.Text("Runtime.SmallTalk.Load.01"));
            e.Only("id", "axis", "side", "text");
            string id = e.Required("id"), axis = e.Required("axis");
            if (!ids.Add(id)) throw e.Error(Loc.T("Runtime.SmallTalk.Load.02", id));
            if (!Personality.Axes.Any(a => a.Id == axis)) throw e.Error(Loc.T("Runtime.SmallTalk.Load.03", axis));
            int sign = e.Required("side") switch
            {
                "left" => -1, "right" => 1,
                _ => throw e.Error(Loc.Text("Runtime.SmallTalk.Load.04"))
            };
            if (!lines.TryGetValue((axis, sign), out var pool)) lines[(axis, sign)] = pool = [];
            pool.Add(Loc.Xml("SmallTalk", id, "text", e.Required("text")));
        }
        if (lines.Count == 0) throw root.Error(Loc.Text("Runtime.SmallTalk.Load.05"));
    }

    // Match the three strongest traits in the character sheet, ignoring axes with no dialogue.
    public static string Line(Game g, Actor npc)
    {
        var traits = Personality.Axes.Select(a => (a.Id, Value: npc.PersonalityValues.GetValueOrDefault(a.Id)))
            .Select(t => (Key: (t.Id, Math.Sign(t.Value)), Weight: Math.Abs(t.Value)))
            .Where(t => lines.ContainsKey(t.Key))
            .OrderByDescending(t => t.Weight).Take(3).ToArray();
        if (traits.Length == 0) traits = lines.Keys.Select(key => (key, 1)).ToArray();

        int window = (int)(g.Turn / Society.GossipInterval);
        int roll = (int)(WorldGen.Sample(g.Seed ^ 0x3f4b57, npc.Id, window) % traits.Sum(t => t.Weight));
        int i = 0;
        while (roll >= traits[i].Weight)
        {
            roll -= traits[i].Weight;
            i++;
        }
        var pool = lines[traits[i].Key];
        return pool[(int)(WorldGen.Sample(g.Seed ^ 0x2782ba, npc.Id, window) % pool.Count)];
    }
}
