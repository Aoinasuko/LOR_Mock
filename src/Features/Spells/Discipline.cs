namespace Resanagia;

public enum Shape { Normal, Trap, Projectile, Touch, Beam, Self, Mist, Breath, Ring, Ball, Spore, Sigil, Splash, Pool, Coat, Gaze }
public sealed record Dose(Essence Effect, int Power, int Chance, Delivery Method = Delivery.Direct, Trigger When = Trigger.Contact)
{
    public int Seed { get; init; }
    public string Element { get; init; } = "";
    public string Wound { get; init; } = "";
    public Essence? Content { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public HitSpell? OnHit { get; init; }
}
public sealed record Formula(string Id, string Name, int Year, int SiteId, string PlantId, string LiquidId,
    Dose[] Effects, string Parent, bool Spell, bool Offensive, int Cost, int Range, int Radius, Shape Form = Shape.Normal, int Duration = 0)
{
    public string Profile { get; init; } = "";

    // Preserve one intrinsic title across study, casting and every physical copy.
    internal string ItemName(Kind kind) => Loc.T("Magic.Written",
        Id.StartsWith("fixed-", StringComparison.Ordinal) ? Loc.Label(Name) : Name, ItemPrefixes.KindName(kind));
}
public sealed record Liquid(string Id, string Name, string Source, Essence Effect, int Power);

public partial class Game
{
    public List<Formula> Formulas = [];
    public List<Formula> AncientSpells = [];
    public List<Liquid> Liquids = [];
}

public partial class Item
{
    // Keep the actual formula on a physical item so that later discoveries
    // cannot change potions, books, scrolls or coated arrows already in play.
    public Formula? Formula;
}

internal static partial class Discipline
{
    internal static Rarity ScriptRarity(Kind medium, Formula? f) =>
        medium == Kind.Book && f is { Year: 0, Spell: true } && !f.Id.StartsWith("fixed-", StringComparison.Ordinal)
            ? Rarity.Unique : Rarity.Common;

    // Lost spells can be studied, but never enter shops, guilds or copying recipes.
    internal static Item AncientBook(Game g)
    {
        int index = g.AncientSpells.Count + 1;
        string id = $"ancient-spell-{index}";
        var rng = ModApi.RandomFor(g, "AncientSpell", index, 0);
        var first = SharedEffects.Pick(rng, SharedEffects.Pool, EffectSource.Spell);
        var seed = new Formula(id, "", 0, 0, "", "", [new Dose(first, 1, 100)],
            "", true, Harmful(first), 0, 0, 0);
        var form = ShapeFormula(rng, seed with { Effects = ResearchSpell(rng, seed, seed.Offensive, ancient: true) });
        string word = ItemNames.Title(g, new Item { Id = -index });
        var spell = form with { Name = Title(g, word), Effects = SharedEffects.Stamp(g, id, form.Effects) };
        spell = HitSpells.Roll(g, spell);
        g.AncientSpells.Add(spell);
        var book = Spellcraft.Inscribe(spell.Name, Kind.Book, rng.Next(6, 10), 0, formula: spell);
        book.Recipe = Loc.T("Magic.AncientBook");
        book.Identified = false;
        return ItemDefinitions.Materialize(g, book);
    }

    internal static string Summary(Formula f)
    {
        static string Label(Essence effect)
        {
            string key = SharedEffects.Key(effect);
            return Loc.Xml("EffectDef", key, "name", Loc.Xml("EffectDef", key, "itemName", Flora.Label(effect)));
        }
        var effects = f.Effects.Where(d => d.Chance > 0).Select(d => d.Effect).Distinct().Select(Label);
        string names = string.Join(Loc.Text("Magic.EffectJoin"), effects);
        string form = SpellShapes.Title(f.Form);
        return names.Length == 0 ? form : Loc.T("Magic.EffectShape", names, form);
    }

    public static IEnumerable<Formula> Spells(Game g) => g.Formulas.Where(f => f.Spell && f.Year <= g.Year);
    internal static bool CanInscribe(Game g, string name, Kind kind) =>
        kind != Kind.Scroll || Scrolls.HasDesign(name) ||
        Spells(g).Any(f => f.Name == name && Scrolls.CanBind(f));

