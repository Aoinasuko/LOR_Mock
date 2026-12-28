namespace Resanagia;

public sealed record Sighting(int Hero, int X, int Y, int Z, long Turn);
public sealed record Passage(int X, int Y, int Z, Sighting Landing);
public partial class Actor
{
    public Sighting? Pursuit;
}

public partial class Game
{
    public List<Passage> Tracks = [];
    public uint DistantState;
    internal bool PositionsChanged;
}

public static partial class Sim
{
    const int MemoryTurns = 32;
    static readonly (int X, int Y)[] Steps =
        [(0, 1), (1, 0), (0, -1), (-1, 0), (-1, -1), (1, -1), (1, 1), (-1, 1)];
    static int Detection(Actor a) => Math.Max(Gear.Range(Gear.Ranged(a)),
        a.Role switch { Role.Guard => 15, _ when a.Schools != null => 10, Role.Monster => 6, _ => 8 });

    // A witness must see both the actor and the object being handled.
    internal static bool SeesAction(Game g, Actor witness, Actor actor, int x, int y)
    {
        if (!witness.Alive || witness.Sleep > 0 || Immobilized(witness) || witness.Z != actor.Z) return false;
        int range = Math.Min(Detection(witness), AnatomyRules.Sight(witness));
        return witness.Distance(actor) <= range && witness.Distance(x, y) <= range &&
            !Perception.Hidden(witness, actor) && Clear(g, witness.X, witness.Y, actor.X, actor.Y, actor.Z) &&
            (actor.X == x && actor.Y == y || Clear(g, witness.X, witness.Y, x, y, actor.Z));
    }

    // Only a witness remembers which floor a fleeing traveller reached. A
    // pursuer rounding a corner later can also pick up fresh tracks locally.
    static void WitnessTransition(Game g, int x, int y, int z)
    {
        var p = g.Player;
        var landing = new Sighting(p.Id, p.X, p.Y, p.Z, g.Turn);
        g.Tracks.Add(new Passage(x, y, z, landing));
        foreach (var a in g.Actors)
        {
            if (!a.Alive || !a.Hostile || a.Companion || a.Z != z || a.Sleep > 0) continue;
            // The traveller has already moved to the landing, so evaluate the
            // witness's senses at the old stair rather than across floors.
            int distance = a.Distance(x, y);
            if (distance <= Detection(a) && !Perception.Hidden(a, p, distance) && Clear(g, a.X, a.Y, x, y, z))
                a.Pursuit = landing;
        }
    }

    sealed partial class Neighborhood
    {
        bool OffDuty(Actor a)
        {
            if (a.Tireless) return false;
            if (a.Raid is { Party: > 0 }) return !night;
            if (a.Role == Role.Guard && a.CaravanId == 0) return night != a.NightShift;
            if (Markets.Fixed(a)) return Doors.ShopClosed(g, a);
            bool nocturnal = a.Cycle == ActivityCycle.Nocturnal;
            if (a.CaravanId != 0 || a.Role is Role.Resident or Role.Merchant or Role.Recruit or Role.Captive)
                return nocturnal ? g.Minute is >= 600 and < 1080 : g.Minute is >= 1320 or < 360;
            return nocturnal != night;
        }

        // Decisions cost actions, but the gauge is always updated by the world clock.
        // Companions camp with the player. Guards keep their watch rotation.
        bool RestAction(Actor a)
        {
            if (a.Timed("Sleep") > 0) return true;
            if (a.Tireless) return false;
            if (a.Rest == 0) return true;
            bool sleeping = a.Sleep > 0;
            bool inactive = a.Companion ? p.Sleep > 0 : OffDuty(a);
            bool foraging = !a.Companion && a.Role is Role.Animal or Role.Beast && a.Hunger < 55;
            if (sleeping && a.Rest < Actor.MaxRest / 4) return true;
            bool tracking = a.Pursuit is { } last && last.Hero == p.Id && g.Turn - last.Turn <= MemoryTurns;
            if (a.Alert > 0 || a.Flight != null || a.Quarry != 0 || a.ChargingSkill != null || tracking ||
                (!inactive || foraging) && a.Rest > Game.TurnsPerHour)
            {
                a.RestSleep = 0;
                return false;
            }
            if (sleeping) return true;
            if ((a.Detained || ReachBed(a)) && a.Alive && !Immobilized(a) && a.Alert == 0)
                a.RestSleep = 1;
            return true;
        }

        // A hex can outlive combat. Check our party and the nearby sector even
        // without a visible foe, before choosing an offensive spell or moving.
        bool BreakAlliedHex(Actor a)
        {
            foreach (string id in a.Skills)
            {
                if (!EnemySkills.HexBreakers.Contains(id)) continue;
                var rule = EnemySkills.Get(id);
                if (a.Mp < Faiths.Cost(a, rule.Cost)) continue;
                bool NeedsAid(Actor t) => t.BodyClock is { CurseCount: > 0 } && EnemySkills.Friends(g, a, t);
                var recipient = NeedsAid(a) ? a :
                    NeedsAid(p) && a.Distance(p) <= rule.Range && !Perception.Hidden(a, p) && Clear(g, a.X, a.Y, p.X, p.Y, a.Z) ? p :
                    Nearest(a, rule.Range, NeedsAid);
                if (recipient != null && Skill(g, a, recipient, id)) return true;
            }
            return false;
        }

