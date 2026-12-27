using System.Xml.Linq;

namespace Resanagia;

// Attached to one dose, not to the formula as a whole. A follow-up has no slot for another trigger.
public sealed record HitSpell(string Profile, Essence Effect, int Power, string Element, string Wound = "");

internal static partial class HitSpells
{
    internal static int Chance { get; set; }

    internal static Shape Form(HitSpell hit) => SpellShapes.Get(hit.Profile).Form;

    internal static HitSpell? Read(XElement row)
    {
        if (!row.Attributes().Any(a => a.Name.LocalName.StartsWith("onHit", StringComparison.Ordinal))) return null;
        var profile = SpellShapes.Find(row, row.Required("onHitShape"), true);
        var effect = row.Choice<Essence>("onHitEffect");
        string element = row.IfPresent("onHitElement") ?? SharedEffects.Of(effect).Element;
        string wound = row.IfPresent("onHitWound") ?? "";
        if (effect == Essence.Tick)
            throw row.Error(Loc.Text("Runtime.HitSpells.Read.01"));
        if ((string?)row.Attribute("effect") == nameof(Essence.Tick) && profile.Form != Shape.Self)
            throw row.Error(Loc.Text("Runtime.HitSpells.Read.02"));
        if (wound.Length > 0 && effect != Essence.Damage)
            throw row.Error(Loc.Text("Runtime.HitSpells.Read.03"));
        return new(profile.Id, effect, row.Number("onHitPower", 1, 35), element, wound);
    }

    internal static Formula Roll(Game g, Formula f)
    {
        if (f.Effects.Any(d => d.Effect == Essence.Tick && d.OnHit == null))
            return f with { Effects = SharedEffects.Stamp(g, f.Id, f.Effects) };
        if (!f.Spell || Chance == 0 || f.Id.StartsWith("fixed-", StringComparison.Ordinal) ||
            f.Effects.Length == 0 || f.Effects.Any(d => d.OnHit != null)) return f;
        var rng = ModApi.RandomFor(g, "hit-spell:" + f.Id, f.Year, 0);
        if (rng.Next(100) >= Chance) return f;

        // A friendly spell never launches an attack at the recipient. An offensive spell
        // may instead benefit its caster, as with life drain.
        var candidates = SharedEffects.Pool.Where(e => e != Essence.Tick && SharedEffects.Allows(e, EffectSource.Spell) &&
            (f.Offensive || !Discipline.Harmful(e)) && !f.Effects.Any(d => d.Effect == e)).ToArray();
        if (candidates.Length == 0) return f;
        var effect = SharedEffects.Pick(rng, candidates, EffectSource.Spell);
        var elements = SharedEffects.Of(effect).Elements;
        string element = elements[rng.Next(elements.Length)];
        bool hostile = Discipline.Harmful(effect);
        var follow = f with { Offensive = hostile };
        int reach = f.Form == Shape.Ring ? f.Radius : f.Range;
        var shapes = Discipline.SpellForms.Where(p => p.Chance(follow) > 0 && (hostile
            ? p.MaxRange >= reach && p.Form is Shape.Touch or Shape.Projectile or Shape.Gaze or Shape.Beam or Shape.Breath or Shape.Ball
            : p.Form == Shape.Self)).ToArray();
        if (shapes.Length == 0) return f;
        int shapeRoll = rng.Next(shapes.Sum(p => p.Weight));
        string profile = shapes.First(p => (shapeRoll -= p.Weight) < 0).Id;
        int i = rng.Next(f.Effects.Length);
        var doses = f.Effects.ToArray();
        int power = Math.Clamp(doses[i].Power + rng.Next(-2, 3), 1, 35);
        string wound = effect == Essence.Damage ? WoundDefinitions.ForElement(element, doses[i].Seed) : "";
        doses[i] = doses[i] with { OnHit = new(profile, effect, power, element, wound) };
        return f with { Effects = doses };
    }

    // Use the same line of fire and blast radius when estimating danger and resolving a hit.
    internal static (Formula Spell, Arcana.Aim Aim)? Plan(Game g, Actor caster, Actor victim, HitSpell hit, int seed)
    {
        if (!caster.Alive || g.ReactionDepth >= 6) return null;
        var profile = SpellShapes.Get(hit.Profile);
        var shape = profile.Form;
        bool offensive = Discipline.Harmful(hit.Effect);
        Actor target = shape is Shape.Self or Shape.Ring ? caster : victim;
        if (!target.Alive || caster.Z != target.Z) return null;
        var dose = new Dose(hit.Effect, hit.Power, 100, shape == Shape.Mist ? Delivery.Mist : Delivery.Wave)
        {
            Element = hit.Element, Wound = hit.Wound, Seed = seed
        };
        string name = Name(hit);
        var spell = new Formula("on-hit-" + seed, name, 0, 0, "", "", [dose], "", true, offensive,
            0, profile.MaxRange, profile.MinRadius, shape, shape == Shape.Trap ? profile.MinTurns : 0) { Profile = profile.Id };
        var aim = Arcana.Trace(g, caster, spell, target.X, target.Y);
        return aim.Error.Length != 0 ? null : (spell, aim);
    }

    internal static void Fire(Game g, Actor caster, Actor victim, HitSpell hit, int seed)
    {
        if (Plan(g, caster, victim, hit, seed) is not { } plan) return;
        CombatVisuals.Cast(g, caster, plan.Spell, plan.Aim);
        Arcana.Resolve(g, caster, plan.Spell, plan.Aim, 0, Sim.Witnessed(g, caster, plan.Aim.Targets.FirstOrDefault() ?? caster));
    }
}
