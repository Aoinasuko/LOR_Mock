namespace Resanagia;

public partial class Game
{
    public int PlayerDamagePercent = 100;

    // Scale a hit only once, before capping it at the remaining part HP.
    // Vitality and internal injuries are then derived from the actual loss.
    internal int IncomingDamage(Actor target, int amount)
    {
        if (amount <= 0) return 0;
        long percent = target == Player || target.Companion && !target.Hostile && target.CanBePet
            ? Math.Clamp(PlayerDamagePercent, 50, 200) : 100;
        if (target.Stone > 0) percent *= 2;
        if (Auras.Has(target, Essence.HolyShield)) percent /= 2;
        int toughness = Traits.Bonus(target, TraitKind.Toughness, "");
        if (toughness == 0) toughness = 100;
        return (int)Math.Clamp((amount * percent * toughness + 5000) / 10000, 1, int.MaxValue);
    }

    // During a single action the player can both take damage and regain HP.
    // Count the impacts, independently of any healing. Not part of saved state.
    internal long PlayerHits;
    // Transient, like PlayerHits. Keep the music steady between blows.
    internal long BattleUntil;
    internal void MarkCombat(Actor attacker, Actor target)
    {
        if (target is TrainingTarget) return;
        if ((attacker == Player || attacker.Companion) != (target == Player || target.Companion))
            BattleUntil = Turn + 4;
    }
}

public static partial class Sim
{
    // Wounds are measured relative to this creature's own limbs.
    static int Impairment(Actor a, int first)
    {
        int loss = 100 - a.Hp[first] * 50 / a.MaxHp[first] - a.Hp[first + 1] * 50 / a.MaxHp[first + 1];
        int ends = first == 2 ? AnatomyRules.MissingPair(a, BodySlot.LeftHand, BodySlot.RightHand) :
            AnatomyRules.MissingPair(a, BodySlot.LeftFoot, BodySlot.RightFoot);
        loss = Math.Min(100, loss + ends * 25);
        return a.MindLimb > 0 ? loss / 2 : loss;
    }
    public static int Accuracy(Actor a) => Accuracy(a, a.Weapon ?? Gear.At(a, WearSlot.OffHand));
    static int Accuracy(Actor a, Item? weapon) =>
        Society.WeaponAim(weapon) + Stats.Value(a, Stat.Dexterity) / 3 + Society.Proficiency(a, weapon) -
        Impairment(a, 2) * 55 / 100 + a.AccuracyValue + CombatValues.Modifier(a, "Status:AccuracyValue") -
        (a.Dizziness > 0 ? 25 : 0) - (a.Confusion > 0 ? 30 : 0);
    static bool CanDodge(Actor a) => a is not TrainingTarget && a.Sleep <= 0 && !Immobilized(a);
    public static int Evasion(Actor a) => !CanDodge(a) ? 0 :
        Math.Max(0, 5 + Stats.Value(a, Stat.Dexterity) / 3 + 2 * Talents.Level(a, Talent.Evasion) +
            Gear.Equipped(a).Sum(Society.ArmorEvasion) - Impairment(a, 4) / 5 +
            a.DodgeValue + Family.Evasion(a) + CombatValues.Modifier(a, "Status:DodgeValue") - (a.Dizziness > 0 ? 10 : 0)
            - 4 * AnatomyRules.MissingPair(a, BodySlot.LeftEar, BodySlot.RightEar)
            - (AnatomyRules.Lost(a, BodySlot.Tail) ? 8 : 0) - (AnatomyRules.Lost(a, BodySlot.Spine) ? 15 : 0));
    static bool Ally(Actor a) => a.Role == Role.Player || a.Companion;
    static string Who(Game g, Actor a) => a.Role == Role.Player ? Loc.T("Text.SimCombat.Who.01") : a.DisplayName(g);
    internal static bool Witnessed(Game g, Actor? attacker, Actor victim) =>
        Ally(victim) || (attacker != null && Ally(attacker)) ||
        (victim.Distance(g.Player) <= 5 && CanSee(g, victim));

