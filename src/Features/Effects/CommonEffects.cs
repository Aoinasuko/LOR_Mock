namespace Resanagia;

// One resolver for spells, weapons, food, monster skills and environmental doses.
// A stamped dose carries its original element and wound across all these paths.
internal static class CommonEffects
{
    internal static (int Sides, int Bonus) DamageDice(int power) => (6 + power / 3, power / 6);

    internal static string DamageText(int power)
    {
        var (sides, bonus) = DamageDice(power);
        return $"1d{sides}" + (bonus == 0 ? "" : $"+{bonus}");
    }

    internal static int RollDamage(Game g, int power)
    {
        var (sides, bonus) = DamageDice(power);
        return Sim.RollDice(g, 1, sides, bonus, effect: true);
    }

    internal static bool Handles(Essence e) => e is >= Essence.Regen and <= Essence.Tick or
        Essence.Heal or Essence.Miasma or Essence.Identify or Essence.Reforge or Essence.Charge or
        Essence.Magnet or Essence.Sleep or Essence.Paralysis or Essence.Pain or Essence.Poison;

    internal static int InternalPart(Game g, Actor a)
    {
        int count = 0, part = -1;
        if (a.PartParents is { } parents)
            for (int i = 0; i < parents.Length; ++i)
                if (parents[i] >= 0 && a.Hp[i] > 0 && Sim.EffectRoll(g, ++count) == 0) part = i;
        if (part >= 0) return part;
        int core = AnatomyRules.Index(a, BodySlot.Core);
        if (core >= 0 && a.Hp[core] > 0) return core;
        if (a.Hp.Length > 1 && a.Hp[1] > 0) return 1;
        return Array.FindIndex(a.Hp, hp => hp > 0);
    }

    static int RandomPart(Game g, Actor a)
    {
        int first = Sim.EffectRoll(g, a.Hp.Length);
        for (int i = 0; i < a.Hp.Length; ++i)
        {
            int slot = (i + first) % a.Hp.Length;
            if (a.Hp[slot] > 0) return slot;
        }
        return 1;
    }

