namespace Resanagia;

// Keep a species' restrictions separate from the victim's defenses. A spell
// disallowed here never spends a turn, mana, a charge or an item.
internal static class FatalActions
{
    internal static bool Restricted(Actor user, bool learned = false) =>
        user.Role == Role.Monster && !(learned && (user.IsBoss || user.IsPackLeader)) &&
        CreatureDefinitions.Find(user.Species)?.AvoidFatal == true;

    internal static bool Fatal(Essence id) => SharedEffects.Of(id).Fatal;

    internal static bool Contains(Formula formula)
    {
        foreach (var dose in formula.Effects)
            if (dose.Chance > 0 && (Fatal(dose.Effect) || dose.Content is { } inner && Fatal(inner)))
                return true;
        return false;
    }

    // Skills may be shared effects, named techniques, or attribute attacks
    // with separate contact and inhalation effects.
    internal static bool Contains(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        var rule = EnemySkills.Get(name);
        if (rule.Effect is { } effect && Fatal(effect)) return true;
        if (SharedEffects.Traditional(name) is { } id && Fatal(id)) return true;
        string attack = rule.Attack ?? (name == "火矢" ? "火炎" : name);
        return ElementData.Attacks.ContainsKey(attack) && SharedEffects.AttackEffects(attack).Any(Fatal);
    }

    internal static bool ForbiddenSkill(Actor user, string name)
    {
        if (!Restricted(user) || !Contains(name)) return false;
        // A boss may learn extra spells outside the species' innate list.
        if (!user.IsBoss && !user.IsPackLeader) return true;
        var species = CreatureDefinitions.Find(user.Species)!;
        return species.Skill == name || species.Abilities.Contains(name);
    }

    internal static bool Contains(MartialArt art) => Contains(art.OnUse) ||
        art.Chance > 0 && Contains(art.OnHit);

    internal static bool Forbidden(Actor user, Formula formula, bool learned) =>
        Restricted(user, learned) && Contains(formula);

    internal static bool Forbidden(Actor user, Item item) => Restricted(user) &&
        (item.Formula is { } f ? Contains(f) : Contains(item.Effect));
}
