namespace Resanagia;

internal static partial class Flora
{
    public static string Label(Essence effect) => SharedEffects.Of(effect).Name;

    static string Timed(StatusDefinition status, int power) => Loc.T("Text.PlantEffects.Amount.04", status.Label, status.Duration(power));

    public static string Amount(Essence effect, int power) => effect switch
    {
        Essence.Light => Loc.T("Text.PlantEffects.Amount.01", power * 12),
        Essence.Ward => Loc.T("Text.PlantEffects.Amount.02", power * 4),
        Essence.Sleep => Timed(StatusDefinitions.Sleep, power),
        Essence.Paralysis => Timed(StatusDefinitions.Paralysis, power),
        Essence.Stone => Timed(StatusDefinitions.Petrification, power),
        Essence.Hallucination => Timed(StatusDefinitions.Hallucination, power),
        Essence.Poison => $"{StatusDefinitions.Poison.Label} +{StatusDefinitions.Poison.Duration(power)}",
        Essence.Drowsy => Loc.T("Text.PlantEffects.Amount.05", power * 2),
        Essence.Ignite => Loc.T("Text.PlantEffects.Amount.06", power),
        Essence.Blast => Loc.T("Text.PlantEffects.Amount.07", power),
        Essence.Damage => $"{Label(effect)} {power}  {CommonEffects.DamageText(power)}",
        Essence.Mutation => Label(effect),
        Essence.Enhance => Loc.T("Infusion.Effect", Enhancement.Max),
        Essence.Antidote => Loc.T("Text.PlantEffects.Amount.08", power),
        Essence.Pain => Loc.T("Text.PlantEffects.Amount.09", power),
        Essence.Fire or Essence.Frost or Essence.Shock => $"{Label(effect)} {power}",
        >= Essence.Air => $"{Label(effect)} {power}（{SharedEffects.Of(effect).Description}）",
        _ => $"{Label(effect)} +{power}"
    };

    public static void Apply(Game g, Actor a, Essence effect, int power, Actor? source = null, bool magic = false, int seed = 0, bool announce = true, int? contactSlot = null,
        string? element = null, string? wound = null, bool internalHit = false, bool reflectable = true, Item? appraisal = null) =>
        TryApply(g, a, effect, power, source, magic, seed, announce, contactSlot, element, wound, internalHit, reflectable, appraisal);

    internal static bool TryApply(Game g, Actor a, Essence effect, int power, Actor? source = null, bool magic = false, int seed = 0, bool announce = true, int? contactSlot = null,
        string? element = null, string? wound = null, bool internalHit = false, bool reflectable = true, Item? appraisal = null, HitSpell? followUp = null)
    {
        if (!a.Alive || power <= 0 || g.ReactionDepth >= 6) return false;
        if (a is TrainingTarget)
        {
            if (effect is not (Essence.Damage or Essence.Sword)) return false;
            announce = false;
        }
        using var impact = new ItemGuard.Impact(g);
        // A movement can cross a puddle, and a shock can create another
        // discharge. Bound these secondary effects without losing the source.
        g.ReactionDepth++;
        try
        {
            return ApplyCore(g, a, effect, power, source, magic,
                seed == 0 ? SharedEffects.Seed(g, SharedEffects.Key(effect)) : seed, announce, contactSlot, element, wound, internalHit, reflectable, appraisal, followUp);
        }
        finally { g.ReactionDepth--; }
    }

