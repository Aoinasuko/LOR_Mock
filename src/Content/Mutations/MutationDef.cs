namespace Resanagia;

internal enum Change { HP, MP, Attack, Defense, Speed, Accuracy, Evasion, Regen, Resist, Ability }
internal sealed record MutationDef(string Name, Change Kind, int Amount, int Slot, string Element, Stat Target)
{
    public string Effect(Actor a)
    {
        string label = Kind switch
        {
            Change.HP => (Slot < 0 ? Loc.T("Text.ElementData.Effect.01") : Loc.Label(Sim.BodyPart(a, Slot))) + Loc.T("Text.ElementData.Effect.02"),
            Change.MP => Loc.T("Text.ElementData.Effect.03"),
            Change.Attack => Loc.T("Text.ElementData.Effect.04"),
            Change.Defense => Loc.T("Text.ElementData.Effect.05"),
            Change.Speed => Loc.T("Text.ElementData.Effect.06"),
            Change.Accuracy => Loc.T("Text.ElementData.Effect.07"),
            Change.Evasion => Loc.T("Text.ElementData.Effect.08"),
            Change.Regen => Loc.T("Text.ElementData.Effect.09"),
            Change.Ability => Stats.Label(Target),
            _ => Loc.Label(Element) + Loc.T("Text.ElementData.Effect.12")
        };
        string unit = Kind switch
        {
            Change.Regen or Change.Accuracy or Change.Evasion => "%",
            Change.Resist => Loc.T("Text.ElementData.Effect.13"),
            _ => ""
        };
        return $"{label} {Amount:+0;-0;0}{unit}";
    }
}

internal static partial class ElementData
{
    static void LoadMutations()
    {
        var mutations = XmlData.Root("Mutations.xml", "Mutations");
        mutations.Only();
        Dictionary<string, MutationDef> pool = [];
        foreach (var e in mutations.Elements())
        {
            if (e.Name != "Mutation" || e.HasElements) throw e.Error(Loc.Text("Runtime.MutationDef.LoadMutations.01"));
            e.Only("name", "stat", "amount", "slot", "element", "target");
            Change stat = e.Choice<Change>("stat");
            Stat target = stat == Change.Ability ? e.Choice<Stat>("target") : default;
            if (stat != Change.Ability && e.Attribute("target") != null)
                throw e.Error(Loc.Text("Runtime.MutationDef.LoadMutations.02"));
            int slot = Optional(e, "slot", 0, 5, -1);
            if (slot >= 0 && stat != Change.HP) throw e.Error(Loc.Text("Runtime.MutationDef.LoadMutations.03"));
            string element = stat == Change.Resist ? e.Required("element") : "";
            if (stat == Change.Resist && !Names.Contains(element) || stat != Change.Resist && e.Attribute("element") != null)
                throw e.Error(Loc.Text("Runtime.MutationDef.LoadMutations.04"));
            string name = e.Required("name");
            int amount = e.Number("amount", -100, 100);
            if (amount == 0 || !pool.TryAdd(name, new(name, stat, amount, slot, element, target)))
                throw e.Error(Loc.T("Runtime.MutationDef.LoadMutations.05", name));
        }
        if (pool.Count == 0) throw mutations.Error(Loc.Text("Runtime.MutationDef.LoadMutations.06"));
        Mutations = pool;
    }
}
