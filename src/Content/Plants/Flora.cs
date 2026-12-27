using System.Xml.Linq;

namespace Resanagia;

public enum Spread { Seed, Runner, Wind, Spore, Animal, Water, Burst }

// A world's strains are saved with their properties. Editing the XML only
// changes the founder varieties of newly created worlds.
public sealed partial record Plant(string Id, string Name, string Type, Biome[] Biomes,
    int Days, int Yield, Essence Effect, int Power,
    int Touch, int Spores, bool Detox, bool Fixed, Spread Spread = Spread.Seed, int Vigor = 3, int Range = 2)
{
    public bool IsBase { get; init; }
    public string? BasePlantId { get; init; }
    [System.Text.Json.Serialization.JsonIgnore] public bool IsCrop => Type == "Crop";
    public bool OnEat { get; init; } = true;
    public bool OnUse { get; init; }
    public string Element { get; init; } = "";
    public int ColorIndex { get; init; } = -1;
    public string Display(Actor reader) => ColorIndex < 0 || PlantKnowledge.KnowsEffect(reader, this)
        ? Loc.Label(Name) : Loc.T("Plant.Mask", Loc.T("Plant.Ink" + ColorIndex), Loc.Label(Type));
}

public partial class Game
{
    public List<Plant> Plants = [];
}

public partial class Item
{
    public string PlantId = "";
}

internal static partial class Flora
{
    static readonly List<Plant> founders = [];
    internal static Plant? Founder(string id) => founders.Find(p => p.Id == id);
    static int wildCount;

    static readonly string[] types = ["Crop", "Herb", "Mushroom"];

    public static void Load() => Load(XmlData.Root("Plants.xml", "Plants"));

