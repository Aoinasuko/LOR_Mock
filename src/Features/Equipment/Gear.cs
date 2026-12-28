using System.Xml.Linq;

namespace Resanagia;

public enum WearSlot { MainHand, OffHand, Shield, Head, Body, Arms, Legs, Feet, Ring, LeftRing, Neck, Pet, LightSource }
public enum AffixKind { Bonus, Resist, Slayer, Burst, Sense, Skill, Immunity, Elemental }
public sealed record GearEffect(AffixKind Kind, string Target, int Value, bool Special = false, bool Whole = false, int Chance = 0);

public partial class Actor
{
    public Dictionary<WearSlot, Item> OtherGear = [];
}

public partial class Item
{
    // Generated effects are immutable, so a workshop copy cannot change the template.
    public GearEffect[] Affixes = [];
}

internal enum WeaponStyle { Blade, Blunt, Bow }

internal static class Gear
{
    sealed record Shape(WearSlot Slot, WeaponStyle Style, int Range);
    sealed record Count(int Min, int Max, int SpecialMin, int SpecialMax);
    sealed record Pattern(string Id, AffixKind Kind, string Target, WearSlot? Slot, int Admission,
        int Min, int Max, int UniqueMin, int UniqueMax, int NegativeChance, int WholeChance,
        int Chance, Essence? Shared, string? ItemName)
    {
        internal bool Allows(int sign) => sign > 0 ? NegativeChance < 100 : NegativeChance > 0;
        internal bool Admitted(Random rng) => (Admission == 100 || rng.Next(100) < Admission) &&
            (Shared is not { } shared || SharedEffects.Admitted(shared, rng.Next(100)));
    }
    static readonly Dictionary<string, Shape> shapes = [];
    static readonly Dictionary<Rarity, Count> counts = [];
    static readonly Dictionary<string, Pattern> patterns = [];
    static readonly Dictionary<WearSlot, Pattern[]> candidates = [];
    static readonly string[] bonuses = ["Speed", "Regeneration", "Magic",
        SpellAmplification.Target, "Vitality", "Mana", "Reflection", "Luck", "Levitation"];
    static readonly string[] immunities = ["Poison", "Sleep", "Paralysis", "Petrification", "Hallucination", "Blind", "Mist"];
    internal static bool SlayerFlag(string target) => target is "IsHuman" or "IsFairy" or "IsUndead" or "IsDragon";

    public static void Load()
    {
        shapes.Clear();
        foreach (var e in XmlData.Root("Weapons.xml", "Weapons").Elements())
        {
            var style = e.Choice<WeaponStyle>("style");
            if (e.Attribute("slot") != null ||
                (style != WeaponStyle.Bow && e.Attribute("range") != null))
                throw e.Error(Loc.Text("Runtime.Gear.Load.01"));
            shapes.Add(e.Required("id"), new(WearSlot.MainHand, style,
                style == WeaponStyle.Bow ? e.Number("range", 2, 20) : 1));
        }
        foreach (var e in XmlData.Root("Armor.xml", "Armors").Elements())
        {
            var slot = e.Choice<WearSlot>("slot");
            if (slot is WearSlot.MainHand or WearSlot.OffHand or WearSlot.LeftRing or WearSlot.LightSource ||
                e.Attribute("style") != null || e.Attribute("hands") != null || e.Attribute("range") != null)
                throw e.Error(Loc.Text("Runtime.Gear.Load.02"));
            shapes.Add(e.Required("id"), new(slot, WeaponStyle.Blunt, 0));
        }
        if (!shapes.Values.Any(s => s.Slot == WearSlot.MainHand && s.Style != WeaponStyle.Bow) ||
            !shapes.Values.Any(s => s.Slot == WearSlot.Body))
            throw new InvalidDataException(Loc.Text("Runtime.Gear.Load.03"));
        LoadEnchantments(XmlData.Root("Enchantments.xml", "Enchantments"));
    }

