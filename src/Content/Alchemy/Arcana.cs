namespace Resanagia;

// No generated names are registered globally. Even a one-use scroll leaves
// a record of its school so that fractional practice survives save / reload.
public sealed record SpellSchool(string Basis, int Cost);

public partial class Actor
{
    public Dictionary<string, SpellSchool>? Schools;
}

internal static class Arcana
{
    public static bool Heals(Formula f) => !f.Offensive && f.Effects.Any(d => d.When != Trigger.滞在 && d.Effect is Essence.Heal or Essence.AllHeal);

    static string Basis(Formula f) => SpellShapes.School(f) ?? f.Effects[0].Effect switch
    {
        Essence.Heal or Essence.AllHeal or Essence.Regen or Essence.Food => "治癒",
        Essence.Mana or Essence.ManaHeal or Essence.ManaLost => "魔力吸収",
        Essence.Antidote => "浄化の光",
        Essence.BreakCurse or Essence.RemoveItemCurse => "解呪",
        Essence.Purify or Essence.RemoveCurse => "浄化",
        Essence.Identify => "鑑定",
        Essence.Light => "灯明",
        Essence.Ward => "守護",
        Essence.Poison => "毒",
        Essence.Paralysis => "神経毒の霧",
        Essence.Pain => "目眩の呪文",
        Essence.Fire or Essence.Ignite or Essence.Blast => "火矢",
        Essence.Frost => "冷気",
        Essence.Shock => "電撃",
        Essence.Mutation => "歪みの呪い",
        Essence.Sleep or Essence.Drowsy => "眠れる毒煙",
        _ => "火矢"
    };

    public static SkillDefinition Skill(Formula f) => SkillDefinitions.Spell(Basis(f)).Variation(f.Name);

    public static void Study(Actor actor, Formula f) =>
        (actor.Schools ??= [])[f.Name] = new(Basis(f), f.Cost);

    public static bool Ground(Formula f) => !f.Spell || f.Form is Shape.罠 or Shape.霧 or Shape.胞子 or Shape.魔法陣;
    public static bool Centered(Formula f) => f.Form is Shape.自己中心 or Shape.円 || f.Form == Shape.通常 && !f.Offensive;
    public static bool Aimed(Formula f) => f.Offensive && !Ground(f) && !Centered(f);
    public static string AimHint(Formula f) => Effect_Enhance.Targeted(f) ? Loc.T("Infusion.Hint", Enhancement.Max) :
        !f.Spell ? Loc.T("Text.Arcana.AimHint.01") : f.Form switch
    {
        Shape.吐息 or Shape.球 or Shape.円 or Shape.魔法陣 or Shape.胞子 => Loc.T("Aim." + f.Form),
        Shape.罠 => Loc.T("Text.Arcana.AimHint.02"),
        Shape.霧 => Loc.T("Text.Arcana.AimHint.03"),
        Shape.自己中心 => f.Offensive ? Loc.T("Text.Arcana.AimHint.04") : Loc.T("Text.Arcana.AimHint.05"),
        Shape.接触 => f.Offensive ? Loc.T("Text.Arcana.AimHint.06") : Loc.T("Text.Arcana.AimHint.07"),
        Shape.発射物 => Loc.T("Text.Arcana.AimHint.08"),
        Shape.視線 => Loc.T("Aim.Gaze"),
        Shape.光線 => Loc.T("Text.Arcana.AimHint.09"),
        _ => f.Offensive ? Loc.T("Text.Arcana.AimHint.10") : Loc.T("Text.Arcana.AimHint.11")
    };

    public static string Summary(Game g, Formula f, int bonus = 0)
    {
        var parent = g.Formulas.Find(p => p.Id == f.Parent);
        string origin = Loc.T("Text.Arcana.Summary.02", f.Year, g.Site(f.SiteId)?.Name ?? Loc.T("Text.Arcana.Summary.01"));
        if (parent != null) origin += Loc.T("Text.Arcana.Summary.03", parent.Name);
        string aim = AimHint(f);
        if (f.Effects.Any(d => d.Effect == Essence.Blast))
            aim += Loc.T("Text.Arcana.Summary.04");
        return Loc.T("Text.Arcana.Summary.05", origin, Basis(f), Discipline.Describe(f, bonus), aim);
    }

    public static string Describe(Item item, Formula f)
    {
        string action = item.Kind == Kind.Book ? Loc.T("Text.Arcana.Describe.01") : Loc.T("Text.Arcana.Describe.02");
        return Loc.T("Text.Arcana.Describe.03", action, AimHint(f), item.Power, Basis(f), Discipline.Describe(f, item.Power));
    }

