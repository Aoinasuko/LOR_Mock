namespace Resanagia;

public static partial class Sim
{
    sealed partial class Neighborhood
    {
        // A handler returns false to let the next eligible branch act.
        // Calls that can themselves enter Fight must never appear inside a combat tree.
        static readonly Dictionary<string, Job> Builtins = new(StringComparer.Ordinal)
        {
            ["Wait"] = new(null, (_, _, _) => true),
            ["FollowParent"] = new(false, (s, a, _) =>
            {
                if (a.BornOn < 0 || a.Companion || a.CaravanId != 0 ||
                    a.Role is not (Role.Animal or Role.Monster) || a.Alert != 0 || Family.Adult(a)) return false;
                s.FollowParent(a);
                return true;
            }),
            ["ChooseAction"] = new(false, (s, a, _) => NpcActions.Active && NpcActions.Act(s.g, a, null)),
            ["CleanseAlly"] = new(false, (s, a, _) => a.Skills.Count > 0 && a.Cooldown == 0 &&
                a.Silenced == 0 && a.Wits >= Intellect.Human && s.BreakAlliedHex(a)),
            ["UseSupplies"] = new(false, (s, a, _) =>
                (a.Bag.Count > 0 || a.Wits == Intellect.High && a.Schools != null) && Tactics.Act(s.g, a)),
            ["TravelRoad"] = new(false, (s, a, _) => s.RoadAction(a)),
            ["Raid"] = new(false, (s, a, _) => s.BeastRaid(a)),
            ["Companion"] = new(false, (s, a, _) => { s.Companion(a); return true; }),
            ["Hostile"] = new(false, (s, a, _) => { s.Hostile(a); return true; }),

            ["Species"] = new(false, (s, a, _) => s.SpeciesAction(a)),
            ["SettleDispute"] = new(false, (s, a, _) => s.DisputeAction(a)),
            ["ProtectHome"] = new(false, (s, a, _) => s.ProtectHome(a)),
            ["Intercept"] = new(false, (s, a, _) => s.Intercept(a)),
            ["VisitStorage"] = new(false, (s, a, _) => s.VisitStorage(a)),
            ["Patrol"] = new(false, (s, a, _) =>
            {
                if ((s.g.Turn + a.Id) % 2 == 0 && s.towns.TryGetValue(a.SiteId, out var town)) s.Patrol(a, town);
                return true;
            }),
            ["Serve"] = new(false, (s, a, _) => s.ServeCustomer(a)),
            ["Work"] = new(false, (s, a, _) => { s.WorkNearHome(a); return true; }),

            ["DefendTerritory"] = new(false, (s, a, _) => s.DefendTerritory(a)),
            ["AvoidPredator"] = new(false, (s, a, _) => s.AvoidPredator(a)),
            ["Scavenge"] = new(false, (s, a, _) => a.Hunger < 55 && a.HasTrait("Scavenger") && s.Scavenge(a)),
            ["StayWithPack"] = new(false, (s, a, _) => s.StayWithPack(a)),
            ["Feed"] = new(false, (s, a, _) => s.FeedBeast(a)),
            ["Migrate"] = new(false, (s, a, _) =>
            {
                if (!RoamingBeast(a)) return false;
                s.Migrate(a);
                return true;
            }),
            ["Roam"] = new(false, (s, a, _) => { s.Roam(a); return true; }),

            ["ChooseCombatAction"] = new(true, (s, a, t) => NpcActions.Act(s.g, a, t)),
            ["UseCombatSupplies"] = new(true, (s, a, t) => Tactics.Act(s.g, a, t)),
            ["MartialArt"] = new(true, (s, a, t) => MartialArts.TryNpcArt(s.g, a, t!)),
            ["Skill"] = new(true, (s, a, t) => Skill(s.g, a, t!)),
            ["Shoot"] = new(true, (s, a, t) => Gear.Range(Gear.Ranged(a)) > 1 && Shoot(s.g, a, t!)),
            ["Melee"] = new(true, (s, a, t) =>
            {
                if (a.Distance(t!) > 1) return false;
                Strike(s.g, a, t!);
                return true;
            }),
            ["Pursue"] = new(true, (s, a, t) => { s.Approach(a, t!.X, t.Y); return true; })
        };
    }
}
