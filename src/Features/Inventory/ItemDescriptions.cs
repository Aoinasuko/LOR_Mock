namespace Resanagia;

public static partial class Society
{
    static string DescribeGear(Item item)
    {
        var material = MaterialDefinitions.Of(item);
        int power = EquipmentPower(item);
        string stats = item.Durability > 0 ? $"{Loc.Label(item.Effect)}+{power}" : Loc.T("Text.SocietyEquipment.DescribeGear.02");
        return Loc.T("Text.SocietyEquipment.DescribeGear.03", Loc.Label(item.Material), stats, item.Durability, material?.Properties);
    }

    public static string Describe(Item item) => item.Cursed
        ? Loc.T("GearCurse.Hint") + "\n" + DescribeItem(item) : DescribeItem(item);

    static string DescribeItem(Item item)
    {
        if (item.Kind == Kind.Gold) return Loc.T("Gold.Description");
        if (Journals.IsPage(item))
        {
            string summary = (Journals.Count(item) is { Length: > 0 } count ? count + "\n" : "") + Loc.T("Journal.Hint");
            return item.Entries is { Count: > 0 } notes
                ? summary + "\n\n" + string.Join("\n", notes.Take(3).Select(n => Grid.Cut(n.Title, 44)))
                : summary;
        }
        if (!item.Identified)
            return Loc.T(item.NameKnown ? "Text.SocietyEquipment.Describe.01" : "Text.SocietyEquipment.Describe.02") + Journals.Reference(item);
        if (PotionMixing.Failed(item)) return Loc.T("Mix.Inert");
        if (item.Kind == Kind.Arrow) return Arrows.Describe(item);
        if (item.Kind == Kind.Seed && item.FloraWorld is { } world)
            return PlantKnowledge.Details(world, item);
        if (item.Kind == Kind.Potion && item.Formula is { Spell: false } medicine)
            return Discipline.Describe(medicine, Discipline.Bonus(item)) +
                (Effect_Enhance.Targeted(medicine) ? "\n" + Arcana.AimHint(medicine) : "");
        if (item.Kind == Kind.Corpse)
            return item.Spoiled || item.Serving == null ? Loc.T("Corpse.NoMeat") :
                Cooking.Warning(item.Serving) + Loc.T("Text.SocietyEquipment.Describe.05");
        if (item.BaseId.StartsWith(Cooking.Prefix, StringComparison.Ordinal) && item.Kind is Kind.Tool or Kind.Ingredient)
            return item.Kind == Kind.Tool ? Loc.T("Text.SocietyEquipment.Describe.06") :
                Loc.T("Text.SocietyEquipment.Describe.07");
        if (item.Kind == Kind.Sign) return item.Inscription.Length == 0 ? Loc.T("Text.SocietyEquipment.Describe.08") : item.Inscription;
        if (item.Kind == Kind.Cage) return Loc.T("Text.SocietyEquipment.Describe.09");
        if (Arrows.Oil(item.Effect)) return Loc.T("Text.SocietyEquipment.Describe.10") + Arrows.Preview(item);
        if (LightSources.IsSource(item)) return LightSources.Description(item);
        if (item.Kind == Kind.Container || item.WonderId.Length > 0) return Wonders.Describe(item);
        if (item.Effect == "Blank") return Loc.T("Text.SocietyEquipment.Describe.11");
        if (item.Kind is Kind.Book or Kind.Scroll && item.Formula is { Spell: true } spell)
            return Arcana.Describe(item, spell);
        if (item.Kind == Kind.Wand && item.Formula is { Spell: true } bound)
            return Wands.Describe(item, bound);
        string effect = item.Effect;
        return item.Kind switch
        {
            Kind.Armor or Kind.Weapon => DescribeGear(item),
            Kind.Manual => Loc.T("Manual.Hint"),
            Kind.Food => Nutrition.Describe(item),
            Kind.Potion when effect == "mana" => Loc.T("Text.SocietyEquipment.Describe.13", item.EffectivePower),
            Kind.Potion when effect == "antidote" => Loc.T("Text.SocietyEquipment.Describe.14", item.EffectivePower, item.EffectivePower / 2),
            Kind.Potion when effect == "mutation" => Loc.T("Text.SocietyEquipment.Describe.15"),
            Kind.Potion when effect == "water" => Loc.T("Text.SocietyEquipment.Describe.16"),
            Kind.Potion when effect == "venom" => Loc.T("Text.SocietyEquipment.Describe.17"),
            Kind.Potion => Loc.T("Text.SocietyEquipment.Describe.18", item.EffectivePower),
            Kind.Scroll => effect switch
            {
                "heal" => Loc.T("Text.SocietyEquipment.Describe.21", 8 + item.EffectivePower * 2),
                "ward" => Loc.T("Text.SocietyEquipment.Describe.22", 30 + item.EffectivePower * 5),
                "light" => Loc.T("Text.SocietyEquipment.Describe.23", 120 + 15 * item.EffectivePower),
                Recall.Spell => Loc.T("Recall.Description"),
                Wands.ChargeSpell => Loc.T("Text.SocietyEquipment.Describe.24", 1 + item.EffectivePower),
                _ => Loc.T("Text.SocietyEquipment.Describe.25")
            },
            Kind.Book => Loc.T("Text.SocietyEquipment.Describe.26", Loc.Label(item.Effect), item.EffectivePower) +
                (effect == Wands.ChargeSpell ? Loc.T("Text.SocietyEquipment.Describe.27") : Spellcraft.Details(effect)),
            Kind.Material => Loc.T("Text.SocietyEquipment.Describe.28"),
            Kind.Blood => Loc.T("Text.SocietyEquipment.Describe.29"),
            Kind.Tool => Loc.Xml("Items", item.BaseId, "description", ItemDefinitions.All.GetValueOrDefault(item.BaseId)?.Description ?? effect).Replace("{power}",
                (ItemDefinitions.Behavior(item) is Item_Expedition tool ? tool.Strength(item) : item.EffectivePower).ToString()),
            _ => effect
        };
    }
}
