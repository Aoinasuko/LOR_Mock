using System.Xml.Linq;

namespace Resanagia;

public partial class Item
{
    public string CatalystId = "";
    public int Charges, MaxCharges;
}

internal static class Wands
{
    public const string ChargeSpell = "recharge";
    sealed record Catalyst(MaterialDef Gem, int Charges, int Power);
    static Catalyst[] catalysts = [];
    static ItemDef[] designs = [], fixedDesigns = [];
    static int minimum, maximum, gemWeight, chestChance;
    public static int Fee { get; private set; }

    public static void Load() => Read(XmlData.Root("Wands.xml", "Wands"));

    internal static void Read(XElement root)
    {
        root.Only("baseMin", "baseMax", "gemWeight", "fee", "chestChance");
        var gems = new List<Catalyst>();
        foreach (var e in root.Elements())
        {
            if (e.Name != "Catalyst" || e.HasElements || !string.IsNullOrWhiteSpace(e.Value))
                throw e.Error(Loc.Text("Runtime.Wands.Read.01"));
            e.Only("material", "charges", "power");
            string id = e.Required("material");
            if (!MaterialDefinitions.All.TryGetValue(id, out var material) || gems.Any(c => c.Gem == material))
                throw e.Error(Loc.T("Runtime.Wands.Read.02", id));
            gems.Add(new(material, e.Number("charges", 0, 30), e.Number("power", 0, 20)));
        }
        if (gems.Count == 0) throw root.Error(Loc.Text("Runtime.Wands.Read.03"));
        int low = root.Number("baseMin", 2, 60);
        (minimum, maximum, gemWeight, Fee, chestChance) = (low, root.Number("baseMax", low, 60),
            root.Number("gemWeight", 1, 10000), root.Number("fee", 1, 999),
            root.Number("chestChance", 0, 100));
        catalysts = gems.ToArray();
        var all = ItemDefinitions.All.Values.Where(d => d.Kind == Kind.Wand);
        designs = all.Where(d => d.Effect.Length == 0).ToArray();
        fixedDesigns = all.Where(d => d.Effect.Length != 0).ToArray();
    }

    internal static bool CanBind(Formula spell) =>
        spell.Spell && spell.Form is Shape.Touch or Shape.Projectile or Shape.Beam &&
        SharedEffects.Allows(spell, EffectSource.Wand);

    // Aiming a wand can miss, independently of the spellcasting check for learnt magic.
    internal static int Accuracy(Actor a, Formula spell) =>
        Math.Clamp(88 + 2 * Stats.Delta(a, Stat.Intellect) + Arcana.Skill(spell).Level(a) - 1 -
            (a.Confusion > 0 ? 25 : 0), 35, 100) * Sim.PainPercent(a) / 100;

    static IEnumerable<Formula> Candidates(Game g) => Discipline.Spells(g).Where(CanBind);
    internal static bool Available(Game g) => fixedDesigns.Length > 0 || Candidates(g).Any();

