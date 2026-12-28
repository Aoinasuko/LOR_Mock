using System.Xml.Linq;

namespace Resanagia;

public partial class Actor
{
    public HashSet<string> Traits = [];
    public bool HasTrait(string id) => Traits.Contains(id);
    internal int TraitHpRate
    {
        get
        {
            int total = 0;
            foreach (var id in Traits) total += Resanagia.Traits.Of(id).HpRate;
            return total;
        }
    }
}

public enum TraitKind
{
    Special, Block, Ward, Stat, Toughness, Critical, Growth, SureHit, SpellPower, Counter,
    Hit, Retaliate, Kill, Death, Crisis, Pulse
}

internal sealed record Trait(string Id, string Name, TraitKind Kind, bool Random, int Chance, int Proc,
    string Target, int Amount, int Interval, Essence? Effect, string Desc, string EffectDesc, TraitBase? Behavior,
    Dictionary<string, int>? Stats, Dictionary<string, int>? Wards, int HpRate, int StartGold)
{
    public bool AffectsVitals => Id == "Unyielding" || Kind == TraitKind.Stat || Stats != null || HpRate != 0;
}

internal static partial class Traits
{
    static readonly Dictionary<string, Trait> catalog = [];
    static Trait[] randomPool = [];
    static int maxRandom;
    public static IEnumerable<Trait> All => catalog.Values;
    public static Trait Of(string id) => catalog[id];
    static bool Payload(TraitKind kind) => kind is TraitKind.Hit or TraitKind.Retaliate or TraitKind.Kill
        or TraitKind.Death or TraitKind.Crisis or TraitKind.Pulse;
    static bool Ranked(TraitKind kind) => kind is TraitKind.Toughness or TraitKind.Critical
        or TraitKind.Growth or TraitKind.SureHit or TraitKind.SpellPower;

    public static void Load() => Load(XmlData.Root("Traits.xml", "Traits"));
    internal static void Load(XElement root)
    {
        root.Only("maxRandom");
        int limit = root.Number("maxRandom", 0, 20);
        Dictionary<string, Trait> next = [];
        foreach (var e in root.Elements())
        {
            if (e.Name != "Trait" || e.Elements().Any(x => x.Name != "StatusFix" && x.Name != "ElementDefFix"))
                throw e.Error(Loc.Text("Runtime.Traits.Load.01"));
            e.Only("id", "name", "type", "target", "amount", "randomApply", "chance", "proc", "interval", "desc", "effectDesc", "class", "hpRateFix", "startGold");
            string id = e.Required("id");
            string Label(string field) => Loc.Xml("Traits", id, field, (string?)e.Attribute(field) ?? "");
            string name = Loc.Xml("Traits", id, "name", e.Required("name"));
            if (id.Any(char.IsWhiteSpace)) throw e.Error(Loc.Text("Runtime.Traits.Load.02"));
            var kind = e.Attribute("type") == null ? TraitKind.Special : e.Choice<TraitKind>("type");
            var behavior = ModHooks.Bind<TraitBase>(e);
            if (behavior != null && kind != TraitKind.Special)
                throw e.Error(Loc.Text("Runtime.Traits.Load.03"));
            bool payload = Payload(kind);
            bool hasTarget = payload || kind is TraitKind.Block or TraitKind.Stat or TraitKind.Growth or TraitKind.Ward or TraitKind.Counter;
            string target = hasTarget ? e.Required("target") : "";
            int max = kind switch
            {
                TraitKind.Growth => 1000,
                TraitKind.Critical or TraitKind.Toughness or TraitKind.SureHit or TraitKind.SpellPower => 100,
                _ => 35
            };
            int amount = kind is TraitKind.Special or TraitKind.Block ? 0 : e.Number("amount", 1, max);
            int interval = kind == TraitKind.Pulse ? e.Number("interval", 1, 2880) : 0;
            int proc = payload ? e.Number("proc", 1, 100) : 100;
            if (kind is TraitKind.Ward or TraitKind.Counter && !ElementData.Names.Contains(target))
                throw e.Error(Loc.Text("Runtime.Traits.Load.05"));
            if (kind is TraitKind.Stat or TraitKind.Growth) _ = e.Choice<Stat>("target");
            Essence? effect = kind == TraitKind.Block || payload ? e.Choice<Essence>("target") : null;
            Dictionary<string, int>? modifiers = null, wards = null;
            if (e.Element("StatusFix") is { } stats)
            {
                modifiers = [];
                foreach (var field in stats.Attributes())
                {
                    string key = field.Name.LocalName;
                    Stat stat = key switch
                    {
                        "STR" => Stat.Strength, "END" => Stat.Endurance, "DEX" => Stat.Dexterity,
                        "INT" => Stat.Intelligence, "MAG" => Stat.Magical, "CHA" => Stat.Charisma,
                        _ => throw stats.Error(Loc.T("Runtime.Traits.Load.06", key), key)
                    };
                    modifiers.Add(stat.ToString(), stats.Number(key, -100, 100));
                }
            }
            if (e.Element("ElementDefFix") is { } elements)
                wards = elements.Attributes().ToDictionary(a => a.Name.LocalName,
                    a => elements.Number(a.Name.LocalName, -20, 20));
            var rule = new Trait(id, name, kind, e.Flag("randomApply"), e.IntOr("chance", 1, 0, 100), proc, target, amount, interval, effect,
                Label("desc"), Label("effectDesc"), behavior, modifiers, wards, e.IntOr("hpRateFix", 0, -100, 1000), e.IntOr("startGold", 0, 0, 9999));
            if (!next.TryAdd(id, rule)) throw e.Error(Loc.T("Runtime.Traits.Load.07", id));
        }
        foreach (var wound in DomainRows.For("Wound"))
        {
            string key = wound.Element("ID")!.Value;
            string label = Loc.Xml("Wounds", key, "name", wound.Element("Label")!.Value);
            string id = WoundDefinitions.TraitId(key);
            next.Add(id, new(id, Loc.T("Bestiary.Resistant", label), TraitKind.Special, false, 0, 100,
                "", 0, 0, null, Loc.T("Bestiary.Wound", label), Loc.T("Bestiary.WoundInfo"), null, null, null, 0, 0));
        }
        catalog.Clear();
        foreach (var entry in next) catalog.Add(entry.Key, entry.Value);
        maxRandom = limit;
        randomPool = catalog.Values.Where(p => p.Random && p.Chance > 0).ToArray();
    }

