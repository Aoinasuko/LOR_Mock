namespace Resanagia;

public static partial class Society
{
    static readonly string NoScrollTarget = Loc.T("Text.SocietyEquipment.NoScrollTarget.01");

    static bool Invoke(Game g, string effect, int power, bool fromScroll = false)
    {
        Actor p = g.Player;
        int strength = SpellAmplification.Strength(p, effect, fromScroll ? power : Talents.Power(p, power), fromScroll);
        if (!fromScroll && effect is "heal" or "ward" or "light" && !Talents.AimSpell(g, p, effect)) return true;
        switch (effect)
        {
            case "fireArrow":
                var target = g.PreferredEnemy(8);
                return target != null ? Sim.Magic(g, target, strength, true) : Fail(g, Loc.T("Log.SocietyEquipment.Invoke.02"));
            case "heal":
                Sim.Heal(g, p, strength);
                CombatVisuals.Spell(g, p, p, effect);
                g.Log(Loc.T("Log.SocietyEquipment.Invoke.03"), LogTone.Recovery);
                return true;
            case "ward":
                Sim.Ward(p, strength);
                CombatVisuals.Spell(g, p, p, effect);
                g.Log(Loc.T("Log.SocietyEquipment.Invoke.04"));
                return true;
            case "light":
                p.Torch += strength;
                CombatVisuals.Spell(g, p, p, effect);
                g.Log(Loc.T("Log.SocietyEquipment.Invoke.05"));
                return true;
            default: return false;
        }
    }

    public static bool Cast(Game g, string skill)
    {
        Actor p = g.Player;
        if (!p.Alive || p.Unconscious) return false;
        if (!p.Skills.Contains(skill)) return Fail(g, Loc.T("Log.SocietyEquipment.Cast.01"));
        if (!SpellStock.Check(g, p, skill)) return false;
        if (skill == Recall.Spell) return Fail(g, Loc.T("Recall.Select"));
        if (skill == Wands.ChargeSpell)
            return p.Bag.Find(Wands.NeedsCharge) is { } wand ? Wands.Recharge(g, p, wand) : Fail(g, Loc.T("Log.SocietyEquipment.Cast.02"));
        if (Discipline.Spell(g, skill) is { } spell)
            return Arcana.Cast(g, p, Arcana.Nearest(g, spell), spell);
        int cost = Talents.Cost(p, skill);
        if (!Mana.CanPay(g, p, cost)) return Fail(g, Loc.T("Log.SocietyEquipment.Cast.03", cost));
        if (Spellcraft.Attack(skill))
        {
            var target = g.PreferredEnemy(8);
            return Spellcraft.Cast(g, target, skill);
        }
        if (!Invoke(g, skill, p.SpellRanks.GetValueOrDefault(skill, 1))) return false;
        return Mana.Pay(g, p, skill, cost);
    }
}
