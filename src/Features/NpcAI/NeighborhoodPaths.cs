namespace Resanagia;

public static partial class Sim
{
    sealed partial class Neighborhood
    {
        bool Open(Actor a, int x, int y, int z)
        {
            if (!g.Inside(x, y, z)) return false;
            var tile = g.At(x, y, z);
            if (!tile.Walkable || tile.Terrain == Terrain.Lava || tile.ClosedDoor && !Doors.CanOpen(g, a, tile)) return false;
            if (TrainingTarget.At(g, x, y, z) != null) return false;
            if (a.Marine && !tile.Aquatic) return false;
            if (tile.Aquatic && !CanFloat(a) && !(a.Companion && p.Boat && z == 0)) return false;
            if (z != 0 && !WaterPassage(g.At(a.X, a.Y, a.Z), tile)) return false;
            return !occupied.TryGetValue(Game.Index(x, y, z), out var other) || !other.Alive;
        }

        void Step(Actor a, int x, int y, int z)
        {
            if (a.HasTrait("CantMove") || CharmStalls(g, a)) return;
            if (a.Hallucination > 0)
            {
                var delta = g.Pick(Steps);
                (x, y, z) = (a.X + delta.X, a.Y + delta.Y, a.Z);
                if (!Open(a, x, y, z) || p.Distance(x, y, z) == 0) return;
            }
            else if (a.Confusion > 0 && a.Z == z && a.Distance(x, y) == 1 && g.Roll(3) == 0)
            {
                var delta = g.Pick(Steps);
                if (Open(a, a.X + delta.X, a.Y + delta.Y, z)) (x, y) = (a.X + delta.X, a.Y + delta.Y);
            }
            if (a.Z == z && g.At(x, y, z) is { ClosedDoor: true } door)
            {
                Doors.OpenFor(g, a, x, y, door);
                return;
            }
            var oldSector = Sector(a);
            long oldCell = Game.Index(a.X, a.Y, a.Z);
            // An effect can move an actor outside Step between two actions.
            // Remove its indexed position without evicting a new occupant.
            bool displaced = occupied.GetValueOrDefault(oldCell) != a;
            if (displaced)
            {
                foreach (var (cell, actor) in occupied)
                    if (actor == a) { occupied.Remove(cell); break; }
            }
            else occupied.Remove(oldCell);
            if (a.Z == z) Relocate(g, a, x, y);
            else
            {
                (a.X, a.Y, a.Z) = (x, y, z);
                Arrive(g, a);
            }
            occupied[Game.Index(a.X, a.Y, a.Z)] = a;
            if (displaced || oldSector != Sector(a))
            {
                if (displaced)
                {
                    foreach (var group in sectors.Values)
                        if (group.Remove(a)) break;
                }
                else sectors.GetValueOrDefault(oldSector)?.Remove(a);
                if (Indexed(a)) AddToSector(a);
            }
        }

        bool ConnectedStair(int x, int y, int z, int dz)
        {
            Tile here = g.At(x, y, z);
            if (!(dz > 0 ? here.Up : here.Down)) return false;
            Tile there = g.At(x, y, z + dz);
            return there.Walkable && (dz > 0 ? there.Down : there.Up);
        }

        bool StraightPath(Actor a, int tx, int ty, int reach)
        {
            // Sight extends across a shaft or lava, but a direct walking
            // shortcut must not drag a pursuer back into a dead end.
            int dx = Math.Sign(tx - a.X), dy = Math.Sign(ty - a.Y);
            int distance = a.Distance(tx, ty) - reach;
            if (distance > 32) return false;
            var prior = g.At(a.X, a.Y, a.Z);
            for (int i = 1; i <= distance; i++)
            {
                int x = a.X + i * dx, y = a.Y + i * dy;
                if (!Open(a, x, y, a.Z)) return false;
                var next = g.At(x, y, a.Z);
                if (Drop(prior, next) > 0) return false;
                prior = next;
            }
            return true;
        }

