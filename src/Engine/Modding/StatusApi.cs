namespace Resanagia;

public static partial class ModApi
{
    public static IEnumerable<string> Statuses => StatusDefinitions.IDs;
    public static int StatusTurns(Actor actor, string id) => StatusDefinitions.Of(id).Turns(actor);
    public static bool ApplyStatus(Game game, Actor actor, string id, int power) =>
        StatusDefinitions.Of(id).Apply(game, actor, power);
    public static bool ClearStatus(Game game, Actor actor, string id) =>
        StatusDefinitions.Of(id).Clear(game, actor);
}
