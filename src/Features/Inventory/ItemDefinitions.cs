using System.Xml.Linq;

namespace Resanagia;

public readonly record struct Nutrient(string Skill, int Xp)
{
    internal Nutrient(Stat stat, int xp) : this(Stats.Keys[(int)stat], xp) { }
}

internal sealed record ItemDef(string Id, Kind Kind, string Name, string Kana, int Power, int Price,
    string Effect, string Appearance, MaterialDef[] Materials, int Weight, bool Waterproof)
{
    public string Label => Loc.Xml(Kind switch { Kind.Weapon => "Weapons", Kind.Armor => "Armor", _ => "Items" }, Id, "name", Name);
    public string Description { get; init; } = "";
    public int? FreshHours { get; init; }
    public bool Preserve { get; init; }
    public bool WildOnly { get; init; }
    public Nutrient[] Nutrients { get; init; } = [];
    public Item_Behavior? Behavior { get; init; }

    public int DiceCount { get; init; }
    public int DiceSides { get; init; }
    public int DiceBonus { get; init; }
    public int AccuracyValue { get; init; }
    public int DodgeValue { get; init; }
    public bool Heavy { get; init; }
    public bool Rare { get; init; }
    public string WeaponSkill { get; init; } = "";

    public Rarity Quality(Rarity rolled) => Rare && rolled < Rarity.Rare ? Rarity.Rare : rolled;

    public string FullName(MaterialDef material, int style)
    {
        string table = Kind == Kind.Armor ? "Armor" : "Weapons";
        string m = Loc.Xml("Materials", material.Id, "name", material.Name);
        string item = Loc.Xml(table, Id, "name", Name);
        if (style == 2)
        {
            m = Loc.Xml("Materials", material.Id, "kana", m == material.Name ? material.Kana : m);
            item = Loc.Xml(table, Id, "kana", item == Name ? Kana : item);
        }
        return Loc.T(style switch { 0 => "Items.Gear", 1 => "Items.MadeOf", _ => "Items.Kana" }, m, item);
    }

    public Item Create(Game g, MaterialDef material) => ItemDefinitions.Materialize(g, Create(0, material));

    public Item Create(int instanceId, MaterialDef material)
    {
        var template = FixedFormulas.Is(Kind, Effect) ? FixedFormulas.Template(Effect) : null;
        if (Kind == Kind.Scroll && template != null) template = Scrolls.Bind(template);
        return Build(instanceId, material, template);
    }

    Item Build(int instanceId, MaterialDef material, Formula? template) => new()
    {
        Id = instanceId,
        BaseId = Id,
        Kind = Kind,
        Coins = Kind == Kind.Gold ? 1 : 0,
        Name = Name,
        MaterialId = material.Id,
        Material = material.Name,
        Weight = (int)Math.Max(1, (long)Weight * material.WeightPercent / 100),
        Waterproof = Waterproof,
        Price = EffectPrices.Base(Kind, Effect, template, Power, Price),
        Power = Power,
        Rarity = Quality(Rarity.Common),
        Effect = Effect,
        Formula = template,
        Appearance = Appearance,
        Identified = true
    };
}

internal static class ItemDefinitions
{
    public static IReadOnlyDictionary<string, ItemDef> All { get; private set; } = new Dictionary<string, ItemDef>();
    public static Item_Behavior? Behavior(Item item) => All.GetValueOrDefault(item.BaseId)?.Behavior;

    // Drafts are also used to describe recipes and check capacity. Allocate an ID
    // and notify the definition exactly once, only when a real item is produced.
    internal static Item Materialize(Game g, Item draft)
    {
        if (draft.Id != 0) throw new InvalidOperationException(Loc.Text("Runtime.ItemDefinitions.Materialize.01"));
        if (draft.Kind == Kind.Manual && draft.ArtId == 0) MartialArts.Inscribe(g, draft);
        draft.Id = g.Id();
        if (draft.Formula is { } f && f.Id.StartsWith("fixed-", StringComparison.Ordinal)) draft.Formula = FixedFormulas.Stamp(g, f);
        if (Behavior(draft) is { } handler && ModHooks.Enabled(handler))
        {
            try { handler.OnCreated(g, draft); }
            catch (Exception ex) { ModHooks.Failed(g, handler, ex); }
        }
        if (ComponentSystem.Has(ComponentEvent.Created)) ComponentSystem.Fire(new(g,ComponentEvent.Created,Item:draft));
        return ItemKnowledge.Track(g, draft);
    }

