namespace Resanagia;

public enum Delivery { Direct, Sap, Thorn, Spores, Pollen, Mist, Potion, Spray, Ray, Wave }
public enum Trigger { Contact, Internal, Inhaled, Wound, Wet, Heat, Stay }
internal enum Encounter { Handle, Drift, Swallow, Arrow, Spell, Stay }

public sealed partial record Plant
{
    public Dose[] Reactions { get; init; } = [];
    public bool Airborne => Reactions.Any(r => Exposure.Air(r.Method));
}

internal static class Exposure
{
    static readonly Dictionary<Delivery, Trigger[]> paths = [];
    static readonly Dictionary<(string Plant, bool Air), Dose> known = [];
    static int airborneRate, lingerRate, zoneLingerRate;
    static readonly Delivery[] surfaces = [Delivery.Sap, Delivery.Thorn];
    static readonly Delivery[] clouds = [Delivery.Spores, Delivery.Pollen, Delivery.Mist];

    public static bool Air(Delivery via) => clouds.Contains(via);
    public static void Load()
    {
        var root = XmlData.Root("Reactions.xml", "Reactions");
        root.Only("airborne", "linger", "zoneLinger");
        airborneRate = root.Number("airborne", 0, 100);
        lingerRate = root.Number("linger", 0, 100);
        zoneLingerRate = root.Number("zoneLinger", 0, 100);
        paths.Clear(); known.Clear();
        foreach (var e in root.Elements())
        {
            if (e.HasElements || e.Name != "Path" && e.Name != "Fixed") throw e.Error(Loc.Text("Runtime.Exposure.Load.01"));
            if (e.Name != "Path") continue;
            e.Only("method", "triggers");
            var method = e.Choice<Delivery>("method");
            var triggers = e.Required("triggers").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s =>
                Enum.TryParse<Trigger>(s, out var t) && t.ToString() == s && Enum.IsDefined(t) ?
                t : throw e.Error(Loc.T("Runtime.Exposure.Load.02", s))).Distinct().ToArray();
            if (method == Delivery.Direct || !paths.TryAdd(method, triggers) || !triggers.Contains(Trigger.Contact))
                throw e.Error(Loc.Text("Runtime.Exposure.Load.03"));
            if (triggers.Contains(Trigger.Inhaled) && !Air(method) && method != Delivery.Spray)
                throw e.Error(Loc.Text("Runtime.Exposure.Load.04"));
            if (triggers.Contains(Trigger.Stay))
                throw e.Error(Loc.Text("Runtime.Exposure.Load.05"));
        }
        if (paths.Count != Enum.GetValues<Delivery>().Length - 1) throw root.Error(Loc.Text("Runtime.Exposure.Load.06"));
        foreach (var e in root.Elements("Fixed"))
        {
            e.Only("plant", "method", "trigger", "effect");
            string id = e.Required("plant");
            var method = e.Choice<Delivery>("method");
            var trigger = e.Choice<Trigger>("trigger");
            var plant = Flora.Founder(id) ?? throw e.Error(Loc.T("Runtime.Exposure.Load.07", id));
            if ((Air(method) ? plant.Spores : plant.Touch) == 0)
                throw e.Error(Loc.T("Runtime.Exposure.Load.08", id));
            if ((!Air(method) && !surfaces.Contains(method)) || !paths[method].Contains(trigger) ||
                !known.TryAdd((id, Air(method)), new(e.Choice<Essence>("effect"), 1, 100, method, trigger)))
                throw e.Error(Loc.Text("Runtime.Exposure.Load.09"));
        }
    }

    static T Pick<T>(Random rng, T[] values) => values[rng.Next(values.Length)];
    static Dose Generate(Random rng, Delivery[] routes, int power)
    {
        var via = Pick(rng, routes);
        var op = SharedEffects.Pick(rng, SharedEffects.RawPlants, EffectSource.Plant);
        return new(op, Math.Min(power, op == Essence.Poison ? 35 : 12), 10 * rng.Next(5, 11), via, Pick(rng, paths[via]));
    }

    public static void Assign(Game g)
    {
        var rng = new Random(unchecked(g.Seed * 9049 + 5807));
        for (int i = 0; i < g.Plants.Count; ++i)
        {
            var plant = g.Plants[i];
            List<Dose> recipes = [];
            void Add(bool airborne, int strength)
            {
                if (plant.Fixed)
                {
                    var path = known.GetValueOrDefault((plant.Id, airborne)) ?? (airborne ?
                        new(Essence.Poison, 1, 100, Delivery.Spores, Trigger.Inhaled) : new(Essence.Pain, 1, 100, Delivery.Sap, Trigger.Contact));
                    recipes.Add(path with { Power = strength, Element = plant.Element });
                    return;
                }
                Delivery[] routes = !airborne ? surfaces : plant.Type == "Mushroom" ?
                    [Delivery.Spores, Delivery.Mist] : [Delivery.Pollen, Delivery.Mist];
                recipes.Add(Generate(rng, routes, strength));
                if (rng.Next(3) == 0)
                {
                    var extra = Generate(rng, routes, rng.Next(2, 8));
                    if (extra.Effect != recipes[^1].Effect) recipes.Add(extra);
                }
            }
            if (plant.Touch > 0) Add(false, plant.Touch);
            if (plant.Spores > 0) Add(true, plant.Spores);
            else if (!plant.Fixed && rng.Next(100) < airborneRate) Add(true, rng.Next(2, 10));
            g.Plants[i] = plant with { Reactions = plant.Fixed ? recipes.ToArray() : SharedEffects.Stamp(g, plant.Id, recipes.ToArray()) };
            Sim.Payload(g, plant.Effect, SharedEffects.Seed(g, "food:" + plant.Id));
        }
    }

    // Primary effects remain usable on an ordinary, uninjured target.
    // Secondary compounds can require a wound, water or heat.
    public static Dose[] Compose(Random rng, Dose[] doses, Shape shape)
    {
        return doses.Select((d, index) =>
        {
            var via = shape switch
            {
                Shape.Beam => Delivery.Ray,
                Shape.Mist => Delivery.Mist,
                Shape.Splash => Delivery.Spray,
                Shape.Coat or Shape.Pool => Delivery.Potion,
                Shape.Trap when rng.Next(2) == 0 => Delivery.Spores,
                _ => Delivery.Wave
            };
            var triggers = paths[via];
            if (index == 0) triggers = triggers.Where(t => t is Trigger.Contact or Trigger.Internal).ToArray();
            int chance = shape is Shape.Mist or Shape.Trap or Shape.Pool ? zoneLingerRate : lingerRate;
            bool delayed = index > 0 && rng.Next(100) < chance;
            return d with { Method = via, When = delayed ? Trigger.Stay : Pick(rng, triggers) };
        }).ToArray();
    }

    public static string Description(Dose d, int bonus = 0) =>
        DeliveryText(d, Flora.Amount(d.Effect, Math.Max(1, d.Power + bonus)));

    internal static string DeliveryText(Dose d, string effect)
    {
        string route = d.Method == Delivery.Direct ? "" : $"{Loc.Label(d.Method.ToString())} → {Loc.Label(d.When.ToString())} → ";
        string content = d.Content is { } op ? Loc.T("Text.Exposure.Description.01", Flora.Label(op)) :
            d.Effect == Essence.EraseSpecies ? Loc.T("Text.Exposure.Description.02", BodyEffects.Species(d.Seed)) :
            d.Effect == Essence.TrainTalent ? Loc.T("Text.Exposure.Description.01", BodyEffects.Skill(d.Seed)) : "";
        return $"{route}{effect}{content}  {d.Chance}%";
    }
    public static string Describe(Plant plant) => string.Concat(plant.Reactions.Select(d => "\n" + Description(d)));

    internal static bool CanInhale(Game g, Actor a) =>
        a.Protection <= 0 && !a.Marine && !a.HasTrait("Breathless") &&
        !(a.Z < 0 && g.At(a.X, a.Y, a.Z).Aquatic) && !Society.Immune(a, "Mist");

    internal static bool Enters(Game g, Actor a, Dose d, Encounter eventKind)
    {
        bool inhaled = d.When is Trigger.Inhaled or Trigger.Internal &&
            eventKind is Encounter.Drift or Encounter.Spell or Encounter.Stay &&
            (Air(d.Method) || d.Method == Delivery.Spray) && CanInhale(g, a);
        bool wound = a.Wounds.Count > 0 || a.Hp.Where((hp, slot) => hp < a.MaxHp[slot]).Any();
        return d.When switch
        {
            Trigger.Contact => true,
            Trigger.Stay => eventKind == Encounter.Stay,
            Trigger.Inhaled => inhaled,
            Trigger.Wound => wound,
            Trigger.Heat => a.Burning > 0 || Sim.FireAt(g, a.X, a.Y, a.Z),
            Trigger.Wet => a.WetTurns > 0 || g.At(a.X, a.Y, a.Z).Terrain is Terrain.Water or Terrain.Sea or Terrain.Oasis,
            Trigger.Internal => eventKind is Encounter.Swallow or Encounter.Arrow ||
                d.Method == Delivery.Wave || inhaled || wound ||
                d.Method == Delivery.Thorn && Gear.At(a, WearSlot.Arms) is not { Durability: > 0 },
            _ => false
        };
    }

    public static bool LocalHealing(Dose dose, Encounter encounter) =>
        dose.Effect == Essence.Heal && dose.When == Trigger.Contact && encounter != Encounter.Swallow;

    public static bool Apply(Game g, Actor target, Dose d, Encounter encounter, int bonus = 0, Actor? source = null, bool magic = false, int? hitSlot = null, bool reflectable = true, Item? appraisal = null)
    {
        if (!target.Alive || !Enters(g, target, d, encounter) || d.Chance < 100 && g.Roll(100) >= d.Chance)
            return false;
        if (d.Content is { } content) g.Payloads.TryAdd(Sim.PayloadKey(d.Effect, d.Seed), content);
        bool internalHit = encounter == Encounter.Swallow || d.When is Trigger.Internal or Trigger.Inhaled;
        int? contact = d.When == Trigger.Inhaled ? CommonEffects.InternalPart(g, target) : internalHit ? null : hitSlot;
        bool landed = Flora.TryApply(g, target, d.Effect, Math.Max(1, d.Power + bonus), source, magic || encounter == Encounter.Spell,
            d.Seed, contactSlot: contact, element: d.Element, wound: d.Wound, internalHit: internalHit, reflectable: reflectable, appraisal: appraisal, followUp: d.OnHit);
        if (landed && d.Effect != Essence.Tick && d.OnHit != null && source != null)
            HitSpells.Fire(g, source, target, d.OnHit, d.Seed);
        return true;
    }

    public static void Contact(Game g, Actor a, Plant plant, Actor? source = null)
    {
        using var impact = new ItemGuard.Impact(g);
        foreach (var d in plant.Reactions)
        {
            if (!a.Alive) break;
            if (Air(d.Method)) continue;
            if (Apply(g, a, d, Encounter.Handle, source: source) && a == g.Player)
                g.Log(Loc.T("Battle.Exposed", plant.Display(g.Player), Loc.Label(d.Method.ToString())));
        }
    }
}
