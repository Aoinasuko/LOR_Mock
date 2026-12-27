namespace Resanagia;

public static partial class Society
{
    internal static bool CanTend(Item item) => !Markets.Unpaid(item) && !item.Spoiled && (
        item.Kind == Kind.Potion && PotionMixing.CanMix(item) ||
        item.Kind == Kind.Food && item.PlantId.Length > 0 ||
        ItemDefinitions.Behavior(item) is Item_Expedition { Dressing: true } && item.Durability > 0);

    internal static bool CanTreatPart(Game g, Item item, int slot)
    {
        if (!AnatomyRules.Missing(g.Player, slot)) return true;
        if ((g.Player.OpenStumps & (1UL << slot)) == 0) return false;
        if (item.Kind == Kind.Tool) return ItemDefinitions.Behavior(item) is Item_Expedition { Bandage: true };
        if (item.Kind == Kind.Potion) return PotionMixing.Ingredients(g, item).Any(d => d.When == Trigger.接触 && d.Effect == Essence.Regen);
        return g.Plants.Any(x => x.Id == item.PlantId && x.OnUse && x.Effect == Essence.Regen);
    }

    internal static bool Tend(Game g, Item item, int slot)
    {
        var p = g.Player;
        if (!CanTend(item) || !p.Bag.Contains(item) || (uint)slot >= p.Hp.Length || !CanTreatPart(g, item, slot)) return false;
        if (item.Kind == Kind.Tool)
        {
            p.CareSlot = slot;
            try { return Use(g, item); }
            finally { p.CareSlot = -1; }
        }
        var plant = g.Plants.Find(x => x.Id == item.PlantId);
        if (plant == null && item.Kind != Kind.Potion) return false;
        var doses = plant == null ? PotionMixing.Ingredients(g, item).Where(d => d.When == Trigger.接触).ToList()
            : plant.Reactions.Where(d => !Exposure.Air(d.Method) && d.When == Trigger.接触).ToList();
        if (plant is { OnUse: true })
            doses.Insert(0, new(plant.Effect, plant.Power, 100) { Element = plant.Element });
        p.Bag.Remove(item);
        ItemKnowledge.Learn(g, item);
        if (plant != null) PlantKnowledge.Learn(g, item, false);
        g.Log(Loc.T("Tend.Applied", Loc.Label(Sim.BodyPart(p, slot)), item.Label));
        foreach (var dose in doses)
            if (p.Alive) Exposure.Apply(g, p, dose, Encounter.Handle, source: p, hitSlot: slot, reflectable: false);
        ModHooks.Used(g, p, item);
        return true;
    }

    internal static bool Throwable(Item item) => !Markets.Unpaid(item) && item.Kind != Kind.Blood;
    internal static Formula Missile(Game g, Item item)
    {
        bool shatters = item.Kind == Kind.Potion && item.Rarity != Rarity.Unique && !Wonders.IsArtifact(item);
        if (shatters && item.Formula is { Spell: false } f) return f;
        Dose[] doses = !shatters ? [] : PotionMixing.CanMix(item) ? PotionMixing.Ingredients(g, item).ToArray() :
            item.Effect == "毒液" ? [new(Essence.Poison, Math.Max(1, item.Power), 100)] : [];
        return new("throw-" + item.Id, item.Label, g.Year, 0, "", "", doses, "", false,
            !shatters || doses.Any(d => Discipline.Harmful(d.Effect)), 0, 5, 0, Shape.飛散, shatters ? 3 : 0);
    }

    internal static bool Hurl(Game g, Item item, int x, int y)
    {
        var p = g.Player;
        if (!p.Bag.Contains(item) || !Throwable(item)) return false;
        var f = Missile(g, item);
        if (!Discipline.CanThrow(g, f, x, y) || p.Distance(x, y) == 0 && item.Kind != Kind.Potion) return false;
        p.Bag.Remove(item);
        CombatVisuals.Flight(g, p, Sim.Line(p.X, p.Y, x, y), false, Ink.Gold);
        g.Log(Loc.T("Log.Residual.Throw.01", item.Label));
        if (item.Kind == Kind.Potion && item.Rarity != Rarity.Unique && !Wonders.IsArtifact(item))
        {
            ItemKnowledge.Learn(g, item);
            Discipline.Place(g, f, item.Formula == null ? 0 : Discipline.Bonus(item), p, x, y, p.Z);
            ModHooks.Used(g, p, item);
        }
        else
        {
            Put(g, item, x, y, p.Z);
            if (g.Occupant(x, y, p.Z) is { Alive: true } victim)
            {
                Sim.Provoke(g, victim);
                Sim.WoundHit(g, p, victim, Sim.HitLocation(g, victim), Math.Clamp(1 + item.Weight / 400, 1, 15),
                    "物理", "Bruise", item.Label);
            }
        }
        return true;
    }
}