    public static Actor? Nearest(Game g, Formula f) => !f.Offensive || Centered(f) ? g.Player :
        g.PreferredEnemy(f.Range);

    static bool Matches(Game g, Actor caster, Actor a, Formula f) =>
        Discipline.Affects(g, f, caster == g.Player || caster.Companion, caster.Hostile, a);

    // The keyboard preview and the simulation trace the very same path.
    // X and Y denote the actual impact, which can be short of the cursor.
    internal sealed class Aim(int x, int y)
    {
        public int X = x, Y = y;
        public string Error = "";
        public List<Actor> Targets = [];
        public HashSet<(int, int)> Cells = [];
        public List<(int, int)> Path = [];
        public Aim Fail(string reason) { Error = reason; return this; }
    }

    public static Aim Trace(Game g, Actor caster, Formula f, int x, int y)
    {
        int z = caster.Z;
        if (Centered(f)) (x, y) = (caster.X, caster.Y);
        var aim = new Aim(x, y);
        if (!g.Inside(x, y, z) || caster.Distance(x, y) > f.Range ||
            f.Form == Shape.接触 && caster.Distance(x, y) > 1)
            return aim.Fail(Loc.T("Log.Arcana.Trace.01"));
        if (caster == g.Player ? !Sim.CanSee(g, x, y, z) : !Sim.Clear(g, caster.X, caster.Y, x, y, z))
            return aim.Fail(Loc.T("Log.Arcana.Trace.02"));
        var tile = g.At(x, y, z);
        if (tile.Opaque) return aim.Fail(Loc.T("Log.Arcana.Trace.03"));
        if (!f.Spell && !Discipline.CanThrow(g, f, x, y) ||
            f.Form == Shape.罠 && (!tile.Walkable || tile.Aquatic || tile.Terrain is Terrain.Lava or Terrain.Water or Terrain.Oasis))
            return aim.Fail(Loc.T("Log.Arcana.Trace.04"));

        Actor? At(int cx, int cy) => g.Player.Distance(cx, cy, z) == 0 && g.Player.Alive
            ? g.Player : g.Occupant(cx, cy, z);
        bool groundItem = Discipline.ContactFire(f) && Sim.Fuel(g, x, y, z) || f.Effects.Any(d => d.Effect is Essence.Magnet or Essence.Reforge or Essence.Charge or Essence.EquipBreak)
            && g.Ground.Any(i => i.X == x && i.Y == y && i.Z == z);
        bool area = f.Form is Shape.吐息 or Shape.球 or Shape.円 || Ground(f);
        if (!area && !Centered(f) && !groundItem && (At(x, y) is not { } primary ||
            primary != caster && Perception.Hidden(caster, primary)))
            return aim.Fail(Loc.T("Log.Arcana.Trace.05"));

        if (f.Form == Shape.視線 && (At(x, y) is not { } eyes || !Sim.GazeHits(g, caster, eyes)))
            return aim.Fail(Loc.T("Aim.NoEyes"));
        if (f.Form == Shape.吐息)
        {
            if (x == caster.X && y == caster.Y) return aim.Fail(Loc.T("Log.Arcana.Trace.05"));
            aim.Cells.UnionWith(SpellShapes.Breath(g, caster, x, y));
        }
        else
        {
            if (f.Spell && f.Form is Shape.発射物 or Shape.視線 or Shape.光線 && (x != caster.X || y != caster.Y))
            {
                foreach (var cell in Sim.Line(caster.X, caster.Y, x, y))
                {
                    aim.Path.Add(cell);
                    if (f.Form == Shape.光線) aim.Cells.Add(cell);
                }
            }
            for (int dx = -f.Radius; dx <= f.Radius; ++dx)
            for (int dy = -f.Radius; dy <= f.Radius; ++dy)
            {
                int cx = x + dx, cy = y + dy;
                if (SpellShapes.Contains(g, f, dx, dy) && g.Inside(cx, cy, z) &&
                    Sim.Clear(g, x, y, cx, cy, z) && !g.At(cx, cy, z).Opaque)
                    aim.Cells.Add((cx, cy));
            }
        }
        foreach (var (cx,cy) in aim.Cells)
            if (At(cx,cy) is { Alive: true } body && !(f.Form == Shape.円 && body == caster) &&
                (f.Form != Shape.通常 || !f.Spell || Matches(g,caster,body,f)) &&
                !aim.Targets.Contains(body)) aim.Targets.Add(body);
        if (!area && !groundItem && aim.Targets.Count == 0) return aim.Fail(Loc.T("Log.Arcana.Trace.07"));
        return aim;
    }

