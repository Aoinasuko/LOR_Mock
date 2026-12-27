namespace Resanagia;

internal static partial class Discipline
{
    sealed record Source(string Id, string Name, string Habitat, Essence[] Effects, int Min, int Max);
    static readonly List<Source> sources = [];
    static SpellShapes.Profile[] spellForms = [], potionForms = [];
    internal static IEnumerable<SpellShapes.Profile> SpellForms => spellForms;
    static int interval, doubleSpell, tripleSpell;
    static string[] Colours => Vocabulary.Get("Alchemy.Colours");
    static string[] Methods => Vocabulary.Get("Alchemy.Methods");

    public static void Load()
    {
        var root = XmlData.Root("Alchemy.xml", "Alchemy");
        root.Only("interval", "spells", "potions", "doubleSpell", "tripleSpell", "onHitChance");
        HitSpells.Chance = root.IntOr("onHitChance", 3, 0, 100);
        doubleSpell = root.IntOr("doubleSpell", 30, 0, 100);
        tripleSpell = root.IntOr("tripleSpell", 10, 0, 100);
        if (doubleSpell + tripleSpell > 100)
            throw root.Error(Loc.Text("Runtime.Alchemy.Load.01"));
        SpellShapes.ValidateSchools();
        SpellShapes.Profile[] FormsFor(string key, bool spell) =>
            root.Required(key).Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(name => SpellShapes.Find(root, name, spell)).ToArray();
        spellForms = FormsFor("spells", true);
        potionForms = FormsFor("potions", false);
        interval = root.Number("interval", 3, 25);
        sources.Clear();
        foreach (var e in root.Elements())
        {
            if (e.Name != "Liquid" || e.HasElements) throw e.Error(Loc.Text("Runtime.Alchemy.Load.02"));
            e.Only("id", "name", "source", "effects", "min", "max");
            var id = e.Required("id");
            string place = e.Required("source");
            if (sources.Any(s => s.Id == id) || (id != "water" && Workshop.Parts.ContainsKey(id)))
                throw e.Error(Loc.T("Runtime.Alchemy.Load.03", id));
            if (place is not ("River" or "Oasis" or "Sea" or "Waterfall" or "Grass" or "Tree" or "Volcano" or "Shop"))
                throw e.Error(Loc.T("Runtime.Alchemy.Load.04", place));
            int min = e.Number("min", 1, 15);
            var effects = e.Required("effects").Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => SharedEffects.TryResolve(s, out var op)
                    ? op : throw e.Error(Loc.T("Runtime.Alchemy.Load.05", s))).Distinct().ToArray();
            if (!effects.Any(id => SharedEffects.Of(id).Pool > 0 && SharedEffects.Allows(id, EffectSource.Other)))
                throw e.Error(Loc.Text("Runtime.Alchemy.Load.06"));
            sources.Add(new(id, e.Required("name"), place, effects, min, e.Number("max", min, 15)));
        }
        foreach (var list in new[] { spellForms, potionForms })
        {
            if (list.Any(p => p.Liquid != null && !sources.Any(s => s.Id == p.Liquid)))
                throw root.Error(Loc.Text("Runtime.Alchemy.Load.07"));
            foreach (var source in sources)
                foreach (bool harmful in new[] { true, false })
                    if (!list.Any(p => (p.Liquid == null || p.Liquid == source.Id) && (p.Offensive == null || p.Offensive == harmful)))
                        throw root.Error(Loc.T("Runtime.Alchemy.Load.08", source.Id));
        }
        if (sources.Count < 2 || !sources.Any(s => s.Id == "water") || !Workshop.Parts.ContainsKey("water") ||
            !Workshop.Benches.ContainsKey("lab")) throw root.Error(Loc.Text("Runtime.Alchemy.Load.09"));
    }

    public static void Start(Game g)
    {
        var random = new Random(unchecked(g.Seed * 5281 + 923));
        foreach (var source in sources)
        {
            string name = source.Id == "water" ? Workshop.Parts["water"].Name :
                Pick(random, Colours) + Loc.Text("Runtime.Alchemy.Start.01") + source.Name;
            g.Liquids.Add(new(source.Id, name, source.Habitat, SharedEffects.Pick(random, source.Effects),
                random.Next(source.Min, source.Max + 1)));
        }
    }

    static T Pick<T>(Random rng, T[] list) => list[rng.Next(list.Length)];

    internal static bool Harmful(Essence effect) => SharedEffects.Of(effect).Harmful;

    static string Title(Game g, string proposed)
    {
        string name = proposed;
        for (int i = 2; g.Formulas.Any(r => r.Name == name) || g.AncientSpells.Any(r => r.Name == name) || ItemDefinitions.Spells.Contains(name) || Spellcraft.Attack(name) || FixedFormulas.Has(name); i++)
            name = proposed + $"〈{i}〉";
        return name;
    }

    static Dose[] Extract(Random rng, Plant herb, Liquid liquid, Formula? previous)
    {
        var effects = new List<Dose>();
        void Add(Essence effect, int power, int chance)
        {
            if (SharedEffects.Of(effect).Pool == 0 || !SharedEffects.Allows(effect, EffectSource.Potion)) return;
            int i = effects.FindIndex(d => d.Effect == effect);
            if (i < 0) effects.Add(new(effect, power, chance));
            else effects[i] = effects[i] with { Power = Math.Min(25, effects[i].Power + power) };
        }
        Add(herb.Effect, Math.Clamp(herb.Power + rng.Next(2, 6), 1, 18), 100);
        Add(liquid.Effect, liquid.Power + rng.Next(3), rng.Next(5, 11) * 10);
        if (herb.Reactions.Length > 0)
        {
            var trace = Pick(rng, herb.Reactions);
            Add(trace.Effect, Math.Clamp(trace.Power / 2, 2, 12), rng.Next(2, 8) * 10);
        }
        else if (previous != null)
        {
            var inherited = Pick(rng, previous.Effects);
            Add(inherited.Effect, Math.Max(1, inherited.Power / 2), rng.Next(3, 9) * 10);
        }
        // A restricted catalyst can be discovered during distillation even when
        // neither the raw plant nor the solvent can carry that effect.
        if (effects.Count < 3 && SharedEffects.Refined.Length != 0 &&
            SharedEffects.Draw(rng, SharedEffects.Refined, EffectSource.Potion) is { } traceEffect)
            Add(traceEffect, Math.Max(1, herb.Power / 2), 60);
        return effects.ToArray();
    }

    internal static int SpellEffectCount(int draw) =>
        draw < tripleSpell ? 3 : draw < tripleSpell + doubleSpell ? 2 : 1;

    // Roll once per historical discovery. Books, scrolls and descendants
    // that refer to this school must not reroll its list of effects.
    static Dose[] ResearchSpell(Random rng, Formula parent, bool offensive)
    {
        int count = SpellEffectCount(rng.Next(100));
        var related = parent.Effects.Where(d => Harmful(d.Effect) == offensive &&
            SharedEffects.Of(d.Effect).Pool > 0 && SharedEffects.Allows(d.Effect, EffectSource.Spell))
            .Select(d => d.Effect).Distinct().ToList();
        while (related.Count < count)
        {
            var candidates = SharedEffects.Pool.Where(e => SharedEffects.Allows(e, EffectSource.Spell) &&
                Harmful(e) == offensive && !related.Contains(e)).ToArray();
            if (candidates.Length == 0) break;
            related.Add(SharedEffects.Pick(rng, candidates, EffectSource.Spell));
        }
        return related.Take(count).Select((op, index) => new Dose(op,
            Math.Clamp((parent.Effects.FirstOrDefault(d => d.Effect == op)?.Power ?? rng.Next(3, 8)) + rng.Next(-1, 4), 2, 18),
            index == 0 ? 100 : rng.Next(3, 10) * 10)).ToArray();
    }

    // Use a separate per-year stream. Existing cities, discoveries and the
    // local biome influence research without moving the political simulation RNG.
    public static void Year(Game g)
    {
        if (g.Plants.Count == 0 || g.Liquids.Count == 0) return;
        int y = g.Year;
        bool write = y > g.HistoryYears ? y % 2 == 0 : y is 2 or 4 || y % interval == 2;
        if (!write && y <= g.HistoryYears && y is not (1 or 3) && y % interval != 0) return;
        var towns = g.Sites.Where(s => s.IsTown && s.Founded <= y).ToArray();
        if (towns.Length == 0) return;
        var rng = new Random(unchecked(g.Seed * 7307 + y * 31469));
        var site = y <= 2 ? towns[0] : Pick(rng, towns);
        var older = g.Formulas.Where(f => f.Year < y && !f.Spell).ToArray();
        var baseDrug = older.LastOrDefault();
        Formula f;
        string discovery;
        if (write && baseDrug != null)
        {
            var prior = g.Formulas.Where(x => x.Spell && x.Year < y && x.SiteId == site.Id).ToArray();
            var parent = prior.Length > 0 && rng.Next(4) == 0 ? Pick(rng, prior) : baseDrug;
            bool offensive = Harmful(parent.Effects[0].Effect);
            var doses = ResearchSpell(rng, parent, offensive);
            if (doses.Length == 0) return;
            discovery = Loc.T("Runtime.Alchemy.Year.01", parent.Name);
            f = new($"spell-{y}", "", y, site.Id, parent.PlantId, parent.LiquidId, doses, parent.Id,
                true, offensive, 0, 0, 0);
        }
        else
        {
            var biome = g.At(site.X, site.Y, 0).Biome;
            var local = g.Plants.Where(p => p.Biomes.Contains(biome)).ToArray();
            var herbs = y == 3 ? g.Plants.Where(p => Harmful(p.Effect)).ToArray() :
                rng.Next(3) == 0 && local.Length > 0 ? local : g.Plants.ToArray();
            var herb = y == 1 ? g.Plants.Find(p => p.Id == "healleaf") ?? g.Plants[0] :
                Pick(rng, herbs.Length > 0 ? herbs : g.Plants.ToArray());
            var liquids = g.Liquids.Where(l => !older.Any(p => p.PlantId == herb.Id && p.LiquidId == l.Id)).ToArray();
            var liquid = y == 1 ? g.Liquids.Single(l => l.Id == "water") :
                Pick(rng, liquids.Length > 0 ? liquids : g.Liquids.ToArray());
            var prior = older.LastOrDefault(p => p.PlantId == herb.Id || p.LiquidId == liquid.Id && p.SiteId == site.Id);
            var doses = Extract(rng, herb, liquid, prior);
            if (doses.Length == 0) return;
            f = new($"potion-{y}", "", y, site.Id, herb.Id, liquid.Id, doses, prior?.Id ?? "",
                false, Harmful(doses[0].Effect), 0, 0, 0);
            discovery = Loc.T("Runtime.Alchemy.Year.02", herb.Name, liquid.Name, Pick(rng, Methods));
        }
        f = ShapeFormula(rng, f);
        string effects = string.Join(Loc.Text("Runtime.Alchemy.Year.03"), f.Effects.Take(2).Select(d => Flora.Label(d.Effect)));
        var ruler = g.Nations.Find(n => n.Id == site.NationId)?.Sovereign;
        string titleWord = ruler != null && rng.Next(8) == 0 ? ruler.Name :
            ItemNames.Title(g, new Item { Id = y }, site.Id);
        string fullName = Title(g, f.Spell ? SpellName(f, titleWord)
            : Loc.T("Runtime.Alchemy.Year.04", titleWord, effects));
        string text = Loc.T("Runtime.Alchemy.Year.07", discovery, fullName, (f.Spell ? Loc.Text("Runtime.Alchemy.Year.05") : Loc.Text("Runtime.Alchemy.Year.06")));
        f = f with { Name = fullName };
        if (f.Effects.Any(d => d.Effect == Essence.RestoreParts))
            f = f with { Effects = f.Effects.Select(d => d.Effect == Essence.RestoreParts ? d with { When = Trigger.Contact, Chance = 100 } : d).ToArray() };
        f = f with { Effects = SharedEffects.Stamp(g, f.Id, f.Effects) };
        if (f.Spell) f = HitSpells.Roll(g, f);
        g.Formulas.Add(f);
        g.History.Add(new(y, Loc.T("Runtime.Alchemy.Year.08", site.Name, text, SpellShapes.Title(f.Form), Flora.Label(f.Effects[0].Effect)), site.Id));
    }

    static Formula ShapeFormula(Random rng, Formula f)
    {
        var profiles = f.Spell ? spellForms : potionForms;
        bool targeted = !f.Offensive && f.Effects.Any(d => d.Effect == Essence.Enhance);
        if (targeted)
        {
            var preferred = profiles.Where(p => p.Form == (f.Spell ? Shape.Touch : Shape.Coat) && p.Chance(f) > 0).ToArray();
            if (preferred.Length > 0) profiles = preferred;
        }
        int roll = rng.Next(profiles.Sum(p => p.Chance(f)));
        var profile = profiles.First(p => (roll -= p.Chance(f)) < 0);
        var form = profile.Form;
        int radius = profile.Radius(rng);
        int range = profile.Range(rng, f.Spell);
        var doses = Exposure.Compose(rng, f.Effects, form);
        if (f.Spell)
        {
            doses = doses.Select(d => d with { When = form == Shape.Mist && rng.Next(2) == 0 ?
                Trigger.Inhaled : Trigger.Contact }).ToArray();
        }
        if (targeted)
            doses = doses.Select(d => d.Effect == Essence.Enhance ? d with { When = Trigger.Contact, Power = 1, Chance = 100 } : d).ToArray();
        bool field = form is Shape.Mist or Shape.Sigil or Shape.Trap or Shape.Pool || doses.Any(d => d.When == Trigger.Stay);
        return f with
        {
            Form = form,
            Profile = profile.Id,
            Effects = doses,
            Range = range,
            Radius = radius,
            Duration = f.Spell && form is Shape.Mist or Shape.Sigil ? Discipline.FieldDuration(form, doses.Max(d => d.Power)) : field ? rng.Next(profile.MinTurns, profile.MaxTurns + 1) : 0,
            Cost = f.Spell ? SpellShapes.Cost(form, Math.Clamp(1 + doses.Length + doses[0].Power / 5, 3, 10)) : 0
        };
    }
}