    internal static void LoadEnchantments(XElement root)
    {
        root.Only();
        counts.Clear();
        patterns.Clear();
        candidates.Clear();
        foreach (var e in root.Elements())
        {
            if (e.Name == "Count" && !e.HasElements)
            {
                e.Only("rarity", "normalMin", "normalMax", "specialMin", "specialMax");
                var rarity = e.Choice<Rarity>("rarity");
                int min = e.Number("normalMin", 1, 20), specialMin = e.Number("specialMin", rarity == Rarity.Unique ? 1 : 0, 10);
                var count = new Count(min, e.Number("normalMax", min, 20), specialMin, e.Number("specialMax", specialMin, 10));
                if ((rarity != Rarity.Unique && count.SpecialMax > 0) || !counts.TryAdd(rarity, count))
                    throw e.Error(Loc.Text("Runtime.Gear.LoadEnchantments.01"));
            }
            else if (e.Name == "Candidates" && patterns.Count == 0) ReadPool(e);
            else throw e.Error(Loc.Text("Runtime.Gear.LoadEnchantments.02"));
        }
        if (counts.Count != Enum.GetValues<Rarity>().Length || patterns.Count == 0)
            throw root.Error(Loc.Text("Runtime.Gear.LoadEnchantments.03"));
        foreach (var slot in shapes.Values.Select(s => s.Slot).Distinct())
        {
            var options = patterns.Values.Where(p => p.Slot == null || p.Slot == slot).ToArray();
            if (!options.Any(p => p.Allows(1))) throw root.Error(Loc.Text("Runtime.Gear.ReadPool.07"));
            candidates.Add(slot, options);
        }
    }

    static void ReadPool(XElement pool)
    {
        pool.Only();
        foreach (var e in pool.Elements())
        {
            if (e.HasElements || !Enum.TryParse<AffixKind>(e.Name.ToString(), out var kind))
                throw e.Error(Loc.Text("Runtime.Gear.ReadPool.01"));
            e.Only("id", "target", "slot", "admission", "min", "max", "uniqueMin", "uniqueMax",
                "negativeChance", "wholeChance", "chance", "itemName");
            string key = e.Required("id"), target = e.Required("target");
            string? itemName = e.IfPresent("itemName") is { } label ? Loc.Xml("Enchantments", key, "itemName", label) : null;
            WearSlot? slot = e.Attribute("slot") == null ? null : e.Choice<WearSlot>("slot");
            int admission = e.IntOr("admission", 100, 1, 100);
            int min = e.Number("min", 1, 100), max = e.Number("max", min, 100);
            int uniqueMin = e.IntOr("uniqueMin", min, min, 100);
            int uniqueMax = e.IntOr("uniqueMax", Math.Max(max, uniqueMin), Math.Max(max, uniqueMin), 100);
            int negative = e.IntOr("negativeChance", 0, 0, 100);
            int whole = e.IntOr("wholeChance", 0, 0, 100);
            if (slot is WearSlot.OffHand or WearSlot.LeftRing ||
                negative > 0 && kind is not (AffixKind.Bonus or AffixKind.Resist or AffixKind.Skill))
                throw e.Error(Loc.Text("Runtime.Gear.ReadPool.03"));
            if (kind == AffixKind.Sense && (target is not ("Infrared" or "Telepathy") || uniqueMax > 20))
                throw e.Error(Loc.Text("Runtime.Gear.ReadPool.04"));
            Essence? shared = kind == AffixKind.Burst && SharedEffects.Skill(target, out var effect) ? effect : null;
            if (kind == AffixKind.Bonus && !bonuses.Contains(target) ||
                kind == AffixKind.Skill && !SkillDefinitions.Has(target) ||
                kind == AffixKind.Immunity && !immunities.Contains(target) ||
                kind is AffixKind.Resist or AffixKind.Burst or AffixKind.Elemental && shared == null && !ElementData.Names.Contains(target) ||
                kind == AffixKind.Slayer && !SlayerFlag(target) && !CreatureDefinitions.Enemies.Any(c => c.Name == target) &&
                    !Family.HasRace(target) && !CreatureDefinitions.Wildlife.SelectMany(row => row).Any(c => c.Name == target))
                throw e.Error(Loc.T("Runtime.Gear.ReadPool.05", target));
            if (kind != AffixKind.Resist && e.Attribute("wholeChance") != null ||
                kind != AffixKind.Burst && e.Attribute("chance") != null ||
                kind == AffixKind.Resist && uniqueMax > 20)
                throw e.Error(Loc.Text("Runtime.Gear.ReadPool.06"));
            if (shared is { } id && (SharedEffects.Of(id).Pool == 0 || !SharedEffects.Allows(id, EffectSource.Other))) continue;
            var p = new Pattern(key, kind, target, slot, admission, min, max, uniqueMin, uniqueMax, negative, whole,
                kind == AffixKind.Burst ? e.Number("chance", 1, 100) : 0, shared, itemName);
            if (!patterns.TryAdd(key, p)) throw e.Error(Loc.T("Runtime.Gear.ReadPool.02", key), "id");
        }
    }

