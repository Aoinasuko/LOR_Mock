using System.Xml.Linq;
namespace Resanagia;

public enum BodySlot
{
    Head, Core, LeftArm, RightArm, LeftLeg, RightLeg,
    Brain, LeftEye, RightEye, LeftEar, RightEar, Neck,
    Heart, Liver, LeftKidney, RightKidney, LeftLung, RightLung, Stomach, Gut,
    LeftHand, RightHand, LeftFoot, RightFoot, LeftWing, RightWing,
    Spine, Tail, LeftSensor, RightSensor, Shell, Gland, Pump, Filter
}

public partial class Actor
{
    // Indices refer to this individual's HP array. Surface parts have no parent.
    public int[]? PartParents, PartChances;
    // The individual may be a hybrid or have procedurally sized limbs.
    public double[]? PartHpRates;
}

internal sealed record BodyDefinition(string[] Names, double[] HPRates, bool Armed, BodySlot[] Slots, bool OptionalWings,
    int[] Parents, int[] Chances)
{
    public string Attacks { get; init; } = "unarmed";

    // The first six regions anchor armor coverage and the old injury actions.
    // Additional parts have independent HP. Only the final wing pair can be optional.
    public static BodyDefinition Read(XElement body)
    {
        body.Only("id", "armed", "optionalWings", "attacks");
        var parts = new Dictionary<BodySlot, XElement>();
        foreach (var part in body.Elements())
        {
            if (part.Name != "Part" || part.HasElements) throw part.Error(Loc.Text("Runtime.BodyDefinition.Read.01"));
            part.Only("slot", "name", "hpRate", "inside", "chance");
            var slot = part.Choice<BodySlot>("slot");
            if (!parts.TryAdd(slot, part))
                throw part.Error(Loc.T("Runtime.BodyDefinition.Read.02", slot));
        }
        bool optional = body.Flag("optionalWings");
        bool wings = parts.ContainsKey(BodySlot.LeftWing);
        if (wings != parts.ContainsKey(BodySlot.RightWing) || optional && !wings)
            throw body.Error(Loc.Text("Runtime.BodyDefinition.Read.03"));
        BodySlot[] anchors = [BodySlot.Head, BodySlot.Core, BodySlot.LeftArm, BodySlot.RightArm, BodySlot.LeftLeg, BodySlot.RightLeg];
        if (!parts.ContainsKey(BodySlot.LeftArm) && wings && !optional)
        {
            anchors[2] = BodySlot.LeftWing;
            anchors[3] = BodySlot.RightWing;
        }
        if (!anchors.All(parts.ContainsKey)) throw body.Error(Loc.Text("Runtime.BodyDefinition.Read.04"));
        var slots = anchors.Concat(parts.Keys.Except(anchors).OrderBy(slot => slot is BodySlot.LeftWing or BodySlot.RightWing)).ToArray();
        // Resolve after sorting so forward references use the same indices as Body.Build.
        var parents = new int[slots.Length];
        var chances = new int[slots.Length];
        Array.Fill(parents, -1);
        for (int i = 0; i < slots.Length; i++)
        {
            var part = parts[slots[i]];
            if (part.Attribute("inside") == null)
            {
                if (part.Attribute("chance") != null) throw part.Error(Loc.Text("Runtime.BodyDefinition.Read.05"));
                continue;
            }
            if (i < anchors.Length) throw part.Error(Loc.T("Runtime.BodyDefinition.Read.06", slots[i]));
            var outer = part.Choice<BodySlot>("inside");
            if (!parts.TryGetValue(outer, out var surface)) throw part.Error(Loc.T("Runtime.BodyDefinition.Read.07", outer));
            if (surface.Attribute("inside") != null) throw part.Error(Loc.Text("Runtime.BodyDefinition.Read.08"));
            if (optional && outer is BodySlot.LeftWing or BodySlot.RightWing)
                throw part.Error(Loc.Text("Runtime.BodyDefinition.Read.09"));
            parents[i] = Array.IndexOf(slots, outer);
            chances[i] = part.Number("chance", 1, 100);
        }
        return new(slots.Select(s => parts[s].Required("name")).ToArray(), slots.Select(s => Rate(parts[s], "hpRate")).ToArray(),
            body.Flag("armed"), slots, optional, parents, chances) { Attacks = AttackMethods.SetId(body, "unarmed") };
    }

    static double Rate(XElement node,string field) => double.TryParse(node.Required(field),
        System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture,
        out double value) && value is > 0 and <= 10000 ? value : throw node.Error(field);

    internal static int ScaleHp(int value, double percent) =>
        (int)Math.Clamp(Math.Round(value * percent / 100, MidpointRounding.AwayFromZero), 1, int.MaxValue);

    public void Build(Actor a, bool flies)
    {
        int n = Slots.Length - (OptionalWings && !flies ? 2 : 0);
        a.Anatomy = Names[..n];
        a.Parts = Slots[..n];
        a.PartParents = Parents[..n];
        a.PartChances = Chances[..n];
        a.BrainSlot = Array.IndexOf(a.Parts, BodySlot.Brain);
        a.NeckSlot = Array.IndexOf(a.Parts, BodySlot.Neck);
        a.PartHpRates = HPRates[..n];
        a.Hp = new int[n];
        a.MaxHp = new int[n];
        a.Prostheses = 0;
        a.OrganSource = null;
        a.MindLimb = 0;
        ResetHealth(a);
    }

    // Only for a newly built or inherited anatomy, before applying stats.
    internal static void ResetHealth(Actor a)
    {
        a.VitalMaximum = Stats.BaseHealth;
        a.HpAdjustments = null;
        for (int i = 0; i < a.Hp.Length; i++)
            a.Hp[i] = a.MaxHp[i] = ScaleHp(Stats.BaseHealth, a.PartHpRates![i]);
    }
}
