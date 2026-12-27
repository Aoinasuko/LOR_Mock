using System.Text.Json.Serialization;
using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// Components are shared, state belongs to the recipient. An infection has an
// element and an originator in addition to its remaining lifetime.
public readonly record struct StatusContext(string StatusID, int Remaining, MiasmaCurse? Infection = null);

public abstract class StatusComponent : DefinitionBehavior
{
    public string ComponentID { get; internal set; } = "";
    public virtual void OnApplied(Game game, Actor target, StatusContext state) { }
    public virtual void OnTimeElapsed(Game game, Actor target, StatusContext state) { }
    public virtual void OnExpired(Game game, Actor target, StatusContext state) { }
    public virtual int ModifyDamage(Game game, Actor target, string element, int amount) => amount;
}

public partial class Actor
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? TimedStatuses;
}

public static partial class ModApi
{
    public static IEnumerable<string> Statuses => StatusDefinitions.IDs;
    public static int StatusTurns(Actor actor, string id) => StatusDefinitions.Of(id).Turns(actor);
    public static bool ApplyStatus(Game game, Actor actor, string id, int power) =>
        StatusDefinitions.Of(id).Apply(game, actor, power);
    public static bool ClearStatus(Game game, Actor actor, string id) =>
        StatusDefinitions.Of(id).Clear(game, actor);
}

internal static class StatusDefinitions
{
    static readonly Dictionary<string, StatusDefinition> definitions = new(StringComparer.Ordinal);
    internal static StatusDefinition Wet { get; private set; } = null!;
    internal static StatusDefinition Blind { get; private set; } = null!;
    internal static StatusDefinition Miasma { get; private set; } = null!;
    internal static IEnumerable<string> IDs => definitions.Keys;
    internal static StatusDefinition Of(string id) => definitions.TryGetValue(id, out var definition)
        ? definition : throw new InvalidDataException($"StatusDef / {id}");

    internal static void Load()
    {
        definitions.Clear();
        foreach (var row in Rows("StatusDef"))
        {
            var def = new StatusDefinition(row);
            definitions.Add(def.Id, def);
        }
        Blind = Of("Blind");
        Wet = Of("Wet");
        Miasma = Of("Miasma");
    }

    internal static void Tick(Game g, Actor target)
    {
        if (target.TimedStatuses is not { Count: > 0 } active) return;
        foreach (var id in active.Keys.ToArray())
            if (target.Alive) Of(id).Tick(g, target);
    }

    internal static int Damage(Game g, Actor target, string element, int amount)
    {
        if (target.WetTurns > 0) amount = Wet.Damage(g, target, element, amount);
        if (target.Blind > 0) amount = Blind.Damage(g, target, element, amount);
        if (target.BodyClock is { Miasmas.Count: > 0 }) amount = Miasma.Damage(g, target, element, amount);
        if (target.TimedStatuses is { Count: > 0 } active)
            foreach (var id in active.Keys.ToArray())
                if (active.ContainsKey(id)) amount = Of(id).Damage(g, target, element, amount);
        return amount;
    }
}

internal sealed class StatusDefinition
{
    enum Stacking { Longest, Extend, Replace, PerElement }
    readonly Stacking stacking;
    readonly int basis, rate, divisor, limit;
    internal string Id { get; }
    internal string Label { get; }
    readonly StatusComponent[] parts;
    internal int SpreadRadius { get; }
    internal int SpreadDivisor { get; }

    static int Number(XElement row, string key, int fallback, int min = 0, int max = 100000)
    {
        if (row.Element(key) is not { } e) return fallback;
        return int.TryParse(e.Value, out int value) && value >= min && value <= max ? value : throw e.Error(key);
    }

    internal StatusDefinition(XElement row)
    {
        Id = Value(row, "ID");
        Label = Loc.Xml("StatusDef", Id, "name", Value(row, "Label"));
        string mode = Value(row, "Stacking");
        if (!Enum.TryParse(mode, out stacking) || !Enum.IsDefined(stacking) || mode != stacking.ToString() ||
            (stacking == Stacking.PerElement) != (Id == "Miasma")) throw row.Error(Id + " / Stacking");
        basis = Number(row, "BaseTurns", 0);
        rate = Number(row, "PowerRate", 1);
        divisor = Number(row, "PowerDivisor", 1, 1);
        limit = Number(row, "MaxTurns", int.MaxValue, 1, int.MaxValue);
        var used = new HashSet<string>();
        var list = new List<(int Priority, StatusComponent Part)>();
        foreach (var entry in DomainRows.Components(row))
        {
            string key = Value(entry, "ID"), type = Value(entry, "Class");
            if (!used.Add(key)) throw entry.Error(Id + " / " + key);
            StatusComponent part;
            switch (type)
            {
                case "Messages":
                    part = new StatusMessages(Value(entry, "BeginKey"), Value(entry, "EndKey"));
                    break;
                case "ElementScale":
                    var id = Value(entry, "ElementID");
                    if (!Rows("ElementDef").Any(e => Value(e, "ID") == id)) throw entry.Error(id);
                    part = new ElementScale(DomainRows.Key("Element", id), Number(entry, "Percent", 100, 0, 1000));
                    break;
                case "MiasmaDamage" when Id == "Miasma":
                    part = new MiasmaDamage(Number(entry, "PowerDivisor", 6, 1));
                    break;
                case "MiasmaSpread" when Id == "Miasma":
                    if (SpreadRadius != 0) throw entry.Error(type);
                    SpreadRadius = Number(entry, "Radius", 2, 1, 20);
                    SpreadDivisor = Number(entry, "PowerDivisor", 2, 2);
                    part = new MiasmaSpread(SpreadDivisor);
                    break;
                default:
                    var binding = new XElement("Status", new XAttribute("class", type), new XAttribute("id", key));
                    CopyOrigin(entry, binding);
                    binding.AddAnnotation(new ModHooks.Source(entry));
                    part = ModHooks.Bind<StatusComponent>(binding)!;
                    break;
            }
            part.Id = Id;
            part.ComponentID = key;
            list.Add((Number(entry, "Priority", 0, -100000), part));
        }
        parts = list.OrderBy(x => x.Priority).Select(x => x.Part).ToArray();
    }

