namespace Resanagia;

public static partial class Sim
{
    public static bool ShotClear(Game g, Actor target) => ShotClear(g, g.Player, target);

    public static bool ShotClear(Game g, Actor p, Actor target)
    {
        if (Gear.Ranged(p) is not { } bow) return false;
        int range = Gear.Range(bow);
        if (range <= 1 || !p.Alive || p.Unconscious || !target.Alive || target == p || p.Distance(target) > range ||
            target.Z != p.Z || (p == g.Player ? !CanSee(g, target) : Perception.Hidden(p, target))) return false;
        foreach (var (x, y) in Line(p.X, p.Y, target.X, target.Y))
        {
            if (g.At(x, y, p.Z).Opaque) return false;
            if (g.Occupant(x, y, p.Z) is { } blocker && blocker != target) return false;
            if (target != g.Player && g.Player.Alive && g.Player.Distance(x, y, p.Z) == 0) return false;
        }
        return true;
    }

    public static bool Shoot(Game g, Actor target) => Shoot(g, g.Player, target);

    public static bool Shoot(Game g, Actor shooter, Actor target)
    {
        if (Gear.Ranged(shooter) is not { } bow || !ShotClear(g, shooter, target))
        {
            if (shooter == g.Player) g.Log(Loc.T("Log.Weapons.Shoot.02"));
            return false;
        }
        var arrow = Arrows.Ready(shooter);
        if (arrow == null && shooter != g.Player)
        {
            arrow = shooter.Bag.Find(i => i.Kind == Kind.Arrow && i.ArrowCount > 0 && !Markets.Unpaid(i));
            if (arrow != null) shooter.QuiverId = arrow.Id;
        }
        if (arrow == null)
        {
            if (shooter == g.Player) g.Log(Loc.T("Log.Weapons.Shoot.03"));
            return false;
        }
        Arrows.Spend(g, shooter, arrow);
        Blow(g, shooter, target, bow, false, arrow);
        return true;
    }

    internal readonly record struct HitContest(int Aim, int Dodge, int Precision = 100, int WeightPenalty = 0)
    {
        static int Curve(int difference) => difference switch
        {
            <= -100 => 5,
            < -70 => 5 + (difference + 100) * 15 / 30,
            < 0 => 20 + (difference + 70) * 30 / 70,
            <= 70 => 50 + difference * 20 / 70,
            < 100 => 70 + (difference - 70) * 25 / 30,
            _ => 95
        };
        public int Chance => Math.Clamp(Curve(Aim - Dodge) * Precision * (100 - WeightPenalty) / 10000, 5, 95);
        public bool Hits(int roll) => roll <= Chance;
    }

    internal static int AimScore(Actor attacker, Item? weapon) => Accuracy(attacker, weapon);

    internal static HitContest PhysicalContest(Actor attacker, Actor defender, Item? weapon) =>
        new(AimScore(attacker, weapon), Evasion(defender), PainPercent(attacker),
            weapon == null ? 0 : Society.DualPenalty(attacker));