    internal static bool Apply(Game g, Actor target, Essence effect, int power, Actor? source,
        bool magic, int seed, int? contact, string? element, string? wound, bool internalHit, bool announce, Item? appraisal, HitSpell? followUp = null)
    {
        var def = SharedEffects.Of(effect);
        bool undead = target.HasTrait("IsUndead");
        if (effect == Essence.Sleep && undead || effect == Essence.TurnUndead &&
            (!undead || target.IsBoss || target.IsPackLeader || target.UniqueNpcId != null ||
             target.Role is Role.Boss or Role.Demon or Role.Giant)) return false;

        if (string.IsNullOrEmpty(element)) element = def.Element;
        int slot = contact ?? (internalHit ? effect == Essence.Damage ? InternalPart(g, target) : RandomPart(g, target)
            : Sim.HitLocation(g, target));
        if ((uint)slot >= target.Hp.Length) return false;

        // A lingering flame rerolls its damage on contact, from the original power.
        int contactPower = power;
        if (effect == Essence.Damage) power = RollDamage(g, power);
        bool inversion = undead && effect is Essence.Heal or Essence.AllHeal && element == "holy";
        if (def.Harmful || inversion)
        {
            CreatureLore.Engage(g, source, target);
            if (source == g.Player && target != source && !target.Hostile && !target.Companion) Sim.Provoke(g, target);
            int spell = magic && element != "magic" ? Sim.Resistance(target, slot, "magic") : 0;
            if (!def.IgnoresResistance && !inversion && effect is not (Essence.Damage or Essence.Sword or Essence.ShutterHex))
            {
                int chance = effect switch
                {
                    Essence.DeathSentence => Math.Min(95, 30 + 3 * (power - 1)),
                    Essence.Death => Math.Min(95, 20 + 3 * (power - 1)),
                    Essence.TurnUndead => Math.Clamp(50 + 3 * power - target.Level, 0, 95),
                    _ => 100
                };
                int ward = Sim.Resistance(target, slot, element);
                int adjusted = Sim.Scale(Sim.Scale(chance, ward), spell);
                if (effect is Essence.Death or Essence.DeathSentence or Essence.TurnUndead) adjusted = Math.Min(95, adjusted);
                if (!Sim.Applies(g, adjusted, 0)) return false;
                if (effect is not (Essence.Miasma or Essence.Death or Essence.DeathSentence or Essence.TurnUndead))
                    power = Sim.Scale(Sim.Scale(power, ward), spell);
            }
            else if (!def.IgnoresResistance) power = Sim.Scale(power, spell);
            if (power <= 0) return false;
        }

        if (effect == Essence.Miasma)
        {
            if (undead || MiasmaInfection.Infected(target, element)) return false;
            MiasmaInfection.Seed(g, target, effect, element, power, source, magic);
            return true;
        }
        if (announce && Sim.Witnessed(g, source, target))
        {
            var who = target == g.Player ? Loc.T("Log.PlantEffects.ApplyCore.01") : target.DisplayName(g);
            if (effect is Essence.Heal or Essence.AllHeal && !inversion) g.Log(Loc.T("Battle.Heal", who), LogTone.Recovery);
            else g.Log(Loc.T("Battle.Effect", who, Loc.Label(def.Name)));
        }

        if (Auras.Timed(effect))
        {
            Auras.Grant(target, effect, power);
            return true;
        }
        if (element == "fire" && effect is Essence.Damage or Essence.Sword)
            Sim.Ignite(g, target.X, target.Y, target.Z, source,
                [new Dose(effect, contactPower, 100) { Element = element, Wound = wound ?? "Burn", Seed = seed, OnHit = followUp }], magic);
        int before = target.Hp[slot];
        switch (effect)
        {
            case Essence.Heal or Essence.AllHeal:
                if (inversion)
                {
                    Sim.WoundHit(g, source, target, slot, power, element, "Burn", def.Name);
                    return target.Hp[slot] < before;
                }
                target.CareWound = null;
                target.CareSlot = -1;
                Sim.Heal(g, target, power, source, effect == Essence.Heal ? slot : null);
                break;
            case Essence.Regen:
                Sim.Regenerate(target, slot, power);
                break;
            case Essence.Damage:
                if (element == "physical" && !magic && !internalHit && source != null && source != target)
                    power = Protection.Absorb(g, target, slot, power);
                Sim.WoundHit(g, source, target, slot, power, element,
                    string.IsNullOrEmpty(wound) ? WoundDefinitions.ForElement(element, seed) : wound, def.Name);
                return target.Hp[slot] < before;
            case Essence.Sword:
                Sim.WoundHit(g, source, target, slot, power, "physical", "Cut", def.Name, 10);
                if (target.Alive && target.Hp[slot] > 0)
                    Sim.WoundHit(g, source, target, slot, power, element, WoundDefinitions.ForElement(element, seed), def.Name, 10);
                return target.Hp[slot] < before;
            case Essence.Tick:
                HitSpells.Schedule(g, target, power, seed, followUp);
                break;
            case Essence.ShutterHex:
                Hex(g, source, target, slot, power, def.Name);
                break;
            case Essence.Poison:
                Sim.AddPoison(g, target, power, source);
                break;
            case Essence.Sleep:
                StatusDefinitions.Sleep.Apply(g, target, power, source?.Id);
                break;
            case Essence.Paralysis:
                StatusDefinitions.Paralysis.Apply(g, target, power, source?.Id);
                break;
            case Essence.Stone:
                StatusDefinitions.Petrification.Apply(g, target, power, source?.Id);
                break;
            case Essence.Pain or Essence.Relief:
                Sim.ChangePain(target, effect == Essence.Relief ? -power : power);
                break;
            case Essence.DeathSentence:
                var clock = target.BodyClock ??= new();
                if (clock.Doom > 0 && clock.Doom <= 10) break;
                clock.Doom = 10;
                clock.DoomSource = source?.Id;
                clock.DoomPower = power;
                break;
            case Essence.Death or Essence.TurnUndead:
                Sim.KillByVitality(g, source, target, def.Name);
                break;
            case Essence.RemoveCurse:
                Auras.Purify(g, target, power);
                break;
            case Essence.ManaHeal:
                target.Mp = Math.Min(target.MaxMp, target.Mp + power);
                break;
            case Essence.ManaLost:
                int shortage = power - target.Mp;
                target.Mp = Math.Max(0, -shortage);
                if (shortage > 0) Sim.BodyHit(g, source, target, slot, shortage, def.Name, "Bruise");
                break;
            case Essence.Identify:
                return Identify(g, source, target, power, appraisal);
            default:
                return ApplyItem(g, source, target, slot, target.X, target.Y, target.Z, effect, power);
        }
        return true;
    }

    static void Hex(Game g, Actor? source, Actor target, int slot, int power, string name)
    {
        int bursts = target.BodyClock?.CurseCount ?? 0;
        int x = target.X, y = target.Y, z = target.Z;
        Sim.WoundHit(g, source, target, slot, power, "holy", "Burn", name);
        if (bursts <= 0) return;
        bool Visible(int u, int v) => Sim.Clear(g, x, y, u, v, z);
        var victims = g.Actors.Append(g.Player).Append(target)
            .Where(a => a.Alive && a.Distance(x, y, z) <= 3 && Visible(a.X, a.Y)).Distinct().ToArray();
        for (int i = 0; i < bursts; ++i)
        {
            if (g.Frames != null) CombatVisuals.Impact(g, target, name, Visible);
            foreach (var a in victims)
            {
                if (!a.Alive) continue;
                int strength = Math.Max(1, power - power * a.Distance(x, y, z) / 6);
                Flora.Apply(g, a, Essence.Damage, strength, source, true, announce: false, element: "holy", wound: "Burn", reflectable: false);
            }
        }
    }