    internal static int HitLocation(Game g, Actor target)
    {
        int roll = g.Roll(100);
        int location = roll < PartRules.Head ? 0 : roll < PartRules.Head + PartRules.Core ? 1 : g.Roll(2, 6);
        // Only intact surface parts can be selected directly. Preserve the
        // ordinary six-region table when the body has no other exterior.
        if (target.Hp.Length > 6 && EffectRoll(g, 100) < PartRules.Additional)
        {
            bool Exposed(int i) => target.Hp[i] > 0 && AnatomyRules.Surface(target, i) == i;
            int count = 0;
            for (int i = 6; i < target.Hp.Length; i++) if (Exposed(i)) count += PartRules.Of(target, i).Weight;
            if (count > 0)
            {
                int choice = EffectRoll(g, count);
                for (int i = 6; i < target.Hp.Length; i++)
                    if (Exposed(i) && (choice -= PartRules.Of(target, i).Weight) < 0) return i;
            }
        }
        // A creature bound to its skull can outlive the entire torso.
        return target.Hp[location] > 0 ? location : target.Hp[1] > 0 ? 1 : 0;
    }

    enum DamageRule { Normal, Fatal, Mercy }

    // Instant death, timed death, erasure and slaughter remove the torso even
    // on low difficulty. Resolve the usual death hooks, drops and credit.
    internal static void FatalHit(Game g, Actor? attacker, Actor target, string source) =>
        Harm(g, attacker, target, 1, target.Hp[1], source, rule: DamageRule.Fatal);

    internal static void MercifulHit(Game g, Actor? attacker, Actor target, int slot, int amount, string source) =>
        Harm(g, attacker, target, slot, amount, source, wound: "Bruise", rule: DamageRule.Mercy);

    internal static void WoundHit(Game g, Actor? attacker, Actor target, int slot, int power, string element,
        string woundId, string source, int resistancePenalty = 0)
    {
        int ward = element.Length > 0 ? Resistance(target, slot, element) - resistancePenalty : 0;
        Harm(g, attacker, target, slot, power, source, element, woundId, wardAtContact: ward);
    }

    static int VitalDamage(Actor target, int slot, WoundRule injury, int basis, int internalLoss)
    {
        int vital = WoundRule.Scale(basis, injury.VitalDamage);
        if (slot is 0 or 1 || slot == target.NeckSlot) vital *= 2;
        return vital + WoundRule.Scale(internalLoss, injury.VitalDamage);
    }

