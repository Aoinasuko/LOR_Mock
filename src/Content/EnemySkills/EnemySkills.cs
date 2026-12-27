using System.Xml.Linq;

namespace Resanagia;

public abstract class EnemySkill_Behavior : DefinitionBehavior
{
    public virtual int Score(Game game, Actor caster, Actor target, int score) => score;
    public virtual bool CanCast(Game game, Actor caster, Actor target) => true;
    public virtual void Cast(Game game, Actor caster, Actor target, int power) { }
    public virtual void Interrupted(Game game, Actor caster) { }
}

public sealed record PendingSkill(string Id, int Target, int Remaining, int Z);

public partial class Actor
{
    public PendingSkill? ChargingSkill;
}

internal static partial class EnemySkills
{
    internal enum Pattern { Direct, Projectile, Ray, Cone, Burst, Gaze, Mist, Ring }

    internal sealed record Technique(string Id, int Range, int Cost, int Min, int Max, int Windup, bool Self,
        bool Hurt, bool Magic, int Score, int Power, string? Attack, Essence? Effect, EnemySkill_Behavior? Handler)
    {
        internal bool Breath { get; init; }
        internal int PowerMax { get; init; }
        internal Pattern Shape { get; init; }
        internal int Radius { get; init; }
        internal string Element { get; init; } = "";
        internal string? Wound { get; init; }
        internal HitSpell? OnHit { get; init; }
        internal int EffectPower { get; init; }
        internal int Chance { get; init; }
        internal string? WeaponSkill { get; init; }
        internal int WeaponHits { get; init; }
        internal string? ManualEquipment { get; init; }
        internal bool Custom => WeaponHits > 0 || Handler != null || Attack != null || Effect != null;
        internal bool NeedsVoice => !Custom || Magic || Cost > 0;
        internal int Cooldown(Game g) => Max == Min ? Min : g.Roll(Min, Max + 1);
    }

    static readonly Dictionary<string, Technique> rules = [];
    internal static readonly HashSet<string> HexBreakers = [];
    internal static Technique Default = null!;
    internal static int Skip, MaxRange;
    internal static Technique Get(string id) => rules.GetValueOrDefault(id, Default);
    internal static IEnumerable<string> Names => rules.Keys;
    internal static bool Custom(string id) => Get(id).Custom;
    internal static Shape Form(Technique r) => r.Self ? Shape.Self : r.Breath || r.Shape == Pattern.Cone ? Shape.Breath :
        r.Shape == Pattern.Burst ? Shape.Ball : r.Shape == Pattern.Ray ? Shape.Beam :
        r.Shape == Pattern.Gaze ? Shape.Gaze : r.Shape == Pattern.Mist ? Shape.Mist :
        r.Shape == Pattern.Ring ? Shape.Ring : r.Shape == Pattern.Projectile ? Shape.Projectile : r.Range == 1 ? Shape.Touch : Shape.Normal;

    internal static int Reach(Actor a, int minimum)
    {
        int reach = Math.Max(minimum, a.Schools != null ? 10 : a.LearnedArts.Count > 0 ? 8 : 0);
        foreach (string skill in a.Skills)
            reach = Math.Max(reach, Custom(skill) ? Get(skill).Range : FixedFormulas.Template(skill)?.Range ?? Get(skill).Range);
        return reach;
    }

