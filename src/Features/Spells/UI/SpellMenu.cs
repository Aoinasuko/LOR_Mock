using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Spells() => Spells(0);
    void Spells(int selected)
    {
        var spellRows = P.Skills.Select((s, index) =>
        {
            int cost = Talents.Cost(P, s);
            int burden = Mana.VitalCost(g, P, cost);
            bool available = CanCast(s);
            string label = $"{SpellKnowledge.Label(P, s)}    {StockLabel(s)}";
            string detail = SpellSummary(s);
            void Select() => ConfirmCastCost(s, () => ChooseSpell(s, index), () => Spells(index));
            return new Row(label, detail, available ? Select : null, !available ? Dim : burden > 0 ? Coral : Sky,
                Section: Loc.T("Skills.Magic"), PageNames: SpellPageNames(), DetailName: SpellKnowledge.Label(P, s));
        });
        int firstSkill = Math.Max(1, P.Skills.Count);
        var spells = spellRows.DefaultIfEmpty(new Row(Loc.T("Skills.NoSpell"), Loc.T("Log.Commands.Spells.01"),
            null, Dim, Section: Loc.T("Skills.Magic"), Placeholder: true));
        var arts = g.Arts.Where(art => P.LearnedArts.Contains(art.Id)).ToArray();
        Open(Loc.T("UI.Commands.Spells.01", P.Mp, Sim.VitalStatus(P)),
            spells.Concat(arts.Select((art, i) => MartialRow(art, firstSkill + i))).Concat(ActiveSkills(firstSkill + arts.Length)),
            null, P.Skills.Count == 0 ? Math.Max(firstSkill, selected) : selected);
    }

    string CastPrice(int cost)
    {
        if (P.Silenced > 0) return Loc.T("UI.Commands.CastPrice.01");
        if (!Mana.CanPay(g, P, cost)) return Loc.T("UI.Commands.CastPrice.02", cost);
        int loss = Mana.VitalCost(g, P, cost);
        return $"{cost} MP" + (loss > 0 ? Loc.T("UI.Commands.CastPrice.03", loss) : "");
    }

    string CastWarning(int cost)
    {
        if (P.Silenced > 0) return Loc.T("UI.Commands.CastWarning.01", P.Silenced);
        if (!Mana.CanPay(g, P, cost)) return Loc.T("UI.Commands.CastWarning.02");
        int loss = Mana.VitalCost(g, P, cost);
        return Loc.T("UI.Commands.CastWarning.03", cost - P.Mp, loss) +
            (loss > P.VitalHp ? Loc.T("Wound.Overcast") : !P.HasTrait("Unyielding") && P.VitalHp - loss <= P.FaintHp ? Loc.T("UI.Commands.CastWarning.04") : "");
    }

    void ConfirmCastCost(string spell, Action cast, Action cancel)
    {
        if (!SpellStock.Check(g, P, spell)) { cancel(); return; }
        int cost = Talents.Cost(P, spell);
        if (!Mana.CanPay(g, P, cost)) { g.Log(CastWarning(cost)); cancel(); return; }
        if (Mana.VitalCost(g, P, cost) == 0) { cast(); return; }
        string info = $"{SpellKnowledge.Label(P, spell)}    {CastPrice(cost)}\n{Sim.VitalStatus(P)}\n\n{CastWarning(cost)}";
        if (SpellKnowledge.Unknown(P, spell)) info += Loc.T("UI.Commands.ConfirmCastCost.01");
        Confirm(Loc.T("UI.Commands.ConfirmCastCost.02"), info + Loc.T("UI.Commands.ConfirmCastCost.03"), cast, cancel);
    }

    void ChooseSpell(string s, int index)
    {
        void Back() => Spells(index);
        void Invoke() => Act(() => Society.Cast(g, s));
        bool unknown = SpellKnowledge.Unknown(P, s);
        string label = SpellKnowledge.Label(P, s);
        if (s == Recall.Spell) OpenRecall(null, Back);
        else if (Discipline.Spell(g, s) is { } formula) AimSpell(formula, null, Back);
        else if (s == "fireArrow" || Spellcraft.Attack(s))
        {
            const int range = 8;
            void CastAt(Actor a)
            {
                if (s == "fireArrow") Attack(a, true, Back);
                else CheckStrike(a, () => Act(() => Spellcraft.Cast(g, a, s)), Back, s, unknown);
            }
            if (g.LockedTarget is { } chosen)
            {
                if (chosen.Distance(P) > range) { CloseMenu(); g.Log(Loc.T("Target.SpellRange", range)); }
                else if (unknown && Mana.VitalCost(g, P, Talents.Cost(P, s)) == 0)
                    Confirm(label + Loc.T("UI.Commands.ChooseSpell.09"), TargetName(chosen) + "\n" +
                        Loc.T("UI.Commands.ChooseSpell.10", CastPrice(Talents.Cost(P, s))), () => CastAt(chosen), Back);
                else CastAt(chosen);
                return;
            }
            Open(label + (unknown ? Loc.T("UI.Commands.ChooseSpell.01") : Loc.T("UI.Commands.ChooseSpell.02")), Visible(range).Select(a =>
                new Row(TargetName(a), Loc.T("UI.Commands.ChooseSpell.03", range, CastPrice(Talents.Cost(P, s))) + (Illusion(a)?.Hint ?? Profile(a)),
                    () => CastAt(a), a.Hostile ? Coral : Paper)), Back);
        }
        else if (unknown && s is ("identify" or Wands.ChargeSpell))
        {
            var items = s == "identify" ? Appraisable() : P.Bag.Where(Wands.NeedsCharge);
            Open(label + Loc.T("UI.Commands.ChooseSpell.04"), items.Select(i =>
                CarriedItem(i, () => Act(() => s == "identify" ? Society.Identify(g, i, true) : Wands.Recharge(g, P, i)),
                    CastPrice(Talents.Cost(P, s)) + Loc.T("UI.Commands.ChooseSpell.06")))
                .DefaultIfEmpty(new Row(Loc.T("UI.Commands.ChooseSpell.07"), Loc.T("UI.Commands.ChooseSpell.08"), Back, Dim)), Back);
        }
        else if (unknown && Mana.VitalCost(g, P, Talents.Cost(P, s)) == 0)
            Confirm(label + Loc.T("UI.Commands.ChooseSpell.09"), Loc.T("UI.Commands.ChooseSpell.10", CastPrice(Talents.Cost(P, s))), Invoke, Back);
        else if (unknown) Invoke();
        else if (s == "identify") Identify(true, Back);
        else if (s == Wands.ChargeSpell) ChargeMenu(Back);
        else if (s == "heal") Healing(Invoke, Back);
        else Invoke();
    }
}