    internal static GearEffect MaterialEffect(string id, int value)
    {
        if (!patterns.TryGetValue(id, out var p) || p.Slot != null || !p.Allows(1) || value <= 0 ||
            p.Kind == AffixKind.Resist && value > 20)
            throw new InvalidDataException(Loc.T("Runtime.Gear.ReadPool.05", id));
        return new(p.Kind, p.Target, value, Whole: p.Kind == AffixKind.Resist, Chance: p.Chance);
    }

    static string Prefix(GearEffect effect, WearSlot slot)
    {
        if (candidates[slot].FirstOrDefault(p => p.Kind == effect.Kind && p.Target == effect.Target &&
            p.Allows(effect.Value))?.ItemName is { } name) return name;
        if (effect.Kind == AffixKind.Burst && SharedEffects.Skill(effect.Target, out var id))
            return ItemPrefixes.Effect(id);
        string target = EffectLabel(effect);
        return effect.Kind switch
        {
            AffixKind.Resist => Loc.T(effect.Value > 0 ? "Gear.Resistance" : "Gear.Weakness", target),
            _ => effect.Value < 0 ? Loc.T("Gear.Decrease", target) : target
        };
    }

    internal static IEnumerable<string> Prefixes(Item item)
    {
        // Keep one short name per resistance even though details show both scopes.
        var groups = item.Affixes.GroupBy(f => (f.Kind, f.Target))
            .Select(g => (Effects: g, Total: g.Sum(f => f.Value)))
            .Where(g => g.Total != 0)
            .OrderByDescending(g => g.Effects.Key.Kind switch
            {
                AffixKind.Burst or AffixKind.Slayer or AffixKind.Elemental => 3,
                AffixKind.Sense or AffixKind.Immunity => 2,
                AffixKind.Resist => 1,
                _ => 0
            })
            .ThenByDescending(g => g.Effects.Any(f => f.Whole))
            .ThenByDescending(g => Math.Abs(g.Total));
        foreach (var (effects, total) in groups)
        {
            var dominant = effects.Where(f => Math.Sign(f.Value) == Math.Sign(total))
                .MaxBy(f => (f.Special, f.Whole, Math.Abs(f.Value)))!;
            yield return Prefix(dominant, Slot(item));
        }
    }

