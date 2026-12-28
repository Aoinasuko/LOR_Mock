using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    static string Service(Facility f) => f switch
    {
        Facility.Tavern => Loc.T("UI.Records.Service.01"),
        Facility.Smith => Loc.T("UI.Records.Service.02"),
        Facility.Magic => Loc.T("UI.Records.Service.03"),
        Facility.Market => Loc.T("UI.Records.Service.04"),
        Facility.Inn => Loc.T("UI.Records.Service.05", RestService.InnFee),
        Facility.Hall => Loc.T("UI.Records.Service.06"),
        Facility.Barracks => Loc.T("Barracks.Service"),
        Facility.Temple => Loc.T("UI.Records.Service.07", Temple.Fee),
        Facility.Church => Loc.T("UI.Records.Service.08", Restoration.Fee),
        Facility.Home => Loc.T("UI.Records.Service.09"),
        Facility.Guild => Loc.T("UI.Records.Service.Guild"),
        _ => Loc.T("UI.Records.Service.10")
    };
    void Guide()
    {
        if (HasLevels) { OpenFloors(); return; }
        if (Local is not { IsTown: true } s) { Atlas(P.X, P.Y); return; }
        TownGuide(s);
    }
    Row DecorRecord(DecorDesign d, bool located)
    {
        var town = g.Site(d.SiteId)!;
        return new(Loc.T("UI.Records.DecorRecord.01", d.Year, d.Glyph, d.Name), Heritage.Describe(g, d) +
            (located ? Loc.T("UI.Records.DecorRecord.02") : Loc.T("UI.Records.DecorRecord.03")),
            located ? () => Atlas(town.X, town.Y) : null, d.Color);
    }
    void LocalDecor(Site town)
    {
        var furnishings = g.Cells(town, P.Z).GroupBy(c => Heritage.At(g, c.X, c.Y, P.Z))
            .Where(group => group.Key != null).OrderByDescending(group => group.Key!.Year);
        Open(town.Name + Loc.T("UI.Records.LocalDecor.01"), furnishings.Select(group =>
        {
            var d = group.Key!;
            var sample = group.MinBy(c => P.Distance(c.X, c.Y));
            return new Row($"{d.Glyph}   {d.Name}", Heritage.Describe(g, d) +
                Loc.T("UI.Records.LocalDecor.02", group.Count(), FacilityLabel(sample.Tile), Bearing(sample.X, sample.Y)),
                P.Z == 0 ? () => Mark(sample.X, sample.Y, d.Name) : () => Travel(sample.X, sample.Y), d.Color);
        }), () => TownGuide(town));
    }
    void Civic()
    {
        if (CampMenu()) return;
        if (Local is not { IsTown: true } && (P.Z != 0 || Local is { EndZ: not 0 })) { Guide(); return; }
        if (Local is not { IsTown: true } town)
        {
            var settlers = g.Actors.Where(a => a.Alive && a.Companion && !Perception.Hidden(P, a) && !a.Detained && !Family.Child(a) && a.Z == 0 && a.Role != Role.Animal);
            if (!settlers.Any()) { g.Log(Loc.T("Log.Records.Civic.01")); return; }
            Open(Loc.T("UI.Records.Civic.01"), settlers.Select(a => new Row(TargetName(a), Profile(a) + Loc.T("UI.Records.Civic.02"),
                () => Confirm(Loc.T("UI.Records.Civic.03"), TargetName(a) + Loc.T("UI.Records.Civic.04"), () => Act(() => WorldGen.Found(g, a))))));
            return;
        }
        TownGuide(town);
    }
}