    internal static bool CanDirect(Actor caster, Actor target) =>
        caster == target || target.Companion || !target.Hostile && target.Role is not (Role.Monster or Role.Animal or Role.Beast);

    public static bool Cast(Game g, Actor caster, Actor? target, Formula f, Item? source = null)
    {
        if (Centered(f) || caster != g.Player && !f.Offensive || target == null && Ground(f)) target = caster;
        if (target == null || !target.Alive || target.Z != caster.Z)
        {
            if (caster == g.Player) g.Log(Loc.T("Log.Arcana.Cast.01"));
            return false;
        }
        return CastAt(g, caster, f, target.X, target.Y, source);
    }

    internal static Formula Impact(Formula f, int bonus, int distance) => f with
    {
        Effects = f.Effects.Select(d => d with { Power = SpellShapes.Strength(f.Form, Math.Max(1, d.Power + bonus), distance) }).ToArray()
    };

    public static bool CastAt(Game g, Actor caster, Formula f, int x, int y, Item? source = null, int? slot = null, Item? appraisal = null)
    {
        bool player = caster == g.Player;
        bool Fail(string reason) { if (player) g.Log(reason); return false; }
        if (!caster.Alive || caster.Unconscious || !f.Spell || f.Year > g.Year) return false;
        if (source == null)
        {
            if (!caster.Skills.Contains(f.Name)) return Fail(Loc.T("Log.Arcana.CastAt.01"));
            if (!SpellStock.Check(g, caster, f.Name)) return false;
            if (!Mana.CanPay(g, caster, Faiths.Cost(caster, f.Cost))) return Fail(Loc.T("Log.Arcana.CastAt.02", Faiths.Cost(caster, f.Cost)));
        }
        else
        {
            if (!caster.Bag.Contains(source) || source.Kind is not (Kind.Scroll or Kind.Wand) ||
                (!player && !source.Identified) || Markets.Unpaid(source) || source.Formula is not { Spell: true } bound ||
                bound.Id != f.Id || source.Effect != bound.Name || bound.Year > g.Year) return false;
            if (source.Kind == Kind.Wand && source.Charges <= 0 && !Wonders.InfiniteWand(source))
                return Fail(Loc.T("Log.Arcana.CastAt.03"));
            f = bound;
        }
        var aim = Trace(g, caster, f, x, y);
        if (aim.Error != "") return Fail(aim.Error);
        if (slot is int part && (f.Form != Shape.接触 || aim.Targets.FirstOrDefault() is not { } patient ||
            !CanDirect(caster, patient) || (uint)part >= patient.Hp.Length || AnatomyRules.Missing(patient, part))) return false;
        if (!player && f.Offensive && aim.Targets.Any(a => !Matches(g, caster, a, f))) return false;
        if (player && aim.Targets.Contains(caster) && f.Effects.Any(d => d.Effect == Essence.Identify))
        {
            bool Eligible(Item item) => item != source && !Markets.Unpaid(item) && PlantKnowledge.NeedsAppraisal(g, item);
            var held = caster.Bag.Concat(Gear.Equipped(caster));
            if (appraisal != null && (!held.Contains(appraisal) || !Eligible(appraisal))) return false;
            appraisal ??= held.FirstOrDefault(Eligible);
            if (appraisal == null) return Fail(Loc.T("Log.SocietyEquipment.Invoke.01"));
        }
        Item? chosen = null;
        if (Effect_Enhance.Targeted(f) && aim.Targets.Contains(caster))
        {
            chosen = Effect_Enhance.Resolve(caster, source);
            if (chosen == null) return Fail(Loc.T("Infusion.Empty"));
        }

        CombatVisuals.Cast(g, caster, f, aim);
        if (player && source != null) ItemKnowledge.Learn(g, source);
        Study(caster, f);
        int power = Talents.Power(caster, f.Name, source?.EffectivePower ?? caster.SpellRanks.GetValueOrDefault(f.Name, 1));
        f = SpellAmplification.ForCast(caster, f, power, source);
        bool witnessed = Sim.Witnessed(g, caster, aim.Targets.FirstOrDefault() ?? caster);
        // A blast can kill the user and scatter the items. Charge the source
        // after validation, before rolling accuracy or applying any effect.
        int loss = 0;
        if (source == null) loss = Mana.Reserve(g, caster, f.Name, Faiths.Cost(caster, f.Cost));
        else if (source.Kind == Kind.Scroll) caster.Bag.Remove(source);
        else if (!Wonders.InfiniteWand(source))
        {
            source.Charges--;
            if (witnessed) g.Log(Loc.T("Log.Arcana.CastAt.05", (player ? Loc.T("Log.Arcana.CastAt.04") : caster.DisplayName(g)), source.Label, source.Charges, source.MaxCharges));
        }
        if (Aimed(f))
        {
            if (aim.Targets.FirstOrDefault() is { } first && first != caster)
            {
                if (player) Sim.Provoke(g, first);
                else CreatureLore.Engage(g, caster, first);
            }
            if (!Talents.AimSpell(g, caster, f.Name, witnessed)) return Mana.Complete(g, loss);
        }
        else
        {
            Talents.TrainSpell(g, caster, f.Name);
            int accuracy = Sim.PainPercent(caster);
            if (source == null && accuracy < 100 && g.Roll(100) >= accuracy)
            {
                if (witnessed) g.Log(Loc.T("Magic.Fizzle"));
                return Mana.Complete(g, loss);
            }
        }

        Resolve(g, caster, f, aim, power, witnessed, slot, chosen, appraisal);
        return Mana.Complete(g, loss);
    }

