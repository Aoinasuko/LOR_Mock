using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void BountyMenu(Actor speaker, int selected = 0)
    {
        var town = g.Site(speaker.SiteId);
        if (town?.Barracks is not { } board || !Society.Serving(g, speaker)) { CloseMenu(); return; }
        int last = board.Until - 1;
        string deadline = Loc.T("UI.Errands.ErrandText.05", last / 120, SeasonName(last % 120), last % 30 + 1);
        List<Row> entries = [];
        foreach (var offer in Bounties.List(g, speaker))
        {
            var target = g.Actors.Find(a => a.Id == offer.TargetId);
            if (target == null) continue;
            string name = target.DisplayName(g);
            string label = $"{Column(name, 34)} Lv{offer.Level,-3}  {offer.Gold,5} G";
            var proof = target.Dead ? Bounties.Proof(P, offer) : null;
            string detail = Loc.T("Barracks.Notice", offer.Level, offer.Gold, deadline) + "\n" +
                (proof == null ? Loc.T("Barracks.Missing") : proof.Value.Body.Label);
            int index = entries.Count;
            void HandOver() => Open(name,
                [new(Loc.T("Barracks.HandOver"), detail, () => Act(() => Bounties.Claim(g, speaker, offer)), Gold)],
                () => BountyMenu(speaker, index));
            entries.Add(new(label, detail, proof == null ? null : HandOver, proof == null ? Paper : Moss, DetailName: name));
        }
        if (entries.Count == 0) entries.Add(new(Loc.T("Barracks.Empty"), deadline, null, Dim));
        Open(Loc.T("Barracks.Bounties") + "   " + town.Name, entries, () => Meet(speaker), selected);
    }
}
