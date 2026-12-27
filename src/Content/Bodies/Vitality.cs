namespace Resanagia;

public partial class Actor
{
    // Deficits survive equipment changes. HP rates are already included in both maxima.
    public bool HasVitality = true, Unconscious;
    public int VitalLoss;
    public int VitalBase, VitalMaximum;
    public int MaxVitalHp => HasVitality ? Math.Max(1, (VitalMaximum > 0 ? VitalMaximum : MaxHp[0] + MaxHp[1]) + Society.Bonus(this, "Vitality")) : 0;
    public int VitalHp => HasVitality ? MaxVitalHp - VitalLoss : 0;
    internal static int FaintThreshold(int max) => max / 5;
    internal static int WakeThreshold(int max) => (3 * max + 9) / 10;
    public int FaintHp => FaintThreshold(MaxVitalHp);
    public int WakeHp => WakeThreshold(MaxVitalHp);
}

public static partial class Sim
{
    public static string VitalStatus(Actor a) => !a.HasVitality ? Loc.T("Text.Vitality.VitalStatus.01") :
        Loc.T("Text.Vitality.VitalStatus.02", a.VitalHp, a.MaxVitalHp) + (a.Unconscious ? Loc.T("Text.Vitality.VitalStatus.03", a.WakeHp) : "");

    internal static void SyncVitality(Actor a)
    {
        int max = a.MaxVitalHp, hp = max - a.VitalLoss;
        a.Unconscious = a.HasVitality && a.Alive && hp >= 0 && !a.HasTrait("Unyielding") &&
            (hp <= Actor.FaintThreshold(max) || a.Unconscious && hp < Actor.WakeThreshold(max));
        if (a.Unconscious) a.Sleep = 0;
    }

    internal static void KillByVitality(Game g, Actor? source, Actor target, string cause)
    {
        if (!target.Alive) return;
        if (target.HasVitality) target.VitalLoss = target.MaxVitalHp + 1;
        Die(g, source, target, Witnessed(g, source, target));
    }

    static void RestoreVitality(Actor a, int amount)
    {
        if (!a.HasVitality || a.VitalLoss == 0) return;
        a.VitalLoss = Math.Max(0, a.VitalLoss - amount);
        SyncVitality(a);
    }

    static void RecoverConsciousness(Game g, Actor a)
    {
        if (!a.Unconscious || AnatomyRules.Failing(a)) return;
        RestoreVitality(a, (a.MaxVitalHp + 19) / 20);
        if (!a.Unconscious && Witnessed(g, null, a))
            g.Log(Loc.T("Log.Vitality.RecoverConsciousness.01", Who(g, a)), LogTone.Recovery);
    }
}
