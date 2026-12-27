namespace Resanagia;

public partial class Game
{
    internal bool Reflecting;
    internal Shape? ActiveSpellShape;
    internal int TraitDepth;
}

internal static partial class Traits
{
    // The payload can trigger another formula. Restore the enclosing shape on exit.
    internal readonly struct Casting : IDisposable
    {
        readonly Game game;
        readonly Shape? previous;

        internal Casting(Game g, Formula formula) : this(g, formula.Spell ? formula.Form : Shape.Normal) { }

        internal Casting(Game g, Shape shape)
        {
            game = g;
            previous = game.ActiveSpellShape;
            g.ActiveSpellShape = shape;
        }

        public void Dispose() => game.ActiveSpellShape = previous;
    }

    internal static bool Reflects(Actor target, Shape? shape) =>
        shape is Shape.Projectile or Shape.Beam or Shape.Touch && target.HasTrait("Reflect");

    // A reflected spell keeps the original power, payload and trigger. The
    // reflected hit can be resisted, but cannot bounce back a second time.
    public static bool Intercept(Game g, Actor? caster, Actor target, Action reverse)
    {
        if (g.Reflecting || caster is not { Alive: true } || target == caster || !Reflects(target, g.ActiveSpellShape))
            return false;
        CreatureLore.Engage(g, caster, target);
        if (Sim.Witnessed(g, caster, target))
            g.Log(Loc.T("Log.TraitActions.Intercept.01", target.DisplayName(g)));
        g.Reflecting = true;
        try { reverse(); }
        finally { g.Reflecting = false; }
        return true;
    }

    public static void Trigger(Game g, Actor owner, TraitKind kind, Actor recipient, bool contact = true)
    {
        if (owner.Traits.Count == 0 || !recipient.Alive || g.TraitDepth >= 6) return;
        g.TraitDepth++;
        try
        {
            foreach (var id in owner.Traits)
            {
                var p = Of(id);
                if (p.Behavior is { } handler && ModHooks.Enabled(handler))
                {
                    try { handler.OnTrigger(g, owner, kind, recipient); }
                    catch (Exception ex) { ModHooks.Failed(g, handler, ex); }
                    if (!recipient.Alive || kind != TraitKind.Death && !owner.Alive) break;
                }
                if (contact && kind == TraitKind.Retaliate)
                {
                    if (p.Kind == TraitKind.Counter)
                    {
                        int slot = Sim.HitLocation(g, recipient);
                        if (Sim.Witnessed(g, owner, recipient))
                            g.Log(Loc.T("Log.TraitActions.Trigger.01", owner.DisplayName(g), p.Name));
                        Sim.WoundHit(g, owner, recipient, slot, p.Amount, p.Target,
                            WoundDefinitions.ForElement(p.Target, slot), p.Name);
                    }
                    if (id == "TouchRef_Paralysis")
                        Flora.Apply(g, recipient, Essence.Paralysis, 3, owner);
                    if (!recipient.Alive) break;
                }
                if (p.Kind != kind || p.Effect is not { } effect) continue;
                if (kind == TraitKind.Pulse && (g.Turn + owner.Id) % p.Interval != 0) continue;
                if (p.Proc < 100 && !Sim.Applies(g, p.Proc, 0)) continue;
                if (kind != TraitKind.Pulse && Sim.Witnessed(g, owner, recipient))
                    g.Log(Loc.T("Log.TraitActions.Trigger.01", owner.DisplayName(g), p.Name));
                Flora.Apply(g, recipient, effect, p.Amount, owner, false, SharedEffects.Seed(g, "trait/" + id, owner.Id));
                if (!recipient.Alive || kind != TraitKind.Death && !owner.Alive) break;
            }
        }
        finally { g.TraitDepth--; }
    }

    public static void Tick(Game g, Actor a)
    {
        if (!a.Alive || a.Traits.Count == 0) return;
        foreach (string id in a.Traits)
        {
            if (Of(id).Behavior is not { } handler || !ModHooks.Enabled(handler)) continue;
            try { handler.OnTick(g, a); }
            catch (Exception ex) { ModHooks.Failed(g, handler, ex); }
            if (!a.Alive) return;
        }
        if (a.HasTrait("Regeneration")) Sim.RegenerateTrait(g, a);
        Trigger(g, a, TraitKind.Pulse, a);
    }

    internal static bool RollCombat(Game g, Actor attacker, TraitKind kind)
    {
        int chance = Bonus(attacker, kind, "");
        return chance > 0 && Sim.EffectRoll(g, 100) < chance;
    }
}