    static void Harm(Game g, Actor? attacker, Actor target, int slot, int damage, string source, string element = "",
        string wound = "", Wound? continuing = null, AttackMethod? method = null, bool impact = true, StrikeContext? strike = null, bool critical = false,
        DamageRule rule = DamageRule.Normal, int? wardAtContact = null, bool woundResisted = false)
    {
        if (!target.Alive || damage <= 0 || rule == DamageRule.Mercy && target.Hp[slot] <= 1) return;
        if (attacker == target) attacker = null;
        if (attacker != null && impact && continuing == null) g.MarkCombat(attacker, target);
        bool resisted = woundResisted;
        if (element.Length > 0)
        {
            int ward = wardAtContact ?? Resistance(target, slot, element);
            if (CombatRules.Active)
                ward = CombatRules.Modify(g, strike ?? new(attacker, target, null, null, slot, element), CombatStat.Resistance, ward);
            resisted = ward > 0;
            damage = Scale(damage, ward);
        }
        if (ModHooks.Active)
        {
            ModHooks.Damage(g, attacker, target, slot, ref damage);
            if (damage <= 0 || !target.Alive) return;
        }
        if (wound.Length == 0) wound = ElementData.Attacks.GetValueOrDefault(element)?.Wound ?? "Bruise";
        WoundRule injury = continuing?.Rule ?? WoundDefinitions.Get(wound);
        if (rule != DamageRule.Fatal)
            damage = g.IncomingDamage(target, StatusDefinitions.Damage(g, target, element, damage));
        if (target is TrainingTarget dummy)
        {
            // No part HP cap, wounds or death. Report the same vitality loss as a real impact.
            dummy.Record(g, VitalDamage(target, slot, injury, damage, 0), element, critical);
            return;
        }
        int local = continuing == null ? WoundRule.Scale(damage, injury.PartDamage) : damage;
        // A wound resistance protects the struck part without halving the vital hit.
        if (rule != DamageRule.Fatal && target.HasTrait(injury.Trait))
            local = WoundRule.Scale(local, 50);
        int dealt = Math.Min(local, target.Hp[slot] - (rule == DamageRule.Mercy ? 1 : 0));
        if (dealt > 0 && rule == DamageRule.Normal && continuing == null &&
            Society.Bonus(target, "Luck") is > 0 and var luck && EffectRoll(g, 100) < luck)
        {
            if (Witnessed(g, attacker, target)) g.Log(Loc.T("Battle.Lucky", Who(g, target)));
            return;
        }
        if (dealt <= 0)
        {
            if (method != null && Witnessed(g, attacker, target))
                g.Log(Loc.T("Battle.Resisted", Who(g, target)));
            return;
        }
        if (target == g.Player) g.PlayerHits++;
        bool wasOut = target.Unconscious;
        bool failing = AnatomyRules.Failing(target);
        StatusDefinitions.Wake(g, target);
        target.Alert = 8;
        bool visible = Witnessed(g, attacker, target);
        bool hidden = visible && Perception.Hidden(g, target);

        void DamagePart(int part, int loss, string cause, Wound? previous)
        {
            target.Hp[part] -= loss;
            if (target.Hp[part] > 0)
            {
                Injury(g, target, part, loss, injury, cause, previous, attacker, resisted);
                return;
            }
            AnatomyRules.Sever(target, part, attacker, g);
            if (target.Alive && visible && !hidden && !Perception.Hidden(g.Player, target))
            {
                g.Log(Loc.T("Log.SimCombat.DamagePart.02", Who(g, target), Loc.Label(BodyPart(target, part))), Ally(target) ? LogTone.Danger : LogTone.Normal);
            }
            if (part is 2 or 3 || AnatomyRules.Kind(target, part) is BodySlot.LeftHand or BodySlot.RightHand)
                Hands.DropUnusable(g, target);
        }

        if (visible && method != null && attacker != null) HitMessage(g, attacker, target, method, critical);
        DamagePart(slot, dealt, source, continuing);
        // Roll once for penetration, then use the anatomy to weight the organ hit.
        int internalLoss = 0;
        if (impact && continuing == null && target.Alive && injury.InternalDamage > 0 &&
            target.PartParents is { } parents && Applies(g, injury.Penetration, 0))
        {
            int weight = 0;
            for (int i = 6; i < parents.Length; i++)
                if (parents[i] == slot && target.Hp[i] > 0) weight += target.PartChances![i];
            if (weight > 0)
            {
                int roll = EffectRoll(g, weight);
                for (int i = 6; i < parents.Length; i++)
                {
                    if (parents[i] != slot || target.Hp[i] <= 0 || (roll -= target.PartChances![i]) >= 0) continue;
                    internalLoss = Math.Min(target.Hp[i], WoundRule.Scale(dealt, injury.InternalDamage));
                    DamagePart(i, internalLoss, Loc.T("Log.SimCombat.Harm.03", source, BodyPart(target, slot)), null);
                    break;
                }
            }
        }
        if (target.HasVitality)
        {
            // Vital and local loss are independent percentages of the same impact.
            int basis = local == dealt ? damage : (int)((long)damage * dealt / local);
            int vital = VitalDamage(target, slot, injury, basis, internalLoss);
            if (rule == DamageRule.Mercy) vital = Math.Min(vital, Math.Max(0, target.VitalHp));
            target.VitalLoss += vital;
            SyncVitality(target);
        }
        if (target.Alive)
        {
            if (OrganDeath(g, target, attacker)) return;
            if (visible && !hidden && !failing && AnatomyRules.Failing(target))
                g.Log(Loc.T("Log.SimCombat.DamagePart.03", Who(g, target)), LogTone.Danger);
            if (slot < 2 && AnatomyRules.Lethal(target, slot) && target.Hp[slot] * 10 < 3 * target.MaxHp[slot] && (target.Hp[slot] + dealt) * 10 >= 3 * target.MaxHp[slot])
                Traits.Trigger(g, target, TraitKind.Crisis, target);
            if (!target.Alive) return;
            if (visible && target.Unconscious && !wasOut)
                g.Log(Loc.T("Log.SimCombat.Harm.04", Who(g, target)), LogTone.Danger);
            if (target.Role == Role.Guard && target.Unconscious && !wasOut) Justice.ResolveRaids(g);
            return;
        }
        Die(g, attacker, target, visible);
    }