    public static ItemDef[] Tributes { get; private set; } = [];
    public static string[] Spells { get; private set; } = [];
    public static ItemDef[] Foods { get; private set; } = [];

    public static void Load()
    {
        FixedFormulas.Index(XmlData.Root("FixedFormulas.xml", "FixedFormulas"));
        var defs = new Dictionary<string, ItemDef>();
        void Read(XElement root, params Kind[] allowed)
        {
            root.Only();
            foreach (var e in root.Elements())
            {
                if (e.HasElements || !string.IsNullOrWhiteSpace(e.Value) ||
                    !Enum.TryParse<Kind>(e.Name.ToString(), out var kind) || !allowed.Contains(kind))
                    throw e.Error(Loc.Text("Runtime.ItemDefinitions.Load.01"));
                var gear = kind is Kind.Weapon or Kind.Armor;
                string powerField = kind != Kind.Armor ? "power" :
                    e.Choice<WearSlot>("slot") == WearSlot.Shield ? "defenceValue" : "partsDefenceValue";
                var magic = kind is Kind.Potion or Kind.Scroll or Kind.Book;
                if (kind == Kind.Wand) e.Only("id", "name", "class", "power", "price", "materials", "weight", "effect");
                else if (kind == Kind.Arrow) e.Only("id", "name", "class", "power", "price", "materials", "weight");
                else if (kind == Kind.Weapon) e.Only("id", "name", "class", "kana", "price", "materials", "weight", "weaponSkill", "diceCount", "diceSides", "diceBonus", "accuracyValue", "style", "range", "attacks", "waterproof");
                else if (kind == Kind.Armor) e.Only("id", "name", "class", "kana", powerField, "price", "materials", "weight", "slot", "waterproof", "heavy", "dodgeValue", "rare");
                else if (magic) e.Only("id", "name", "class", "power", "price", "material", "effect", "weight", "waterproof");
                else if (kind == Kind.Tool) e.Only("id", "name", "class", "power", "price", "material", "description", "weight", "appearance", "freshHours");
                else if (kind == Kind.Container) e.Only("id", "name", "class", "power", "price", "material", "weight", "waterproof", "preserve");
                else if (kind == Kind.Food) e.Only("id", "name", "class", "power", "price", "material", "appearance", "weight", "nutrition", "freshHours", "wildOnly");
                else e.Only("id", "name", "class", "power", "price", "material", "appearance", "weight");
                string id = e.Required("id"), name = e.Required("name");
                string effect = magic ? e.Required("effect") :
                    kind == Kind.Wand && e.Attribute("effect") != null ? e.Required("effect") :
                    kind == Kind.Armor ? "Defense" : "";
                if (kind == Kind.Wand && effect.Length > 0 && !FixedFormulas.Is(kind, effect))
                    throw e.Error(Loc.T("Runtime.ItemDefinitions.Load.02", effect), "effect");
                if (kind == Kind.Potion && !Supported(kind).Contains(effect) && effect.Any(char.IsAsciiLetter))
                    FixedFormulas.SimplePotion(e, effect);
                if (magic && !(kind is Kind.Scroll or Kind.Book && effect == "Blank") && (FixedFormulas.Has(effect) ?
                    !FixedFormulas.Is(kind, effect) :
                    !Supported(kind).Contains(effect)))
                    throw e.Error(Loc.T("Runtime.ItemDefinitions.Load.03", effect, kind));
                int count = kind == Kind.Weapon ? e.Number("diceCount", 1, 100) : 0;
                int sides = kind == Kind.Weapon ? e.Number("diceSides", 1, 1000) : 0;
                int bonus = e.IntOr("diceBonus", 0, 0, 999);
                // Keep a single baseline for item pricing, quality and the combat roll.
                int power = kind == Kind.Weapon ? new DamageDice(count, sides, bonus).Average : e.Number(powerField, 1, 9999);
                var def = new ItemDef(id, kind, name, gear ? e.Required("kana") : "",
                    power, e.Number("price", kind == Kind.Blood ? 0 : 1, 9999),
                    effect, (string?)e.Attribute("appearance") ?? name, Resolve(e, gear || kind is Kind.Arrow or Kind.Wand), e.Number("weight", 1, 1000000), e.Flag("waterproof"))
                {
                    WeaponSkill = kind == Kind.Weapon ? e.Required("weaponSkill") : "",
                    DiceCount = count, DiceSides = sides, DiceBonus = bonus,
                    AccuracyValue = kind == Kind.Weapon ? e.Number("accuracyValue", 0, 1000) : 0,
                    DodgeValue = kind == Kind.Armor ? e.Number("dodgeValue", 0, 1000) : 0,
                    Heavy = e.Flag("heavy"),
                    Rare = e.Flag("rare"),
                    Description = kind == Kind.Tool ? e.Required("description") : "",
                    FreshHours = e.Attribute("freshHours") != null ? e.Number("freshHours", 0, 8760) : null,
                    Preserve = e.Flag("preserve"),
                    WildOnly = e.Flag("wildOnly"),
                    Nutrients = ReadNutrients(e),
                    Behavior = ModHooks.Bind<Item_Behavior>(e) ?? (kind == Kind.Torch ? new Item_Torch { Id = id } : null)
                };
                if (def.Behavior is Item_Usable && kind is not (Kind.Tool or Kind.Torch or Kind.Food or Kind.Potion or Kind.Scroll))
                    throw e.Error(Loc.Text("Runtime.ItemDefinitions.Load.04"));
                if (!defs.TryAdd(id, def)) throw e.Error(Loc.T("Runtime.ItemDefinitions.Load.05", id));
            }
            foreach (var kind in allowed)
                if (!defs.Values.Any(d => d.Kind == kind)) throw root.Error(Loc.T("Runtime.ItemDefinitions.Load.06", kind));
        }

        var items = XmlData.Root("Items.xml", "Items");
        Read(items, Kind.Potion, Kind.Book, Kind.Scroll, Kind.Food, Kind.Torch, Kind.Material, Kind.Blood, Kind.Container, Kind.Arrow, Kind.Sign, Kind.Cage, Kind.Tool, Kind.Wand, Kind.Gold, Kind.Journal, Kind.Manual);
        Read(XmlData.Root("Weapons.xml", "Weapons"), Kind.Weapon);
        Read(XmlData.Root("Armor.xml", "Armors"), Kind.Armor);
        foreach (var weapon in defs.Values.Where(d => d.Kind == Kind.Weapon))
            if (!defs.TryGetValue(weapon.WeaponSkill, out var family) || family.Kind != Kind.Weapon || family.WeaponSkill != family.Id)
                throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.08", Kind.Weapon, weapon.WeaponSkill));
        foreach (string container in new[] { "bag", "box", "chest", "dryBag" })
            if (!defs.TryGetValue(container, out var c) || c.Kind != Kind.Container)
                throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.07", container));
        foreach (var (id, kind) in new[] { ("rations", Kind.Food), ("meat", Kind.Food), ("torch", Kind.Torch), ("immortal", Kind.Blood), ("arrow", Kind.Arrow), ("sign", Kind.Sign), ("cage", Kind.Cage), ("gold", Kind.Gold), ("journal", Kind.Journal), ("martialManual", Kind.Manual) })
            if (!defs.TryGetValue(id, out var def) || def.Kind != kind) throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.08", kind, id));
        foreach (var kind in new[] { Kind.Potion, Kind.Book, Kind.Scroll })
        {
            var designs = defs.Values.Where(d => d.Kind == kind).ToArray();

            foreach (var effect in Supported(kind))
                if (!designs.Any(d => d.Effect == effect)) throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.09", kind, effect));
        }
        foreach (string id in new[] { Restoration.Arm, Restoration.Leg })
            if (!defs.TryGetValue(id, out var prosthesis) || prosthesis.Kind != Kind.Tool)
                throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.10", id));
        Tributes = defs.Values.Where(d => d.Kind == Kind.Material).ToArray();
        if (Tributes.DistinctBy(d => d.Name).Count() != Tributes.Length) throw items.Error(Loc.Text("Runtime.ItemDefinitions.Load.11"));
        Foods = defs.Values.Where(d => d.Kind == Kind.Food && !d.WildOnly).ToArray();
        foreach (var (id, kind) in new[] { ("blankBook", Kind.Book), ("blankScroll", Kind.Scroll) })
            if (!defs.TryGetValue(id, out var page) || page.Kind != kind || page.Effect != "Blank")
                throw items.Error(Loc.T("Runtime.ItemDefinitions.Load.12", kind, id));
        Spells = defs.Values.Where(d => d.Kind == Kind.Book && d.Effect != "Blank" || d.Kind == Kind.Scroll && FixedFormulas.Is(d.Kind, d.Effect))
            .Select(d => d.Effect).Distinct().ToArray();
        All = defs;
    }

