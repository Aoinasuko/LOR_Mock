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
        target.HasTrait("Reflect") && shape is null or Shape.Projectile or Shape.Gaze or Shape.Beam or Shape.Breath;

    // A reflected spell keeps the original power, payload and trigger. The
    // reflected hit can be resisted, but cannot bounce back a second time.
    public static bool Intercept(Game g, Actor? caster, Actor target, int power, Action reverse)
    {
        if (g.Reflecting || caster is not { Alive: true } || target == caster || target.Traits.Count == 0) return false;
        bool reflect = Reflects(target, g.ActiveSpellShape);
        if (!reflect && !target.HasTrait("Manavore")) return false;
        CreatureLore.Engage(g, caster, target);
        if (Sim.Witnessed(g, caster, target))
            g.Log(Loc.T("Log.TraitActions.Intercept.03", target.DisplayName(g), (reflect ? Loc.T("Log.TraitActions.Intercept.01") : Loc.T("Log.TraitActions.Intercept.02"))));
        if (!reflect) target.Mp = Math.Min(target.MaxMp, target.Mp + Math.Max(power, 1));
        else
        {
            g.Reflecting = true;
            try { reverse(); }
            finally { g.Reflecting = false; }
        }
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
                    if (id == "TouchRef_Poison")
                        Sim.WoundHit(g, owner, recipient, Sim.HitLocation(g, recipient), 3, "poison", "Acid", p.Name);
                    if (id == "TouchRef_Paralysis")
                        Flora.Apply(g, recipient, Essence.Paralysis, 3, owner);
                    if (!recipient.Alive) break;
                }
                if (p.Kind != kind || p.Effect is not { } effect) continue;
                if (id == "Gaze" && !Sim.GazeHits(g, owner, recipient)) continue;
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
        if (a.HasTrait("Photosynthesis") && a.Z == 0 && g.Minute is >= 360 and < 1080 && g.HungerTick)
            a.Hunger = Math.Min(100, a.Hunger + 2);
        if (a.HasTrait("VenomBlood") && a.Poison > 0)
        {
            Sim.Detox(a, 1);
            a.Mp = Math.Min(a.MaxMp, a.Mp + 1);
        }
        Trigger(g, a, TraitKind.Pulse, a);
    }

    public static void ModifyAttack(Game g, Actor a, Actor d, Item? weapon, bool arrow, bool blade, bool sleeping,
        int slot, ref int attack, ref int armor)
    {
        bool night = g.Minute is < 360 or >= 1080;
        static bool Fresh(Actor t) => t.Hp.AsSpan().SequenceEqual(t.MaxHp);
        foreach (var id in a.Traits)
        {
            switch (id)
            {
                case "Rage" when a.Hp[1] * 2 <= a.MaxHp[1]: attack += 4; break;
                case "Finisher" when d.Hp[0] * 10 <= 3 * d.MaxHp[0] || d.Hp[1] * 10 <= 3 * d.MaxHp[1]: attack += 4; break;
                case "Hunter" when d.Role == Role.Animal: attack += 5; break;
                case "NightFang" when night: attack += 3; break;
                case "Dayblade" when !night && a.Z == 0: attack += 3; break;
                case "Ambusher" when sleeping: attack += 6; break;
                case "Sniper" when arrow: attack += 4; break;
                case "Brawler" when weapon == null: attack += 3; break;
                case "Duellist" when !g.Actors.Append(g.Player).Any(t => t != a && t != d && t.Alive && t.Distance(a) <= 2): attack += 3; break;
                case "Pack" when g.Actors.Append(g.Player).Any(t => t != a && t != d && t.Alive && t.Species == a.Species && t.Hostile == a.Hostile && t.Distance(a) <= 1): attack += 4; break;
                case "GiantSlayer" when d.MaxHp[1] > a.MaxHp[1]: attack += 4; break;
                case "Skyhunter" when Sim.CanFly(d): attack += 5; break;
                case "Witchbane" when d.MaxMp > a.MaxMp: attack += 4; break;
                case "ToxicFang" when d.Poison > 0: attack += 4; break;
                case "BloodScent" when d.Wounds.Any(w => w.Bleeding): attack += 5; break;
                case "ArmorPierce": armor /= 2; break;
                case "ShieldBreak" when Gear.At(d, WearSlot.Shield) is { Durability: > 0 }: armor = Math.Max(0, armor - 6); break;
                case "Cleave" when blade && !arrow: attack += 3; break;
                case "Maul" when !blade && weapon != null: attack += 3; break;
                case "FirstStrike" when Fresh(d): attack += 4; break;
            }
        }
        foreach (var id in d.Traits)
            armor += id switch
            {
                "StoneSkin" => 2,
                "CrownGuard" when slot == 0 => 4,
                "HeartGuard" when slot == 1 => 4,
                "Brace" when slot is 2 or 3 => 4,
                "Greaves" when slot is 4 or 5 => 4,
                "ArrowGuard" when arrow => 5,
                "DuelGuard" when a.Distance(d) <= 1 => 3,
                "IronHide" when blade => 4,
                "Elastic" when !blade => 4,
                "DeepGuard" => Math.Clamp(-d.Z / 10, 0, 5),
                _ => 0
            };
        if (d.HasTrait("Aegis") && Fresh(d)) armor += Math.Max(0, attack - armor) / 2;
    }
}
