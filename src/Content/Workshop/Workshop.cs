using System.Globalization;
using System.Xml.Linq;

namespace Resanagia;

internal sealed record WorkshopPart(string Id, string Name, MaterialDef Material, int Weight, int Price,
    string Bench = "", Facility[]? Shops = null)
{
    public string BaseId => (Shops == null ? "stock-" : "bench-") + Id;
    public Item Create(Game g) => new()
    {
        Id = g.Id(),
        BaseId = this.BaseId,
        Name = Name,
        Appearance = Name,
        Kind = Shops == null ? Kind.Resource : Kind.Tool,
        Effect = Shops == null ? Loc.Text("Runtime.Workshop.Create.01") : Loc.T("Station.Portable"),
        MaterialId = Material.Id,
        Material = Material.Name,
        Power = 1,
        Identified = true,
        Weight = Math.Max(1, Weight * Material.WeightPercent / 100),
        Price = Price
    };
}

public abstract class Recipe_Behavior : DefinitionBehavior
{
    public virtual void OnProduced(Game game, Actor worker, IReadOnlyList<Item> inputs, IReadOnlyList<Item> products) { }
}

internal record PartCost(WorkshopPart Part, int Amount)
{
    public WorkshopPart[] Alternatives { get; init; } = [];
    public IEnumerable<WorkshopPart> Choices => Alternatives.Prepend(Part);
    public string Label => string.Join("/", Choices.Select(p => p.Name));
    public IEnumerable<Item> Supply(Actor p) => Choices.SelectMany(part => Smithing.Supply(p, part)).OrderBy(i => i.Stolen);
}
internal record CraftPlan(string Id, string Name, Talent Skill, WorkshopPart Bench, PartCost[] Costs,
    Facility[] Teachers, string Spell, Kind Kind, int? Power = null, Formula? Research = null)
{
    public bool Binding => Kind is Kind.Scroll or Kind.Book;
    public string Output { get; init; } = Id;
    public int Count { get; init; } = 1;
    public int RequiredLevel { get; init; } = 1;
    public Recipe_Behavior? Behavior { get; init; }
    // One notation lesson covers both writing media.
    public string Lesson => Binding ? "spell-" + Spell : Id;
}

internal static class Workshop
{
    public static readonly Dictionary<string, WorkshopPart> Benches = [], Parts = [];
    public static readonly Dictionary<string, CraftPlan> Plans = [];
    public static readonly List<BuildingPlan> Fixtures = [];

    public static IEnumerable<string> Suppliers(WorkshopPart part)
    {
        var kind = part.Shops == null ? Kind.Resource : Kind.Tool;
        return ShopProfiles.All.Where(shop => (shop.Keep.Count == 0 || shop.Keep.Contains(kind)) &&
            (shop.Supplies.Any(c => c.Part == part) || shop.Rotation.Any(group => group.Pool.Contains(part))))
            .Select(shop => shop.Label).Distinct();
    }

    static string[] Words(XElement e, string key) =>
        e.Required(key).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    static Facility[] Shops(XElement e, string key)
    {
        var shops = new List<Facility>();
        foreach (var value in Words(e, key))
        {
            if (!Enum.TryParse<Facility>(value, out var shop) || shop.ToString() != value ||
                shop is not (Facility.Smith or Facility.Market or Facility.Magic) || shops.Contains(shop))
                throw e.Error(Loc.T("Runtime.Workshop.Shops.01", value));
            shops.Add(shop);
        }
        return shops.ToArray();
    }

