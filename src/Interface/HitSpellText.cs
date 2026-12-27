namespace Resanagia;

internal static partial class HitSpells
{
    static string EffectLabel(Essence effect) =>
        Loc.Xml("Effects", SharedEffects.Key(effect), "name", Flora.Label(effect));

    internal static string Name(HitSpell hit)
    {
        var form = Form(hit);
        string shape = Loc.Language == "Japanese" ? SpellShapes.Title(form) : Loc.T("ArcPage.Shape." + form);
        return Loc.T("HitSpell.Name", EffectLabel(hit.Effect), shape);
    }

    internal static string Describe(Dose dose) =>
        dose.OnHit is { } hit ? Describe(dose.Effect, dose.Effect == Essence.Tick
            ? hit with { Power = Math.Clamp(dose.Power, 1, 35) } : hit) : "";

    internal static string Describe(Essence trigger, HitSpell hit)
    {
        string element = hit.Element.Length == 0 ? SharedEffects.Of(hit.Effect).Element : hit.Element;
        return Loc.T(trigger == Essence.Tick ? "Delay.Trigger" : "HitSpell.Trigger", EffectLabel(trigger), Name(hit),
            Loc.Xml("Elements", element, "name", element), SpellShapes.Strength(Form(hit), hit.Power));
    }
}
