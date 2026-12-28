using System.Text.Json.Serialization;

namespace Resanagia;

public partial class Actor
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, int>? TimedStatuses;

    internal int Timed(string key) => TimedStatuses?.GetValueOrDefault(key) ?? 0;
    internal void SetTimed(string key, int value)
    {
        if (value > 0) (TimedStatuses ??= [])[key] = value;
        else if (TimedStatuses?.Remove(key) == true && TimedStatuses.Count == 0) TimedStatuses = null;
    }

    [JsonIgnore] public int Paralysis { get => Timed("Paralysis"); set => SetTimed("Paralysis", value); }
    [JsonIgnore] public int Stone { get => Timed("Petrification"); set => SetTimed("Petrification", value); }
    [JsonIgnore] public int Hallucination { get => Timed("Hallucination"); set => SetTimed("Hallucination", value); }

    // Bedtime and exhaustion depend on rest, an induced sleep expires on its own clock.
    public int RestSleep;
    [JsonIgnore] public int Sleep
    {
        get => Math.Max(RestSleep, Timed("Sleep"));
        set
        {
            RestSleep = Math.Max(0, value);
            if (value <= 0) SetTimed("Sleep", 0);
        }
    }
}