    internal static void Load(XElement root)
    {
        root.Only("range", "cost", "cooldownMin", "cooldownMax", "skipChanceDenominator");
        int low = root.Number("cooldownMin", 0, 100);
        MaxRange = root.Number("range", 1, 20);
        Default = new("", MaxRange, root.Number("cost", 0, 1000), low,
            root.Number("cooldownMax", low, 100), 0, false, false, false, 0, 0, null, null, null);
        Skip = root.Number("skipChanceDenominator", 0, 100);
        rules.Clear();
        HexBreakers.Clear();
        foreach (var e in root.Elements())
        {
            e.Only("id", "range", "cost", "cooldownMin", "cooldownMax", "windup", "self", "hurt", "magic",
                "score", "power", "powerMax", "breath", "attack", "effect", "class",
                "shape", "radius", "element", "effectPower", "chance", "weaponSkill", "wound", "weaponHits", "manualEquipment",
                "onHitEffect", "onHitShape", "onHitPower", "onHitElement", "onHitWound");
            string id = e.Required("id");
            int min = e.IntOr("cooldownMin", Default.Min, 0, 100);
            var r = new Technique(id, e.IntOr("range", Default.Range, 1, 20), e.IntOr("cost", Default.Cost, 0, 1000),
                min, e.IntOr("cooldownMax", Math.Max(min, Default.Max), min, 100), e.IntOr("windup", 0, 0, 100),
                e.Flag("self"), e.Flag("hurt"), e.Flag("magic"), e.IntOr("score", 40, 0, 10000),
                e.IntOr("power", 5, 1, 10000), (string?)e.Attribute("attack"),
                e.Attribute("effect") == null ? null : e.Choice<Essence>("effect"), ModHooks.Bind<EnemySkill_Behavior>(e))
            {
                Shape = e.Attribute("shape") == null ? Pattern.Direct : e.Choice<Pattern>("shape"),
                Radius = e.IntOr("radius", 0, 0, 10),
                Element = (string?)e.Attribute("element") ?? "",
                Wound = (string?)e.Attribute("wound"),
                OnHit = HitSpells.Read(e),
                EffectPower = e.IntOr("effectPower", 0, 1, 10000),
                WeaponSkill = (string?)e.Attribute("weaponSkill"),
                WeaponHits = e.IntOr("weaponHits", 0, 1, 10),
                ManualEquipment = e.IfPresent("manualEquipment"),
                Chance = e.IntOr("chance", 100, 1, 100)
            };
            if (r.WeaponHits > 0 && (r.Shape is not (Pattern.Direct or Pattern.Ring) || r.Range != 1 || r.Self ||
                r.Effect != null || r.Handler != null || r.Attack != null))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.01", id));
            if (r.ManualEquipment != null &&
                (r.ManualEquipment is not ("head" or "shield" or "weapon") ||
                r.Magic || r.Cost > 0 || r.Handler != null || r.Shape is not (Pattern.Direct or Pattern.Ring or Pattern.Cone) ||
                r.WeaponHits > 0 && r.ManualEquipment != "weapon" ||
                !r.Self && r.Shape == Pattern.Direct && r.Range != 1))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.02", id));
            if (r.Shape == Pattern.Mist && (r.Effect == null || r.Attack != null || r.Radius != 2))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.03", id));
            if (r.Wound != null && r.Effect != Essence.Damage)
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.04", id));
            if (r.OnHit != null && r.Effect == null)
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.05", id));
            if (r.Shape != Pattern.Direct && (!r.Custom || r.Handler != null || e.Flag("breath")) ||
                r.Self && r.Shape is not (Pattern.Direct or Pattern.Burst) ||
                r.Shape is Pattern.Cone or Pattern.Burst or Pattern.Ring && r.Radius == 0 ||
                r.Shape is Pattern.Direct or Pattern.Ray or Pattern.Gaze && r.Radius > 0 ||
                (e.Attribute("chance") != null || r.EffectPower > 0) && (r.Effect == null || e.Flag("breath")))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.06", id));
            if (r.WeaponSkill is { } weapon && (r.Attack == null || r.Handler != null ||
                ItemDefinitions.All.GetValueOrDefault(weapon)?.Kind != Kind.Weapon))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.07", id));
            if (e.Flag("breath"))
            {
                if (r.Effect == null || r.Handler != null || r.Self || r.Attack != null)
                    throw e.Error(Loc.Text("Runtime.EnemySkills.Load.08"));
                r = r with { Breath = true, PowerMax = e.IntOr("powerMax", r.Power, r.Power, 10000) };
            }
            else if (e.Attribute("powerMax") != null) throw e.Error(Loc.Text("Runtime.EnemySkills.Load.09"));
            if (r.Shape == Pattern.Cone || r.Breath) r = r with { Range = 5, Radius = 2 };
            if (r.Self || r.Range == 1 || r.Breath || r.Shape != Pattern.Direct)
            {
                var shape = Form(r);
                r = r with { Min = SpellShapes.Cost(shape, r.Min), Max = SpellShapes.Cost(shape, r.Max),
                    Cost = SpellShapes.Cost(shape, r.Cost) };
            }
            if (e.Name != "Skill" || e.HasElements || id.Any(char.IsWhiteSpace) || !rules.TryAdd(id, r) ||
                r.Attack != null && !ElementData.Attacks.ContainsKey(r.Attack) ||
                !r.Custom && !ElementData.Attacks.ContainsKey(id) && !SharedEffects.Skill(id, out _) &&
                    id is not ("Tremor" or "HealingSong" or "fireArrow" or "heal"))
                throw e.Error(Loc.T("Runtime.EnemySkills.Load.10", id));
            if (r.Handler is EnemySkill_ShatterHex) HexBreakers.Add(id);
            MaxRange = Math.Max(MaxRange, r.Range);
        }
    }