        void Fight(Actor a, Actor target)
        {
            if (Perception.Hidden(a, target)) return;
            if (target == p) a.Pursuit = new Sighting(p.Id, p.X, p.Y, p.Z, g.Turn);
            RunTree(TreeFor(a).CombatTree ?? defaultCombat, a, target);
        }

        void Companion(Actor a)
        {
            if (a.Hunger <= 20 && g.HungerTick)
            {
                if (a.Diet == Diet.Herbivore && Edible(g, a.X, a.Y, a.Z, true)) EatPlant(g, a);
                else if (a.Hunger == 20) g.Log(Loc.T("Log.SimAi.Companion.01", a.DisplayName(g)));
            }
            if (!Family.Child(a) && (a.Distance(p) <= 4 || a.Z != p.Z))
            {
                int reach = EnemySkills.Reach(a, 3);
                var foe = Nearest(a, Math.Max(reach, Gear.Range(Gear.Ranged(a))), other => other.Hostile && !other.Companion);
                if (foe != null) { Fight(a, foe); return; }
            }
            if (VisitStorage(a)) return;
            if (a.Z == p.Z && a.Distance(p) is > 1 and <= 32) Approach(a, p.X, p.Y);
        }

        static bool Intruder(Actor foe) => foe.Hostile && !foe.Companion &&
            foe.Role is Role.Monster or Role.Beast or Role.Animal or Role.Giant or Role.Demon;

        bool ProtectHome(Actor a)
        {
            // The canopy residents repel intruders on their own storey without
            // patrolling, responding to crimes or giving chase across stairs.
            if (a.UniqueNpcId == null || a.Z != a.HomeZ || a.Distance(a.HomeX, a.HomeY) > 6 ||
                Nearest(a, EnemySkills.Reach(a, 2), Intruder) is not { } intruder) return false;
            Fight(a, intruder);
            return true;
        }

        bool Intercept(Actor a)
        {
            int range = Math.Clamp(7 + Personality.Change(a, TraitEffect.Intervention), 1, 12);
            var foe = Nearest(a, range, Intruder);
            if (foe == null) return false;
            Fight(a, foe);
            return true;
        }

        bool StayWithPack(Actor a)
        {
            if (a.PackId == 0 || !packLeaders.TryGetValue(a.PackId, out var leader) || leader == a ||
                !leader.Alive || leader.Companion || leader.Detained) return false;
            if (a.Z == leader.Z && leader.Pursuit != null && a.Hostile && Clear(g, leader.X, leader.Y, a.X, a.Y, a.Z))
                a.Pursuit = leader.Pursuit;
            if (a.Distance(leader) <= 1) return false;
            Approach(a, leader.X, leader.Y, leader.Z);
            return true;
        }

        bool Scavenge(Actor a)
        {
            carrion ??= g.Ground.Where(i => i.Kind == Kind.Corpse && i.Serving is { Poison: 0 } &&
                !i.Spoiled && i.Rarity != Rarity.Unique && i.ShopId == 0 && i.Trap == null).ToList();
            var body = carrion.Where(i => a.Z == i.Z && a.Distance(i.X, i.Y) <= 9 &&
                Clear(g, a.X, a.Y, i.X, i.Y, a.Z)).MinBy(i => a.Distance(i.X, i.Y));
            if (body == null) return false;
            if (a.Distance(body.X, body.Y) > 1) Approach(a, body.X, body.Y);
            else
            {
                carrion.Remove(body);
                if (!g.Ground.Remove(body)) return false;
                a.Hunger = 100;
            }
            return true;
        }

        bool Hunt(Actor a)
        {
            var prey = Nearest(a, 9, other => other.Role == Role.Animal && other.Diet != Diet.Carnivore &&
                !other.Companion && !RelatedBeast(a, other));
            bool canAmbush = a.Distance(p) <= (p.Sleep > 0 ? 10 : 4) && !Perception.Hidden(a, p) && Clear(g, a.X, a.Y, p.X, p.Y, a.Z);
            if (canAmbush && (prey == null || a.Distance(p) < a.Distance(prey)))
            {
                a.Hostile = true;
                a.Alert = 8;
                if (CanSee(g, a)) g.Log(Loc.T("Log.SimAi.Hunt.01", a.DisplayName(g)));
                Fight(a, p);
                return true;
            }
            if (prey == null) return false;
            Fight(a, prey);
            return true;
        }

        bool Graze(Actor a)
        {
            if (Edible(g, a.X, a.Y, a.Z, true)) { EatPlant(g, a); return true; }
            for (int r = 1; r <= 6; r++)
                for (int x = a.X - r; x <= a.X + r; x++)
                    for (int y = a.Y - r; y <= a.Y + r; y++)
                    {
                        if (a.Distance(x, y) == r && Edible(g, x, y, a.Z, true) && Open(a, x, y, a.Z))
                        {
                            Approach(a, x, y);
                            return true;
                        }
                    }
            return false;
        }