    internal static bool OrganDeath(Game g, Actor a, Actor? attacker = null)
    {
        if (!a.Alive || !a.HasVitality || a.VitalHp >= 0) return false;
        var cause = attacker ?? Originator(g, a.OrganSource);
        bool visible = Witnessed(g, cause, a);
        Die(g, cause, a, visible, organFailure: AnatomyRules.Failing(a));
        return true;
    }

    static void Die(Game g, Actor? attacker, Actor target, bool visible, bool organFailure = false)
    {
        if (target.Dead) return;
        target.Dead = true;
        if (target.CurrentAIJob != null) Neighborhood.FinishJob(g, target, true);
        target.Unconscious = false;
        if (visible) g.Log(Loc.T(target.HasTrait("IsUndead") ? "Wound.Destroyed" : organFailure ? "Log.SimCombat.OrganDeath.01" : "Log.SimCombat.Die.01", Who(g, target)), Ally(target) ? LogTone.Danger : LogTone.Normal);
        if (target.Role == Role.Animal && attacker != null && (attacker.Diet == Diet.Carnivore ||
            attacker.Role == Role.Monster && Ecology.Of(attacker)?.Hunt == true))
            Nutrition.Hunt(g, attacker, target);
        Society.OnDeath(g, target, attacker);
        if (ModHooks.Active) ModHooks.Death(g, attacker, target);
        if (attacker is { Alive: true })
        {
            Traits.Trigger(g, attacker, TraitKind.Kill, attacker);
            Traits.Trigger(g, target, TraitKind.Death, attacker);
        }
        Scenarios.Evaluate(g, target, attacker);
        if (target.IsBoss || target.Role is Role.Demon or Role.Giant or Role.Beast && attacker != null)
        {
            string name = target.DisplayName(g);
            string text = attacker != null ? Loc.T("Boss.Slain", attacker.DisplayName(g), name) :
                Loc.T("Boss.Fallen", g.Site(target.SiteId)?.Name, name);
            WorldGen.Record(g, Loc.T("Boss.Hunt"), text, target.IsBoss ? target.SiteId : 0);
        }
    }

    internal static void Provoke(Game g, Actor target)
    {
        if (target is TrainingTarget) return;
        // Even a missed arrow gives away the point it was fired from.
        Actor p = g.Player;
        CreatureLore.Engage(g, p, target);
        target.Pursuit = new Sighting(p.Id, p.X, p.Y, p.Z, g.Turn);
        if (target.Hostile) return;
        target.Hostile = true;
        target.Companion = false;
        target.Affinity = -100;
        target.Alert = 12;
        StatusDefinitions.Wake(g, target);
        if (target.Role is not (Role.Resident or Role.Merchant or Role.Guard or Role.Recruit or Role.Captive)) return;
        Site? site = g.Site(target.SiteId);
        if (site is not { IsTown: true }) return;
        int response = 0;
        foreach (var actor in g.Actors)
        {
            if (!actor.Alive || actor.Companion || actor.SiteId != site.Id || actor == target || actor.Z != target.Z) continue;
            int outrage = Math.Clamp(25 + Personality.Change(actor, TraitEffect.Outrage), 1, 100);
            actor.Affinity = Math.Max(-100, actor.Affinity - outrage);
            if (actor.Role != Role.Guard || (site.Kind == SiteKind.Slum && actor.Distance(target.X, target.Y) > 4)) continue;
            actor.Alert = 36;
            StatusDefinitions.Wake(g, actor);
            actor.Hostile = true;
            actor.Pursuit = target.Pursuit;
            response++;
        }
        g.Log(response > 0 ? Loc.T("Log.SimCombat.Provoke.01", site.Name) : Loc.T("Log.SimCombat.Provoke.02"));
    }

    enum Hazard { Fire, Corrosion, Impact, Lightning }

