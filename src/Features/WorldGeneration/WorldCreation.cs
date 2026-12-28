namespace Resanagia;

internal static class WorldCreation
{
    internal static Game Generate(int seed, string? scenario = null, int playerDamagePercent = 100,
        int structurePercent = 100, int historyYears = 500, Action<GenerationProgress>? report = null)
    {
        var game = new Game
        {
            Seed = seed, ScenarioId = scenario ?? Scenarios.Default,
            PlayerDamagePercent = playerDamagePercent, StructurePercent = structurePercent, HistoryYears = historyYears
        };
        WorldGen.Generate(game, report);
        Society.Generate(game, postRequests: false, report);
        report?.Invoke(new("Creatures", 0, 4));
        Sim.Spawn(game);
        report?.Invoke(new("Creatures", 1, 4));
        Errands.Refresh(game);
        Society.SeedRumors(game);
        MartialArts.Stock(game);
        WorldGen.DungeonDoors(game);
        MartialArts.Bury(game);
        report?.Invoke(new("Creatures", 2, 4));
        Flasias.Begin(game);
        Ecology.Seed(game);
        report?.Invoke(new("Creatures", 3, 4));
        Errands.Refresh(game);
        game.History = game.History.OrderBy(e => e.Year).ToList();
        TreeFurniture.InitialStock(game);
        TownFurniture.Place(game, game.Sites);
        ModHooks.WorldCreated(game);
        report?.Invoke(new("Creatures", 4, 4));
        return game;
    }
}