    internal static void Load(XElement root)
    {
        root.Only("generated");
        int count = root.Number("generated", 0, 1000);
        List<Plant> definitions = [];
        HashSet<string> ids = [], names = [];
        var habitats = new Dictionary<string, PlantHabitat>();
        var bases = new HashSet<string>(StringComparer.Ordinal);
        foreach (var definition in DefinitionCatalog.Rows("PlantDef"))
        {
            if (definition.Element("IsBase") is not { } flag) continue;
            if (!bool.TryParse(flag.Value, out bool enabled)) throw flag.Error(Loc.T("Runtime.XmlData.Flag.01", "IsBase"));
            if (enabled) bases.Add(DomainRows.Key("Plant", DefinitionCatalog.Value(definition, "ID")));
        }
        foreach (var e in root.Elements())
        {
            if (e.Name != "Plant" || e.HasElements) throw e.Error(Loc.Text("Runtime.Flora.Load.01"));
            e.Only("id", "name", "type", "biomes", "days", "yield",
                "effect", "power", "touch", "spores", "detox", "spread", "vigor", "range",
                "seasons", "soil", "host", "lifetime", "offspring", "class", "onEat", "onUse", "element");
            string id = e.Required("id"), name = e.Required("name"), type = e.Required("type");
            if (id.StartsWith("wild-") || id.Any(char.IsWhiteSpace) || !ids.Add(id) || !names.Add(name))
                throw e.Error(Loc.Text("Runtime.Flora.Load.02"));
            if (!types.Contains(type)) throw e.Error(Loc.Text("Runtime.Flora.Load.03"));
            if (PlantHabitat.Read(e) is { } habitat) habitats[id] = habitat;
            var biomes = new List<Biome>();
            foreach (string key in e.Required("biomes").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!BiomeData.TryParse(key, out var b) ||
                    b == Biome.Ocean || biomes.Contains(b)) throw e.Error(Loc.T("Runtime.Flora.Load.04", key));
                biomes.Add(b);
            }
            int touch = e.Attribute("touch") == null ? 0 : e.Number("touch", 0, 40);
            int spores = e.Attribute("spores") == null ? 0 : e.Number("spores", 0, 99);
            var effect = e.Choice<Essence>("effect");
            bool detox = e.Flag("detox");
            if (spores > 0 && type != "Mushroom") throw e.Error(Loc.Text("Runtime.Flora.Load.05"));
            if (detox && effect != Essence.Poison) throw e.Error(Loc.Text("Runtime.Flora.Load.06"));
            var spread = e.Choice<Spread>("spread");
            int range = e.Number("range", 1, spread == Spread.Runner ? 1 : 32);
            if (spores > 0 && spread != Spread.Spore) throw e.Error(Loc.Text("Runtime.Flora.Load.07"));
            definitions.Add(new(id, name, type, biomes.ToArray(), e.Number("days", 1, 120), e.Number("yield", 1, 10),
                effect, e.Number("power", 1, 12), touch, spores, detox, true, spread, e.Number("vigor", 1, 10), range)
            {
                IsBase = bases.Contains(id),
                OnUse = e.Flag("onUse"), OnEat = e.Attribute("onEat") == null || e.Flag("onEat"),
                Element = (string?)e.Attribute("element") ?? ""
            });
        }
        foreach (var (id, type) in new[] { ("wheat", "Crop"), ("healleaf", "Herb"), ("puffcap", "Mushroom") })
            if (!definitions.Any(p => p.Id == id && p.Type == type && p.Biomes.Contains(Biome.Grass) && p.Touch == 0 && p.Spores == 0 && p.Effect == (id == "healleaf" ? Essence.Heal : Essence.Food)))
                throw root.Error(Loc.T("Runtime.Flora.Load.08", type, id));
        if (count > 0 && !definitions.Any(p => p.IsBase))
            throw root.Error("PlantDef: IsBase=true");
        founders.Clear();
        founders.AddRange(definitions);
        PlantHabitat.All = habitats;
        wildCount = count;
    }

    // Keep the name pool independent of the other generators and of system locale.
    static string[] roots => Vocabulary.Get("Flora.roots");
    static string[][] endings =>
        [Vocabulary.Get("Flora.Crops"), Vocabulary.Get("Flora.Herbs"), Vocabulary.Get("Flora.Fungi")];

    static (Spread Mode, int Vigor, int Range) Strategy(Random random, int type, Biome home, bool toxicSpores)
    {
        // Riverbanks favour drifting stems, fungi favour spores. Underground
        // spread wins close competition but cannot leap over an empty strip.
        var mode = random.Next(100) switch
        {
            _ when toxicSpores => Spread.Spore,
            < 60 when type == 2 => Spread.Spore,
            < 14 when home == Biome.Grass || BiomeData.Of(home).Wet => Spread.Water,
            < 27 => Spread.Runner,
            < 50 => Spread.Wind,
            < 67 => Spread.Animal,
            < 83 => Spread.Burst,
            _ => type == 2 ? Spread.Runner : Spread.Seed
        };
        var (vigor, distance) = mode switch
        {
            Spread.Runner => (random.Next(7, 11), 1),
            Spread.Wind => (random.Next(1, 5), random.Next(8, 25)),
            Spread.Spore => (random.Next(3, 8), random.Next(3, 9)),
            Spread.Animal => (random.Next(2, 6), random.Next(5, 14)),
            Spread.Water => (random.Next(4, 9), random.Next(5, 10)),
            Spread.Burst => (random.Next(3, 7), random.Next(3, 6)),
            _ => (random.Next(2, 6), random.Next(1, 3))
        };
        return (mode, vigor, distance);
    }

    public static void Generate(Game g)
    {
        var rng = new Random(unchecked(g.Seed * 28537 + 4129));
        var ecology = new Random(unchecked(g.Seed * 6481 + 2063));
        g.Plants.Clear();
        var colors = new Random(unchecked(g.Seed * 67213 + 97));
        g.Plants.AddRange(founders.Select(p => p with { Biomes = [.. p.Biomes], ColorIndex = colors.Next(10) }));
        var names = founders.Select(f => f.Name).ToHashSet();

        var biomes = BiomeData.All.Select(row => row.Key).Where(b => b != Biome.Ocean).ToArray();
        rng.Shuffle(biomes);
        // Select a viable habitat first. A strain can diverge in its effects
        // and dispersal, but never starts outside its parent's biome list.
        var homes = types.Select(type => biomes.Select(home => (
            Home: home, Parents: founders.Where(p => p.IsBase && p.Type == type && p.Biomes.Contains(home)).ToArray()
        )).Where(h => h.Parents.Length != 0).ToArray()).ToArray();
        var active = Enumerable.Range(0, types.Length).Where(t => homes[t].Length != 0).ToArray();
        bool Preferred(Essence id) => SharedEffects.Allows(id, EffectSource.Plant) &&
            (SharedEffects.Of(id).Pool == 100 || SharedEffects.Admitted(id, rng.Next(100)));
        // Shuffled decks avoid exhausting the name pool or retrying forever.
        var decks = endings.Select(suffixes =>
        {
            var deck = roots.SelectMany(root => suffixes.Select(s => root + s)).ToArray();
            rng.Shuffle(deck);
            return deck;
        }).ToArray();
        int[] next = new int[types.Length];
        for (int index = 0; index < wildCount && active.Length != 0; index++)
        {
            int type = active[index % active.Length];
            string proposed = decks[type][next[type]++ % decks[type].Length];
            string name = proposed;
            for (int n = 2; !names.Add(name); n++) name = $"{proposed}〈{n}〉";
            var (home, parents) = homes[type][(index / active.Length + type * 3) % homes[type].Length];
            var ancestor = parents[WorldGen.Sample(g.Seed ^ 41721, index, (int)home) % parents.Length];
            var effect = type switch
            {
                0 when rng.Next(3) != 0 && Preferred(Essence.Food) => Essence.Food,
                1 when rng.Next(3) == 0 => SharedEffects.Draw(rng, SharedEffects.Pool.Take((int)Essence.Food), EffectSource.Plant) ?? SharedEffects.Pick(rng, SharedEffects.RawPlants, EffectSource.Plant),
                2 when rng.Next(3) == 0 && Preferred(Essence.Poison) => Essence.Poison,
                _ => SharedEffects.Pick(rng, SharedEffects.RawPlants, EffectSource.Plant)
            };
            bool detox = effect == Essence.Poison && rng.Next(3) < (type == 2 ? 2 : 1);
            int touch = rng.Next(100) < (type == 0 ? 4 : 16) ? rng.Next(2, 9) : 0;
            int spores = type == 2 && rng.Next(8) == 0 ? rng.Next(22, 37) : 0;
            var spread = Strategy(ecology, type, home, spores > 0);
            g.Plants.Add(new("wild-" + index, name, ancestor.Type, [home],
                Math.Clamp(ancestor.Days + rng.Next(-2, 4), 1, 120), Math.Clamp(ancestor.Yield + rng.Next(-1, 2), 1, 10),
                effect, rng.Next(2, 13), touch, spores, detox, false,
                spread.Mode, spread.Vigor, spread.Range) { BasePlantId = ancestor.Id });
        }
        Exposure.Assign(g);
    }

    public static string Habit(Plant plant)
    {
        string method = plant.Spread switch
        {
            Spread.Seed => Loc.T("Text.Flora.Habit.01"),
            Spread.Runner => plant.Type == "Mushroom" ? Loc.T("Text.Flora.Habit.02") : Loc.T("Text.Flora.Habit.03"),
            Spread.Wind => plant.Type == "Mushroom" ? Loc.T("Text.Flora.Habit.04") : Loc.T("Text.Flora.Habit.05"),
            Spread.Spore => Loc.T("Text.Flora.Habit.06"),
            Spread.Animal => Loc.T("Text.Flora.Habit.07"),
            Spread.Water => Loc.T("Text.Flora.Habit.08"),
            Spread.Burst => plant.Type == "Mushroom" ? Loc.T("Text.Flora.Habit.09") : Loc.T("Text.Flora.Habit.10"),
            _ => throw new ArgumentOutOfRangeException()
        };
        return Loc.T("Text.Flora.Habit.11", method, plant.Range, plant.Vigor);
    }

    public static string Describe(Plant plant, Actor? reader = null, bool tasted = false)
    {
        string range = string.Join("・", plant.Biomes.Select(b => BiomeData.Of(b).Name));
        string text = Loc.T("Text.Flora.Describe.03", plant.Type, (plant.Fixed ? Loc.T("Text.Flora.Describe.01") : Loc.T("Text.Flora.Describe.02")), range) +
            Loc.T("Text.Flora.Describe.04", plant.Days, plant.Yield);
        string habit = reader == null || PlantKnowledge.KnowsEcology(reader, plant) ? Habit(plant) : Loc.T("Flora.UnknownHabit");
        if (!tasted && reader != null && !PlantKnowledge.KnowsEffect(reader, plant))
            return text + habit + "\n" + Loc.T("Flora.UnknownEffect");
        text += habit;
        string effect = Amount(plant.Effect, plant.Power);
        if (plant.OnUse) text += "\n" + Loc.T("Tend.Use") + effect;
        if (plant.OnEat) text += "\n" + Loc.T("ItemPage.Eat") + effect;
        if (plant.Detox) text += Loc.T("Text.Flora.Describe.06");
        else if (plant.Effect == Essence.Poison) text += Loc.T("Text.Flora.Describe.07");
        if (plant.Reactions.Any(r => r is { Method: Delivery.Sap, When: Trigger.Internal }))
            text += Loc.T("Text.Flora.Describe.08");
        return text + Exposure.Describe(plant);
    }

    public static Item Seed(Game g, Plant plant, bool preview = false)
    {
        string name = plant.Name + (plant.Type == "Mushroom" ? Loc.Text("Runtime.Flora.Seed.01") : Loc.Text("Runtime.Flora.Seed.02"));
        return new()
        {
            Id = preview ? 0 : g.Id(),
            BaseId = "seed-" + plant.Id,
            PlantId = plant.Id,
            FloraWorld = g,
            Kind = Kind.Seed,
            Name = name,
            Appearance = name,
            Identified = true,
            MaterialId = "grain",
            Material = MaterialDefinitions.All["grain"].Name,
            Weight = 15,
            Price = 1 + plant.Days / 2 + plant.Power / 4,
            Power = 1
        };
    }

    public static Item Harvest(Game g, Plant plant, bool preview = false)
    {
        // Crops, medicinal leaves and mushrooms can all replace a vegetable
        // in existing dishes. Eating and brewing use the exact same species.
        var values = new int[Stats.All.Length];
        int satiety = plant.Type switch
        {
            "Crop" => 22,
            "Mushroom" => 13,
            _ => 7
        };
        var stat = plant.Effect switch
        {
            Essence.Heal or Essence.Ward => Stat.Endurance,
            Essence.Mana or Essence.Mutation or Essence.Light => Stat.Magic,
            Essence.Antidote or Essence.Poison => Stat.Intellect,
            Essence.Paralysis or Essence.Shock => Stat.Dexterity,
            Essence.Sleep or Essence.Frost => Stat.Charisma,
            _ => Stat.Strength
        };
        values[(int)stat] = plant.Power + 3;
        if (plant.Effect == Essence.Food) satiety += plant.Power;
        int toxin = plant.OnEat && plant.Effect == Essence.Poison ? plant.Power : 0;
        PlantDose[]? doses = !plant.OnEat || plant.Effect is Essence.Poison or Essence.Food ? null :
            [new(plant.Effect, plant.Power, SharedEffects.Seed(g, "food:" + plant.Id), plant.Element)];
        return new()
        {
            Id = preview ? 0 : g.Id(),
            BaseId = "plant-" + plant.Id,
            PlantId = plant.Id,
            FloraWorld = g,
            Kind = Kind.Food,
            Name = plant.Name,
            Appearance = plant.Name,
            Identified = true,
            MaterialId = "raw",
            Material = MaterialDefinitions.All["raw"].Name,
            Weight = plant.Type == "Crop" ? 200 : 60,
            Price = EffectPrices.Value(plant.Effect, EffectSource.Plant, plant.Power) ?? 2 + plant.Power / 3,
            Power = satiety,
            Serving = new("Vegetable", plant.Name, true, false, toxin, values, doses, plant.Detox)
        };
    }
}