    // Copy published research only onto uninscribed designs. Fixed designs
    // retain their exact spell and remain available before any discoveries.
    public static Item Make(Game g, Random rng, int level = 1, ItemDef? design = null)
    {
        var pool = design is { Effect.Length: > 0 } || designs.Length == 0 ? [] : Candidates(g).ToArray();
        var available = pool.Length == 0 ? fixedDesigns : designs;
        if (available.Length == 0 && design is not { Effect.Length: > 0 })
            throw new InvalidOperationException(Loc.Text("Runtime.Wands.Make.01"));
        var def = design ?? available[rng.Next(available.Length)];
        var shaft = def.Materials[rng.Next(def.Materials.Length)];
        var gem = catalysts[rng.Next(catalysts.Length)];
        var wand = def.Create(g, shaft);
        Mount(wand, gem);
        wand.Charges = wand.MaxCharges = rng.Next(minimum, maximum + 1) + gem.Charges;
        var spell = wand.Formula ?? (pool.Length == 0
            ? FixedFormulas.Spell(g, fixedDesigns[rng.Next(fixedDesigns.Length)].Effect)!
            : Discipline.Inscription(g, pool[rng.Next(pool.Length)], EffectSource.Wand, wand.Id));
        wand.Formula = spell;
        wand.Effect = spell.Name;
        wand.Year = g.Year;
        wand.Rarity = rng.Next(100) switch
        {
            < 50 => Rarity.Common,
            < 78 => Rarity.Uncommon,
            < 92 => Rarity.Rare,
            < 98 => Rarity.Epic,
            _ => Rarity.Legendary
        };
        wand.Power += gem.Power + (int)wand.Rarity;
        wand.Price = EffectPrices.Base(Kind.Wand, wand.Effect, spell, wand.Power, def.Price)
            + wand.MaxCharges * 2 + (wand.Power - def.Power) * 4;
        wand.Name = def.Effect.Length == 0 ? spell.ItemName(Kind.Wand) : def.Name;
        wand.Appearance = Loc.T("Wand.Appearance", Loc.Label(gem.Gem.Name), Loc.Label(shaft.Name));
        wand.Recipe = spell.Id.StartsWith("fixed-", StringComparison.Ordinal)
            ? Loc.T("Wand.FixedRecipe", Loc.Label(shaft.Name), Loc.Label(gem.Gem.Name), Loc.Label(spell.Name))
            : Loc.T("Wand.Recipe", Loc.Label(shaft.Name), Loc.Label(gem.Gem.Name), spell.Year);
        ItemLevels.Apply(wand, level);
        return wand;
    }

    static void Mount(Item wand, Catalyst gem)
    {
        wand.CatalystId = gem.Gem.Id;
        wand.Weight += Math.Max(1, gemWeight * gem.Gem.WeightPercent / 100);
    }

    // Before year one there is no published spell to copy. Stamp this lost
    // spell on the wand itself so it cannot enter shops or research lists.
    internal static void EngraveAncient(Game g, Item wand)
    {
        var rng = ModApi.RandomFor(g, wand.WonderId, wand.Id, 0);
        var gem = catalysts[rng.Next(catalysts.Length)];
        Mount(wand, gem);
        wand.Power += 8 + gem.Power;
        var main = SharedEffects.Pick(rng, [Essence.Damage, Essence.Sword], EffectSource.Wand);
        var secondary = SharedEffects.Pick(rng, [Essence.Pain, Essence.Stone, Essence.Poison, Essence.Paralysis, Essence.ManaLost], EffectSource.Wand);
        var shape = rng.Next(2) == 0 ? Shape.Beam : Shape.Projectile;
        var method = shape == Shape.Beam ? Delivery.Ray : Delivery.Wave;
        var id = $"ancient-wand-{wand.Id}";
        int power = Discipline.RollSpellPower(rng, ancient: true);
        var effects = SharedEffects.Stamp(g, id, [
            new(main, power, 100, method),
            new(secondary, power, rng.Next(5, 9) * 10, method)
        ]);
        wand.Effect = ItemNames.Title(g, wand, variant: 1);
        wand.Formula = new(id, wand.Effect, 0, 0, "", "", effects, "", true, true, 0, rng.Next(8, 11), 0, shape);
    }

    public static void Stock(Game g, Actor mage, Random rng, int count)
    {
        if (!Available(g)) return;
        for (int j = 0; j < count; j++)
        {
            var fixedDesign = j == 0 && fixedDesigns.Length > 0 ? fixedDesigns[rng.Next(fixedDesigns.Length)] : null;
            mage.Bag.Add(Make(g, rng, mage.Level, fixedDesign));
        }
    }

    public static void Treasure(Game g, Item chest)
    {
        if (chest.Contents.Count >= chest.Power || !Available(g)) return;
        var rng = new Random(unchecked(g.Seed * 1201 + chest.Id * 653));
        if (rng.Next(100) >= chestChance) return;
        var wand = Make(g, rng);
        wand.Identified = rng.Next(4) == 0;
        chest.Contents.Add(wand);
    }

    public static string Describe(Item wand, Formula f) =>
        MountNotes(wand, f).TrimEnd() + "\n" + Discipline.Describe(f, wand.EffectivePower, fromWand: true);