    static PartCost[] Costs(XElement e)
    {
        var costs = new List<PartCost>();
        HashSet<string> used = [];
        foreach (var value in Words(e, "parts"))
        {
            var fields = value.Split(':');
            if (fields.Length != 2 || !int.TryParse(fields[1], out int count) || count is < 1 or > 99)
                throw e.Error(Loc.T("Runtime.Workshop.Costs.01", value));
            var choices = new List<WorkshopPart>();
            foreach (string token in fields[0].Split('|'))
            {
                var options = token.StartsWith('#') ? Parts.Values.Where(p => p.Material.Matches(token)).ToArray() :
                    Parts.TryGetValue(token, out var part) ? [part] : Array.Empty<WorkshopPart>();
                if (options.Length == 0 || options.Any(p => !used.Add(p.Id)))
                    throw e.Error(Loc.T("Runtime.Workshop.Costs.02", token));
                choices.AddRange(options);
            }
            if (e.Name != "Recipe" && choices.Count != 1) throw e.Error(Loc.Text("Runtime.Workshop.Costs.03"));
            costs.Add(new(choices[0], count) { Alternatives = choices.Skip(1).ToArray() });
        }
        return costs.ToArray();
    }

    static WorkshopPart Station(XElement e) => Benches.GetValueOrDefault(e.Required("bench"))
        ?? throw e.Error(Loc.Text("Runtime.Workshop.Station.01"));

    static WorkshopPart Read(XElement e)
    {
        var mat = MaterialDefinitions.All.GetValueOrDefault(e.Required("material")) ?? throw e.Error(Loc.Text("Runtime.Workshop.Read.01"));
        string id = e.Required("id");
        string name = e.Name == "Bench" ? Loc.Xml("Workshop", id, "name", e.Required("name")) : e.Required("name");
        return new(id, name, mat, e.Number("weight", 1, 100000),
            e.Number("price", 1, 9999), Shops: e.Name == "Bench" ? Shops(e, "shops") : null);
    }