        void UseStair(Actor a, int dz, int targetZ)
        {
            int z = a.Z + dz;
            var here = g.At(a.X, a.Y, a.Z);
            bool rope = here.Rope?.Connects(z) == true;
            bool lift = here.Lift && !rope;
            if (lift)
            {
                z = Storeys.Stops(g, a.X, a.Y, a.Z, dz)
                    .TakeWhile(stop => dz > 0 ? stop <= targetZ : stop >= targetZ).LastOrDefault(a.Z);
                if (z == a.Z) return;
            }
            foreach (var slot in LandingArea(g, a.X, a.Y, z, 1))
            {
                if (!Open(a, slot.X, slot.Y, z)) continue;
                bool visible = CanSee(g, a);
                Step(a, slot.X, slot.Y, z);
                if (a.Z == z && (visible || CanSee(g, a)))
                    g.Log(Loc.T(rope ? "Daily.RopeActor" : lift ? "Storeys.Actor" : "Log.SimAi.UseStair.03", a.DisplayName(g),
                        Loc.T(dz > 0 ? "Log.SimAi.UseStair.01" : "Log.SimAi.UseStair.02")));
                return;
            }
        }

        readonly PriorityQueue<(int X, int Y, int FirstX, int FirstY, int Cost), int> frontier = new();
        readonly Dictionary<(int X, int Y), int> best = [];
        // Search one floor per decision. A stair is a goal only if both ends
        // exist. Replan on the next turn, including when another creature moves.
        void Approach(Actor a, int tx, int ty, int? targetZ = null)
        {
            int z = a.Z, dz = Math.Sign((targetZ ?? z) - z);
            if (dz == 0 && (a.Distance(tx, ty) == 0 || !g.Inside(tx, ty, z))) return;
            if (dz != 0 && ConnectedStair(a.X, a.Y, z, dz)) { UseStair(a, dz, targetZ!.Value); return; }
            int reach = dz == 0 && !Open(a, tx, ty, z) ? 1 : 0;
            if (dz == 0 && a.Distance(tx, ty) <= reach) return;
            if (dz == 0 && (a.X == tx || a.Y == ty || Math.Abs(a.X - tx) == Math.Abs(a.Y - ty)))
            {
                int nx = a.X + Math.Sign(tx - a.X), ny = a.Y + Math.Sign(ty - a.Y);
                if (StraightPath(a, tx, ty, reach))
                {
                    Step(a, nx, ny, z);
                    return;
                }
            }
            frontier.Clear();
            best.Clear();
            best[(a.X, a.Y)] = 0;
            frontier.Enqueue((a.X, a.Y, a.X, a.Y, 0), 0);
            int budget = dz != 0 || a.Companion ? 512 : 160;
            while (--budget >= 0 && frontier.TryDequeue(out var pos, out _))
            {
                if (best[(pos.X, pos.Y)] < pos.Cost) continue;
                if (dz != 0 ? ConnectedStair(pos.X, pos.Y, z, dz) : Distance(pos.X, pos.Y, tx, ty) <= reach)
                {
                    Step(a, pos.FirstX, pos.FirstY, z);
                    return;
                }
                var from = g.At(pos.X, pos.Y, z);
                foreach (var move in Steps)
                {
                    int x = pos.X + move.X, y = pos.Y + move.Y;
                    if (best.TryGetValue((x, y), out int oldCost) && oldCost <= pos.Cost + 1) continue;
                    if (!Open(a, x, y, z)) continue;
                    int cost = pos.Cost + 1 + Drop(from, g.At(x, y, z)) * 3;
                    if (cost >= best.GetValueOrDefault((x, y), int.MaxValue)) continue;
                    best[(x, y)] = cost;
                    frontier.Enqueue((x, y, pos.Cost == 0 ? x : pos.FirstX, pos.Cost == 0 ? y : pos.FirstY, cost),
                        cost + Distance(x, y, tx, ty));
                }
            }
        }

        void Wander(Actor a, int radius)
        {
            var delta = g.Pick(Steps);
            int x = a.X + delta.X, y = a.Y + delta.Y;
            if (Distance(x, y, a.HomeX, a.HomeY) > radius || !Open(a, x, y, a.Z)) return;
            Tile dest = g.At(x, y, a.Z);
            if (Drop(g.At(a.X, a.Y, a.Z), dest) == 0 && dest.Terrain != Terrain.Stairs &&
                (dest.Terrain != Terrain.Door || a.Role is Role.Monster or Role.Demon or Role.Giant or Role.Beast))
                Step(a, x, y, a.Z);
        }
    }
}
