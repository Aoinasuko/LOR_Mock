namespace Resanagia;

// Estimate possible side effects on the current positions. Never roll hit,
// resistance or trigger chances, or reveal the identity of unseen actors.
internal class EffectRisk(Game world)
{
    protected readonly Game game = world;
    protected readonly HashSet<Actor> exposed = [];
    protected readonly HashSet<string> causes = [];

    internal bool Threatens(Actor caster, Actor intended) => exposed.Contains(caster) || caster.Wits == Intellect.High &&
        exposed.Any(a => a != intended && (a == game.Player ? caster.Companion : a.Hostile == caster.Hostile));

    // A wand or scroll can be used before its owner knows the school. Inspect
    // the formula directly rather than registering a skill just for a preview.
    internal static int Bonus(Actor caster, Formula formula, Item? source)
    {
        if (!formula.Spell) return source?.Formula == null ? 0 : Discipline.Bonus(source);
        return source?.EffectivePower ?? Talents.SpellBonus(caster);
    }

    public void Direct(Actor target) => exposed.Add(target);

    public void Element(Actor target, string effect, int power = 1, int itemId = 0)
    {
        if (SharedEffects.Skill(effect, out var shared))
        {
            Shared(target, shared, power, SharedEffects.Seed(game, effect, itemId));
            return;
        }
        if (!ElementData.Attacks.TryGetValue(effect, out var attack)) return;
        if (attack.Cloud != "" && attack.Inhale.Length != 0)
        {
            causes.Add(attack.Cloud);
            foreach (var a in game.Actors.Prepend(game.Player))
                if (a.Alive && a.Distance(target) <= attack.Radius &&
                    Sim.Clear(game, target.X, target.Y, a.X, a.Y, target.Z)) exposed.Add(a);
        }
        if (attack.Touch.Any(rule => rule.Op == EffectOp.Conduct))
            foreach (var (a, _) in Sim.Conducted(game, target))
            {
                causes.Add(Loc.Text("Runtime.EffectRisk.Element.01"));
                exposed.Add(a);
            }
    }

    internal void Shared(Actor target, Essence effect, int power, int seed, string? element = null)
    {
        if (effect == Essence.Shutter)
        {
            causes.Add(Flora.Label(effect));
            foreach (var a in Auras.Adjacent(game, target)) exposed.Add(a);
            return;
        }
        if (!Discipline.Harmful(effect)) return;
        exposed.Add(target);
        if (effect == Essence.Miasma || SharedEffects.Behavior(effect) is Effect_Miasma)
        {
            if (effect != Essence.Miasma || string.IsNullOrEmpty(element)) element = SharedEffects.Of(effect).Element;
            if (MiasmaInfection.Infected(target, element) || StatusDefinitions.Miasma.Duration(power) < 2 ||
                StatusDefinitions.Miasma.SpreadRadius == 0 || power < StatusDefinitions.Miasma.SpreadDivisor) return;
            causes.Add(Flora.Label(effect));
            foreach (var ally in MiasmaInfection.Nearby(game, target, effect, element)) exposed.Add(ally);
            return;
        }
        if (effect is Essence.Fire or Essence.Frost or Essence.Shock)
            Element(target, Flora.Label(effect));
        if (effect == Essence.Conduct)
            foreach (var (a, _) in Sim.Conducted(game, target)) { causes.Add(Loc.Text("Runtime.EffectRisk.Shared.01")); exposed.Add(a); }
        if (effect == Essence.Chain)
        {
            HashSet<Actor> struck = [];
            Actor? next = target;
            for (int i = 0; i < 4 && next != null; i++)
            {
                var t = next;
                struck.Add(t);
                exposed.Add(t);
                Element(t, "lightning");
                next = game.Actors.Append(game.Player).Where(b => b.Alive && !struck.Contains(b) &&
                    b.Distance(t) <= 3 && Sim.Clear(game, t.X, t.Y, b.X, b.Y, t.Z)).MinBy(b => b.Distance(t));
            }
            causes.Add(Flora.Label(effect));
            return;
        }
        int radius = effect switch
        {
            Essence.Blast or Essence.Spill or Essence.Briar or Essence.Steam or Essence.Thunder or Essence.Aftershock => 1,
            Essence.EraseSpecies => 3,
            Essence.ShutterHex when target.BodyClock is { CurseCount: > 0 } => 3,
            Essence.Nova or Essence.Rime or Essence.Vortex or Essence.Scatter or Essence.Cinder =>
                Math.Clamp(1 + power / 5, 1, 4),
            _ => 0
        };
        if (radius == 0) return;
        causes.Add(effect == Essence.Blast ? Loc.Text("Runtime.EffectRisk.Shared.02") : Flora.Label(effect));
        string? race = effect == Essence.EraseSpecies && seed != 0 ? BodyEffects.Species(seed) : null;
        foreach (var a in game.Actors.Prepend(game.Player))
        {
            if (!a.Alive || a.Distance(target) > radius || race != null && a.Species != race) continue;
            exposed.Add(a);
            if (effect == Essence.Nova) Element(a, "lightning");
        }
    }

    public void Dose(Actor target, Formula formula, Encounter via, int bonus = 0, Actor? caster = null)
    {
        foreach (var d in formula.Effects)
        {
            if (d.Chance == 0) continue;
            if (via == Encounter.Swallow && !Exposure.Enters(game, target, d, via)) continue;
            if (via == Encounter.Arrow && d.When is Trigger.Stay or Trigger.Inhaled) continue;
            Shared(target, d.Effect, Math.Max(1, d.Power + bonus), d.Seed, d.Element);
            if (d.OnHit is not { } hit || HitSpells.Plan(game, d.Effect == Essence.Tick ? target : caster ?? game.Player, target, hit, d.Seed) is not { } plan) continue;
            foreach (var body in plan.Aim.Targets)
            {
                if (Tactics.Inverted(body, hit.Effect, hit.Element)) Direct(body);
                int strength = SpellShapes.Strength(plan.Spell.Form, hit.Power, body.Distance(plan.Aim.X, plan.Aim.Y));
                Shared(body, hit.Effect, strength, d.Seed, hit.Element);
            }
        }
    }
}