    static void Wear(Game g, Actor owner, Item? item, Hazard hazard, int amount, bool magic = false, int? wholeWard = null)
    {
        if (item == null || ApplyWear(g, owner, item, hazard, amount, magic, wholeWard) is not { } damage) return;
        if (Ally(owner)) g.Log(Loc.T("Log.SimCombat.Wear.01", Who(g, owner), item.Label, damage) +
            (item.Durability == 0 ? Loc.T("Log.SimCombat.Wear.02") : ""), LogTone.Danger);
    }

    static string? ApplyWear(Game g, Actor owner, Item item, Hazard hazard, int amount, bool magic, int? wholeWard)
    {
        if (amount <= 0 || item.Durability <= 0 || item.Rarity == Rarity.Unique ||
            MaterialDefinitions.Of(item) is not { } material) return null;
        string? damage = hazard switch
        {
            Hazard.Fire when material.Burns => Loc.T("Text.SimCombat.Wear.01"),
            Hazard.Corrosion when material.Corrodes => Loc.T("Text.SimCombat.Wear.02"),
            Hazard.Lightning when material.Group == "gem" => Loc.T("Text.SimCombat.Wear.03"),
            Hazard.Impact when material.Brittle => item.Durability <= amount ? Loc.T("Text.SimCombat.Wear.04") : Loc.T("Text.SimCombat.Wear.05"),
            _ => null
        };
        if (damage == null || owner.Protection > 0) return null;
        var element = hazard switch { Hazard.Fire => "fire", Hazard.Corrosion => "poison", Hazard.Lightning => "lightning", _ => "physical" };
        int ItemWard(string name, int? ward = null) => (ward ?? Society.Resistance(owner, -1, name)) +
            item.GearEffects.Where(f => f.Kind == AffixKind.Resist && f.Target == name && !f.Whole).Sum(f => f.Value);
        amount = Scale(amount, ItemWard(element, wholeWard));
        if (magic) amount = Scale(amount, ItemWard("magic"));
        return ItemGuard.Damage(g, owner, item, amount) ? damage : null;
    }

    static void ExposeGear(Game g, Actor owner, Hazard hazard, int amount, bool magic = false)
    {
        foreach (var item in Society.Equipped(owner)) Wear(g, owner, item, hazard, amount, magic);
    }

    internal static void Strike(Game g, Actor attacker, Actor defender)
    {
        if (!attacker.Alive || attacker.Unconscious || !defender.Alive || defender.Distance(attacker) > 1) return;
        Item? right = attacker.Weapon is { Durability: > 0 } main &&
            Hands.CanHold(attacker, WearSlot.MainHand, main) ? main : null;
        Item? left = Gear.At(attacker, WearSlot.OffHand) is { Durability: > 0 } off && Hands.CanHold(attacker, WearSlot.OffHand, off) ? off : null;
        if ((right ?? left) != null && attacker.NaturalAttacks != null && EffectRoll(g, 4) == 0)
        {
            Blow(g, attacker, defender, null, false);
            return;
        }
        Blow(g, attacker, defender, right ?? left, false);
        if (right != null && left is { Durability: > 0 } && attacker.Alive && !attacker.Unconscious && defender.Alive &&
            Gear.At(attacker, WearSlot.OffHand) == left && Hands.Left(attacker))
            Blow(g, attacker, defender, left, true);
    }

    public static bool Attack(Game g, Actor target)
    {
        if (g.Player.Unconscious || target == g.Player || !target.Alive || target.Distance(g.Player) > 1) return false;
        Strike(g, g.Player, target);
        return true;
    }

    public static bool Cast(Game g, Actor target)
    {
        int bonus = Society.SpellPower(g.Player);
        if (bonus <= 0) { g.Log(Loc.T("Log.SimCombat.Cast.01")); return false; }
        if (!SpellStock.Check(g, g.Player, "fireArrow")) return false;
        if (!Mana.CanPay(g, g.Player, Talents.Cost(g.Player, "fireArrow"))) { g.Log(Loc.T("Log.SimCombat.Cast.02")); return false; }
        if (!Magic(g, target, SpellAmplification.Strength(g.Player, "fireArrow", bonus, false), true)) return false;
        return Mana.Pay(g, g.Player, "fireArrow", Talents.Cost(g.Player, "fireArrow"));
    }

