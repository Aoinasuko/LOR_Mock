namespace Resanagia;

// Store references to designs, not hundreds of unclaimed physical items.
// A catalog copy keeps the original material, enchantments and inscription.
public sealed record ErrandReward(string BaseId, int CatalogId = 0, int Seed = 0)
{
    Item Pattern(Game g) => g.Catalog.First(i => i.Id == CatalogId);

    internal Item Preview(Game g)
    {
        if (CatalogId != 0) return Pattern(g).MakeCopy(0, true);
        var def = ItemDefinitions.All[BaseId];
        return def.Create(0, def.Materials[0]);
    }

    internal Item Create(Game g)
    {
        if (CatalogId != 0) return Pattern(g).MakeCopy(g, true);
        var def = ItemDefinitions.All[BaseId];
        if (def.Kind == Kind.Wand) return Wands.Make(g, new Random(Seed), design: def);
        var item = def.Create(g, def.Materials.Single());
        item.Year = g.Year;
        return item;
    }
}

internal sealed class ErrandPosting(Game game)
{
    ErrandReward[][]? pools;

    // Prepare the four groups only on days with new notices. A large number
    // of weapon designs should not crowd wands or scrolls off the board.
    ErrandReward[][] Pools()
    {
        var patterns = game.Catalog.Where(i => i.Id != 0 && i.Year <= game.Year && i.Rarity != Rarity.Unique &&
            i.Kind is Kind.Potion or Kind.Scroll or Kind.Weapon or Kind.Armor);
        var groups = patterns.GroupBy(i => i.Kind == Kind.Armor ? Kind.Weapon : i.Kind)
            .Select(group => group.Select(i => new ErrandReward(i.BaseId, i.Id)).ToArray()).ToList();
        var wands = ItemDefinitions.All.Values.Where(d => d.Kind == Kind.Wand && d.Effect.Length > 0 &&
            FixedFormulas.Circulates(d.Effect)).Select(d => new ErrandReward(d.Id)).ToArray();
        if (wands.Length > 0) groups.Add(wands);
        return groups.ToArray();
    }

    ErrandReward[] Draw(Errand q)
    {
        if (q.RewardId.Length > 0) return [new(q.RewardId)];
        pools ??= Pools();
        var rng = ModApi.RandomFor(game, "Requests.Rewards", q.ClientId, q.Until);
        var rewards = new ErrandReward[rng.Next(1, 4)];
        for (int index = 0; index < rewards.Length; index++)
        {
            var group = pools[rng.Next(pools.Length)];
            var reward = group[rng.Next(group.Length)];
            rewards[index] = reward.CatalogId == 0 ? reward with { Seed = rng.Next() } : reward;
        }
        return rewards;
    }

    internal void Publish(Errand q)
    {
        q.Rewards = Draw(q);
        game.Errands.Add(q);
        RequestRules.Changed(game, q, ErrandState.Posted);
    }
}