    static bool ApplyCore(Game g, Actor a, Essence effect, int power, Actor? source, bool magic, int seed, bool announce = true, int? contactSlot = null,
        string? element = null, string? wound = null, bool internalHit = false, bool reflectable = true, Item? appraisal = null, HitSpell? followUp = null)
    {
        if (magic && reflectable && source != null && a.Traits.Count > 0 &&
            Traits.Intercept(g, source, a, () => ApplyCore(g, source, effect, power, a, true, seed,
                announce, null, element, wound, internalHit, false, followUp: followUp))) return false;
        if (effect is Essence.Ignite or Essence.Scorch or Essence.BurnPaper)
            Sim.Ignite(g, a.X, a.Y, a.Z, source, [new Dose(effect, power, 100) { Element = "fire", Seed = seed }], magic);
        if (Traits.Blocks(a, effect) || effect == Essence.Charm && Effect_Charm.Immune(a)) return false;
        if (ModHooks.Active)
        {
            ModHooks.Effect(g, source, a, effect, ref power);
            if (power <= 0 || !a.Alive) return false;
        }
        var behavior = SharedEffects.Behavior(effect);
        if (Auras.Curse(effect) && Auras.Repelled(a, power)) return false;
        if (behavior == null && CommonEffects.Handles(effect))
        {
            bool landed = CommonEffects.Apply(g, a, effect, power, source, magic, seed, contactSlot, element, wound, internalHit, announce, appraisal, followUp);
            if (a.Alive) Sim.OrganDeath(g, a, source);
            if (a.Role == Role.Guard && Sim.Immobilized(a)) Justice.ResolveRaids(g);
            return landed;
        }
        if (behavior == null) switch (effect)
        {
            case >= Essence.Mana and <= Essence.Food or >= Essence.Air and <= Essence.Shelter:
                Wonders.ApplyBlessing(g, a, effect, effect switch { Essence.Light => power * 12, Essence.Ward => power * 4, _ => power }, source: source, contactSlot: contactSlot);
                if (a == g.Player || a.Companion)
                {
                    string who = a == g.Player ? Loc.T("Log.PlantEffects.ApplyCore.01") : a.DisplayName(g);
                    g.Log(Loc.T("Battle.Blessing", who, Loc.Label(Label(effect))), LogTone.Recovery);
                }
                return true;
            case Essence.Blast:
                Sim.Blast(g, a, power, source, magic);
                return true;
            case Essence.Fire or Essence.Frost or Essence.Shock:
                Sim.ElementHit(g, source, a, contactSlot ?? 1, power, SharedEffects.Of(effect).Element, Label(effect), magic);
                return true;
            case Essence.Drowsy or Essence.Mutation or Essence.Ignite:
                Sim.PlantHazard(g, a, effect, power, source, magic, Label(effect), contactSlot ?? 1);
                return true;
        }

        var def = SharedEffects.Of(effect);
        if (def.Harmful)
        {
            if (string.IsNullOrEmpty(element)) element = def.Element;
            CreatureLore.Engage(g, source, a);
            if (source == g.Player && a != source && !a.Hostile && !a.Companion) Sim.Provoke(g, a);
            if (!def.IgnoresResistance)
            {
                int ward = Sim.Resistance(a, contactSlot ?? 1, element);
                int spell = magic && element != "magic" ? Sim.Resistance(a, contactSlot ?? 1, "magic") : 0;
                if (!Sim.Applies(g, 100, ward, spell)) return false;
                // Miasma checks for infection here. Its damage uses current wards on each turn.
                if (effect != Essence.DeathClock && behavior is not Effect_Miasma)
                    power = Sim.Scale(Sim.Scale(power, ward), spell);
                if (power <= 0) return false;
            }
            if (effect == Essence.Charm && !Effect_Charm.CanTame(g, a, source, power)) return false;
        }
        if (announce && behavior == null && Sim.Witnessed(g, source, a)) g.Log(Loc.T("Battle.Effect", a == g.Player ? Loc.T("Log.PlantEffects.ApplyCore.01") : effect == Essence.Invisibility ? Loc.T("Log.PlantEffects.ApplyCore.03") : a.DisplayName(g), Loc.Label(def.Name)));
        if (behavior != null)
        {
            if (!ModHooks.Enabled(behavior)) return false;
            try { behavior.Apply(g, a, power, source, magic, seed); }
            catch (Exception ex) { ModHooks.Failed(g, behavior, ex); return false; }
            if (Sim.OrganDeath(g, a, source)) return true;
        }
        else if (effect >= Essence.Infrared) ExtraEffects.Apply(g, a, effect, power, source);
        else if (effect >= Essence.ShatterGear)
        {
            BodyEffects.Apply(g, a, effect, power, source, magic, seed);
            if (Sim.OrganDeath(g, a, source)) return true;
        }
        else if (effect >= Essence.Pillar) Sim.FieldEffect(g, a, effect, power, source, magic, seed);
        else Sim.LegacyEffect(g, a, effect, power, source, magic, contactSlot);
        if (a.Role == Role.Guard && Sim.Immobilized(a)) Justice.ResolveRaids(g);
        return true;
    }
}

public static partial class Sim
{
    // Capture the victims once. A blast is a pressure wave, not another
    // exposure. Corpses and items created by the hit cannot detonate again.
    internal static void Blast(Game g, Actor center, int power, Actor? source, bool magic)
    {
        if (g.Frames != null) CombatVisuals.Impact(g, center, "Explosion", (_, _) => true);
        var victims = g.Actors.Prepend(g.Player).Prepend(center)
            .Where(a => a.Alive && a.Distance(center) <= 1).Distinct().ToArray();
        if (victims.Any(v => Witnessed(g, source, v))) g.Log(Loc.T("Battle.Blast"), LogTone.Danger);
        foreach (var victim in victims)
        {
            CreatureLore.Engage(g, source, victim);
            int raw = victim == center ? power : (power + 1) / 2;
            int force = magic ? Scale(raw, Resistance(victim, 1, "magic")) : raw;
            if (source == g.Player && victim != source && !victim.Companion && !victim.Hostile)
                Provoke(g, victim);
            Harm(g, source, victim, 1, force, "Explosion", "physical", "Bruise");
        }
    }

    internal static void PlantHazard(Game g, Actor a, Essence effect, int power, Actor? source, bool magic, string name, int slot)
    {
        CreatureLore.Engage(g, source, a);
        string element = effect switch
        {
            Essence.Drowsy => "mental",
            Essence.Mutation => "chaos",
            Essence.Ignite => "fire",
            _ => throw new ArgumentOutOfRangeException(nameof(effect))
        };
        int ward = Resistance(a, slot, element), spell = magic ? Resistance(a, slot, "magic") : 0;
        int strength = Scale(Scale(power, ward), spell);
        if (!Applies(g, 100, ward, spell))
        {
            if (Ally(a)) g.Log(Loc.T("Log.PlantEffects.PlantHazard.01", Who(g, a), name));
            return;
        }
        switch (effect)
        {
            case Essence.Mutation: Mutate(g, a); return;
            case Essence.Drowsy: a.Drowsy = Math.Max(a.Drowsy, strength * 2); break;
            case Essence.Ignite:
                if (g.At(a.X, a.Y, a.Z) is { Aquatic: true } or { Terrain: Terrain.Water or Terrain.Oasis or Terrain.Sea }) return;
                a.Burning = Math.Max(a.Burning, strength);
                a.IgnitedBy = source?.Id;
                a.BurnSlot = slot;
                break;
            default: throw new ArgumentOutOfRangeException(nameof(effect));
        }
        if (a.Role == Role.Guard && Immobilized(a)) Justice.ResolveRaids(g);
        if (Witnessed(g, source, a)) Afflicted(g, a, effect == Essence.Drowsy ? "Drowsy" : "Burning");
    }
}
