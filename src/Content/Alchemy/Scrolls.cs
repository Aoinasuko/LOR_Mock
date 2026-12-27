namespace Resanagia;

internal static class Scrolls
{
    // Check the original research before preparing a copy for the reader.
    internal static bool CanBind(Formula spell) =>
        spell.Spell && spell.Form == Shape.Self && SharedEffects.Allows(spell, EffectSource.Scroll);

    internal static Formula Bind(Formula spell)
    {
        if (!spell.Id.StartsWith("fixed-", StringComparison.Ordinal) && !CanBind(spell))
            throw new InvalidOperationException(Loc.T("Runtime.Spellcraft.Inscribe.01", spell.Name));
        if (spell.Form == Shape.Self && spell.Profile == "self" &&
            spell.Range == 0 && spell.Radius == 0 && spell.Duration == 0 &&
            spell.Effects.All(d => d.When == Timing(d) && d.Method == Delivery.Wave &&
                d.OnHit is null or { Profile: "self" })) return spell;
        return spell with
        {
            Form = Shape.Self, Profile = "self", Range = 0, Radius = 0, Duration = 0,
            Effects = spell.Effects.Select(d => d with
            {
                Method = Delivery.Wave, When = Timing(d),
                OnHit = d.OnHit is { } hit ? hit with { Profile = "self" } : null
            }).ToArray()
        };
    }

    static Trigger Timing(Dose dose) => dose.Effect == Essence.Heal ? Trigger.Internal : Trigger.Contact;

    internal static bool HasDesign(string skill) =>
        ItemDefinitions.All.Values.Any(d => d.Kind == Kind.Scroll && d.Effect == skill);
}