    internal int Duration(int power) => (int)Math.Clamp(basis + (long)power * rate / divisor, 1, limit);
    internal int Turns(Actor a) => Id switch
    {
        "Wet" => a.WetTurns, "Blind" => a.Blind,
        "Miasma" => a.BodyClock is { Miasmas.Count: > 0 } b ? b.Miasmas.Max(m => m.Remaining) : 0,
        _ => a.TimedStatuses?.GetValueOrDefault(Id) ?? 0
    };
    void Set(Actor a, int turns)
    {
        if (Id == "Wet") a.WetTurns = turns;
        else if (Id == "Blind") a.Blind = turns;
        else if (turns > 0) (a.TimedStatuses ??= [])[Id] = turns;
        else if (a.TimedStatuses?.Remove(Id) == true && a.TimedStatuses.Count == 0) a.TimedStatuses = null;
    }

    internal bool Apply(Game g, Actor target, int power)
    {
        if (!target.Alive || power < 0) return false;
        if (stacking == Stacking.PerElement)
        {
            string element = SharedEffects.Of(Essence.Miasma).Element;
            if (Effect_Miasma.Infected(target, element)) return false;
            Effect_Miasma.Seed(g, target, Essence.Miasma, element, power, null, false);
            return Effect_Miasma.Infected(target, element);
        }
        int current = Turns(target), remaining = Duration(power);
        if (stacking == Stacking.Extend) remaining = (int)Math.Min(limit, (long)remaining + current);
        else if (stacking == Stacking.Longest) remaining = Math.Max(current, remaining);
        if (current == remaining) return false;
        Set(target, remaining);
        if (current == 0) Begin(g, target, new(Id, remaining));
        return true;
    }

    internal void Shorten(Game g, Actor target, int amount)
    {
        if (amount <= 0 || stacking == Stacking.PerElement) return;
        int current = Turns(target);
        if (current <= amount) Clear(g, target);
        else Set(target, current - amount);
    }

    internal void LiftInfection(Game g, Actor target, MiasmaCurse infection)
    {
        if (target.BodyClock is not { } clock || !clock.Miasmas.Remove(infection)) return;
        End(g, target, new(Id, 0, infection with { Remaining = 0 }));
        if (clock.Empty && target.BodyClock == clock) target.BodyClock = null;
    }

    internal bool Clear(Game g, Actor target)
    {
        if (Turns(target) <= 0) return false;
        if (stacking == Stacking.PerElement)
        {
            foreach (var infection in target.BodyClock!.Miasmas.ToArray())
                LiftInfection(g, target, infection);
        }
        else
        {
            Set(target, 0);
            End(g, target, new(Id, 0));
        }
        return true;
    }

    internal void Tick(Game g, Actor target)
    {
        int current = Turns(target);
        if (current <= 0) return;
        Set(target, current - 1);
        Elapse(g, target, new(Id, current - 1));
    }

    internal void Begin(Game g, Actor target, StatusContext state) =>
        Dispatch(g, target, Moment.Applied, state);

    internal void Elapse(Game g, Actor target, StatusContext state)
    {
        Dispatch(g, target, Moment.Elapsed, state);
        if (state.Remaining == 0 && target.Alive) End(g, target, state);
    }

    void End(Game g, Actor target, StatusContext state) => Dispatch(g, target, Moment.Expired, state);

    internal int Damage(Game g, Actor target, string element, int amount) =>
        Dispatch(g, target, Moment.Damage, default, element, amount);

    // A component may damage its owner or replace a condition. Do not re-enter
    // the same hook recursively, but still let another actor receive the effect.
    enum Moment { Applied, Elapsed, Expired, Damage }
    [ThreadStatic] static HashSet<(StatusComponent, Actor, Moment)>? invoking;

    int Dispatch(Game g, Actor target, Moment when, StatusContext state, string element = "", int amount = 0)
    {
        foreach (var part in parts)
        {
            if (!target.Alive) break;
            if (!ModHooks.Enabled(part) || !(invoking ??= []).Add((part, target, when))) continue;
            try
            {
                switch (when)
                {
                    case Moment.Applied: part.OnApplied(g, target, state); break;
                    case Moment.Elapsed: part.OnTimeElapsed(g, target, state); break;
                    case Moment.Expired: part.OnExpired(g, target, state); break;
                    case Moment.Damage: amount = Math.Max(0, part.ModifyDamage(g, target, element, amount)); break;
                }
            }
            catch (Exception ex) { ModHooks.Failed(g, part, ex); }
            finally { invoking.Remove((part, target, when)); }
        }
        return amount;
    }
}

internal sealed class StatusMessages(string begin, string end) : StatusComponent
{
    public override void OnApplied(Game g, Actor target, StatusContext state)
    {
        if (target == g.Player) g.Log(Loc.T(begin));
    }
    public override void OnExpired(Game g, Actor target, StatusContext state)
    {
        if (target == g.Player) g.Log(Loc.T(end));
    }
}

internal sealed class ElementScale(string elementID, int percent) : StatusComponent
{
    public override int ModifyDamage(Game g, Actor target, string element, int amount) =>
        element == elementID ? (int)Math.Min(int.MaxValue, ((long)amount * percent + 50) / 100) : amount;
}