    internal static void Blow(Game g, Actor attacker, Actor defender, Item? weapon, bool second, Item? arrow = null, MartialArt? art = null)
    {
        using var impact = new ItemGuard.Impact(g);
        g.MarkCombat(attacker, defender);
        if (arrow != null) CombatVisuals.Spell(g, attacker, defender, "arrow");
        // Snapshot the matchup before the opening attack wakes the target or awards experience.
        bool mobile = CanDodge(defender);
        var method = art == null ? AttackMethods.Pick(g, attacker, weapon, arrow != null, defender) : MartialArts.Method(art, weapon);
        var contest = PhysicalContest(attacker, defender, weapon);
        StrikeContext? strike = CombatRules.Active || ModHooks.Active ? new(attacker, defender, weapon, arrow, -1, method.Element) { MethodId = method.Id, ArtId = art?.Id ?? 0 } : null;
        if (strike != null && CombatRules.Active)
            contest = new(CombatRules.Modify(g, strike, CombatStat.Aim, contest.Aim),
                CombatRules.Modify(g, strike, CombatStat.Dodge, contest.Dodge), contest.Precision, contest.WeightPenalty);
        int basis = weapon == null && art == null ? method.PhysicalBase(attacker) : attacker.Attack;
        var profile = PhysicalAttack.For(attacker, weapon, arrow != null, basis, arrow?.Power ?? 0);
        if (attacker == g.Player && !second && !(Controlled(attacker) && defender.Companion)) Provoke(g, defender);
        else if (defender == g.Player) CreatureLore.Engage(g, attacker, defender);
        int die = g.Roll(1, 101);
        if (weapon == null) Talents.Train(g, attacker, Talent.Unarmed);
        else Society.Practice(g, attacker, weapon);
        if (mobile) Talents.Train(g, defender, Talent.Evasion);
        Stats.Gain(g, attacker, Stat.Dexterity, 2);
        if (!contest.Hits(die) && !Traits.RollCombat(g, attacker, TraitKind.SureHit))
        {
            if (strike != null) ModHooks.Strike(g, strike, false, 0);
            if (mobile) Stats.Gain(g, defender, Stat.Dexterity, 3);
            if (Witnessed(g, attacker, defender)) MissMessage(g, attacker, defender, mobile);
            return;
        }
        int attack = profile.Damage(profile.Dice.Roll(g));
        int slot = HitLocation(g, defender);
        var protection = Protection.At(defender, slot);
        int armor = method.Element == "physical" ? protection.Roll(g, defender) : 0;
        string source = Loc.T("Battle.Origin", Who(g, attacker), method.Name);
        int reflection = arrow == null && attacker != defender && attacker.Distance(defender) <= 1
            ? Society.Bonus(defender, "Reflection") : 0;
        Dictionary<string, int>? pursuit = null;
        List<(GearEffect Effect, int ItemId)>? bursts = null;
        if (attacker.Weapon != null || attacker.Armor != null || attacker.OtherGear.Count > 0)
        {
            foreach (var item in Society.Equipped(attacker))
            {
                if (item.Durability <= 0 || item.Kind == Kind.Weapon && item != weapon) continue;
                foreach (var f in item.GearEffects)
                {
                    if (f.Kind == AffixKind.Elemental)
                    {
                        pursuit ??= [];
                        pursuit[f.Target] = pursuit.GetValueOrDefault(f.Target) + f.Value;
                    }
                    if (f.Kind == AffixKind.Slayer && (Gear.SlayerFlag(f.Target)
                        ? defender.HasTrait(f.Target)
                        : f.Target == defender.Species || f.Target == CreatureDefinitions.RaceOf(defender.Species)))
                    {
                        attack += f.Value;
                        source += Loc.T("Runtime.Weapons.Blow.01", Gear.EffectLabel(f));
                    }
                    if (f.Kind == AffixKind.Burst && g.Roll(100) < f.Chance) (bursts ??= []).Add((f, item.Id));
                }
            }
        }
        if (g.Roll(5) == 0)
        {
            Wear(g, attacker, weapon, Hazard.Impact, 8);
            Wear(g, defender, protection.Armor ?? protection.Shield, Hazard.Impact, 8);
        }
        if (art != null)
        {
            if (weapon == null && MartialArts.EquipmentFor(attacker, art) is { } gear) attack += Society.EquipmentPower(gear);
            attack = (attack * art.Power + 50) / 100;
        }
        else attack = (attack * method.Percent + 50) / 100;
        if (strike != null) strike = strike with { Part = slot };
        if (strike != null && CombatRules.Active)
        {
            attack = CombatRules.Modify(g, strike, CombatStat.Attack, attack);
            armor = CombatRules.Modify(g, strike, CombatStat.Armor, armor);
        }
        int hp = defender.Hp[slot];
        int damage = Math.Max(1, attack - armor);
        bool critical = Faiths.Critical(g, attacker);
        if (critical) damage *= 2;
        else if (Traits.RollCombat(g, attacker, TraitKind.Critical))
        {
            critical = true;
            damage = (damage * 3 + 1) / 2;
        }
        if (contest.Precision < 100)
            damage = WoundRule.Scale(damage, g.Roll(contest.Precision, 101));
        string element = method.Element;
        if (element == "fire")
            Ignite(g, defender.X, defender.Y, defender.Z, attacker,
                [new Dose(Essence.Damage, damage, 100) { Element = element, Wound = "Burn" }]);
        Harm(g, attacker, defender, slot, damage, source, element,
            element != "physical" ? WoundDefinitions.ForElement(element, slot) : method.Form switch
        {
            AttackForm.Pierce => "Puncture",
            AttackForm.Cut => "Cut",
            _ => "Bruise"
        },
            method: method, critical: critical, strike: strike);
        int lost = Math.Max(0, hp - defender.Hp[slot]);
        if (strike != null) ModHooks.Strike(g, strike, true, lost);
        // Only the original melee blow reflects. Direct damage cannot start a reflection loop.
        if (reflection > 0 && lost > 0 && attacker.Alive)
        {
            int returned = (lost * reflection + 99) / 100;
            if (Witnessed(g, attacker, defender)) g.Log(Loc.T("Battle.Reflected", Who(g, defender)));
            Harm(g, defender, attacker, HitLocation(g, attacker), returned, Gear.BonusLabel("Reflection"), "physical", "Bruise");
        }
        // The strike landed. Each element checks its own resistance even if the physical hit was absorbed.
        if (pursuit != null)
            foreach (var (type, force) in pursuit)
            {
                if (!attacker.Alive || !defender.Alive) break;
                int part = defender.Hp[slot] > 0 ? slot : HitLocation(g, defender);
                Harm(g, attacker, defender, part, force, Loc.T("Gear.Elemental", Loc.Label(type)), type,
                    WoundDefinitions.ForElement(type, part));
            }
        if (attacker.Alive && defender.Hp[slot] < hp && method.OnHit is { } follow)
            HitSpells.Fire(g, attacker, defender, follow, SharedEffects.Seed(g, method.Id, attacker.Id));
        if (defender.Alive && defender.Hp[slot] < hp)
        {
            Stats.Gain(g, defender, Stat.Endurance, 4);
            if (attacker.Alive && method.Effect is not ("" or "Bleed") && Applies(g, method.Chance, 0))
                MethodEffect(g, attacker, defender, slot, method, source);
            if (defender.Alive && attacker.Alive) Traits.Trigger(g, defender, TraitKind.Retaliate, attacker, arrow == null && attacker.Distance(defender) <= 1);
            if (defender.Alive && attacker.Alive) Traits.Trigger(g, attacker, TraitKind.Hit, defender);
        }
        // Elemental and other martial impacts have their own resistance check.
        // A landed blow can ignite a foe even when its physical damage was absorbed.
        if (art != null && defender.Alive && attacker.Alive) MartialArts.OnHit(g, attacker, defender, slot, art);
        // A confirmed strike spends one layer, even if physical damage killed the target
        // or retaliation killed the attacker. Only the hand that hit loses a use.
        if (arrow == null && weapon is { CoatHits: > 0 })
            CoatingHit(g, attacker, defender, slot, weapon);
        if (!attacker.Alive) return;
        if (arrow == null) Stats.Gain(g, attacker, Stat.Strength, 3);
        else
        {
            Stats.Gain(g, attacker, Stat.Dexterity, 2);
            Stats.Gain(g, attacker, Stat.Intellect, 2);
        }
        if (arrow != null) CoatingHit(g, attacker, defender, slot, arrow);
        if (arrow != null && ModHooks.Active) ModHooks.ArrowHit(g, attacker, defender, arrow, slot);
        if (bursts == null) return;
        foreach (var (f, itemId) in bursts)
        {
            if (!attacker.Alive || !defender.Alive) break;
            string name = f.Target == "fire" ? Loc.Text("Runtime.Weapons.Blow.02") : Loc.Label(SharedEffects.SkillName(f.Target)) + Loc.Text("Runtime.Weapons.Blow.03");
            if (Witnessed(g, attacker, defender)) g.Log(Loc.T("Log.Weapons.Blow.03", name));
            if (SharedEffects.Skill(f.Target, out var effect))
                Flora.Apply(g, defender, effect, f.Value, attacker, true, SharedEffects.Seed(g, f.Target, itemId));
            else ElementHit(g, attacker, defender, HitLocation(g, defender), f.Value, f.Target, name, true);
        }
    }