        bool DefendTerritory(Actor a)
        {
            if (a.Territorial && a.Distance(p) <= 2 && !Perception.Hidden(a, p) && Clear(g, a.X, a.Y, p.X, p.Y, a.Z))
            {
                a.RestSleep = 0;
                a.Hostile = true;
                a.Alert = 6;
                g.Log(Loc.T("Log.SimAi.WildlifeTurn.01", a.DisplayName(g)));
                Fight(a, p);
                return true;
            }
            return false;
        }

        bool AvoidPredator(Actor a)
        {
            if (a.Diet == Diet.Herbivore && a.Alert > 0 &&
                Nearest(a, 4, c => c.Diet == Diet.Carnivore && !c.Companion && !RelatedBeast(a, c)) is { } predator)
            {
                if (a.Territorial) Fight(a, predator);
                else
                {
                    int x = a.X + Math.Sign(a.X - predator.X), y = a.Y + Math.Sign(a.Y - predator.Y);
                    if (Open(a, x, y, a.Z) && Drop(g.At(a.X, a.Y, a.Z), g.At(x, y, a.Z)) == 0 && g.Roll(4) != 0)
                        Step(a, x, y, a.Z);
                }
                return true;
            }
            return false;
        }

        void Roam(Actor a)
        {
            if (a.Role == Role.Beast && a.Z == a.HomeZ && a.Distance(a.HomeX, a.HomeY) > 24)
            {
                TravelStep(a, Math.Sign(a.HomeX - a.X), Math.Sign(a.HomeY - a.Y));
                return;
            }
            if (a.Distance(a.HomeX, a.HomeY, a.HomeZ) > 8) Approach(a, a.HomeX, a.HomeY, a.HomeZ);
            else if (g.Roll(4) == 0) Wander(a, 8);
        }

        bool FollowTracks(Actor a)
        {
            if (a.Pursuit is not { } last || last.Hero != p.Id || g.Turn - last.Turn > MemoryTurns)
            {
                a.Pursuit = null;
                return false;
            }
            // Follow local footprints across rooms and stairs. A visible
            // print or one reachable in four steps can extend the chase.
            for (int j = g.Tracks.Count - 1; j >= 0; j--)
            {
                var t = g.Tracks[j];
                if (t.Landing.Turn <= last.Turn) break;
                if (t.Z == a.Z && a.Distance(t.X, t.Y) <= 4 &&
                    (Clear(g, a.X, a.Y, t.X, t.Y, a.Z) || LandingArea(g, a.X, a.Y, a.Z, 4).Contains((t.X, t.Y))))
                {
                    last = t.Landing;
                    a.Pursuit = last;
                    break;
                }
            }
            if (a.Distance(last.X, last.Y, last.Z) == 0)
            {
                a.Pursuit = null;
                return false;
            }
            Approach(a, last.X, last.Y, last.Z);
            return true;
        }

        void Hostile(Actor a)
        {
            int d = Perception.Hidden(a, p) ? int.MaxValue : a.Distance(p);
            int range = EnemySkills.Reach(a, Detection(a));
            if (a.Wits == Intellect.None && a.Role == Role.Monster && d > 1)
            {
                // A mindless creature responds to contact, but cannot track an unseen foe.
                var neighbor = Nearest(a, 1, other => other.Companion);
                if (neighbor != null) Fight(a, neighbor);
                else if (d <= range && Gear.Range(Gear.Ranged(a)) > 1 && Shoot(g, a, p)) return;
                else if (d <= range && a.Skills.Count > 0 && g.Roll(3) == 0) Skill(g, a, p);
                else if (!SpeciesAction(a)) Wander(a, 5);
                return;
            }
            if (a.Role is Role.Animal or Role.Beast && a.Alert == 0 && d > 4 && a.Affinity > -100)
            {
                a.Hostile = false;
                a.Pursuit = null;
                return;
            }
            Actor? target = hasParty && !a.Rebel ? Nearest(a, Math.Min(range, d - 1), c => c.Companion) : null;
            if (target == null && d <= range && Clear(g, a.X, a.Y, p.X, p.Y, a.Z)) target = p;
            if (target != null)
            {
                a.RestSleep = 0;
                Fight(a, target);
                return;
            }
            if (a.Pursuit != null && FollowTracks(a) || StayWithPack(a)) return;
            if (a.Role == Role.Monster && SpeciesAction(a)) return;
            if (RoamingBeast(a)) { RunTree(wildlifeTree, a, null); return; }
            if (a.Distance(a.HomeX, a.HomeY, a.HomeZ) > 0) Approach(a, a.HomeX, a.HomeY, a.HomeZ);
            else if (a.Role == Role.Monster && (g.Turn + a.Id) % 16 == 0) Wander(a, 2);
        }
    }
}
