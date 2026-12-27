namespace Resanagia;

public partial class Game
{
    internal int ReactionDepth;
}

public static partial class Sim
{
    // Elemental attacks can modify the wound made by their original hit.
    // A standalone dose instead makes the corresponding wound directly.
    internal static void LegacyEffect(Game g, Actor a, Essence effect, int power, Actor? source, bool magic, int? contact = null)
    {
        var def = SharedEffects.Of(effect);
        void Hit(int slot, string wound) => Harm(g, source, a, slot, power, def.Name, wound: wound, impact: effect != Essence.Choke);
        switch (effect)
        {
            case Essence.Choke: Hit(contact ?? 1, "Burn"); return;
            case Essence.Frostbite: Hit(contact ?? 1, "Frost"); return;
            case Essence.HolyBurn: Hit(contact ?? 1, "Burn"); return;
            case Essence.Cut: Hit(contact ?? 1, "Cut"); return;
            case Essence.SoulBurn: Hit(contact ?? HitLocation(g, a), "Soul"); return;
            case Essence.Quake:
                ExposeGear(g, a, Hazard.Impact, power * 3);
                Hit(4, "Bruise"); Hit(5, "Bruise");
                return;
            case Essence.Vampire:
                Hit(contact ?? 1, "Puncture");
                if (source is { Alive: true } && source != a) Heal(source, 2);
                return;
            case Essence.Conduct: Conduct(g, source, a, power, magic); return;
            case Essence.Douse: Extinguish(g, a); return;
        }
        var op = Enum.Parse<EffectOp>(effect.ToString());
        var rule = new EffectRule(op, 100, power, 0, false);
        if (op is EffectOp.Scorch or EffectOp.Acid or EffectOp.Shatter or EffectOp.BurnPaper or EffectOp.Soak or EffectOp.Taint)
            AffectItems(g, a, ElementData.Attacks[def.Element], rule, contact ?? 1, magic);
        else Ail(g, source, a, contact ?? 1, rule, def.Name);
    }
}