    // A follow-up spell shares the original action. Targeting and impact rules still apply.
    internal static void Resolve(Game g, Actor caster, Formula f, Aim aim, int power, bool witnessed,
        int? slot = null, Item? chosen = null, Item? appraisal = null)
    {
        bool player = caster == g.Player;
        int x = aim.X, y = aim.Y;
        if (witnessed)
        {
            string key = f.Form == Shape.罠 ? "Battle.SetTrap" : f.Form == Shape.霧 ? "Battle.Mist" : "Battle.Cast";
            g.Log(Loc.T(key, player ? Loc.T("Log.Arcana.CastAt.04") : caster.DisplayName(g), f.Name),
                !player && aim.Targets.Contains(g.Player) ? LogTone.Danger : LogTone.Normal);
        }
        // Traps and mists let the field handle first contact. Other shapes
        // apply now, with only the dwell condition left for later turns.
        int z = caster.Z;
        if (!Ground(f))
        {
            foreach (var body in aim.Targets)
            {
                if (!body.Alive) continue;
                if (player && body != caster && f.Offensive && (!Aimed(f) || body != aim.Targets[0])) Sim.Provoke(g, body);
                if (!player && f.Offensive) CreatureLore.Engage(g, caster, body);
                int contact = slot ?? Sim.HitLocation(g, body);
                var hit = Impact(f, power, body.Distance(aim.X, aim.Y));
                if (body == caster && chosen != null)
                    Effect_Enhance.Use(caster, chosen, () => { Discipline.Apply(g, body, hit, 0, caster, contact); return true; });
                else Discipline.Apply(g, body, hit, 0, caster, contact, body == caster ? appraisal : null);
            }
            if (f.Effects.Any(d => d.Effect is Essence.EquipBreak or Essence.Magnet or Essence.Reforge or Essence.Charge))
                foreach (var (cx, cy) in aim.Cells)
                    if (cx != caster.X || cy != caster.Y)
                    {
                        if (g.Occupant(cx, cy, z) != null || g.Player.Distance(cx,cy,z) == 0) continue;
                        foreach (var d in Impact(f, power, Math.Max(Math.Abs(cx - x), Math.Abs(cy - y))).Effects)
                            Sim.ApplyGround(g, caster, cx, cy, z, d);
                    }
            if (Discipline.ContactFire(f))
                foreach (var (cx, cy) in aim.Cells)
                    Sim.IgniteFormula(g, cx, cy, z, caster, Impact(f, power, Math.Max(Math.Abs(cx - x), Math.Abs(cy - y))));
        }
        if (f.Form is Shape.霧 or Shape.魔法陣 or Shape.胞子)
            Discipline.Spread(g, f, power, caster, aim.X, aim.Y, z);
        else if (f.Duration > 0)
        {
            if (f.Form == Shape.光線)
            {
                foreach (var (cx, cy) in aim.Cells) Discipline.Place(g, f, power, caster, cx, cy, z);
            }
            else Discipline.Place(g, f, power, caster, aim.X, aim.Y, z);
        }
    }
}
