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
        if (item.Kind == Kind.Potion) return PotionMixing.Ingredients(g, item).Any(d => d.Effect == Essence.Regen);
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
        var doses = plant == null ? PotionMixing.Ingredients(g, item).ToList()
            : plant.Reactions.Where(d => !Exposure.Air(d.Method) && d.When == Trigger.Contact).ToList();
        if (plant is { OnUse: true })
            doses.Insert(0, new(plant.Effect, plant.Power, 100) { Element = plant.Element });
        p.Bag.Remove(item);
        ItemKnowledge.Learn(g, item);
        if (plant != null) PlantKnowledge.Learn(g, item, false);
        g.Log(Loc.T("Tend.Applied", Loc.Label(Sim.BodyPart(p, slot)), item.Label));
        foreach (var dose in doses)
        {
            if (!p.Alive) break;
            if (plant == null) PotionMixing.Apply(g, p, dose, p, slot);
            else Exposure.Apply(g, p, dose, Encounter.Handle, source: p, hitSlot: slot, reflectable: false);
        }
        ModHooks.Used(g, p, item);
        return true;
    }
}
