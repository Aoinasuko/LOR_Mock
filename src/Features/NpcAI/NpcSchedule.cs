namespace Resanagia;

public static partial class Sim
{
    sealed partial class Neighborhood
    {
        public void Act()
        {
            // Keep unseen wildlife and patrols from altering local combat rolls.
            if (g.DistantState == 0) g.DistantState = (uint)g.Seed | 1u;
            // A settlement can fall during an action and spawn new actors at a memorial.
            for (int i = 0, count = g.Actors.Count; i < count; i++)
            {
                var a = g.Actors[i];
                if (!a.Alive) continue;
                bool distant = !a.Companion && a.Distance(p) > 24;
                uint local = g.State;
                if (distant) g.State = g.DistantState;
                Metabolize(g, a);
                a.ActionCredit += Speed(a);
                int actions = a.SweptAt == g.Turn ? 0 : a.ActionCredit / 100;
                a.ActionCredit %= 100;
                for (int action = 0; action < actions && a.Alive && p.Alive; action++)
                {
                    continuedJob = null;
                    try
                    {
                        if (Immobilized(a)) continue;
                        if (g.PositionsChanged) IndexActors();
                        if (RestAction(a)) continue;
                        if (a.Detained && !a.Companion) continue;
                        if (Controlled(a) && CharmedAction(a)) continue;
                        if (JusticeAction(a)) continue;
                        if (a.ChargingSkill is { } pending && EnemySkills.Resume(g, a, pending)) continue;
                        RunTree(TreeFor(a), a, null);
                    }
                    finally
                    {
                        Discipline.EndAction(g, a);
                        if (a.CurrentAIJob != null && (continuedJob != a || !a.Alive)) FinishJob(g, a, true);
                    }
                }
                if (distant) { g.DistantState = g.State; g.State = local; }
                if (!p.Alive) return;
            }
        }
    }
}
