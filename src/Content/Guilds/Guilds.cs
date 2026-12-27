namespace Resanagia;

public enum GuildService { Training, Magic, Fence, Custom }
internal sealed record GuildRule(string Id, string Name, GuildService Service, int Chance, int Fee, int Turns, int Stock, int ReservationLimit);
public sealed record Lesson(string WeaponId, long End);
public sealed record SpellReservation(string SpellId, Kind Kind);

public sealed class Branch
{
    public int SiteId, Delivery;
    public string Guild = "";
    public string[] SpellIds = [];
    public List<SpellReservation> Reservations = [];
    public List<Item> Goods = [];
    public List<Actor> People = [];
}

public partial class Actor
{
    public List<Lesson> Lessons = [];
}

public partial class Game
{
    public List<Branch> Branches = [];
    public HashSet<int> GuildSites = [];
}

internal static class Guilds
{
    public static readonly Dictionary<string, GuildRule> Rules = [];

    public static void Load()
    {
        Rules.Clear();
        var root = XmlData.Root("Guilds.xml", "Guilds");
        root.Only();
        foreach (var e in root.Elements())
        {
            if (e.Name != "Guild" || e.HasElements) throw e.Error(Loc.Text("Runtime.Guilds.Load.01"));
            e.Only("id", "name", "service", "fee", "chance", "turns", "stock", "reservationLimit");
            var id = e.Required("id");
            var service = e.Choice<GuildService>("service");
            int turns = service == GuildService.Training ? e.Number("turns", 1, 34560) : 0;
            int stock = service == GuildService.Magic ? e.Number("stock", 1, 100) : 0;
            int limit = service == GuildService.Magic ? e.Number("reservationLimit", 1, stock) : 0;
            if (!Rules.TryAdd(id, new(id, Loc.Xml("Guilds", id, "name", e.Required("name")), service, e.Number("chance", 0, 100),
                e.Number("fee", 0, 10000), turns, stock, limit))) throw e.Error(Loc.Text("Runtime.Guilds.Load.02"));
        }
        if (Rules.Count == 0) throw root.Error(Loc.Text("Runtime.Guilds.Load.03"));
    }

    public static IEnumerable<Branch> Branches(Game g, Site s) =>
        g.Branches.Where(b => b.SiteId == s.Id && s.IsTown && Rules.ContainsKey(b.Guild));

    public static void Generate(Game g)
    {
        var first = g.Sites.FirstOrDefault(s => s.IsTown);
        foreach (var s in g.Sites.Where(s => s.IsTown && !g.GuildSites.Contains(s.Id)))
        {
            g.GuildSites.Add(s.Id);
            var rng = new Random(unchecked(g.Seed ^ (s.Id * 4933)));
            foreach (var rule in Rules.Values)
            {
                if (first != s && rng.Next(100) >= rule.Chance) continue;
                var branch = new Branch { SiteId = s.Id, Guild = rule.Id };
                if (rule.Service == GuildService.Magic)
                {
                    // An opening selects the branch's permanent repertoire. Deliveries
                    // change physical copies, never the list of discoveries it knows.
                    var draw = ModApi.RandomFor(g, "GuildSpells." + rule.Id, s.Id, g.Year);
                    branch.SpellIds = Discipline.Spells(g).Where(f => f.Year > 0)
                        .Select(f => f.Id).Distinct().OrderBy(_ => draw.Next()).Take(rule.Stock).ToArray();
                }
                if (rule.Service == GuildService.Training)
                {
                    // The town hall hosts guild services. In a hamlet a trainer may work from the tavern.
                    var trainer = g.Actors.Where(a => a.SiteId == s.Id && a.Alive && a.UniqueNpcId == null &&
                        (a.Facility == Facility.Hall || a.Role == Role.Recruit || a.Role == Role.Guard))
                        .OrderByDescending(a => a.Facility == Facility.Hall).FirstOrDefault();
                    if (trainer != null && trainer.HistorySkill < 3)
                    {
                        EnemySkills.LearnHistory(g, trainer, 0, 3 - trainer.HistorySkill);
                        trainer.HistorySkill = 3;
                    }
                }
                g.Branches.Add(branch);
                Restock(g, branch, rule, rng);
            }
        }
    }