    // Keep equipment draws independent from the historical and combat random stream.
    public static void Enchant(Game g, Item item)
    {
        if (item.Kind is not (Kind.Weapon or Kind.Armor)) return;
        var rng = new Random(unchecked(g.Seed * 397 ^ item.Id * 7919 ^ item.Year));
        var count = counts[item.Rarity];
        int ordinary = rng.Next(count.Min, count.Max + 1);
        int exclusive = count.SpecialMax > 0 ? rng.Next(count.SpecialMin, count.SpecialMax + 1) : 0;
        var options = candidates[Slot(item)];
        var admitted = new List<Pattern>(options.Length);
        // Admission is rolled once per definition per item, not once per effect slot.
        // Retry only when a mod with no guaranteed benefit admits no positive entry.
        do
        {
            admitted.Clear();
            foreach (var p in options)
                if (p.Admitted(rng)) admitted.Add(p);
        } while (!admitted.Any(p => p.Allows(1)));

        var affixes = new List<GearEffect>(ordinary + exclusive);
        void Draw(bool first, bool unique)
        {
            var p = admitted[rng.Next(admitted.Count)];
            if (first && !p.Allows(1))
            {
                var benefits = admitted.Where(x => x.Allows(1)).ToArray();
                p = benefits[rng.Next(benefits.Length)];
            }
            int value = unique ? rng.Next(p.UniqueMin, p.UniqueMax + 1) : rng.Next(p.Min, p.Max + 1);
            var previous = affixes.Find(f => f.Kind == p.Kind && f.Target == p.Target);
            bool negative = !first && (previous != null ? previous.Value < 0 : rng.Next(100) < p.NegativeChance);
            bool whole = p.WholeChance > 0 && rng.Next(100) < p.WholeChance;
            affixes.Add(new(p.Kind, p.Target, negative ? -value : value, unique, whole, p.Chance));
            if (previous != null) return;
            // Repeated bonuses can stack, but cannot change sign. Immunities do not stack.
            if ((p.Kind == AffixKind.Immunity || p.Target == "Levitation") && admitted.Any(x => x != p && x.Allows(1)))
                admitted.Remove(p);
            else if (p.Kind == AffixKind.Bonus)
                admitted.RemoveAll(x => x.Kind == p.Kind && x.Target == p.Target && !x.Allows(negative ? -1 : 1));
        }
        for (int i = 0; i < Math.Max(ordinary, exclusive); i++)
        {
            if (i < ordinary) Draw(i == 0, false);
            if (i < exclusive) Draw(i == 0, true);
        }
        item.Affixes = affixes.ToArray();
        ItemLevels.ScaleAffixes(item, 1);
    }

    public static bool Starter(string id) => shapes.TryGetValue(id, out var s) &&
        (s.Slot == WearSlot.Body || s.Slot == WearSlot.MainHand && s.Style != WeaponStyle.Bow);

    public static bool CanWear(Item item) => item.Kind is Kind.Weapon or Kind.Armor || LightSources.IsSource(item);

    public static WearSlot Slot(Item item) => LightSources.IsSource(item) ? WearSlot.LightSource :
        shapes.TryGetValue(item.BaseId, out var shape) ? shape.Slot :
        item.Kind == Kind.Weapon ? WearSlot.MainHand : WearSlot.Body;
    public static bool Bow(Item item) => shapes.TryGetValue(item.BaseId, out var s) && s.Style == WeaponStyle.Bow;
    internal static Item? Ranged(Actor a) =>
        Range(a.Weapon) > 1 && Hands.Right(a) ? a.Weapon :
        At(a, WearSlot.OffHand) is { } off && Range(off) > 1 && Hands.Left(a) ? off : null;
    public static int Range(Item? item) => item is { Durability: > 0 } && shapes.TryGetValue(item.BaseId, out var s) ? s.Range : 0;
    public static bool Cuts(Item? item) => item is { Durability: > 0 } && shapes.TryGetValue(item.BaseId, out var s) && s.Style != WeaponStyle.Blunt;

    public static WearSlot PreferredSlot(Actor a, Item item) => Slot(item) switch
    {
        WearSlot.MainHand when !Hands.Right(a) && Hands.Left(a) => WearSlot.OffHand,
        WearSlot.Ring when At(a, WearSlot.Ring) != null && At(a, WearSlot.LeftRing) == null => WearSlot.LeftRing,
        var slot => slot
    };

    public static string Label(WearSlot slot) => slot switch
    {
        WearSlot.MainHand => Loc.T("Text.Gear.Label.01"),
        WearSlot.OffHand => Loc.T("Text.Gear.Label.02"),
        WearSlot.Shield => Loc.T("Text.Gear.Label.03"),
        WearSlot.Head => Loc.T("Text.Gear.Label.04"),
        WearSlot.Body => Loc.T("Text.Gear.Label.05"),
        WearSlot.Arms => Loc.T("Text.Gear.Label.06"),
        WearSlot.Legs => Loc.T("Text.Gear.Label.07"),
        WearSlot.Feet => Loc.T("Text.Gear.Label.08"),
        WearSlot.Ring => Loc.T("Text.Gear.Label.09"),
        WearSlot.LeftRing => Loc.T("Text.Gear.Label.10"),
        WearSlot.Neck => Loc.T("Text.Gear.Label.11"),
        WearSlot.LightSource => Loc.T("Light.Slot"),
        _ => Loc.T("Text.Gear.Label.12")
    };