    public static bool Magic(Game g, Actor target, int power, bool practice = false)
    {
        if (!g.Player.Alive || g.Player.Unconscious) return false;
        if (!target.Alive || target == g.Player || target.Distance(g.Player) > 8 ||
            !CanSee(g, target))
        {
            g.Log(Loc.T("Log.SimCombat.Magic.01"));
            return false;
        }
        Provoke(g, target);
        if (!practice || Talents.AimSpell(g, g.Player, "fireArrow"))
        {
            CombatVisuals.Spell(g, g.Player, target, "fireArrow");
            g.Log(Loc.T("Battle.FireArrow", Who(g, target)));
            ElementHit(g, g.Player, target, HitLocation(g, target), power, "fire", "fireArrow", true);
        }
        return true;
    }

    // The ray decides who is touched. The shared effect decides what happens to each victim.
    internal static void Breath(Game g, Actor caster, Actor target, EnemySkills.Technique rule, Essence effect)
    {
        if (Witnessed(g, caster, target))
            g.Log(Loc.T("Battle.Breath", Who(g, caster), EnemySkills.Label(rule.Id)), LogTone.Danger);
        bool fire = EnemySkills.Fiery(rule);
        List<(int, int)>? breath = g.Frames == null ? null : [];
        foreach (var (x, y) in SpellShapes.Breath(g, caster, target.X, target.Y))
        {
            breath?.Add((x, y));
            Actor? victim = g.Player.Distance(x, y, caster.Z) == 0 ? g.Player : g.Occupant(x, y, caster.Z);
            if (!fire && (victim == null || !victim.Alive)) continue;
            int power = rule.PowerMax == rule.Power ? rule.Power : g.Roll(rule.Power, rule.PowerMax + 1);
            int amount = SpellShapes.Strength(Shape.Breath, power);
            if (victim is { Alive: true }) EnemySkills.Impact(g, caster, victim, rule, effect, amount);
            if (fire) Ignite(g, x, y, caster.Z, caster, [EnemySkills.Contact(g, caster, rule, amount)], rule.Magic);
        }
        if (breath != null) CombatVisuals.Breath(g, caster.Z, breath);
    }