    public static void Load() => Load(XmlData.Root("Workshop.xml", "Workshop"));
    internal static void Load(XElement root)
    {
        root.Only();
        Benches.Clear(); Fixtures.Clear(); Parts.Clear(); Plans.Clear();
        foreach (var e in root.Elements())
        {
            if (e.HasElements) throw e.Error(Loc.Text("Runtime.Workshop.Load.01"));
            if (e.Name == "Bench")
            {
                e.Only("id", "name", "material", "weight", "price", "shops", "glyph", "color", "units", "parts", "class");
                var entry = Read(e);
                if (!Benches.TryAdd(entry.Id, entry)) throw e.Error(Loc.Text("Runtime.Workshop.Load.02"));
            }
            else if (e.Name == "Supply")
            {
                e.Only("id", "name", "material", "weight", "price");
                var entry = Read(e);
                if (!Parts.TryAdd(entry.Id, entry)) throw e.Error(Loc.Text("Runtime.Workshop.Load.03"));
            }
            else if (e.Name != "Stock" && e.Name != "Recipe" && e.Name != "Binding")
                throw e.Error(Loc.Text("Runtime.Workshop.Load.04"));
        }
        foreach (var e in root.Elements("Stock"))
        {
            e.Only("group", "name", "bench", "weight", "price");
            var group = e.Required("group");
            foreach (var m in MaterialDefinitions.All.Values.Where(m => m.Group == group))
            {
                var part = new WorkshopPart(m.Id, m.Name + Loc.Text("Runtime.Workshop.Load.05") + e.Required("name"), m,
                    e.Number("weight", 1, 100000), e.Number("price", 1, 9999), Station(e).Id);
                if (!Parts.TryAdd(part.Id, part)) throw e.Error(Loc.T("Runtime.Workshop.Load.06", part.Id));
            }
        }
        foreach (var d in ItemDefinitions.All.Values.Where(d => d.Kind is Kind.Weapon or Kind.Armor))
            foreach (var m in d.Materials)
                if (Parts.GetValueOrDefault(m.Id)?.Bench is null or "")
                    throw root.Error(Loc.T("Runtime.Workshop.Load.07", d.Name, m.Id));
        // Resolve the recipe after Stock so each bench has one portable and one installed form.
        foreach (var e in root.Elements("Bench"))
        {
            var bench = Benches[e.Required("id")];
            if (!Parts.TryGetValue(bench.Material.Id, out var main) || main.Bench == "")
                throw e.Error(Loc.Text("Runtime.Workshop.Load.08"));
            var extras = e.Attribute("parts") == null ? [] : Costs(e);
            if (extras.Any(c => c.Part == main)) throw e.Error(Loc.Text("Runtime.Workshop.Load.09"));
            string rgb = e.Required("color");
            if (rgb.Length != 6 || !int.TryParse(rgb, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var color))
                throw e.Error(Loc.Text("Runtime.Workshop.Load.10"));
            Fixtures.Add(new(bench.BaseId, bench.Name, BuildingKind.Workstation, e.Glyph(), color,
                [main], e.Number("units", 1, 99), extras, bench.Shops!, 0, 0)
            {
                Station = bench,
                Behavior = ModHooks.Bind<Furniture_Behavior>(e)
            });
        }
        StockRules.LoadWorkshop();
        foreach (var e in root.Elements("Recipe"))
        {
            e.Only("id", "item", "bench", "teachers", "spell", "parts", "name", "power", "minLevel", "count", "class");
            var def = ItemDefinitions.All.GetValueOrDefault(e.Required("item"));
            if (def == null || def.Kind is not (Kind.Potion or Kind.Container or Kind.Sign or Kind.Cage or Kind.Torch or Kind.Tool))
                throw e.Error(Loc.Text("Runtime.Workshop.Load.11"));
            string spell = e.Required("spell");
            if (!SkillDefinitions.TraditionalSpells.Contains(spell) && !FixedFormulas.Is(Kind.Book, spell)) throw e.Error(Loc.T("Runtime.Workshop.Load.12", spell));
            var name = e.Attribute("name") == null ? def.Label : e.Required("name");
            int? power = e.Attribute("power") == null ? null : e.Number("power", 1, 9999);
            string id = e.Attribute("id") == null ? def.Id : e.Required("id");
            if (id.Any(char.IsWhiteSpace) || id.StartsWith("spell-") || id != def.Id && ItemDefinitions.All.ContainsKey(id))
                throw e.Error(Loc.Text("Runtime.Workshop.Load.13"));
            var plan = new CraftPlan(id, name,
                def.Kind == Kind.Potion ? Talent.Alchemy : Talent.Toolmaking, Station(e), Costs(e), Shops(e, "teachers"), spell, def.Kind, power)
            {
                Output = def.Id, Count = e.IntOr("count", 1, 1, 50), RequiredLevel = e.IntOr("minLevel", 1, 1, 99),
                Behavior = ModHooks.Bind<Recipe_Behavior>(e)
            };
            if (!Plans.TryAdd(id, plan)) throw e.Error(Loc.Text("Runtime.Workshop.Load.14"));
        }
        foreach (var e in root.Elements("Binding"))
        {
            e.Only("kind", "bench", "parts");
            var kind = e.Choice<Kind>("kind");
            if (kind is not (Kind.Book or Kind.Scroll)) throw e.Error(Loc.Text("Runtime.Workshop.Load.15"));
            var costs = Costs(e);
            foreach (var spell in SkillDefinitions.TraditionalSpells)
            {
                var design = ItemDefinitions.All.Values.FirstOrDefault(d => d.Kind == kind && d.Effect == spell);
                if (kind == Kind.Scroll && design == null) continue;
                string id = kind + "-" + spell;
                string name = design?.Label ?? Loc.T("Magic.Written", Loc.Label(spell), ItemPrefixes.KindName(kind));
                if (!Plans.TryAdd(id, new(id, name, Talent.Binding, Station(e), costs, [Facility.Magic], spell, kind)))
                    throw e.Error(Loc.Text("Runtime.Workshop.Load.16"));
            }
        }
        foreach (var cost in Plans.Values.SelectMany(p => p.Costs))
            if (!cost.Choices.Any(part => Suppliers(part).Any()))
                throw root.Error(Loc.T("Runtime.Workshop.Load.17", cost.Label));
    }
}
