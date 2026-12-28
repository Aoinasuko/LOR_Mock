namespace Resanagia;

internal static class TurnFlow
{
    internal readonly record struct Outcome(bool VictoryChanged, bool CanContinue);

    static bool HasControl(Actor actor) =>
        actor.Sleep == 0 && !Sim.Immobilized(actor) && !Sim.Controlled(actor);

    // Some commands, such as a full night's sleep, already advance the world.
    // Keep loss of control observable even when the hero recovers in this call.
    internal static Outcome Perform(Game g, Func<bool> command, bool tick, int cost, bool prayer, Action interrupted)
    {
        bool wasWon = g.Won;
        bool uninterrupted = false;

        int speed = Sim.Speed(g.Player);
        // Silent prayer can be made even while the body cannot move.
        if (!prayer && g.Player.Sleep > 0) interrupted();
        else if (!prayer && Sim.Immobilized(g.Player))
        {
            interrupted();
            g.Log(g.Player.Unconscious ? Loc.T("Log.Commands.Act.01") : Loc.T("Log.Commands.Act.02"));
            Sim.Tick(g);
        }
        else if (!prayer && Sim.Controlled(g.Player)) interrupted();
        else if (command())
        {
            BaseKnowledge.Observe(g);
            Markets.Moved(g);
            Detention.Follow(g);
            if (tick)
                for (int i = 0; i < cost && g.Player.Alive && g.Won == wasWon; i++)
                {
                    Sim.SpendAction(g, speed);
                    if (!HasControl(g.Player)) break;
                }
            Scenarios.Evaluate(g);
            uninterrupted = HasControl(g.Player);
        }
        if (!prayer && Sim.Controlled(g.Player) && g.Won == wasWon)
        {
            interrupted();
            Sim.ResolveCharm(g);
        }
        if (g.Player.Sleep > 0 && g.Player.Alive)
        {
            interrupted();
            Sim.SleepUntilRested(g);
            Scenarios.Evaluate(g);
        }
        Society.UpdateRumors(g);
        return new(g.Won != wasWon, uninterrupted && g.Player.Alive && g.Won == wasWon);
    }
}
