namespace Resanagia;

public static partial class Sim
{
    // All levels advance together. Search only occupied nearby sectors at the
    // actor's own Z. Keep occupancy current as turns are resolved in list order.
    sealed partial class Neighborhood
    {
        readonly Game g;
        readonly Actor p;
        readonly bool night;
        readonly Dictionary<long, Actor> occupied;
        readonly Dictionary<(int X, int Y, int Z), List<Actor>> sectors = [];
        readonly Dictionary<int, Site> towns = [];
        bool hasParty;
        readonly Dictionary<int, Actor> packLeaders = [];
        List<Item>? carrion;
        static int Distance(int x, int y, int tx, int ty) => Util_Grid.Chebyshev(tx, ty, x, y);
        static (int X, int Y, int Z) Sector(Actor a) => (a.X >> 4, a.Y >> 4, a.Z);
        static bool Indexed(Actor a) => a.Hostile || a.Companion || a.Role is Role.Monster or Role.Animal or Role.Beast or Role.Resident or Role.Guard or Role.Merchant or Role.Recruit or Role.Captive;

        public Neighborhood(Game game)
        {
            g = game;
            stores = Sharing.Sources(g).ToList();
            p = g.Player;
            night = g.Minute < 360 || g.Minute >= 1080;
            g.Tracks.RemoveAll(t => t.Landing.Hero != p.Id || g.Turn - t.Landing.Turn > MemoryTurns);
            occupied = new(g.Actors.Count + 1);
            foreach (var s in g.Sites)
            {
                if (!s.IsTown) continue;
                towns[s.Id] = s;
                if (s.Dispute != null || s.MurdererId != 0) ReviewDispute(s);
            }
            if (g.Minute < Game.MinutesPerTurn && towns.Count > 0) PlanRaids();
            IndexActors();
        }

        // One ignition can move several actors outside Step in the same tick.
        void IndexActors()
        {
            g.PositionsChanged = false;
            occupied.Clear();
            sectors.Clear();
            herds.Clear();
            parties.Clear();
            packLeaders.Clear();
            hasParty = false;
            occupied[Game.Index(p.X, p.Y, p.Z)] = p;
            foreach (var a in g.Actors)
            {
                if (!a.Alive) continue;
                if (a.Distance(p) <= 20) CreatureLore.Observe(g, a);
                occupied[Game.Index(a.X, a.Y, a.Z)] = a;
                if (a.Companion) hasParty = true;
                else if (a.PackId != 0 && !a.Detained) packLeaders.TryAdd(a.PackId, a);
                if (Indexed(a)) AddToSector(a);
                if (a.Raid is { Party: > 0 } raid)
                {
                    if (a.Companion || !a.Hostile || a.Detained || a.Role != Role.Monster) a.Raid = null;
                    else
                    {
                        if (!parties.TryGetValue(raid.Party, out var party)) parties[raid.Party] = party = [];
                        party.Add(a);
                    }
                }
                if (a.Lifestyle == BeastLifestyle.Herd && a.BeastHerdId != 0)
                {
                    if (!herds.TryGetValue(a.BeastHerdId, out var herd)) herds[a.BeastHerdId] = herd = [];
                    herd.Add(a);
                }
            }
        }

        void AddToSector(Actor a)
        {
            var key = Sector(a);
            if (!sectors.TryGetValue(key, out var group)) sectors[key] = group = [];
            group.Add(a);
        }

        Actor? Nearest(Actor a, int limit, Func<Actor, bool> valid)
        {
            Actor? nearest = null;
            int minX = (a.X - limit) >> 4, maxX = (a.X + limit) >> 4, minY = (a.Y - limit) >> 4, maxY = (a.Y + limit) >> 4;
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    if (!sectors.TryGetValue((x, y, a.Z), out var group)) continue;
                    foreach (var other in group)
                    {
                        if (!other.Alive || a == other || !valid(other)) continue;
                        int d = a.Distance(other);
                        if (d <= limit && !Perception.Hidden(a, other) && Clear(g, a.X, a.Y, other.X, other.Y, a.Z))
                        {
                            nearest = other;
                            limit = d - 1;
                        }
                    }
                }
            return nearest;
        }
    }
}
