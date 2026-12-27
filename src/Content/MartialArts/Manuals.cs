namespace Resanagia;

public partial class Item
{
    public int ArtId;
}

internal static partial class MartialArts
{
    internal static Item Manual(Game g, MartialArt art)
    {
        var def = ItemDefinitions.All["martialManual"];
        var book = def.Create(0, def.Materials[0]);
        Inscribe(g, book, art);
        return ItemDefinitions.Materialize(g, book);
    }

    // XML supplies and DLL item factories can request a manual by base ID alone.
    internal static void Inscribe(Game g, Item book, MartialArt? art = null)
    {
        if (art == null)
        {
            var available = Published(g);
            if (available.Length == 0) throw new InvalidOperationException(Loc.Text("Runtime.Manuals.Inscribe.01"));
            var rng = ModApi.RandomFor(g, "MartialArts.Reprint", g.NextId, Markets.Date(g));
            art = available[rng.Next(available.Length)];
        }
        if (!art.HasManual) throw new ArgumentException(Loc.Text("Runtime.Manuals.Inscribe.02"), nameof(art));
        book.ArtId = art.Id;
        book.Name = art.Name;
        book.Level = art.Level;
        book.Year = art.Year;
        book.Origin = art.Origin;
        book.WorkshopName = g.Site(art.SiteId)?.Name ?? "";
        book.Price = EffectPrices.Manual(art, book.Price) * (art.Ancient ? 3 : 1) + 2 * book.Level;
        book.Rarity = art.Ancient ? Rarity.Epic : Rarity.Uncommon;
    }

    // Skill knowledge belongs to the reader. A physical copy survives for a successor.
    internal static bool Read(Game g, Item book)
    {
        if (g.Arts.Find(a => a.Id == book.ArtId) is not { HasManual: true } art)
        {
            g.Log(Loc.T("Manual.Unreadable"));
            return false;
        }
        if (!g.Player.LearnedArts.Add(art.Id))
        {
            g.Log(Loc.T("Manual.Known"));
            return false;
        }
        g.Log(Loc.T("Manual.Learned", art.Name));
        return true;
    }

    static Item? ShopCopy(Game g, Actor merchant, MartialArt[] available)
    {
        if (available.Length == 0) return null;
        var rng = ModApi.RandomFor(g, "MartialArts.Stock", merchant.Id, Markets.Date(g));
        return Manual(g, available[rng.Next(available.Length)]);
    }

    static MartialArt[] Published(Game g) =>
        g.Arts.Where(a => !a.Ancient && a.Year <= g.Year && a.HasManual).ToArray();

    // Fixed manuals use the same AbilityDef at execution time as innate users.
    static void RegisterManuals(Game g)
    {
        foreach (string name in EnemySkills.Names)
        {
            var rule = EnemySkills.Get(name);
            if (rule.ManualEquipment is not { } equipment || g.Arts.Any(a => a.Ability == name)) continue;
            var shape = EnemySkills.Form(rule);
            var form = shape switch
            {
                Shape.Self => ArtForm.Self,
                Shape.Breath => ArtForm.Breath,
                Shape.Ring => ArtForm.Sweep,
                _ => rule.WeaponHits > 1 ? ArtForm.Flurry : ArtForm.Strike
            };
            string key = rule.Effect is { } effect ? "Effect:" + SharedEffects.Key(effect) : "";
            g.Arts.Add(new MartialArt(g.Arts.Count + 1, EnemySkills.Label(name), 0, 0, Loc.T("ArtsUI.Fixed"), form,
                equipment, 1, (rule.Min + rule.Max) / 2, rule.WeaponHits > 0 ? rule.Power : 0,
                rule.Self ? 0 : rule.Range, Math.Max(rule.WeaponHits, 1), rule.Self ? key : "",
                rule.Self ? "" : key, SpellShapes.Strength(shape, rule.Power), rule.Chance, 0, false)
                { Ability = name });
        }
    }

    // Seed the shelves after world generation to leave the IDs of townsfolk and loot intact.
    internal static void Stock(Game g)
    {
        RegisterManuals(g);
        var available = Published(g);
        foreach (var smith in g.Actors.Where(a => a.Alive && Markets.Fixed(a) && ShopProfiles.For(g, a).Has(ShopProduct.Manual)))
        {
            if (ShopCopy(g, smith, available) is not { } book) continue;
            book.ShopMade = true;
            Markets.Display(g, smith, book);
        }
    }

    internal static void Restock(Game g, Actor merchant)
    {
        if (ShopProfiles.For(g, merchant).Has(ShopProduct.Manual) && ShopCopy(g, merchant, Published(g)) is { } book)
            merchant.Bag.Add(book);
    }
}
