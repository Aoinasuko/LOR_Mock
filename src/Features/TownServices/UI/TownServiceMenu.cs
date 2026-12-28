using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void TownServices(Actor speaker, List<Row> opts)
    {
        if (!Society.Serving(g, speaker)) return;
        var facility = speaker.Facility;
        if (Guilds.Office(g, speaker) is { } branch) GuildOffer(speaker, branch, opts);
        if (facility == Facility.Inn) opts.Add(new(Loc.T("UI.Records.Civic.10", RestService.InnFee), Service(facility), () => RestOptions(speaker), Gold));
        if (facility == Facility.Church) opts.Insert(0, ChurchService(speaker));
        if (facility == Facility.Barracks)
            opts.Add(new(Loc.T("Barracks.Bounties"), Service(facility), () => BountyMenu(speaker), Gold));
        if (facility == Facility.Temple)
            opts.Add(new(Loc.T("UI.Records.Civic.11", Temple.Fee), Service(facility),
                () => Healing(() => Act(() => Temple.Heal(g, speaker)), () => Meet(speaker)), Aqua));
        if (facility == Facility.Hall)
            opts.Add(new(Loc.T("UI.Records.Civic.12", TownHall.Fee), Loc.T("UI.Records.Civic.13", TownHall.Locations),
                () => Act(() => TownHall.Survey(g, speaker)), Gold));
    }
}
