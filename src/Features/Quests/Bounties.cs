using System.Text.Json.Serialization;

namespace Resanagia;

public partial class Site
{
    [JsonInclude, JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    internal BountyBoard? Barracks;
}

internal sealed record BountyBoard(int Until, List<Bounty> Offers);
internal sealed record Bounty(int TargetId, int Level, int Gold);

// Barracks buy a specific body. The ordinary hunt on the town board
// independently credits the adventurer who killed the target.
internal static class Bounties
{
    internal static void Refresh(Game g)
    {
        int today = Markets.Date(g);
        var towns = g.Sites.Where(s => s.IsTown && (s.Barracks == null || s.Barracks.Until <= today)).ToArray();
        if (towns.Length == 0) return;
        var posts = g.Actors.Where(a => a.Facility == Facility.Barracks && a.Alive).Select(a => a.SiteId).ToHashSet();
        var bosses = g.Actors.Where(a => a.IsBoss && a.Role != Role.Boss && Errands.Huntable(a)).ToArray();
        int until = RequestRules.NextRefresh(today);
        foreach (var town in towns)
        {
            var board = town.Barracks = new(until, []);
            if (!posts.Contains(town.Id) || bosses.Length == 0) continue;
            // A world may have only a handful of historical bosses. In remote
            // towns expand just to the first occupied distance band.
            int radius = Math.Max(RequestRules.LocalRadius, RequestRules.Range(bosses.Min(a => a.Distance(town.X, town.Y))));
            var local = bosses.Where(a => a.Distance(town.X, town.Y) <= radius)
                .OrderBy(a => a.Distance(town.X, town.Y)).ThenBy(a => a.Id).ToArray();
            int start = local.Length > RequestRules.BountySlots ? until / RequestRules.Period % local.Length : 0;
            for (int i = 0; i < Math.Min(local.Length, RequestRules.BountySlots); ++i)
            {
                var target = local[(start + i) % local.Length];
                int gold = RequestRules.BountyBaseGold + RequestRules.BountyGoldPerLevel * target.Level;
                board.Offers.Add(new(target.Id, target.Level, gold));
            }
        }
    }

    internal static IReadOnlyList<Bounty> List(Game g, Actor speaker) =>
        ConversationAccess.CanServe(g, speaker, Facility.Barracks) &&
        g.Site(speaker.SiteId)?.Barracks is { } board && board.Until > Markets.Date(g) ? board.Offers : [];

    // Accept a body straight from a carried cooler, respecting ownership
    // and traps. Spoilage does not erase the identity of a body.
    internal static (List<Item> Source, Item Body)? Proof(Actor player, Bounty offer)
    {
        string id = Cooking.BossCorpseId(offer.TargetId);
        bool Matches(Item i) => i.Kind == Kind.Corpse && i.BaseId == id && !i.Stolen && !Markets.Unpaid(i);
        if (player.Bag.Find(Matches) is { } body) return (player.Bag, body);
        foreach (var box in player.Bag)
            if (box.Kind == Kind.Container && !box.Stolen && !Markets.Unpaid(box) && box.Trap == null &&
                box.Contents.Find(Matches) is { } stored)
                return (box.Contents, stored);
        return null;
    }

    internal static bool Claim(Game g, Actor speaker, Bounty offer)
    {
        if (!List(g, speaker).Any(row => ReferenceEquals(row, offer)) ||
            g.Actors.Find(a => a.Id == offer.TargetId) is not { IsBoss: true, Dead: true } boss)
            return Society.Fail(g, Loc.T("Barracks.Unavailable"));
        if (Proof(g.Player, offer) is not { } proof)
            return Society.Fail(g, Loc.T("Barracks.Missing"));
        if (g.Player.Gold > int.MaxValue - offer.Gold) return Society.Fail(g, Loc.T("Gold.TooMany"));
        proof.Source.Remove(proof.Body);
        foreach (var site in g.Sites)
            site.Barracks?.Offers.RemoveAll(other => other.TargetId == offer.TargetId);
        g.Player.ReceiveGold(g, offer.Gold);
        g.Log(Loc.T("Barracks.Paid", boss.DisplayName(g), offer.Gold), LogTone.Notice);
        return true;
    }
}