    public static Item? At(Actor a, WearSlot slot) => slot switch
    {
        WearSlot.MainHand => a.Weapon,
        WearSlot.Body => a.Armor,
        _ => a.OtherGear.GetValueOrDefault(slot)
    };

    public static void Set(Actor a, WearSlot slot, Item? item)
    {
        if (slot == WearSlot.Shield && a.GuardTurns > 0 && item?.Id != a.GuardShieldId)
            a.GuardTurns = 0;
        if (slot == WearSlot.MainHand) a.Weapon = item;
        else if (slot == WearSlot.Body) a.Armor = item;
        else if (item == null) a.OtherGear.Remove(slot);
        else a.OtherGear[slot] = item;
    }

    public static WearSlot WornAt(Actor a, Item item)
    {
        if (At(a, WearSlot.OffHand) == item) return WearSlot.OffHand;
        if (At(a, WearSlot.LeftRing) == item) return WearSlot.LeftRing;
        return Slot(item);
    }

    public static string SlotLabel(Actor a, Item item) => Label(WornAt(a, item));
    public static IEnumerable<Item> Equipped(Actor a)
    {
        if (a.Weapon != null) yield return a.Weapon;
        if (a.Armor != null) yield return a.Armor;
        foreach (var item in a.OtherGear.Values) yield return item;
    }

    internal static string StrikeText(GearEffect effect)
    {
        if (effect.Kind is AffixKind.Slayer or AffixKind.Elemental)
            return Loc.T("Gear.OnHit", EffectLabel(effect), effect.Value);
        string name = effect.Target == "fire" ? Loc.T("ItemPage.Pillar") : SharedEffects.SkillName(effect.Target);
        return Loc.T("ItemPage.Burst", Loc.T("ItemPage.Power", effect.Value, Loc.Label(name)), effect.Chance);
    }

    internal static string SkillLabel(string key)
    {
        string label = SkillDefinitions.Label(key);
        if (SkillDefinitions.Has(key) && SkillDefinitions.Get(key).IsStatus) return label;
        string suffix = Loc.T("ItemPage.SkillSuffix");
        return label.EndsWith(suffix, StringComparison.Ordinal) ? label : label + suffix;
    }

    internal static int SkillBonus(Actor actor, string key)
    {
        // Skill checks are frequent even for wildlife with no equipment.
        if (actor.Weapon == null && actor.Armor == null && actor.OtherGear.Count == 0) return 0;
        int bonus = 0;
        foreach (var item in Equipped(actor)) bonus += SkillBonus(item, key);
        return bonus;
    }

    internal static int SkillBonus(Item item, string key)
    {
        if (item.Durability <= 0) return 0;
        int bonus = 0;
        foreach (var effect in item.GearEffects)
            if (effect.Kind == AffixKind.Skill && effect.Target == key) bonus += effect.Value;
        return bonus;
    }

    internal static string EffectLabel(GearEffect effect) => effect.Kind switch
    {
        AffixKind.Bonus => BonusLabel(effect.Target),
        AffixKind.Skill => SkillLabel(effect.Target),
        AffixKind.Sense => Loc.T("Gear." + effect.Target),
        AffixKind.Immunity => Loc.T("Gear.Immunity." + effect.Target),
        AffixKind.Elemental => Loc.T("Gear.Elemental", Loc.Label(effect.Target)),
        AffixKind.Slayer when SlayerFlag(effect.Target) => Loc.T("Gear.Slayer." + effect.Target),
        AffixKind.Slayer => Loc.T("Gear.Slayer", Loc.Label(effect.Target)),
        _ => Loc.Label(effect.Target)
    };

    internal static string BonusLabel(string target) => target switch
    {
        "Vitality" or "Mana" or "Reflection" or "Luck" or "Levitation" => Loc.T("Gear." + target),
        "Speed" => Loc.T("UI.Sidebar.Speed"),
        "Regeneration" => Loc.T("Gear.Regen"),
        "Magic" => Loc.T("Gear.SpellPower"),
        SpellAmplification.Target => Loc.T("Gear.CastAmplification"),
        _ => Loc.Label(target)
    };
}
