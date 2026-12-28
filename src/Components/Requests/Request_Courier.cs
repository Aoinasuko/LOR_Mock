using System.Xml.Linq;

namespace Resanagia;

public sealed class Request_Courier : Request_Behavior
{
    string[] cargo = [];

    public override void Configure(XElement definition)
    {
        var settings = definition.Element("ModSettings") ?? throw definition.Error(Loc.Text("Runtime.TravelRequests.Configure.01"));
        settings.Only("items");
        cargo = settings.Required("items").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (cargo.Length == 0 || cargo.Any(id => !ItemDefinitions.All.TryGetValue(id, out var item) ||
            item.Materials.Length != 1 || item.Kind is Kind.Gold or Kind.Blood or Kind.Container or Kind.Wand or Kind.Weapon or Kind.Armor))
            throw settings.Error(Loc.Text("Runtime.TravelRequests.Configure.02"));
    }

    public override bool Prepare(Game game, Site town, Actor client, Errand request, Random random)
    {
        var locals = game.Actors.Where(a => a.Role == Role.Resident && Errands.Resident(a) && a.Z == 0)
            .ToLookup(a => a.SiteId);
        var targets = ModApi.NearbyRequestTargets(town, game.Sites.Where(s => s.IsTown && locals.Contains(s.Id)));
        if (targets.Length == 0) return false;
        var to = targets[random.Next(targets.Length)];
        var residents = locals[to.Id].ToArray();
        request.Kind = ErrandKind.Courier;
        request.Destination(to);
        request.ReportToId = residents[random.Next(residents.Length)].Id;
        request.Key = cargo[random.Next(cargo.Length)];
        request.Goal = Loc.T("Request.Travel.CargoGoal", to.Name, ItemDefinitions.All[request.Key].Label);
        return true;
    }

    public override bool Valid(Game game, Errand q) =>
        game.Site(q.DestinationId)?.IsTown == true && Errands.ReportTo(game, q) is { } person &&
        person.SiteId == q.DestinationId && Errands.Resident(person);

    public override bool Begin(Game game, Errand q)
    {
        var item = ItemDefinitions.All[q.Key];
        var parcel = item.Create(0, item.Materials[0]);
        parcel.Name = Loc.T("Request.Travel.Parcel", item.Label, Errands.ReportTo(game, q)!.DisplayName(game));
        if (!Society.CanCarry(game.Player, [parcel])) { game.Log(Inventory.Full); return false; }
        ItemDefinitions.Materialize(game, parcel);
        parcel.Year = game.Year;
        q.CargoId = parcel.Id;
        game.Player.ReceiveItem(parcel);
        game.Log(Loc.T("Request.Travel.Packed", parcel.Name));
        return true;
    }

    public override bool Ready(Game game, Errand q) =>
        game.Player.Z == 0 && game.At(game.Player.X, game.Player.Y).SiteId == q.DestinationId &&
        Errands.ReportTo(game, q) is { } person && person.Distance(game.Player) <= 1;
}
