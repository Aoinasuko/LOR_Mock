namespace Resanagia;

// Fixed ratings do not earn XP. The actor stores the unmodified value;
// item, faith and temporary bonuses belong to the current loadout.
internal static class CombatValues
{
    public static int Value(Actor a, string id) => id switch
    {
        "DefenceValue" => Global(a),
        "DodgeValue" => Sim.Evasion(a),
        "AccuracyValue" => Sim.Accuracy(a),
        "PartsDefenceValue" => a.PartsDefenceValue + Faiths.Skill(a, "Status:PartsDefenceValue"),
        "AttackDiceBonus" => a.AttackDiceBonus + Modifier(a, "Status:AttackDiceBonus"),
        "AttackDamageBonus" => a.AttackDamageBonus + Modifier(a, "Status:AttackDamageBonus"),
        _ => SkillDefinitions.Status(id).For(a).Start + Modifier(a, SkillDefinitions.Status(id).Key)
    };

    internal static int Global(Actor a)
    {
        if (a is TrainingTarget) return 0;
        int defense = a.DefenceValue + Society.Defense(a);
        if (AnatomyRules.Lost(a, BodySlot.Shell)) defense -= 4;
        return Math.Max(0, defense);
    }

    internal static int Modifier(Actor a, string key) => Gear.SkillBonus(a, key) + Faiths.Skill(a, key);

    // A local enchantment covers precisely the same parts as its armor.
    internal static int Armor(Item item) => Society.EquipmentPower(item) + Gear.SkillBonus(item, "Status:PartsDefenceValue");
}

// Keep the character sheet and live combat on the same dice and modifiers.
internal readonly record struct DamageDice(int Count, int Sides, int Bonus)
{
    internal int Roll(Game g) => Sim.RollDice(g, Count, Sides, Bonus);
    internal int Average => (Count * (Sides + 1) + 1) / 2 + Bonus;
    public override string ToString() => $"{Count}d{Sides}" + (Bonus == 0 ? "" : Bonus.ToString("+0;-0"));
}

// The second roll is a separate strike, never a flat bonus to the first.
internal readonly record struct WeaponRolls(PhysicalAttack Primary, PhysicalAttack? OffHand)
{
    internal int Average => Primary.Average + (OffHand?.Average ?? 0);
    public override string ToString() => OffHand is { } other
        ? $"{Primary.Expression} / {other.Expression}" : Primary.Expression;
}

internal readonly record struct PhysicalAttack(DamageDice Dice, int Material, int Level, int Flat, bool Cursed)
{
    internal int Average => Damage(Dice.Average);

    // Keep multipliers and flat additions in their combat order. Skill,
    // attack method and target defence are applied after the roll.
    internal string Expression
    {
        get
        {
            if (Material == 100 && !Cursed)
                return (Dice with { Bonus = Dice.Bonus + Flat }).ToString();
            var text = Dice.Bonus == 0 ? Dice.ToString() : $"({Dice})";
            if (Material != 100) text += $"×{Material}%";
            if (Cursed) text += "÷2";
            return text + (Flat == 0 ? "" : Flat.ToString("+0;-0"));
        }
    }

    internal static WeaponRolls Loadout(Actor a)
    {
        Item? main = a.Weapon is { Durability: > 0 } right ? right : null;
        Item? off = Gear.At(a, WearSlot.OffHand) is { Durability: > 0 } left ? left : null;
        return new(Preview(a, main ?? off), main != null && off != null ? Preview(a, off) : null);
    }

    internal static PhysicalAttack Preview(Actor a, Item? weapon) =>
        For(a, weapon, weapon != null && Gear.Bow(weapon));

    internal int Damage(int roll)
    {
        int power = Util_Ratio.RoundPercent(roll, Material);
        if (Cursed) power /= 2;
        return Society.TrainedDamage(power + Flat, Level);
    }

    internal static PhysicalAttack For(Actor a, Item? weapon, bool ranged, AttackMethod? natural = null, int arrow = 0)
    {
        if (weapon is { Durability: <= 0 }) weapon = null;
        int attribute = Stats.Value(a, ranged ? Stat.Dexterity : Stat.Strength);
        var def = weapon == null ? null : ItemDefinitions.All.GetValueOrDefault(weapon.BaseId);
        bool bash = weapon != null && !ranged && Gear.Bow(weapon);
        int count = def?.DiceCount ?? 1;
        int sides = bash ? 2 : def?.DiceSides ?? 6;
        int bonus = (bash ? 0 : def?.DiceBonus ?? 0) + attribute / 6;
        if (weapon != null) bonus += weapon.Power - (def?.Power ?? 0) + weapon.Enhancement;
        sides += attribute / 3 + CombatValues.Value(a, "AttackDiceBonus") + (natural?.AttackDiceBonus ?? 0);
        bonus += CombatValues.Value(a, "AttackDamageBonus");
        var dice = new DamageDice(count, Math.Max(1, sides), bonus);
        int material = weapon == null ? 100 : MaterialDefinitions.Of(weapon)?.AttackPercent ?? 100;
        return new(dice, material, Society.Proficiency(a, weapon), arrow, weapon?.Cursed == true);
    }
}

internal readonly record struct Protection(int Local, int Global, int Level, Item? Armor, Item? Shield)
{
    internal DamageDice Dice => new(1 + Math.Min(5, Local / 12 + Level / 12),
        6 + Local / 3 + Global / 3 + Level / 3, Local / 6 + Global / 6);

    internal static Protection At(Actor defender, int part)
    {
        int local = CombatValues.Value(defender, "PartsDefenceValue");
        Item? armor = null;
        var shield = Gear.At(defender, WearSlot.Shield);
        if (shield is { Durability: <= 0 }) shield = null;
        foreach (var item in Gear.Equipped(defender))
        {
            if (item.Kind != Kind.Armor || item.Durability <= 0 || !Society.Covers(defender, item, part)) continue;
            local += CombatValues.Armor(item);
            if (armor == null || Society.EquipmentPower(item) > Society.EquipmentPower(armor)) armor = item;
        }
        var covering = armor ?? shield;
        int level = covering == null ? 0 : Talents.Level(defender, Society.ArmorSkill(covering));
        return new(Math.Max(0, local), CombatValues.Global(defender), level, armor, shield);
    }

    internal int Roll(Game g, Actor defender)
    {
        if (defender is TrainingTarget) return 0;
        int amount = Dice.Roll(g);
        Train(g, defender);
        return amount;
    }

    // Thrown objects and physical techniques don't enter the weapon strike path.
    internal static int Absorb(Game g, Actor defender, int part, int power) =>
        power <= 0 ? 0 : Math.Max(1, power - At(defender, part).Roll(g, defender));

    internal void Train(Game g, Actor defender)
    {
        if (Armor != null) Talents.Train(g, defender, Society.ArmorSkill(Armor));
        if (Shield != null && (Armor == null || Society.ArmorSkill(Shield) != Society.ArmorSkill(Armor)))
            Talents.Train(g, defender, Society.ArmorSkill(Shield));
    }
}