    internal static IEnumerable<Formula> Catalogue(Game g, Branch b)
    {
        foreach (var id in b.SpellIds)
            if (g.Formulas.Find(f => f.Id == id && f.Spell && f.Year > 0 && f.Year <= g.Year) is { } spell)
                yield return spell;
    }

    static void Restock(Game g, Branch b, GuildRule rule, Random rng)
    {
        b.Delivery = Markets.Date(g) + rng.Next(5, 8);
        if (rule.Service == GuildService.Magic)
        {
            b.Goods.Clear();
            var spells = Catalogue(g, b).ToDictionary(f => f.Id);
            foreach (var reservation in b.Reservations)
            {
                if (!spells.Remove(reservation.SpellId, out var spell)) continue;
                b.Goods.Add(Spellcraft.Make(g, spell, reservation.Kind, rng.Next(1, 7)));
                g.Log(Loc.T("Log.Guilds.Restock.01", g.Site(b.SiteId)!.Name, rule.Name, spell.Name));
            }
            b.Reservations.Clear();
            foreach (var spell in spells.Values)
            {
                var kind = rng.Next(2) == 0 || !Scrolls.CanBind(spell) ? Kind.Book : Kind.Scroll;
                b.Goods.Add(Spellcraft.Make(g, spell, kind, rng.Next(1, 7)));
            }
        }
        if (rule.Service == GuildService.Fence)
            while (b.People.Count < 2) b.People.Add(Society.GuildCaptive(g, b.People.Count, rng));
    }

    public static void Advance(Game g)
    {
        Generate(g);
        g.Player.Lessons.RemoveAll(l => l.End <= g.Turn);
        foreach (var b in g.Branches)
        {
            if (b.Delivery > Markets.Date(g) || g.Site(b.SiteId)?.IsTown != true || !Rules.TryGetValue(b.Guild, out var rule)) continue;
            Restock(g, b, rule, new Random(unchecked(g.Seed + b.SiteId * 21977 + Markets.Date(g))));
        }
    }

    internal static bool Available(Game g, Branch b, GuildService service) =>
        g.At(g.Player.X, g.Player.Y, g.Player.Z).SiteId == b.SiteId && g.Site(b.SiteId)?.IsTown == true &&
        !Justice.Wanted(g, b.SiteId) && g.Branches.Contains(b) && Rules[b.Guild].Service == service;

    static bool Pay(Game g, int price)
    {
        if (g.Player.Gold < price) { g.Log(Loc.T("Log.Guilds.Pay.01", price)); return false; }
        g.Player.Gold -= price;
        return true;
    }

    public static int PracticeBonus(Game g, Actor a, string id) => a.Lessons.Count(l => l.WeaponId == SkillDefinitions.WeaponKey(id) && l.End > g.Turn);

    public static bool Train(Game g, Branch b, ItemDef weapon)
    {
        if (weapon.Kind != Kind.Weapon || !Available(g, b, GuildService.Training)) return false;
        var rule = Rules[b.Guild];
        if (!Pay(g, rule.Fee)) return false;
        g.Player.Lessons.Add(new(SkillDefinitions.WeaponKey(weapon.Id), g.Turn + rule.Turns));
        g.Log(Loc.T("Log.Guilds.Train.01", Loc.Label(SkillDefinitions.Weapon(weapon.Id)!.Name), 1 + PracticeBonus(g, g.Player, weapon.Id)));
        return true;
    }