    internal static bool CanCast(Game g, Actor a, Actor foe, Technique r, bool requireMp = true) =>
        CanCast(g, a, foe, r, requireMp, out _);

    internal static bool CanCast(Game g, Actor a, Actor foe, Technique r, bool requireMp, out int impacts)
    {
        impacts = 1;
        if (!r.Self && a.Blind > 0 && a.Distance(foe) > 0) return false;
        if (a.Silenced > 0 && r.NeedsVoice || requireMp && a.Mp < Faiths.Cost(a, r.Cost) ||
            a.Distance(foe) > r.Range || r.Hurt && !Tactics.Hurt(a)) return false;
        if ((r.Shape == Pattern.Gaze || r.Attack != null && ElementData.Attacks[r.Attack].Gaze) && !Sim.GazeHits(g, a, foe)) return false;
        if (r.Effect == Essence.TurnUndead && (!foe.HasTrait("IsUndead") || foe.IsBoss || foe.IsPackLeader ||
            foe.UniqueNpcId != null || foe.Role is Role.Boss or Role.Demon or Role.Giant)) return false;
        if (!r.Self && a.Wits == Intellect.High &&
            (r.Magic && Traits.Reflects(foe, Form(r)) ||
             r.Attack == null && r.Effect is { } effect && Traits.Blocks(foe, effect))) return false;
        if (r.Self && r.Effect == Essence.Relief && a.Pain <= 0) return false;
        if (r.Self && r.Effect is { } buff && (Auras.Has(a, buff) || buff == Essence.Haste && a.BodyClock?.Haste > 0)) return false;
        if (r.Self && r.Effect is { } selfEffect && Tactics.Inverted(a, selfEffect, r.Element)) return false;
        if (r.OnHit is { } trigger && a.Wits >= Intellect.Human && HitSpells.Form(trigger) == Shape.Self &&
            Tactics.Inverted(a, trigger.Effect, trigger.Element)) return false;
        if (r.OnHit is { } extra && Discipline.Harmful(extra.Effect) && (a.Wits >= Intellect.Human || a.Companion) &&
            HitSpells.Plan(g, a, r.Self ? a : foe, extra, 0) is { } follow && Unsafe(g, a, foe, follow.Aim.Targets)) return false;
        if (!r.Self && r.Effect == Essence.Sleep && r.Attack == null && r.Shape == Pattern.Direct &&
            (foe.Sleep > 0 || foe.Unconscious || Traits.Blocks(foe, Essence.Sleep))) return false;
        if (r.Effect is { } curse && r.Attack == null && SharedEffects.Behavior(curse) is Effect_Miasma &&
            (Effect_Miasma.Infected(foe, SharedEffects.Of(curse).Element) || Traits.Blocks(foe, curse) ||
             a.Wits == Intellect.High && Sim.Resistance(foe, 1, SharedEffects.Of(curse).Element) == 20)) return false;
        if (r.Shape != Pattern.Direct)
        {
            var aim = Trace(g, a, foe, r);
            if (!aim.Targets.Contains(foe) || Unsafe(g, a, foe, aim.Targets)) return false;
            if (a.Wits == Intellect.High && r.Attack != null &&
                ElementData.Attacks[r.Attack].Touch.Any(t => t.Op == EffectOp.Conduct) &&
                Unsafe(g, a, foe, aim.Targets.SelectMany(victim => Sim.Conducted(g, victim).Select(t => t.Target)))) return false;
            impacts = aim.Targets.Count;
        }
        if (r.Handler is not { } handler) return true;
        if (!ModHooks.Enabled(handler)) return false;
        try { return handler.CanCast(g, a, r.Self ? a : foe); }
        catch (Exception error) { ModHooks.Failed(g, handler, error); return false; }
    }

