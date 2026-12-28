using System.Xml.Linq;

namespace Resanagia;

public sealed class Request_Expedition : Request_Behavior
{
    SiteKind kind = SiteKind.Dungeon;

    public override void Configure(XElement definition)
    {
        if (definition.Element("ModSettings") is not { } settings) return;
        settings.Only("kind");
        kind = settings.Choice<SiteKind>("kind");
        if (kind is not (SiteKind.Dungeon or SiteKind.Fort or SiteKind.Tower))
            throw settings.Error(Loc.Text("Runtime.TravelRequests.Configure.03"));
    }

    public override bool Prepare(Game game, Site town, Actor client, Errand request, Random random)
    {
        var sites = ModApi.NearbyRequestTargets(town, game.Sites.Where(s => !s.IsFlasia && s.Kind == kind && s.EndZ != 0));
        if (sites.Length == 0) return false;
        var site = sites[random.Next(sites.Length)];
        request.Kind = ErrandKind.Expedition;
        request.Destination(site, site.EndZ);
        request.Goal = site.Name;
        return true;
    }

    public override bool Valid(Game game, Errand q) =>
        game.Site(q.DestinationId) is { IsFlasia: false } site && site.Kind == kind && site.EndZ == q.TargetZ;

    public override void Arrived(Game game, Errand q, Site? site, int z)
    {
        if (site == null || site.Id != q.DestinationId || z != q.TargetZ || q.Progress != 0) return;
        q.Progress = 1;
        game.Log(Loc.T("Request.Travel.Surveyed", site.Name, Game.LevelName(z)));
    }

    public override bool Ready(Game game, Errand q) => q.Progress > 0;
}