    public static bool Order(Game g, Branch b, string spellId, Kind kind)
    {
        if (!Available(g, b, GuildService.Magic) || kind is not (Kind.Book or Kind.Scroll)) return false;
        var rule = Rules[b.Guild];
        if (b.Reservations.Count >= rule.ReservationLimit || b.Reservations.Any(r => r.SpellId == spellId) ||
            Catalogue(g, b).FirstOrDefault(f => f.Id == spellId) is not { } spell ||
            kind == Kind.Scroll && !Scrolls.CanBind(spell) || !Pay(g, rule.Fee)) return false;
        b.Reservations.Add(new(spell.Id, kind));
        g.Log(Loc.T("Log.Guilds.Order.03", spell.Name, (kind == Kind.Book ? Loc.T("Log.Guilds.Order.01") : Loc.T("Log.Guilds.Order.02")), b.Delivery - Markets.Date(g)));
        return true;
    }

    public static bool Buy(Game g, Branch b, Item i)
    {
        if (!Available(g, b, GuildService.Magic) || !b.Goods.Contains(i)) return false;
        if (!Society.CanCarry(g.Player, [i])) { g.Log(Inventory.Full); return false; }
        if (!Pay(g, i.Price)) return false;
        b.Goods.Remove(i);
        g.Player.ReceiveItem(i);
        g.Log(i.Label + Loc.T("Log.Guilds.Buy.01"));
        return true;
    }

    public static int Value(Item i) => i.Stolen ? Math.Max(1, i.Price) : Society.Sale(i);
    public static bool Fence(Game g, Branch b, Item i)
    {
        if (!Available(g, b, GuildService.Fence) || Markets.Unpaid(i) || i.Kind is Kind.Blood or Kind.Gold ||
            i.Contents.Count > 0 || !g.Player.Bag.Remove(i)) return false;
        int gold = Value(i);
        b.Goods.Add(i);
        g.Player.ReceiveGold(g, gold);
        g.Log(Loc.T("Log.Guilds.Fence.01", i.Label, gold));
        return true;
    }

    public static int Price(Actor a) => Math.Max(10, (a.Attack + Society.Attack(a)) * 5 +
        (a.Defense + Society.Defense(a)) * 3 + a.MaxHp.Sum() / 10);

    public static bool Purchase(Game g, Branch b, Actor a)
    {
        if (!Available(g, b, GuildService.Fence) || !b.People.Contains(a) || !Family.OfAge(a)) return false;
        var p = g.Player;
        for (int y = p.Y - 1; y <= p.Y + 1; y++)
            for (int x = p.X - 1; x <= p.X + 1; x++)
            {
                if (p.Distance(x, y) != 1 || !g.Inside(x, y, p.Z) || g.At(x, y, p.Z) is not { Walkable: true, Aquatic: false } ||
                    g.Occupant(x, y, p.Z) != null) continue;
                if (!Pay(g, Price(a) + Rules[b.Guild].Fee)) return false;
                b.People.Remove(a);
                a.X = a.HomeX = x; a.Y = a.HomeY = y; a.Z = a.HomeZ = p.Z;
                g.AddInhabitant(a);
                Detention.Bind(g, a);
                return true;
            }
        g.Log(Loc.T("Log.Guilds.Purchase.01"));
        return false;
    }
}

public static partial class Society
{
    internal static Actor GuildCaptive(Game g, int rank, Random rng)
    {
        uint saved = g.State;
        g.State = (uint)rng.Next() | 1u;
        var race = g.Pick(CreatureDefinitions.Residents).Type;
        var a = new Actor
        {
            Id = g.Id(),
            Role = Role.Resident,
            Name = $"{GivenName(g)}・{g.Pick(NamesStart)}{g.Pick(ClanEnd)}",
            Description = Loc.T("Gen.Guild", g.Pick(Skin), g.Pick(AppearanceDetails)),
            Age = Family.Age(g, race.Name),
            Color = Ink.Dim,
            Background = Loc.Text("Runtime.Guilds.GuildCaptive.01")
        };
        race.Apply(a);
        Speeds.Assign(g, a);
        Family.Person(g, a);
        a.Attack = 5 + rank * 4 + rng.Next(3);
        a.Defense = 2 + rank * 2;
        a.Level = ItemLevels.BaseLevel(a, race) + rank * 10;
        CreatureGrowth.Initialize(g, a, race);
        Faiths.Assign(g, a);
        g.State = saved;
        return a;
    }
}
