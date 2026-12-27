namespace Resanagia;

public static partial class Sim
{
    internal static bool PrayerHeal(Game g, Actor a)
    {
        if (!a.Alive) return false;
        a.Toxins = a.LatentToxins = null;
        a.Onset = a.NervePoison = a.Paralysis = a.Stone = 0;
        a.Burning = a.BurnSlot = 0;
        a.IgnitedBy = null;
        a.Dizziness = a.Confusion = a.Silenced = a.Hallucination = 0;
        StatusDefinitions.Blind.Clear(g, a);
        StatusDefinitions.Wet.Clear(g, a);
        if (a.TimedStatuses != null)
            foreach (string id in a.TimedStatuses.Keys.ToArray()) StatusDefinitions.Of(id).Clear(g, a);
        a.Drowsy = a.Sleep = 0;
        if (a.CharmTurns > 0 || a.CharmerId != null) ReleaseCharm(g, a);
        // Equipment curses and the penalty for changing faith are separate.
        if (a.BodyClock != null) a.BodyClock.Delayed = null;
        BodyEffects.ClearCurses(g, a, restoreFlight: true);
        ExtraEffects.ClearHarmful(a);

        // Removing every wound (including bleeding and frostbite) leaves a
        // simple HP deficit, which Treat can still heal normally afterwards.
        a.CareSlot = -1;
        a.CareWound = null;
        a.Wounds.Clear();
        a.OpenStumps = 0;
        a.StumpSource = null;
        a.BleedReserve = a.PainOffset = 0;
        a.OrganSource = null;
        int percent = g.Roll(30, 51);
        int Recovery(int max) => Math.Max(1, (int)((long)max * percent / 100));
        for (int i = 0; i < a.Hp.Length; ++i)
        {
            // Fitted prostheses count as present. Regrow every absent part
            // at one HP before applying the same recovery as intact parts.
            if (AnatomyRules.Missing(a, i))
            {
                a.Hp[i] = 1;
                a.Prostheses &= ~(1UL << i);
                PartRules.Changed(g, a, i, PartChange.Regrown);
            }
            if (a.Hp[i] < a.MaxHp[i]) Treat(a, i, Recovery(a.MaxHp[i]), false);
        }
        if (a.HasVitality)
        {
            RestoreVitality(a, Recovery(a.MaxVitalHp));
            if (a.Unconscious) RestoreVitality(a, a.WakeHp - a.VitalHp);
        }
        return true;
    }
}