    internal static int Score(Game g, Actor a, Actor foe, Technique r, int impacts = 1)
    {
        if (r.Handler is not { } handler)
        {
            int value = r.Score + (r.Shape == Pattern.Ray && r.Score > 0 ? 10 * (impacts - 1) : 0);
            return r.OnHit is { Effect: Essence.Heal or Essence.AllHeal } hit &&
                HitSpells.Form(hit) == Shape.Self && Tactics.Hurt(a) ? value * 2 : value;
        }
        try { return handler.Score(g, a, r.Self ? a : foe, r.Score); }
        catch (Exception error) { ModHooks.Failed(g, handler, error); return 0; }
    }

    internal static void Cast(Game g, Actor a, Actor foe, Technique r, MartialArt? manual = null)
    {
        if (r.Shape == Pattern.Gaze && !Sim.GazeHits(g, a, foe)) return;
        using var casting = new Traits.Casting(g, r.Magic ? Form(r) : Shape.Normal);
        var target = r.Self ? a : foe;
        a.Mp -= Faiths.Cost(a, r.Cost);
        if (manual == null) a.Cooldown = r.Cooldown(g);
        if (r.Magic)
        {
            int difficulty = Talents.Difficulty(r.EffectPower > 0 ? r.EffectPower : r.Power, r.Effect, r.OnHit);
            int bonus = Talents.SpellBonus(a);
            int Strength(int value) => SpellAmplification.Apply(a, Math.Max(1, value + bonus));
            if (!Talents.AimSpell(g, a, r.Id, Sim.Witnessed(g, a, target), Math.Max(r.Power, difficulty))) return;
            r = r with
            {
                Power = Strength(r.Power),
                PowerMax = r.Breath ? Strength(r.PowerMax) : r.PowerMax,
                EffectPower = r.EffectPower > 0 ? Strength(r.EffectPower) : 0,
                OnHit = r.OnHit is { } hit ? hit with { Power = Strength(hit.Power) } : null
            };
        }
        else if (SkillDefinitions.HasSpell(r.Id))
            SkillDefinitions.Spell(r.Id).Practice(g, a);
        if (ComponentSystem.Has(ComponentEvent.ActionCast))
            ComponentSystem.Cast(g,a,target,"Ability",r.Id);
        if (r.Breath && r.Effect is { } breath)
        {
            Sim.Breath(g, a, foe, r, breath);
            return;
        }
        bool aid = r.Handler is EnemySkill_ShatterHex && Friends(g, a, target);
        if (manual == null && Sim.Witnessed(g, a, target)) g.Log(Loc.T("Log.SimCombat.Skill.01", a.DisplayName(g), Label(r.Id)),
            !aid && target != a && (target == g.Player || target.Companion) ? LogTone.Danger : LogTone.Normal);
        var aim = Trace(g, a, foe, r);
        if (r.Shape == Pattern.Cone) CombatVisuals.Breath(g, a.Z, aim.Cells);
        else if (r.Shape == Pattern.Ring) CombatVisuals.Burst(g, a.Z, aim.Cells, Ink.Aqua);
        else if (r.Shape == Pattern.Direct) CombatVisuals.Spell(g, a, target, r.Id);
        else
        {
            CombatVisuals.Flight(g, a, aim.Path, r.Shape == Pattern.Ray, CombatVisuals.Color(r.Id, Ink.Aqua));
            if (r.Radius > 0) CombatVisuals.Burst(g, a.Z, aim.Cells, Ink.Aqua);
        }
        int power = r.Power;
        if (r.WeaponSkill is { } weapon)
        {
            power = Society.TrainedDamage(power, Society.WeaponLevel(a, weapon));
            SkillDefinitions.Weapon(weapon)?.Practice(g, a);
        }
        if (r.Shape == Pattern.Mist)
        {
            Mist(g, a, foe, r.Id, Contact(g, a, r, power, Delivery.Mist), r.Magic);
            return;
        }
        int z = a.Z;
        foreach (var victim in aim.Targets)
        {
            if (!victim.Alive) continue;
            if (r.WeaponHits > 0)
            {
                var item = MartialArts.MeleeWeapon(a);
                for (int i = 0; i < r.WeaponHits && a.Alive && victim.Alive && a.Distance(victim) == 1 &&
                    !Sim.Immobilized(a) && a.Sleep == 0 && MartialArts.MeleeWeapon(a) == item; i++)
                    Sim.Blow(g, a, victim, item, false, art: manual);
                continue;
            }
            if (victim != a && !aid) CreatureLore.Engage(g, a, victim);
            int Scale(int value) => SpellShapes.Strength(Form(r), value, victim.Distance(target));
            if (r.Attack != null)
                Sim.ElementHit(g, a, victim, Sim.HitLocation(g, victim), Scale(power), r.Attack, r.Id, r.Magic);
            if (victim.Alive && r.Effect is { } effect && Sim.Applies(g, r.Chance, 0))
                Impact(g, a, victim, r, effect, Scale(r.EffectPower > 0 ? r.EffectPower : power));
        }
        // A direct hit can ignite a tile first. Replace that single dose with the complete contact sequence.
        if (Fiery(r)) Ignite(g, a, z, r, aim, power);
        if (r.Handler is not { } handler || !ModHooks.Enabled(handler)) return;
        try { handler.Cast(g, a, target, r.Power); }
        catch (Exception error) { ModHooks.Failed(g, handler, error); }
    }

