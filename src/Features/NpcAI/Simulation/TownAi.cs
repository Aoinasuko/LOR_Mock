namespace Resanagia;

public partial class Actor
{
    public int PatrolIndex;
    public long PatrolUntil;
}

public static partial class Sim
{
    sealed partial class Neighborhood
    {
        void Patrol(Actor guard, Site town)
        {
            var route = town.Patrol;
            if (route.Length == 0) { Wander(guard, 5); return; }
            if (guard.PatrolUntil == 0) guard.PatrolIndex = guard.Id % route.Length;
            var goal = route[guard.PatrolIndex];
            // An occupied crossing still counts as visited. Skip blocked streets
            // after a time limit so construction cannot trap an entire patrol.
            if (guard.PatrolUntil != 0 && (g.Turn >= guard.PatrolUntil || guard.Distance(goal.X, goal.Y, 0) <= 1))
            {
                guard.PatrolIndex = (guard.PatrolIndex + 1) % route.Length;
                goal = route[guard.PatrolIndex];
                guard.PatrolUntil = 0;
            }
            if (guard.PatrolUntil == 0) guard.PatrolUntil = g.Turn + 4 * (guard.Distance(goal.X, goal.Y) + 4);
            Approach(guard, goal.X, goal.Y, 0);
        }

        bool AtWork(Actor a, int x, int y, int z) =>
            z == a.HomeZ && Markets.SamePlot(g, a, g.At(x, y, z));

        Actor? barracksClerk;

        // Recall one guard while the traveler waits inside. The rest keep
        // patrolling, and intercepting attackers still takes priority.
        bool AttendBarracks(Actor guard)
        {
            if (guard.Facility != Facility.Barracks || !AtWork(guard, p.X, p.Y, p.Z)) return false;
            barracksClerk ??= g.Actors.Where(a => a.SiteId == guard.SiteId && a.Role == Role.Guard &&
                a.Facility == Facility.Barracks && a.Alive && !a.Hostile && !a.Companion && !a.Detained &&
                a.Sleep == 0 && !OffDuty(a) && !Immobilized(a) && AtWork(a, p.X, p.Y, p.Z))
                .MinBy(a => (!AtWork(a, a.X, a.Y, a.Z), a.Distance(p), a.Id));
            return barracksClerk == guard;
        }

        bool ServeCustomer(Actor a)
        {
            if (a.Role == Role.Guard && !AttendBarracks(a)) return false;
            if (a.Facility is Facility.None or Facility.Home ||
                p.Distance(a.HomeX, a.HomeY, a.HomeZ) > 4 && !Markets.InsideShop(g, a) && !AtWork(a, p.X, p.Y, p.Z))
                return false;
            if (a.Distance(a.HomeX, a.HomeY, a.HomeZ) == 0 || a.Distance(p) <= 1 && AtWork(a, a.X, a.Y, a.Z)) return true;
            // A customer can be standing on the clerk's usual square.
            if (!Open(a, a.HomeX, a.HomeY, a.HomeZ))
                foreach (var (dx, dy) in Steps)
                {
                    int cx = a.HomeX + dx, cy = a.HomeY + dy;
                    if (!AtWork(a, cx, cy, a.HomeZ) || !Open(a, cx, cy, a.HomeZ)) continue;
                    Approach(a, cx, cy, a.HomeZ);
                    return true;
                }
            Approach(a, a.HomeX, a.HomeY, a.HomeZ);
            return true;
        }

        void WorkNearHome(Actor a)
        {
            bool staff = a.Facility is not (Facility.None or Facility.Home);
            int distance = a.Distance(a.HomeX, a.HomeY, a.HomeZ);
            if (VisitStorage(a)) return;
            int radius = Math.Clamp((staff ? 2 : 4) + Personality.Change(a, TraitEffect.Wander), 1, staff ? 3 : 6);
            if (distance > radius || staff && !AtWork(a, a.X, a.Y, a.Z))
            {
                Approach(a, a.HomeX, a.HomeY, a.HomeZ);
                return;
            }
            if (a.Distance(p) <= 1) return;
            uint roll = WorldGen.Sample(g.Seed, a.Id, (int)g.Turn);
            if (roll % 5 != 0) return;
            var delta = Steps[(roll / 5) % Steps.Length];
            int x = a.X + delta.X, y = a.Y + delta.Y;
            if (Distance(x, y, a.HomeX, a.HomeY) > radius || !Open(a, x, y, a.Z)) return;
            var dest = g.At(x, y, a.Z);
            if (dest.SiteId != a.SiteId || dest.Open || dest.Aquatic || dest.Trap != null ||
                dest.Terrain is Terrain.Stairs or Terrain.Door || staff && !Markets.SamePlot(g, a, dest) ||
                Drop(g.At(a.X, a.Y, a.Z), dest) > 0) return;
            Step(a, x, y, a.Z);
        }
    }
}
