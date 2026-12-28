namespace Resanagia;

public static partial class Society
{
    // Physical ownership is transferred, so even the rarest relic survives succession
    // as a single item at the fallen adventurer's last position.
    public static void OnDeath(Game g, Actor victim, Actor? attacker = null)
    {
        Sim.OnCitizenDeath(g, victim, attacker);
        Justice.OnDeath(g, victim, attacker);
        Errands.OnDeath(g, victim, attacker);
        Roads.OnDeath(g, victim);
        Markets.OnDeath(g, victim);
        Family.OnDeath(g, victim);
        Detention.OnDeath(g, victim);
        void Loot(Item i) => Put(g, i, victim.X, victim.Y, victim.Z);
        foreach (Item i in victim.Bag) Loot(i);
        victim.Bag.Clear();
        var removed = Equipped(victim).Select(item => (Slot: Gear.WornAt(victim, item), Item: item)).ToArray();
        foreach (var pair in removed) Loot(pair.Item);
        victim.Weapon = victim.Armor = null;
        victim.OtherGear.Clear();
        foreach (var (slot, item) in removed) ModHooks.Equipment(g, victim, item, slot, false);
        if (Cooking.Corpse(g, victim) is { } body) Loot(body);
        if (victim.Role != Role.Player && victim.Gold > 0 && (victim.HasTrait("HasMoney") ||
            victim.Role == Role.Monster && victim.BandId == 0))
        {
            Loot(Coinage.Create(g, victim.Gold, false));
            victim.Gold = 0;
        }
        if (victim.Role is Role.Monster or Role.Beast or Role.Giant or Role.Demon)
        {
            if (LootData.Chance(g, LootData.EnemyTradeEvery)) Loot(TradeGood(g));
            if (g.Catalog.Count > 0 && (victim.Role != Role.Monster || LootData.Chance(g, LootData.MonsterEvery)))
                foreach (var item in Treasure(g, new(LootSource.Enemy, g.Site(g.At(victim.X, victim.Y, victim.Z).SiteId),
                    victim.Z, victim.Role == Role.Monster ? 2 : 6, victim.Level, victim, attacker))) Loot(item);
        }
        if ((attacker == g.Player || attacker?.Companion == true) && victim.Role != Role.Player)
        {
            int reward = victim.Gold + (victim.Role == Role.Monster ? g.Roll(4, 15) : 0);
            if (reward > 0) { g.Player.ReceiveGold(g, reward); victim.Gold = 0; g.Log(Loc.T("Log.SocietyEquipment.OnDeath.01", reward)); }
        }
        if (g.Rumors.Find(r => r.ActorId == victim.Id) is { } rumor)
        {
            rumor.Obsolete = true;
            if (attacker == g.Player || attacker?.Companion == true) rumor.Level = 3;
        }
    }
}