    public static string[] Read(XElement e)
    {
        if (e.Attribute("traits") == null) return [];
        string[] ids = e.Required("traits").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (ids.Distinct().Count() != ids.Length) throw e.Error(Loc.Text("Runtime.Traits.Read.01"));
        foreach (string id in ids) if (!catalog.ContainsKey(id)) throw e.Error(Loc.T("Runtime.Traits.Read.02", id));
        return ids;
    }

    // Use an independent stream for birth traits. A cap after uniform sampling
    // prevents entries near the top of the XML from crowding out the others.
    public static void Roll(Game g, Actor a, CreatureDefinition? definition = null)
    {
        definition ??= CreatureDefinitions.Special.GetValueOrDefault(a.Role) ?? CreatureDefinitions.ForActor(a);
        bool wild = definition?.IsRandomNPC == true;
        bool citizen = a.Role is Role.Resident or Role.Recruit or Role.Merchant or Role.Guard or Role.Captive;
        if ((!wild && !citizen) || maxRandom == 0) return;
        var rng = new Random(SharedEffects.Seed(g, "traits", a.Id));
        if (citizen && rng.Next(100) >= 25) return;
        int count = 0, limit = citizen ? 1 : maxRandom;
        var selected = new Trait[limit];
        foreach (var p in randomPool)
        {
            if (citizen && !Ranked(p.Kind) && p.Kind is not (TraitKind.Stat or TraitKind.Ward or TraitKind.Block)) continue;
            if (a.HasTrait(p.Id) || rng.Next(100) >= p.Chance) continue;
            // A birth can grant only one tier of a given ability.
            if (Ranked(p.Kind))
            {
                if (a.Traits.Any(id => Of(id).Kind == p.Kind && Of(id).Target == p.Target)) continue;
                int index = Array.FindIndex(selected, t => t != null && t.Kind == p.Kind && t.Target == p.Target);
                if (index >= 0)
                {
                    if (Better(p, selected[index].Amount)) selected[index] = p;
                    continue;
                }
            }
            int put = count < limit ? count : rng.Next(count + 1);
            if (put < limit) selected[put] = p;
            count++;
        }
        bool stats = false;
        for (int i = 0; i < Math.Min(count, limit); i++)
        {
            var p = selected[i];
            a.Traits.Add(p.Id);
            if (p.AffectsVitals) stats = true;
        }
        if (stats) Stats.Refresh(a, true);
    }

