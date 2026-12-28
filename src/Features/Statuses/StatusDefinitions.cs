using static Resanagia.DefinitionCatalog;

namespace Resanagia;

internal static class StatusDefinitions
{
    static readonly Dictionary<string, StatusDefinition> definitions = new(StringComparer.Ordinal);
    internal static StatusDefinition Wet { get; private set; } = null!;
    internal static StatusDefinition Blind { get; private set; } = null!;
    internal static StatusDefinition Miasma { get; private set; } = null!;
    internal static StatusDefinition Poison { get; private set; } = null!;
    internal static StatusDefinition Sleep { get; private set; } = null!;
    internal static StatusDefinition Paralysis { get; private set; } = null!;
    internal static StatusDefinition Petrification { get; private set; } = null!;
    internal static StatusDefinition Hallucination { get; private set; } = null!;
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
        Poison = Of("Poison");
        Sleep = Of("Sleep");
        Paralysis = Of("Paralysis");
        Petrification = Of("Petrification");
        Hallucination = Of("Hallucination");
    }

    internal static void Wake(Game g, Actor target)
    {
        target.RestSleep = 0;
        if (target.Timed("Sleep") > 0) Sleep.Clear(g, target);
    }

    internal static bool BlocksActions(Actor target)
    {
        if (target.Toxins != null && Poison.BlocksActions || target.WetTurns > 0 && Wet.BlocksActions ||
            target.Blind > 0 && Blind.BlocksActions || target.BodyClock is { Miasmas.Count: > 0 } && Miasma.BlocksActions) return true;
        if (target.TimedStatuses != null)
            foreach (var key in target.TimedStatuses.Keys)
                if (Of(key).BlocksActions) return true;
        return false;
    }

    internal static void Tick(Game g, Actor target, bool action = false)
    {
        if (target.Toxins != null && Poison.ActionClock == action) Poison.Tick(g, target);
        if (!target.Alive || target.TimedStatuses is not { Count: > 0 } active) return;
        foreach (var id in active.Keys.ToArray())
        {
            var status = Of(id);
            if (target.Alive && status.ActionClock == action) status.Tick(g, target);
        }
    }

    internal static int Damage(Game g, Actor target, string element, int amount)
    {
        if (target.WetTurns > 0) amount = Wet.Damage(g, target, element, amount);
        if (target.Blind > 0) amount = Blind.Damage(g, target, element, amount);
        if (target.Toxins != null) amount = Poison.Damage(g, target, element, amount);
        if (target.BodyClock is { Miasmas.Count: > 0 }) amount = Miasma.Damage(g, target, element, amount);
        if (target.TimedStatuses is { Count: > 0 } active)
            foreach (var id in active.Keys.ToArray())
                if (active.ContainsKey(id)) amount = Of(id).Damage(g, target, element, amount);
        return amount;
    }
}