    internal static void Impact(Game g, Actor caster, Actor victim, Technique rule, Essence effect, int power)
    {
        int seed = SharedEffects.Seed(g, rule.Id, caster.Id);
        bool hit = Flora.TryApply(g, victim, effect, power, caster, rule.Magic, seed, announce: false,
            element: rule.Element, wound: rule.Wound,
            followUp: rule.OnHit);
        if (hit && effect != Essence.Tick && rule.OnHit is { } spell)
            HitSpells.Fire(g, caster, victim, spell, seed);
    }

    internal static bool Resume(Game g, Actor a, PendingSkill pending)
    {
        var target = pending.Target == g.Player.Id ? g.Player : g.Actors.Find(other => other.Id == pending.Target);
        a.ChargingSkill = null;
        var r = Get(pending.Id);
        if (target is { Alive: true } && target.Z == pending.Z && a.Z == pending.Z &&
            a.Sleep <= 0 && a.Skills.Contains(pending.Id) && !Perception.Hidden(a, target) &&
            Sim.Clear(g, a.X, a.Y, target.X, target.Y, a.Z) && CanCast(g, a, target, r))
        {
            if (pending.Remaining <= 1) return Sim.Skill(g, a, target, pending.Id);
            a.ChargingSkill = pending with { Remaining = pending.Remaining - 1 };
            return true;
        }
        if (r.Handler is { } handler && ModHooks.Enabled(handler))
        {
            try { handler.Interrupted(g, a); }
            catch (Exception error) { ModHooks.Failed(g, handler, error); }
        }
        return false;
    }
}
