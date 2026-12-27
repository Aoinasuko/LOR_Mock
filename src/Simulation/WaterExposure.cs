using System.Text.Json.Serialization;

namespace Resanagia;

public partial class Actor
{
    // Persist the transition so surfacing, swimming or loading under water
    // does not damage possessions a second time.
    [JsonInclude, JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    internal bool Immersed;
    public int WetTurns;
}

public static partial class Sim
{
    internal static void Wet(Actor a) => a.WetTurns = Math.Min(30, a.WetTurns + 10);

    static int WetDamage(Actor a, string element, int amount) => a.WetTurns <= 0 ? amount : element switch
    {
        "fire" => (amount + 1) / 2,
        "lightning" => (amount * 3 + 1) / 2,
        _ => amount
    };

    static void WaterContact(Game g, Actor a, Tile tile)
    {
        bool wet = tile.BridgeMaterial == null && tile.Terrain is Terrain.Water or Terrain.Sea or Terrain.Oasis &&
            (a.Z < 0 || !CanFly(a) && !a.Boat && !(a.Companion && g.Player.Boat && a.Z == 0));
        if (wet) Wet(a);
        if (a.Immersed == wet) return;
        a.Immersed = wet;
        if (!wet) return;
        Extinguish(g, a);
        SoakItems(g, a);
    }

    // Immersion affects every exposed object. A frost attack's Soak/Taint
    // roll affects gear and a single vulnerable volume or vial.
    static void SoakItems(Game g, Actor a, bool cold = false, bool magic = false, bool taint = false)
    {
        if (a.Protection > 0) return;
        using var impact = new ItemGuard.Impact(g);
        int worn = 0;
        int frostWard = cold ? Society.Resistance(a, -1, "cold") : 0;
        int magicWard = magic ? Society.Resistance(a, -1, "magic") : 0;
        void WetGear(Item item)
        {
            if (a.HasTrait("IronGrip") || item.Durability <= 0) return;
            int wear = 5;
            if (cold)
            {
                int Local(string element) => item.Affixes.Where(f => f.Kind == AffixKind.Resist &&
                    f.Target == element && !f.Whole).Sum(f => f.Value);
                wear = Scale(wear, frostWard + Local("cold"));
                if (magic) wear = Scale(wear, magicWard + Local("magic"));
            }
            if (ItemGuard.Damage(g, a, item, wear)) worn++;
        }
        foreach (var gear in Society.Equipped(a))
            if (!ItemGuard.RepelsWater(g, a, gear)) WetGear(gear);

        List<Item>? candidates = null;
        foreach (var item in Inventory.Exposed(a, true, g))
        {
            if (item.Kind is Kind.Weapon or Kind.Armor) WetGear(item);
            else if (item.Kind is Kind.Book or Kind.Scroll or Kind.Potion &&
                MaterialDefinitions.Of(item) is not { WaterWeak: false } &&
                (item.Effect != "Blank" || item.Entries is { Count: > 0 }) &&
                item.Effect != (taint ? "venom" : "water"))
                (candidates ??= []).Add(item);
        }
        if (worn > 0 && Ally(a)) g.Log(Loc.T("Water.Wear", Who(g, a), worn), LogTone.Danger);
        if (candidates == null) return;
        if (cold) Wash(candidates[EffectRoll(g, candidates.Count)]);
        else foreach (var item in candidates) Wash(item);

        void Wash(Item item)
        {
            if (ItemGuard.Blocks(g, a, item)) return;
            string label = item.Label;
            if (item.Kind == Kind.Potion)
            {
                item.Effect = taint ? "venom" : "water";
                item.Name = item.Appearance = item.Effect;
                item.Formula = null;
                item.Recipe = "";
                if (!taint) item.Power = 0;
                item.Identified = true;
                item.Price = 1;
                item.Rarity = Rarity.Common;
            }
            else Journals.Blank(item);
            if (Ally(a)) g.Log(Loc.T("Log.SimElements.AffectItems.01", label, item.Label));
        }
    }
}