    internal static string MountNotes(Item wand, Formula f) =>
        Wonders.InfiniteWand(wand)
        ? Loc.T("Eternal.Description", f.Name, wand.EffectivePower, Loc.Label(wand.Material),
            Loc.Label(MaterialDefinitions.All[wand.CatalystId].Name), Arcana.AimHint(f))
        :
        Loc.T("Text.Wands.Describe.01", wand.Charges, wand.MaxCharges, wand.EffectivePower, Loc.Label(wand.Material), Loc.Label(MaterialDefinitions.All[wand.CatalystId].Name)) +
        Arcana.AimHint(f);

    public static bool NeedsCharge(Item i) => i is { Kind: Kind.Wand, Identified: true, Formula.Spell: true } &&
        !Wonders.InfiniteWand(i) && !Markets.Unpaid(i) && i.Charges < i.MaxCharges;

    public static int Recovery(Actor actor, int rank, bool fromItem = false) =>
        SpellAmplification.Strength(actor, ChargeSpell, fromItem ? rank : Talents.Power(actor, rank), fromItem);

    public static int Price(Item wand) => (wand.MaxCharges - wand.Charges) * Fee;

    public static bool Recharge(Game g, Actor actor, Item wand, Item? scroll = null, Actor? mage = null)
    {
        bool player = actor == g.Player;
        bool Fail(string reason) { if (player) g.Log(reason); return false; }
        if (!actor.Alive || Sim.Immobilized(actor) || !actor.Bag.Contains(wand) || !NeedsCharge(wand))
            return Fail(Loc.T("Log.Wands.Recharge.01"));
        int amount = wand.MaxCharges - wand.Charges, loss = 0;
        if (mage != null)
        {
            if (!player || scroll != null || !mage.Alive || mage.Role != Role.Merchant || mage.Facility != Facility.Magic ||
                mage.Distance(actor) > 1 || mage.Hostile || mage.Detained || mage.Sleep > 0 || Justice.Refuses(g, mage) ||
                Doors.ShopClosed(g, mage) || Sim.Immobilized(mage)) return Fail(Loc.T("Log.Wands.Recharge.02"));
            int price = Price(wand);
            if (actor.Gold < price) return Fail(Loc.T("Log.Wands.Recharge.03", price));
            actor.Gold -= price;
            mage.Gold += price;
            g.Log(Loc.T("Log.Wands.Recharge.04", mage.DisplayName(g), price));
        }
        else
        {
            if (scroll == null)
            {
                if (!actor.Skills.Contains(ChargeSpell)) return Fail(Loc.T("Log.Wands.Recharge.05"));
                if (!SpellStock.Check(g, actor, ChargeSpell)) return false;
                int cost = Talents.Cost(actor, ChargeSpell);
                if (!Mana.CanPay(g, actor, cost)) return Fail(Loc.T("Log.Wands.Recharge.06", cost));
                loss = Mana.Reserve(g, actor, ChargeSpell, cost);
            }
            else if (scroll.Kind != Kind.Scroll || scroll.Effect != ChargeSpell || (!player && !scroll.Identified) ||
                scroll.WonderId.Length > 0 || Markets.Unpaid(scroll) || !actor.Bag.Remove(scroll)) return false;
            amount = Math.Min(amount, Recovery(actor, scroll?.Power ?? actor.SpellRanks.GetValueOrDefault(ChargeSpell, 1), scroll != null));
            if (scroll != null) Talents.TrainSpell(g, actor, ChargeSpell, fromItem: true);
            else if (!Talents.AimSpell(g, actor, ChargeSpell, Sim.Witnessed(g, actor, actor)))
                return Mana.Complete(g, loss);
        }
        wand.Charges += amount;
        if (player || Sim.Witnessed(g, actor, actor))
            g.Log(Loc.T("Log.Wands.Recharge.08", (player ? Loc.T("Log.Wands.Recharge.07") : actor.DisplayName(g)), wand.Label, amount, wand.Charges, wand.MaxCharges));
        return Mana.Complete(g, loss);
    }
}