    public static string Describe(Actor a) => string.Join("・", a.Traits.Select(id => Of(id).Name));
    public static IEnumerable<string> Details(Actor a, bool detailed = true)
    {
        foreach (var id in a.Traits)
        {
            var p = Of(id);
            yield return p.Desc.Length > 0 ? p.Desc : p.Name;
            if (detailed && Text(p) is { Length: > 0 } detail) yield return $"（{detail}）";
        }
    }
    internal static string Text(Trait p)
    {
        if (p.EffectDesc.Length > 0) return p.EffectDesc;
        string label = p.Effect is { } id ? Flora.Label(id) : Loc.Label(p.Target);
        string when = p.Kind switch
        {
            TraitKind.Block => Loc.T("Text.Traits.Text.01", label),
            TraitKind.Ward => Loc.T("Text.Traits.Text.02", label, p.Amount),
            TraitKind.Stat => $"{label} +{p.Amount}",
            TraitKind.Hit => Loc.T("Text.Traits.Text.03"),
            TraitKind.Retaliate => Loc.T("Text.Traits.Text.04"),
            TraitKind.Kill => Loc.T("Text.Traits.Text.05"),
            TraitKind.Death => Loc.T("Text.Traits.Text.06"),
            TraitKind.Crisis => Loc.T("Text.Traits.Text.07"),
            TraitKind.Pulse => Loc.T("Text.Traits.Text.08", p.Interval),
            _ => ""
        };
        return Payload(p.Kind) ? $"{when}{label} {p.Amount}（{p.Proc}％）" : when;
    }

    public static bool Blocks(Actor a, Essence effect)
    {
        if (Society.Immune(a, effect)) return true;
        if (a.Traits.Count == 0) return false;
        if (a.HeadOnly && effect is Essence.InstantDeath or Essence.DeathClock or Essence.EraseSpecies or Essence.Death or Essence.DeathSentence) return true;
        if (effect is Essence.Death or Essence.InstantDeath or Essence.TurnUndead && a.HasTrait("DeathDef")) return true;
        if (Auras.Curse(effect) && (a.HasTrait("CurseDef") || a.HasTrait("IsUndead"))) return true;
        if (a.HasTrait("Painless") && effect is Essence.Pain or Essence.Relief) return true;
        if (a.HasTrait("Breathless") && effect is Essence.Choke or Essence.FloodLungs) return true;
        var blocked = effect switch
        {
            Essence.DeathSentence => Essence.DeathClock,
            Essence.Death => Essence.InstantDeath,
            Essence.Stone => Essence.Petrify,
            _ => effect
        };
        foreach (var id in a.Traits)
            if (Of(id) is { Kind: TraitKind.Block } p && (p.Effect == effect || p.Effect == blocked)) return true;
        return false;
    }

    static bool Better(Trait p, int current) => current == 0 ||
        (p.Kind == TraitKind.Toughness ? p.Amount < current : p.Amount > current);

    public static int Bonus(Actor a, TraitKind kind, string target)
    {
        int bonus = 0;
        foreach (var id in a.Traits)
        {
            var p = Of(id);
            if (p.Kind == kind && p.Target == target)
            {
                if (!Ranked(kind)) bonus += p.Amount;
                else if (Better(p, bonus)) bonus = p.Amount;
            }
            if (kind == TraitKind.Stat && p.Stats != null) bonus += p.Stats.GetValueOrDefault(target);
            if (kind == TraitKind.Ward && p.Wards != null) bonus += p.Wards.GetValueOrDefault(target);
        }
        return bonus;
    }

    internal static int NativeWard(CreatureDefinition type, string element)
    {
        int points = type.Affinities.GetValueOrDefault(element);
        foreach (var id in type.Traits)
        {
            var p = Of(id);
            if (p.Kind == TraitKind.Ward && p.Target == element) points += p.Amount;
            if (p.Wards != null) points += p.Wards.GetValueOrDefault(element);
        }
        return points;
    }

    internal static string? EquipRestriction(Actor a, Item item)
    {
        foreach (var id in a.Traits)
        {
            if (Of(id).Behavior is not { } handler || !ModHooks.Enabled(handler)) continue;
            try { if (handler.EquipRestriction(a, item) is { } reason) return reason; }
            catch (Exception ex) { ModHooks.Failed(null, handler, ex); }
        }
        return null;
    }
}
