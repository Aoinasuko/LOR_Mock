using System.Xml.Linq;
namespace Resanagia;

public abstract class Element_Behavior : DefinitionBehavior
{
    public abstract void OnImpact(Game game, Actor? source, Actor target, int part, string attack, int power, bool magic);
}

internal enum EffectOp
{
    Scorch, Ignite, BurnPaper, Acid, Venom, Choke, Soak, Taint, Frostbite, Conduct,
    Shatter, Stun, SlowPoison, Nerve, Dizzy, Petrify, HolyBurn, Mutate, Cut, Drain, Shared
}

internal sealed record EffectRule(EffectOp Op, int Chance, int Amount, int Threshold, bool Unguarded, Essence? Effect = null);

internal sealed record ElementAttack(string Name, string Element, string Wound, bool Magic,
    string Cloud, int Radius, int Turns, EffectRule[] Touch, EffectRule[] Inhale, bool Gaze = false);

internal static partial class ElementData
{
    static readonly string[] defaults = ["fire", "cold", "lightning", "poison", "mental", "holy", "chaos", "physical", "magic"];
    public static string[] Names { get; private set; } = defaults;
    static readonly Dictionary<string, Element_Behavior> handlers = [];
    public static void Index() => Index(XmlData.Root("Elements.xml", "Elements"));
    internal static void Index(XElement root)
    {
        var names = new HashSet<string>();
        foreach (var e in root.Elements())
        {
            string name = e.Required("name");
            if (e.Name != "Element" || name.Any(char.IsWhiteSpace) || !names.Add(name))
                throw e.Error(Loc.T("Runtime.ElementData.Index.01", name));
        }
        if (defaults.Except(names).Any()) throw root.Error(Loc.Text("Runtime.ElementData.Index.02"));
        // Preserve the original roll order regardless of how overlays are sorted.
        Names = defaults.Concat(names.Except(defaults)).ToArray();
    }
    internal static void Impact(Game game, Actor? source, Actor target, int part, ElementAttack attack, int power, bool magic)
    {
        if (game.InCombatRule || !handlers.TryGetValue(attack.Element, out var handler) || !ModHooks.Enabled(handler)) return;
        game.InCombatRule = true;
        try { handler.OnImpact(game, source, target, part, attack.Name, power, magic); }
        catch (Exception error) { ModHooks.Failed(game, handler, error); }
        finally { game.InCombatRule = false; }
    }
    public static Dictionary<string, ElementAttack> Attacks { get; private set; } = [];
    public static Dictionary<string, MutationDef> Mutations { get; private set; } = [];

    static int Optional(XElement e, string key, int min, int max, int fallback) =>
        e.Attribute(key) == null ? fallback : e.Number(key, min, max);

    static ElementAttack ReadAttack(XElement e, string element, string wound)
    {
        if (e.Name != "Attack") throw e.Error(Loc.Text("Runtime.ElementData.ReadAttack.01"));
        e.Only("name", "magic", "cloud", "radius", "turns", "gaze");
        List<EffectRule> touch = [], inhale = [];
        foreach (var rule in e.Elements())
        {
            if (rule.Name != "Touch" && rule.Name != "Inhale" || rule.HasElements)
                throw rule.Error(Loc.Text("Runtime.ElementData.ReadAttack.02"));
            rule.Only("op", "effect", "chance", "amount", "threshold", "unguarded");
            Essence? shared = rule.Attribute("effect") != null ? rule.Choice<Essence>("effect") : null;
            if ((rule.Attribute("op") == null) != shared.HasValue) throw rule.Error(Loc.Text("Runtime.ElementData.ReadAttack.03"));
            EffectOp op = shared.HasValue ? EffectOp.Shared : rule.Choice<EffectOp>("op");
            if (op == EffectOp.Shared && shared == null) throw rule.Error(Loc.Text("Runtime.ElementData.ReadAttack.04"));
            if (rule.Name == "Touch" && op == EffectOp.Choke)
                throw rule.Error(Loc.Text("Runtime.ElementData.ReadAttack.05"));
            if (rule.Name == "Inhale" && op is not (EffectOp.Shared or EffectOp.Choke or EffectOp.Dizzy or EffectOp.Stun or EffectOp.SlowPoison
                or EffectOp.Venom or EffectOp.Nerve or EffectOp.Petrify or EffectOp.Mutate or EffectOp.Drain))
                throw rule.Error(Loc.T("Runtime.ElementData.ReadAttack.06", op));
            var target = rule.Name == "Touch" ? touch : inhale;
            target.Add(new(op, Optional(rule, "chance", 0, 100, 100), Optional(rule, "amount", 1, 1000, 1),
                Optional(rule, "threshold", 0, 9999, 0), rule.Flag("unguarded"), shared));
        }
        bool gas = inhale.Count > 0;
        if (!gas && (e.Attribute("cloud") != null || e.Attribute("radius") != null || e.Attribute("turns") != null))
            throw e.Error(Loc.Text("Runtime.ElementData.ReadAttack.07"));
        return new(e.Required("name"), element, wound, e.Flag("magic"), gas ? e.Required("cloud") : "",
            gas ? e.Number("radius", 0, 8) : 0, gas ? e.Number("turns", 1, 24) : 0,
            touch.ToArray(), inhale.ToArray(), e.Flag("gaze"));
    }

    public static void Load() => Load(XmlData.Root("Elements.xml", "Elements"));
    internal static void Load(XElement root)
    {
        root.Only();
        handlers.Clear();
        Dictionary<string, ElementAttack> effects = [];
        HashSet<string> seen = [];
        foreach (var e in root.Elements())
        {
            e.Only("name", "wound", "id", "class");
            string name = e.Required("name");
            if (e.Name != "Element" || !Names.Contains(name) || !seen.Add(name))
                throw e.Error(Loc.T("Runtime.ElementData.Load.01", name));
            if (e.Attribute("id") != null && e.Required("id") != name) throw e.Error(Loc.Text("Runtime.ElementData.Load.02"));
            if (ModHooks.Bind<Element_Behavior>(e) is { } handler) handlers.Add(name, handler);
            foreach (var child in e.Elements())
            {
                var effect = ReadAttack(child, name, e.Required("wound"));
                if (!effects.TryAdd(effect.Name, effect)) throw child.Error(Loc.T("Runtime.ElementData.Load.03", effect.Name));
            }
            if (!effects.TryGetValue(name, out var standard) || standard.Element != name)
                throw e.Error(Loc.T("Runtime.ElementData.Load.04", name));
        }
        if (seen.Count != Names.Length) throw root.Error(Loc.Text("Runtime.ElementData.Load.05"));
        Attacks = effects;

        LoadMutations();
        EnemySkills.Load(XmlData.Root("EnemySkills.xml", "EnemySkills"));
    }
}
