namespace Resanagia;

// Keep the character sheet and live combat on the same dice and modifiers.
internal readonly record struct DamageDice(int Count, int Sides, int Bonus)
{
    internal int Roll(Game g) => Sim.RollDice(g, Count, Sides, Bonus);
    internal int Average => (Count * (Sides + 1) + 1) / 2 + Bonus;
    public override string ToString() => $"{Count}d{Sides}" + (Bonus == 0 ? "" : Bonus.ToString("+0;-0"));
}

internal readonly record struct PhysicalAttack(DamageDice Dice, int Material, int Level, int Flat, bool Cursed)
{
    internal int Damage(int roll)
    {
        int power = (roll * Material + 50) / 100;
        if (Cursed) power /= 2;
        return Society.TrainedDamage(power + Flat, Level);
    }

    internal static PhysicalAttack For(Actor a, Item? weapon, bool ranged, int innate, int arrow = 0)
    {
        if (weapon is { Durability: <= 0 }) weapon = null;
        int attribute = Stats.Value(a, ranged ? Stat.Dexterity : Stat.Strength);
        var def = weapon == null ? null : ItemDefinitions.All.GetValueOrDefault(weapon.BaseId);
        bool bash = weapon != null && !ranged && Gear.Bow(weapon);
        int count = def?.DiceCount ?? 1;
        int sides = bash ? 2 : def?.DiceSides ?? 6;
        int bonus = (bash ? 0 : def?.DiceBonus ?? 0) + attribute / 6;
        if (weapon != null) bonus += weapon.Power - (def?.Power ?? 0) + weapon.Enhancement;
        var dice = new DamageDice(count, Math.Max(1, sides + attribute / 3 + Society.Bonus(a, "DiceSides")), bonus);
        int material = weapon == null ? 100 : MaterialDefinitions.Of(weapon)?.AttackPercent ?? 100;
        // A human's baseline attack (7) is already represented by the die.
        int flat = Math.Max(-2, innate - 7) + Society.Bonus(a, "Attack") + arrow;
        return new(dice, material, Society.Proficiency(a, weapon), flat, weapon?.Cursed == true);
    }
}

internal readonly record struct Protection(int Local, int Global, int Level, Item? Armor, Item? Shield)
{
    internal DamageDice Dice => new(1 + Math.Min(5, Local / 12 + Level / 12),
        6 + Local / 3 + Global / 3 + Level / 3, Local / 6 + Global / 6);

    internal static Protection At(Actor defender, int part)
    {
        int local = 0;
        Item? armor = null;
        var shield = Gear.At(defender, WearSlot.Shield);
        if (shield is { Durability: <= 0 }) shield = null;
        foreach (var item in Gear.Equipped(defender))
        {
            if (item.Kind != Kind.Armor || item.Durability <= 0 || !Society.Covers(defender, item, part)) continue;
            local += Society.EquipmentPower(item);
            if (armor == null || Society.EquipmentPower(item) > Society.EquipmentPower(armor)) armor = item;
        }
        int global = defender.Defense + Society.Defense(defender);
        if (AnatomyRules.Lost(defender, BodySlot.Shell)) global -= 4;
        var covering = armor ?? shield;
        int level = covering == null ? 0 : Talents.Level(defender, Society.ArmorSkill(covering));
        return new(local, Math.Max(0, global), level, armor, shield);
    }

    internal int Roll(Game g, Actor defender)
    {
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
