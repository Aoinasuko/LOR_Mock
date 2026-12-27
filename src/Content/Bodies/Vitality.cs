namespace Resanagia;

public partial class Actor
{
    // Deficits survive equipment changes. HP rates are already included in both maxima.
    public bool HasVitality = true, Unconscious;
    public int VitalLoss;
    public int MaxVitalHp => HasVitality ? MaxHp[0] + MaxHp[1] : 0;
    public int VitalHp => HasVitality ? MaxVitalHp - VitalLoss : 0;
    public int FaintHp => MaxVitalHp / 5;
    public int WakeHp => (3 * MaxVitalHp + 9) / 10;
}

public static partial class Sim
{
    public static string VitalStatus(Actor a) => !a.HasVitality ? Loc.T("Text.Vitality.VitalStatus.01") :
        Loc.T("Text.Vitality.VitalStatus.02", a.VitalHp, a.MaxVitalHp) + (a.Unconscious ? Loc.T("Text.Vitality.VitalStatus.03", a.WakeHp) : "");

    internal static void SyncVitality(Actor a)
    {
        a.Unconscious = a.HasVitality && a.Alive && a.VitalHp >= 0 &&
            (a.VitalHp <= a.FaintHp || a.Unconscious && a.VitalHp < a.WakeHp);
        if (a.Unconscious && !AnatomyRules.Failing(a) && !a.WindSpent && a.HasTrait("SecondWind"))
        {
            a.WindSpent = true;
            a.VitalLoss = a.MaxVitalHp / 2;
            a.Unconscious = false;
        }
        if (a.Unconscious) a.Sleep = 0;
    }

    internal static void KillByVitality(Game g, Actor? source, Actor target, string cause)
    {
        if (!target.Alive) return;
        if (target.HasVitality) target.VitalLoss = target.MaxVitalHp + 1;
        Die(g, source, target, Witnessed(g, source, target));
    }

    internal static void KnockOut(Actor a, int depth = 0)
    {
        if (!a.Alive || !a.HasVitality) return;
        a.VitalLoss = Math.Max(a.VitalLoss, a.MaxVitalHp - Math.Max(0, a.FaintHp - depth));
        SyncVitality(a);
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
