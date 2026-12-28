namespace Resanagia;

internal static class TravelerCreation
{
    internal static void Begin(Game g, CreatureDefinitions.People race, string name, string age,
        string bio, string appearance, string faith, Sex sex)
    {
        // Keep the automatic appearance available to family inheritance only while the text still contains it.
        string look = bio.StartsWith(appearance, StringComparison.Ordinal) ? appearance : "";
        string story = bio[look.Length..].TrimStart();
        var kit = StartingKits.Select(g, race.Type.Name, story);
        Site home = StartingKits.Home(g, kit);
        var p = new Actor
        {
            Id = g.Id(),
            Role = Role.Player,
            Name = name,
            Age = age,
            Description = look,
            Background = story,
            Color = Ink.Sun,
            X = home.X,
            Y = home.Y
        };
        if (g.Occupant(p.X, p.Y) != null)
        {
            var spot = g.Cells(home, 0).Where(c => c.Tile.Walkable && g.Occupant(c.X, c.Y) == null)
                .MinBy(c => p.Distance(c.X, c.Y));
            p.X = spot.X; p.Y = spot.Y;
        }
        race.Type.Apply(p);
        p.FaithId = faith;
        Family.Player(g, p, sex);
        Speeds.Assign(g, p);
        g.PendingTime = 0;
        Family.ChangeTraveler(g, p);
        g.Log(Loc.T("Log.Adventure.Start.01", g.Name, home.Name));
        Society.StartingKit(g, kit);
        ModHooks.HeroStarted(g);
        BaseKnowledge.Observe(g);
        p.ReceiveGold(g, race.GoldBonus);
        if (ModHooks.Active) ModHooks.Journey(g, kit.Id);
        home.Discovered = true; g.AwaitingHeir = false;
        g.ChartSurroundings();
        CreatureLore.ObserveVisible(g);
        g.History.Add(new(g.Year, Loc.T("Runtime.Adventure.Start.01", home.Name, g.Generation, p.Name)));
        if (Scenarios.Current(g).Welcome is { } welcome) g.Log(Loc.T(welcome, home.Name));
    }
}
