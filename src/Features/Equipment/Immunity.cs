namespace Resanagia;

public static partial class Society
{
    public static bool Immune(Actor a, string target)
    {
        if (Unarmed(a)) return false;
        foreach (var item in Equipped(a))
        {
            if (item.Durability <= 0) continue;
            foreach (var effect in item.GearEffects)
                if (effect.Kind == AffixKind.Immunity && effect.Target == target && effect.Value > 0)
                    return true;
        }
        return false;
    }

    // Block new ailments, not direct elemental damage or ordinary rest.
    internal static bool Immune(Actor a, Essence effect) => effect switch
    {
        Essence.Poison or Essence.SlowPoison or Essence.ToxicBloom => a.HasTrait("PoisonDef") || Immune(a, "Poison"),
        Essence.Sleep or Essence.Drowsy => a.HasTrait("SleepDef") || a.HasTrait("IsUndead") || Immune(a, "Sleep"),
        Essence.Paralysis or Essence.Stun or Essence.Panic => a.HasTrait("ParalysisDef") || Immune(a, "Paralysis"),
        Essence.Stone or Essence.Petrify => a.HasTrait("StoneDef") || Immune(a, "Petrification"),
        Essence.Hallucination => a.HasTrait("HallucinationDef") || Immune(a, "Hallucination"),
        Essence.Blind => a.HasTrait("BlindDef") || Immune(a, "Blind"),
        _ => false
    };
}