    // Some effects exist only on a physical medium. Only random workshop
    // products get these variants. Orders and copies preserve the named spell.
    internal static Formula Inscription(Game g, Formula original, EffectSource medium, int itemId)
    {
        var candidates = medium == EffectSource.Wand ? SharedEffects.WandOnly : SharedEffects.ScrollOnly;
        if (candidates.Length == 0 || original.Effects.Length >= 3) return original;
        var rng = ModApi.RandomFor(g, original.Id, itemId, (int)medium);
        var extra = SharedEffects.Draw(rng, candidates.Where(id => Harmful(id) == original.Offensive), medium);
        if (extra is not { } effect) return original;
        string key = $"{original.Id}-{medium}-{itemId}";
        var dose = original.Effects[0] with { Effect = effect, OnHit = null, Seed = 0, Wound = "", Content = null };
        var stamped = SharedEffects.Stamp(g, key, [dose])[0];
        return original with { Id = key, Parent = original.Id, Effects = [.. original.Effects, stamped] };
    }
    public static Formula? Spell(Game g, string name) =>
        g.Formulas.Find(f => f.Spell && f.Year <= g.Year && f.Name == name) ??
        g.AncientSpells.Find(f => f.Name == name) ?? FixedFormulas.Spell(g, name);
    public static IEnumerable<Formula> Potions(Game g) => g.Formulas.Where(f => !f.Spell && f.Year <= g.Year);

    internal static string SummaryLine(Formula? f) =>
        f is { Effects.Length: > 0 } && !f.Id.StartsWith("fixed-", StringComparison.Ordinal)
            ? Loc.T("Formula.Summary", Summary(f)) : "";

    public static string Describe(Formula f, int bonus = 0, bool fromWand = false)
    {
        string summary = SummaryLine(f);
        return (summary.Length == 0 ? "" : summary + "\n") + DeliveryNotes(f, fromWand) + "\n" +
            string.Join("\n", f.Effects.Select(d => Exposure.Description(d, bonus) +
                (d.OnHit == null ? "" : "\n" + HitSpells.Describe(d with { Power = d.Power + bonus }))));
    }

    internal static string DeliveryNotes(Formula f, bool noMana)
    {
        string area = f.Form == Shape.Beam ? Loc.T("Text.Discipline.Describe.01") : f.Radius > 0 ? Loc.T("Text.Discipline.Describe.02", f.Radius) : Loc.T("Text.Discipline.Describe.03");
        string text = f.Spell ? Loc.T("Text.Discipline.Describe.04", SpellShapes.Title(f.Form), (noMana ? 0 : f.Cost), f.Range, area) : Loc.T("Text.Discipline.Describe.05", f.Form, f.Range, area);
        if (f.Duration > 0) text += Loc.T("Text.Discipline.Describe.06", f.Duration) + (f.Form == Shape.Trap ? Loc.T("Text.Discipline.Describe.07") : "");
        if (f.Effects.Any(d => d.When == Trigger.Stay))
            text += Loc.T("Text.Discipline.Describe.08");
        return text;
    }

    public static void Apply(Game g, Actor target, Formula f, int bonus, Actor? source = null, int? hitSlot = null, Item? appraisal = null)
    {
        using var casting = new Traits.Casting(g, f);
        using var impact = new ItemGuard.Impact(g);
        bool drinking = !f.Spell && source == null;
        if (drinking) hitSlot ??= CommonEffects.InternalPart(g, target);
        foreach (var d in f.Effects)
        {
            if (!target.Alive) break;
            if (drinking)
                PotionMixing.Apply(g, target, d with { Power = Math.Clamp(d.Power + bonus, 1, 35) }, target, hitSlot!.Value);
            else
                Exposure.Apply(g, target, d, f.Spell ? Encounter.Spell : Encounter.Arrow,
                    bonus, source ?? target, hitSlot: hitSlot, appraisal: appraisal);
        }
        FixedFormulas.Applied(g, target, source, f, bonus);
    }
}