    static bool Identify(Game g, Actor? source, Actor target, int power, Item? selected)
    {
        if (source == g.Player && target != source)
        {
            CreatureLore.Observe(g, target);
            if (g.CreatureRecords.TryGetValue(target.Id, out var observed)) observed.Stage = 3;
            return true;
        }
        var item = selected ?? target.Bag.Concat(Gear.Equipped(target)).FirstOrDefault(i =>
            !Markets.Unpaid(i) && (target == g.Player ? PlantKnowledge.NeedsAppraisal(g, i) : !i.Identified));
        if (item == null) return false;
        if (item.Kind is Kind.Weapon or Kind.Armor &&
            !Sim.Applies(g, Math.Clamp(95 + 4 * power - item.Level / 2 - 10 * (int)item.Rarity, 5, 100), 0))
        {
            if (target == g.Player) g.Log(Loc.T("Identify.Failed"));
            return false;
        }
        Society.RecallName(g, target, item);
        return true;
    }

    internal static bool ApplyItem(Game g, Actor? source, Actor? target, int slot, int x, int y, int z,
        Essence effect, int power)
    {
        bool Here(Item i) => i.X == x && i.Y == y && i.Z == z && !Markets.Unpaid(i);
        if (effect == Essence.Magnet)
        {
            if (source == null) return false;
            if (target != null && source != target && Sim.Applies(g, Math.Min(95, 10 + 3 * power), 0))
            {
                var loose = target.Bag.Where(i => !Markets.Unpaid(i) && !Detention.Locked(g, i) && i.Kind != Kind.Blood).ToArray();
                if (loose.Length != 0)
                {
                    var item = loose[Sim.EffectRoll(g, loose.Length)];
                    target.Bag.Remove(item);
                    if (target.QuiverId == item.Id) target.QuiverId = 0;
                    Society.DropAt(g, target, item);
                }
            }
            if (source.Z != z) return false;
            var items = g.Ground.Where(Here).ToArray();
            if (items.Length == 0) return false;
            foreach (var (u, v) in Sim.Line(x, y, source.X, source.Y))
            {
                if (g.At(u, v, z).Opaque) break;
                foreach (var i in items) (i.X, i.Y) = (u, v);
            }
            return true;
        }
        bool Suitable(Item item) => item.Kind is Kind.Weapon or Kind.Armor && effect switch
        {
            Essence.RemoveItemCurse => item.Cursed,
            Essence.ItemCurse => !item.Cursed,
            Essence.Charge => item.Durability < 100,
            _ => true
        };
        var gear = target == null ? null : Gear.Equipped(target)
            .Where(i => Society.Covers(target, i, slot) && Suitable(i))
            .MinBy(i => i.Durability);
        var chosen = gear ?? (effect is Essence.ItemCurse or Essence.RemoveItemCurse ? null :
            g.Ground.FirstOrDefault(i => Here(i) && Suitable(i)));
        if (chosen == null)
        {
            if (effect == Essence.Charge &&
                (target?.Bag.FirstOrDefault(Wands.NeedsCharge) ?? g.Ground.FirstOrDefault(i => Here(i) && Wands.NeedsCharge(i))) is { } wand)
            {
                wand.Charges = Math.Min(wand.MaxCharges, wand.Charges + power);
                return true;
            }
            return false;
        }
        int level = Math.Max(1, chosen.Level);
        switch (effect)
        {
            case Essence.ItemCurse when power * 6 >= level:
                chosen.Cursed = true;
                chosen.CursePower = power;
                break;
            case Essence.RemoveItemCurse when power >= chosen.CursePower:
                chosen.Cursed = false;
                chosen.CursePower = 0;
                break;
            case Essence.EquipBreak:
                ItemGuard.Damage(g, target ?? source ?? g.Player, chosen, power * 3 >= level ? chosen.Durability : 2 * power);
                break;
            case Essence.Reforge:
                chosen.Enhancement += Math.Clamp(1 + power / (4 + level / 4), 1, 3);
                if (gear != null) Stats.Refresh(target!);
                break;
            case Essence.Charge:
                chosen.Durability = Math.Min(100, chosen.Durability + Math.Max(1, 10 * power / (1 + level / 10)));
                if (gear != null) Stats.Refresh(target!);
                break;
            default: return false;
        }
        return true;
    }
}

public static partial class Sim
{
    internal static void ApplyGround(Game g, Actor? source, int x, int y, int z, Dose dose)
    {
        if (dose.Effect is not (Essence.Magnet or Essence.EquipBreak or Essence.Reforge or Essence.Charge) ||
            dose.Power <= 0 || !Applies(g, dose.Chance, 0)) return;
        if (CommonEffects.ApplyItem(g, source, null, -1, x, y, z, dose.Effect, dose.Power) &&
            source != null && dose.OnHit is { } hit && HitSpells.Form(hit) == Shape.Self)
            HitSpells.Fire(g, source, source, hit, dose.Seed);
    }
}
