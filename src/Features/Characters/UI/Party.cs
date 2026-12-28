using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    string Profile(Actor a)
    {
        if (a != P) return CreatureProfile(a);
        return $"{a.Glyph}   {Loc.Label(a.Species)}   Lv {a.Level}   {JobName(a)}   {(a.Age != "" ? a.Age + Loc.T("UI.Commands.Profile.01") : "")}\n" +
            Sim.VitalStatus(a) + "\n" + FailureWarning(a) + $"{a.Description}\n{a.Background}\n\n" + CombatStats(a) +
            Loc.T("UI.Commands.Profile.02", a.Hunger, a.Mp, a.MaxMp, PartVitals(a)) +
            $"{Sim.Statuses(a, false)}\n{Sim.HealthSummary(a)}" +
            (a.Skills.Count == 0 ? "" : Loc.T("UI.Commands.Profile.03") + string.Join(Loc.T("UI.Commands.Profile.04"), a.Skills.Select(s => SpellKnowledge.Label(a, s)))) +
            (a.Traits.Count == 0 ? "" : Loc.T("UI.Commands.Profile.05") + Traits.Describe(a) + "\n" + string.Join("\n", Traits.Details(a, Settings.ShowTraitDetails))) +
            Family.Profile(a, g) + Detention.Profile(a);
    }
    void Party() => Open(Loc.T("UI.Commands.Party.01", g.Generation), new[] { P }.Concat(g.Actors.Where(a => a.Companion && a.Alive)).Select(a =>
        Perception.Hidden(g, a) ? new Row(Loc.T("UI.Commands.Party.02"), Profile(a), null, Dim) : new Row(a.DisplayName(g), Profile(a), a == P ? () => Pack() : () => { if (a.Distance(P) <= 1) Meet(a); else Atlas(a.X, a.Y, a.DisplayName(g)); }, a.Color)).Append(new Row(Loc.T("UI.Commands.Party.03"), AttributesOf(s => Stats.Value(P, s)), () => Abilities(0, Party), Gold))
        .Append(new Row(Loc.T("UI.Commands.Party.05"), Family.Profile(P, g), FamilyBook))
        .Append(new Row(Loc.T("UI.Commands.Party.06"), "", PrisonMenu, Gold)));
}