    static string[] Supported(Kind kind) => kind switch
    {
        Kind.Potion => ["heal", "mana", "antidote", "mutation", "fireOil", "stormOil", "nerveOil"],
        Kind.Scroll => ["heal", "light", "identify", "ward", Wands.ChargeSpell, Recall.Spell],
        _ => ["fireArrow", "heal", "light", "identify", "ward", Wands.ChargeSpell, Recall.Spell]
    };

    internal static Nutrient[] ReadNutrients(XElement e)
    {
        if (e.Attribute("nutrition") == null) return [];
        List<Nutrient> result = [];
        foreach (string entry in e.Required("nutrition").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            int separator = entry.IndexOf(':'), split = entry.LastIndexOf(':');
            if (separator <= 0 || separator + 1 >= split ||
                !Enum.TryParse<SkillKind>(entry.AsSpan(0, separator), out _) || !int.TryParse(entry.AsSpan(split + 1), out int xp) || xp is < 1 or > 100 ||
                result.Any(n => n.Skill == entry[..split]))
                throw e.Error(Loc.T("Runtime.ItemDefinitions.ReadNutrients.01", entry));
            result.Add(new(entry[..split], xp));
        }
        return result.ToArray();
    }

    static MaterialDef[] Resolve(XElement e, bool gear)
    {
        string[] keys = gear ? e.Required("materials").Split(' ', StringSplitOptions.RemoveEmptyEntries) : [e.Required("material")];
        List<MaterialDef> result = [];
        foreach (var key in keys)
        {
            if (MaterialDefinitions.All.TryGetValue(key, out var material)) result.Add(material);
            else if (gear && MaterialDefinitions.All.Values.Any(m => m.Matches(key)))
                result.AddRange(MaterialDefinitions.All.Values.Where(m => m.Matches(key)));
            else throw e.Error(Loc.T("Runtime.ItemDefinitions.Resolve.01", key));
        }
        return result.Distinct().ToArray();
    }

    public static Item Supply(Game game, string id)
    {
        var def = All[id];
        if (def.Kind == Kind.Wand) return Wands.Make(game, new Random(game.Roll(int.MaxValue)), design: def);
        var item = def.Create(game, def.Materials.Single());
        if (def.Kind == Kind.Blood)
        {
            item.Rarity = Rarity.Unique;
            item.Year = game.Year;
            ItemLevels.Apply(item, ItemLevels.DragonLevel);
        }
        return item;
    }
}
