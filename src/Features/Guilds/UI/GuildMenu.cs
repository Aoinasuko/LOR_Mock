using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void GuildOffer(Actor speaker, Branch b, List<Row> rows)
    {
        var rule = Guilds.Rules[b.Guild];
        string description = rule.Service switch
        {
            GuildService.Custom => rule.Name,
            GuildService.Training => Loc.T("UI.GuildMenu.GuildMenu.01", rule.Fee),
            GuildService.Magic => Loc.T("UI.GuildMenu.GuildMenu.02", b.SpellIds.Length, b.Goods.Count, DeliveryText(b), rule.Fee, ReservationText(b, rule)),
            _ => Loc.T("UI.GuildMenu.GuildMenu.03", rule.Fee)
        };
        void Visit()
        {
            if (Guilds.Attendant(g, b) != speaker) { CloseMenu(); return; }
            switch (rule.Service)
            {
                case GuildService.Training: TrainingHall(b, rule); break;
                case GuildService.Magic: SpellHall(b, rule); break;
                case GuildService.Custom: ServiceHall(b, rule); break;
                case GuildService.Fence: ThievesHall(b, rule); break;
            }
        }
        rows.Insert(0, new Row(rule.Name, description, Visit,
            rule.Service == GuildService.Training ? Gold : rule.Service == GuildService.Magic ? Sky : Lilac));
    }

    void ReturnToGuild(Branch b)
    {
        if (Guilds.Attendant(g, b) is { } speaker) Meet(speaker);
        else CloseMenu();
    }

    string DeliveryText(Branch b) => Loc.T("UI.GuildMenu.DeliveryText.01", Math.Max(0, b.Delivery - Markets.Date(g)));

    void TrainingHall(Branch b, GuildRule rule)
    {
        var choices = SkillDefinitions.WeaponGroups.Select(weapon =>
        {
            int level = Society.WeaponLevel(P, weapon.Id);
            var skill = SkillDefinitions.Weapon(weapon.Id)!;
            int rate = skill.GrowthRate(P);
            bool canTrain = !skill.NoGrowth && level < Society.MaxWeaponLevel;
            string details = canTrain ? Loc.T("Skill.Lesson", rule.Fee, rate, rate + 10) : Loc.T("UI.GuildMenu.TrainingHall.04");
            return new Row($"{Column(Loc.Label(skill.Name), 12)}Lv {level,2}    {skill.Progress(P)}", details,
                canTrain ? () => Act(() => Guilds.Train(g, b, weapon)) : null, skill.Training(P) > 0 ? Gold : Paper);
        });
        var dummy = g.Furnishings.Values.FirstOrDefault(f => f.ShopOwnerId == b.SiteId && f.Z == P.Z &&
            TreeFurniture.Of(f.StationItem)?.Use == TreeUse.Dummy);
        if (dummy != null)
            choices = choices.Append(new Row($"{dummy.Glyph}  {dummy.Name}   {Bearing(dummy.X, dummy.Y)}",
                dummy.Description, () => Travel(dummy.X, dummy.Y), dummy.Color));
        Open(Loc.T("UI.GuildMenu.TrainingHall.09", rule.Name, P.Gold), choices, () => ReturnToGuild(b), 0,
            Loc.T("UI.GuildMenu.TrainingHall.10", rule.Fee));
    }

    static string ReservationText(Branch b, GuildRule rule) =>
        Loc.T("UI.GuildMenu.SpellHall.06", b.Reservations.Count, Math.Min(b.SpellIds.Length, rule.ReservationLimit));

    void SpellHall(Branch b, GuildRule rule, int tab = 0)
    {
        string[] names = [Loc.T("UI.GuildMenu.SpellHall.01"), Loc.T("UI.GuildMenu.SpellHall.02"), Loc.T("UI.GuildMenu.SpellHall.03")];
        string timing = DeliveryText(b) + "    " + ReservationText(b, rule);
        string Learned(string spell) => !SpellKnowledge.Unknown(P, spell) && P.SpellRanks.TryGetValue(spell, out int rank)
            ? Loc.T("UI.GuildMenu.Learned.01", rank) : Loc.T("UI.GuildMenu.Learned.02");
        var choices = new List<Row>();
        if (tab == 0)
        {
            foreach (var item in b.Goods)
            {
                string notes = item.Identified
                    ? Loc.T("UI.GuildMenu.SpellHall.09", timing, Learned(item.Effect), item.Power, item.Effect) : timing;
                if (item.Identified && item.Kind == Kind.Scroll)
                    notes += "\n" + Loc.T("UI.GuildMenu.SpellHall.08");
                choices.Add(new($"{Column(item.Label + ItemSuffix(item), 32)}{item.Price,3} G", ItemText(item, extra: notes),
                    () => Act(() => Guilds.Buy(g, b, item)), Hue(item), ItemOnly: true, SortItem: item, SortPrice: item.Price));
            }
            if (choices.Count == 0) choices.Add(new(Loc.T("UI.GuildMenu.SpellHall.11"), timing + Loc.T("UI.GuildMenu.SpellHall.12")));
        }
        else
        {
            Kind kind = tab == 1 ? Kind.Book : Kind.Scroll;
            foreach (var spell in Guilds.Catalogue(g, b).Where(f => kind == Kind.Book || Scrolls.CanBind(f)))
            {
                var reserved = b.Reservations.FirstOrDefault(r => r.SpellId == spell.Id);
                bool canOrder = reserved == null && b.Reservations.Count < rule.ReservationLimit;
                string terms = reserved != null
                    ? Loc.T("UI.GuildMenu.Reserved", Loc.T(reserved.Kind == Kind.Book ? "UI.GuildMenu.SpellHall.04" : "UI.GuildMenu.SpellHall.05"))
                    : canOrder ? Loc.T("UI.GuildMenu.SpellHall.13", rule.Fee) : Loc.T("UI.GuildMenu.SpellHall.14");
                string details = $"{timing}\n{terms}\n{Learned(spell.Name)}\n{Arcana.Summary(g, spell)}";
                string label = spell.ItemName(kind);
                choices.Add(new(reserved != null ? Loc.T("UI.GuildMenu.MarkReserved", label) : label, details,
                    canOrder ? () => Act(() => Guilds.Order(g, b, spell.Id, kind)) : null,
                    reserved != null ? Gold : canOrder ? Sky : Dim));
            }
            if (choices.Count == 0) choices.Add(new(Loc.T("UI.GuildMenu.NoSpells"), timing));
        }
        Open($"{rule.Name}    /    {names[tab]}    /    {P.Gold} G", choices, () => ReturnToGuild(b), 0,
            Loc.T("UI.GuildMenu.SpellHall.17"), () => SpellHall(b, rule, Cycle(tab + TabStep, 3)));
    }

    void ThievesHall(Branch b, GuildRule rule, bool captives = false)
    {
        void Back() => ThievesHall(b, rule, captives);
        var choices = new List<Row>();
        if (!captives)
        {
            foreach (var item in P.Bag.Where(i => !Markets.Unpaid(i) && i.Kind is not (Kind.Blood or Kind.Gold) && i.Contents.Count == 0)
                         .OrderByDescending(i => i.Stolen))
            {
                int value = Guilds.Value(item);
                string details = ItemText(item, true);
                choices.Add(new($"{Markets.Tag(item)}{item.Label}{ItemSuffix(item)}   {value} G", details, () =>
                    Confirm(item.Label + Loc.T("UI.GuildMenu.ThievesHall.02"), Loc.T("UI.GuildMenu.ThievesHall.01", value) + details,
                        () => Act(() => Guilds.Fence(g, b, item)), Back),
                    Hue(item), SortItem: item, SortPrice: value, CompareGear: true));
            }
            if (choices.Count == 0)
                choices.Add(new(Loc.T("UI.GuildMenu.ThievesHall.03"), Loc.T("UI.GuildMenu.ThievesHall.04")));
        }
        else
        {
            foreach (var person in b.People.Where(Family.OfAge))
            {
                int basePrice = Guilds.Price(person);
                int total = basePrice + rule.Fee;
                string details = Loc.T("UI.GuildMenu.ThievesHall.05", Loc.Label(person.Species), person.Age, Family.SexName(person.Sex), person.Description) +
                    (CreatureLore.Certain(g, person) ? Loc.T("UI.GuildMenu.ThievesHall.06", PhysicalAttack.Loadout(person), CombatValues.Global(person), Sim.Speed(person), person.MaxHp.Sum()) : "") +
                    Loc.T("UI.GuildMenu.ThievesHall.07", basePrice, rule.Fee, total) +
                    Loc.T("UI.GuildMenu.ThievesHall.08") + DeliveryText(b);
                choices.Add(new($"{person.Name}    {total} G", details, () =>
                    Confirm(person.Name + Loc.T("UI.GuildMenu.ThievesHall.09"), details, () => Act(() => Guilds.Purchase(g, b, person)), Back), Gold));
            }
            if (choices.Count == 0) choices.Add(new(Loc.T("UI.GuildMenu.ThievesHall.10"), DeliveryText(b)));
        }
        Open($"{rule.Name}    /    {(captives ? Loc.T("UI.GuildMenu.ThievesHall.11") : Loc.T("UI.GuildMenu.ThievesHall.12"))}    /    {P.Gold} G", choices,
            () => ReturnToGuild(b), 0, Loc.T("UI.GuildMenu.ThievesHall.13"), () => ThievesHall(b, rule, !captives));
    }
}