    internal static bool Skill(Game g, Actor caster, Actor target, string? charged = null)
    {
        int distance = caster.Distance(target);
        if (caster.Unconscious || caster.Cooldown > 0 || caster.Skills.Count == 0 || caster.Z != target.Z ||
            distance > EnemySkills.MaxRange && distance > EnemySkills.Reach(caster, 0) ||
            Perception.Hidden(caster, target) || !Clear(g, caster.X, caster.Y, target.X, target.Y, caster.Z)) return false;
        bool boss = caster.Role == Role.Boss;
        bool tactical = !boss && caster.Wits == Intellect.High;
        if (charged == null && !boss && !tactical && EnemySkills.Skip != 0 && g.Roll(EnemySkills.Skip) == 0) return false;
        string? known = charged ?? (tactical ? Tactics.BestSkill(g, caster, target, true) : g.Pick(caster.Skills));
        if (known == null) return false;
        if (EnemySkills.SpellFor(g, caster, known) is { } formula)
        {
            if (caster.Silenced > 0 || caster.Mp < Faiths.Cost(caster, formula.Cost)) return false;
            if (caster.Wits >= Intellect.Human && Tactics.FormulaScore(g, caster, target, formula, false) <= 0) return false;
            if (!Arcana.Cast(g, caster, target, formula)) return false;
            caster.Cooldown = g.Roll(3, 7);
            return true;
        }
        var rule = EnemySkills.Get(known);
        if (!EnemySkills.CanCast(g, caster, target, rule)) return false;
        if (charged == null && rule.Windup > 0)
        {
            caster.ChargingSkill = new(known, target.Id, rule.Windup, caster.Z);
            if (Witnessed(g, caster, target)) g.Log(Loc.T("Combat.Charging", Who(g, caster), known));
            return true;
        }
        if (rule.Custom)
        {
            EnemySkills.Cast(g, caster, target, rule);
            return true;
        }
        using var casting = new Traits.Casting(g, known == "fireArrow" ? Shape.Projectile : EnemySkills.Form(rule));
        string skill = known;
        if (SharedEffects.Skill(known, out var trait))
        {
            if (!boss && !tactical && caster.Wits == Intellect.Human &&
                Tactics.SharedScore(g, caster, target, known, trait) == 0) return false;
            var victim = Discipline.Harmful(trait) ? target : caster;
            caster.Cooldown = rule.Cooldown(g);
            caster.Mp -= Faiths.Cost(caster, rule.Cost);
            int basis = g.Roll(4, 9);
            int amount = Talents.Power(caster, basis);
            if (!Talents.AimSpell(g, caster, known, Witnessed(g, caster, victim), Talents.Difficulty(basis, trait))) return true;
            if (Witnessed(g, caster, victim)) g.Log(Loc.T("Log.SimCombat.Skill.01", Who(g, caster), Loc.Label(Flora.Label(trait))),
                victim != caster && Ally(victim) ? LogTone.Danger : LogTone.Normal);
            CombatVisuals.Spell(g, caster, victim, known);
            if (AnatomyRules.Lost(caster, BodySlot.Gland)) amount = Math.Max(1, amount / 2);
            Flora.Apply(g, victim, trait, SpellAmplification.Apply(caster, amount), caster, true, SharedEffects.Seed(g, known, caster.Id), announce: false);
            return true;
        }
        if (skill == "fireArrow") skill = "fire";
        if (skill == "heal") skill = "HealingSong";
        if (skill == "HealingSong" && caster.Wits >= Intellect.Human && caster.HasTrait("IsUndead")) return false;
        if (!ElementData.Attacks.ContainsKey(skill) && skill is not ("HealingSong" or "Tremor")) return false;
        string source = Who(g, caster) + Loc.Text("Runtime.SimCombat.Skill.01") + EnemySkills.Label(skill);
        if (skill != "HealingSong") CreatureLore.Engage(g, caster, target);
        int power = g.Roll(4, 9);
        if (AnatomyRules.Lost(caster, BodySlot.Gland)) power /= 2;
        caster.Cooldown = rule.Cooldown(g);
        if (!boss)
        {
            caster.Mp -= Faiths.Cost(caster, rule.Cost);
            int rank = caster.SpellRanks.GetValueOrDefault(known, 1);
            power += rank - 1;
            if (skill is "HealingSong" || known == "fireArrow" || ElementData.Attacks.GetValueOrDefault(skill)?.Magic == true)
            {
                int difficulty = Talents.Difficulty(power, skill == "HealingSong" ? Essence.AllHeal : null);
                power += Talents.SpellBonus(caster);
                if (!Talents.AimSpell(g, caster, known, Witnessed(g, caster, target), difficulty)) return true;
            }
        }
        if (skill != "HealingSong" && Witnessed(g, caster, target))
            g.Log(Loc.T("Log.SimCombat.Skill.01", Who(g, caster), Loc.Label(known)), Ally(target) ? LogTone.Danger : LogTone.Normal);
        switch (skill)
        {
            case "HealingSong":
                CombatVisuals.Spell(g, caster, caster, skill);
                Flora.Apply(g, caster, Essence.AllHeal, SpellAmplification.Apply(caster, Math.Max(4, power)),
                    caster, true, announce: false, element: "holy");
                if (!caster.HasTrait("IsUndead") && Witnessed(g, caster, target)) g.Log(source + Loc.T("Log.SimCombat.Skill.03"));
                break;
            case "Tremor":
                CombatVisuals.Spell(g, caster, target, skill);
                ExposeGear(g, target, Hazard.Impact, power * 3);
                Harm(g, caster, target, 4, power, source, "physical");
                Harm(g, caster, target, 5, power, source, "physical");
                break;
            default:
                int slot = skill switch
                {
                    "poison3" or "magic2" => 1,
                    "cold2" => g.Roll(2, 4),
                    _ => HitLocation(g, target)
                };
                int intensity = skill switch
                {
                    "fire2" => power + 2,
                    "poison3" or "poison2" => Math.Max(3, power - 5),
                    "magic2" => 0,
                    _ => power
                };
                if (known == "fireArrow" || ElementData.Attacks[skill].Magic)
                    intensity = SpellAmplification.Apply(caster, intensity);
                CombatVisuals.Spell(g, caster, target, known);
                ElementHit(g, caster, target, slot, intensity, skill, source, known == "fireArrow");
                break;
        }
        return true;
    }

}