    static void MethodEffect(Game g, Actor attacker, Actor target, int slot, AttackMethod method, string source)
    {
        if (method.Effect == "Concussion")
        {
            if (Traits.Blocks(target, Essence.Dizzy) || target.Dizziness >= method.Power) return;
            if (target.Dizziness == 0 && Witnessed(g, attacker, target))
                g.Log(Loc.T("Battle.Dizzy", Who(g, target)));
            target.Dizziness = method.Power;
        }
        else if (ElementData.Attacks.ContainsKey(method.Effect))
        {
            if (Witnessed(g, attacker, target)) g.Log(Loc.T("Battle.Follow", Loc.Label(method.Effect)));
            ElementHit(g, attacker, target, slot, method.Power, method.Effect, source);
        }
        else if (SharedEffects.Skill(method.Effect, out var effect))
            Flora.Apply(g, target, effect, method.Power, attacker, false, SharedEffects.Seed(g, method.Id, attacker.Id), contactSlot: slot);
    }

    static void CoatingHit(Game g, Actor attacker, Actor defender, int slot, Item carrier)
    {
        var formula = Arrows.AppliedFormula(carrier);
        string effect = carrier.Coating;
        int power = carrier.CoatPower;
        if (carrier.Kind == Kind.Weapon && --carrier.CoatHits == 0)
        {
            carrier.CoatFormula = null;
            carrier.Coating = "";
            carrier.CoatPower = 0;
            if (attacker == g.Player) g.Log(Loc.T("Coat.WornOff", carrier.Label));
        }
        if (!attacker.Alive || !defender.Alive) return;
        if (formula is { Spell: false })
            Discipline.Apply(g, defender, formula, power - formula.Effects[0].Power, attacker, slot);
        else if (effect.Length != 0)
        {
            if (SharedEffects.Skill(effect, out var coating))
                Flora.Apply(g, defender, coating, power, attacker, false, SharedEffects.Seed(g, effect, carrier.Id), contactSlot: slot);
            else ElementHit(g, attacker, defender, slot, power, effect,
                Loc.T(carrier.Kind == Kind.Arrow ? "Coat.ArrowHit" : "Coat.WeaponHit", Arrows.CoatingName(effect)));
        }
    }
}
