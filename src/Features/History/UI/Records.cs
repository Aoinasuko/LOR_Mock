using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Journal(bool old = false, int selected = 0)
    {
        var records = g.Rumors.Where(r => r.Obsolete == old && (r.Level > 0 || r.Obsolete)).Select((r, j) =>
        {
            if (old && r.ItemId != 0)
                return new Row(Loc.T("UI.Records.Journal.01", r.Name), Loc.T("UI.Records.Journal.02", Society.HistoryDate(r.EventYear), r.Detail),
                    () => History(itemId: r.ItemId, cancel: () => Journal(true, j)), Gold);
            var people = g.Actors.Where(a => r.Sources.Contains(a.Id)).Select(a => a.DisplayName(g));
            string degree = new[] { Loc.T("UI.Records.Journal.03"), Loc.T("UI.Records.Journal.04"), Loc.T("UI.Records.Journal.05"), Loc.T("UI.Records.Journal.06") }[r.Level];
            return new Row($"[{degree}]  {(r.Level > 0 ? r.DisplayName(g) : Perception.Hidden(g, r.ActorId) ? Loc.T("UI.Records.Journal.07") : r.Subject)}", Society.RumorText(g, r) +
                Loc.T("UI.Records.Journal.08") + string.Join("\n", people) + (r.Level == 3 ? Loc.T("UI.Records.Journal.09") :
                    r.IsDragon ? "\n\n" + Loc.T("Talk.Journal." + r.Level) :
                    r.IsLocation ? "\n\n" + Loc.T("Rumor.Place.Follow", g.Site(r.LocationAnchorId)!.Name) : Loc.T("UI.Records.Journal.10")),
                r.Level == 3 ? () => { if (r.Z != 0 && g.Site(r.SiteId) is { } home) Atlas(home.X, home.Y); else Atlas(r.X, r.Y); }
            : null, old ? Dim : r.Level == 3 ? Aqua : r.Level == 2 ? Gold : Paper);
        }).ToList();
        if (records.Count == 0) records.Add(new(Loc.T("UI.Records.Journal.11"), old ? Loc.T("UI.Records.Journal.12") :
            Loc.T("UI.Records.Journal.13")));
        Open(old ? Loc.T("UI.Records.Journal.14") : Loc.T("UI.Records.Journal.15"), records, null, selected, JournalTabs, () =>
        {
            if (!old && TabStep < 0) CreatureBook();
            else if (old && TabStep > 0) Notes();
            else Journal(!old);
        });
    }
    void History(int tab = 0, int itemId = 0, Action? cancel = null)
    {
        var names = new[] { Loc.T("UI.Records.History.01"), Loc.T("UI.Records.History.02"), Loc.T("UI.Records.History.03"), Loc.T("UI.Records.History.04"), Loc.T("UI.Records.History.05"), Loc.T("UI.Records.History.06"), Loc.T("UI.Records.History.07") };
        var known = Known().ToHashSet();
        IEnumerable<Row> records = tab switch
        {
            0 => g.History.AsEnumerable().Reverse().Select(e =>
            {
                var site = g.Site(e.SiteId);
                bool located = site != null && known.Contains(site);
                if (e.DecorId != 0) return DecorRecord(g.Decor[e.DecorId - 1], located);
                string summary = e.Text.Contains(Loc.Text("Runtime.Records.History.01")) ? RecordText(e.Text) : e.Text;
                string body = summary;
                int line = summary.IndexOf('\n');
                if (e.ItemId != 0 && line > 0)
                {
                    body = summary[(line + 1)..];
                    summary = summary[..line];
                }
                string detail = site == null ? body : body + "\n\n" + (e.ItemId == 0 ? "" : site.Name + "\n") +
                    SiteInfo(site, !e.Text.Contains(site.Origin)) + (located ? Loc.T("UI.Records.History.08") : Loc.T("UI.Records.History.09"));
                return new Row(Loc.T("UI.Records.History.10", Society.HistoryDate(e.Year), summary), detail, located ? () => Atlas(site!.X, site.Y) : null,
                    e.ItemId != 0 ? Coral : site != null ? Aqua : e.Text.StartsWith('〈') ? Gold : Paper);
            }),
            1 => g.Nations.Select(n => new Row(n.Name, Loc.T("UI.Records.History.13", n.Founded, (n.Ruined == 0 ? Loc.T("UI.Records.History.11") : n.Ruined + Loc.T("UI.Records.History.12"))) +
                Family.Crown(n) + "\n" + Technology.Summary(g, n.Id, true) + Loc.T("UI.Records.History.14") + string.Join("\n", g.Nations.Where(t => n.Wars.Contains(t.Id)).Select(t => t.Name)) +
                Loc.T("UI.Records.History.15") + string.Join("\n", g.Sites.Where(s => s.IsTown && s.NationId == n.Id).Select(s => s.Name)), null, n.Ruined == 0 ? Aqua : Dim)),
            2 => g.Catalog.OrderBy(i => i.Year).Select(i => new Row(Loc.T("UI.Records.History.16", i.Year, i.Label), ItemText(i), null, Hue(i))),
            6 => g.Decor.AsEnumerable().Reverse().Select(d => DecorRecord(d, known.Contains(g.Site(d.SiteId)!))),
            5 => g.Formulas.AsEnumerable().Reverse().Select((f, n) =>
                ResearchRecord(f, () => { History(5, itemId, cancel); cursor = n; })),
            4 => g.Discoveries.AsEnumerable().Reverse().Select(d => new Row(
                Loc.T("UI.Records.History.16", d.Product.Year, d.Product.Label), ResearchDetails(d), () => Lineage(d, itemId, cancel),
                d.Product.Kind == Kind.Potion ? Moss : Sky)),
            _ => known.OrderBy(s => s.Founded).Select(s => new Row(s.Name, SiteInfo(s) +
                (s.Origin.Length == 0 ? Loc.T("UI.Records.History.17", s.Founded) : "") + Loc.T("UI.Records.History.08"), () => Atlas(s.X, s.Y)))
        };
        int selected = tab == 0 && itemId != 0 ? g.History.Count - 1 - g.History.FindIndex(e => e.ItemId == itemId) : 0;
        Open(Loc.T("UI.Records.History.18", g.Name, names[tab]), records.Select(r => r with { Section = names[tab] }), cancel, selected,
            Loc.T("UI.Records.History.19"), () => History(Cycle(tab + TabStep, names.Length), itemId, cancel));
    }
    string ResearchDetails(Discovery d)
    {
        var item = d.Product;
        var previous = Technology.Parent(g, d);
        string markets = string.Join("\n", d.Learned.Select(pair =>
        {
            var town = g.Site(pair.Key)!;
            var seller = g.Actors.Find(a => a.Alive && a.Role == Role.Merchant && a.SiteId == town.Id &&
                Markets.Stock(g, a).Any(i => i.DiscoveryId == item.Id));
            string stock = !town.IsTown ? Loc.T("UI.Records.ResearchDetails.01") : seller == null ? Loc.T("UI.Records.ResearchDetails.02") :
                (town.FixedPlanId != null ? Game.LevelName(seller.HomeZ) + " " : "") + FacilityLabel(seller) + Loc.T("UI.Records.ResearchDetails.03");
            return Loc.T("UI.Records.ResearchDetails.04", pair.Value, town.Name, stock);
        }));
        return $"{g.Nations.Single(n => n.Id == d.NationId).Name}   {g.Site(d.SiteId)!.Name}\n" +
            Loc.T("UI.Records.ResearchDetails.07", (item.Kind == Kind.Potion ? Loc.T("UI.Records.ResearchDetails.05") : Loc.T("UI.Records.ResearchDetails.06")), d.Stage) +
            Loc.T("UI.Records.ResearchDetails.08", previous.Label, item.Effect, previous.Power, item.Power) +
            (item.Kind == Kind.Armor ? Loc.T("UI.Records.ResearchDetails.09", Inventory.Kg(previous.Weight), Inventory.Kg(item.Weight)) : "") +
            Loc.T("UI.Records.ResearchDetails.10", item.Recipe, markets);
    }

    void Lineage(Discovery d, int itemId, Action? cancel)
    {
        int index = cursor;
        List<Row> entries = [];
        var item = d.Product;
        while (true)
        {
            entries.Add(new(Loc.T("UI.Records.Lineage.01", item.Year, item.Label), ItemText(item), null, Hue(item)));
            var source = g.Discoveries.Find(r => r.Product.Id == item.Id);
            if (source == null) break;
            item = Technology.Parent(g, source);
        }
        Open(Loc.T("UI.Records.Lineage.02", d.Product.Label), entries, () => { History(4, itemId, cancel); cursor = index; });
    }
}
