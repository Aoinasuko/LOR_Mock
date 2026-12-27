using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    void GuildMenu()
    {
        if (Local is not { IsTown: true } town)
        {
            g.Log(Loc.T("Log.GuildMenu.GuildMenu.01"));
            return;
        }
        if (Justice.Wanted(g, town.Id))
        {
            g.Log(Loc.T("Log.GuildMenu.GuildMenu.02"));
            return;
        }
        var branches = Guilds.Branches(g, town).Select(b =>
        {
            var rule = Guilds.Rules[b.Guild];
            string description = rule.Service switch
            {
                GuildService.Custom => "",
                GuildService.Training => Loc.T("UI.GuildMenu.GuildMenu.01", rule.Fee, rule.Turns),
                GuildService.Magic => Loc.T("UI.GuildMenu.GuildMenu.02", b.SpellIds.Length, b.Goods.Count, DeliveryText(b), rule.Fee, ReservationText(b, rule)),
                _ => Loc.T("UI.GuildMenu.GuildMenu.03", rule.Fee)
            };
            void Visit()
            {
                switch (rule.Service)
                {
                    case GuildService.Training: TrainingHall(b, rule); break;
                    case GuildService.Magic: SpellHall(b, rule); break;
                    case GuildService.Custom: ServiceHall(b, rule); break;
                    case GuildService.Fence: ThievesHall(b, rule); break;
                }
            }
            return new Row(rule.Name, description, Visit,
                rule.Service == GuildService.Training ? Gold : rule.Service == GuildService.Magic ? Sky : Lilac);
        }).ToList();
        if (branches.Count == 0) branches.Add(new(Loc.T("UI.GuildMenu.GuildMenu.04"), Loc.T("UI.GuildMenu.GuildMenu.05")));
        Open(Loc.T("UI.GuildMenu.GuildMenu.06", town.Name, P.Gold), branches,
            null, 0, Loc.T("UI.GuildMenu.GuildMenu.07"));
    }

    string DeliveryText(Branch b) => Loc.T("UI.GuildMenu.DeliveryText.01", Math.Max(0, b.Delivery - Markets.Date(g)));

    void TrainingHall(Branch b, GuildRule rule)
    {
        var choices = ItemDefinitions.All.Values.Where(d => d.Kind == Kind.Weapon).Select(weapon =>
        {
            int level = Society.WeaponLevel(P, weapon.Id);
            int rate = Guilds.PracticeBonus(g, P, weapon.Id) + 1;
            decimal gain = SkillDefinitions.Weapon(weapon.Id)!.For(P).Rate / 100m;
            var terms = P.Lessons.Where(l => l.WeaponId == weapon.Id && l.End > g.Turn)
                .OrderBy(l => l.End).Select(l => l.End - g.Turn).ToList();
            string active = terms.Count == 0 ? Loc.T("UI.GuildMenu.TrainingHall.01") :
                Loc.T("UI.GuildMenu.TrainingHall.02", terms.Count, terms[0]);
            string details = Loc.T("UI.GuildMenu.TrainingHall.03", level, active) +
                (level == Society.MaxWeaponLevel ? Loc.T("UI.GuildMenu.TrainingHall.04") :
                Loc.T("UI.GuildMenu.TrainingHall.05", rule.Fee, rule.Turns) +
                Loc.T("UI.GuildMenu.TrainingHall.06", gain * rate, gain * (rate + 1)) +
                Loc.T("UI.GuildMenu.TrainingHall.07"));
            return new Row(Loc.T("UI.GuildMenu.TrainingHall.08", Column(weapon.Name, 12), level, rate), details,
                level >= Society.MaxWeaponLevel ? null : () => Act(() => Guilds.Train(g, b, weapon)), rate > 1 ? Gold : Paper);
        });
        var dummy = g.Furnishings.Values.FirstOrDefault(f => f.ShopOwnerId == b.SiteId && f.Z == P.Z &&
            TreeFurniture.Of(f.StationItem)?.Use == TreeUse.Dummy);
        if (dummy != null)
            choices = choices.Append(new Row($"{dummy.Glyph}  {dummy.Name}   {Bearing(dummy.X, dummy.Y)}",
                dummy.Description, () => Travel(dummy.X, dummy.Y), dummy.Color));
        Open(Loc.T("UI.GuildMenu.TrainingHall.09", rule.Name, P.Gold), choices, GuildMenu, 0,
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
            foreach (var spell in Guilds.Catalogue(g, b).Where(f => kind == Kind.Book || SharedEffects.Allows(f, EffectSource.Scroll)))
            {
                var reserved = b.Reservations.FirstOrDefault(r => r.SpellId == spell.Id);
                bool canOrder = reserved == null && b.Reservations.Count < rule.ReservationLimit;
                string terms = reserved != null
                    ? Loc.T("UI.GuildMenu.Reserved", Loc.T(reserved.Kind == Kind.Book ? "UI.GuildMenu.SpellHall.04" : "UI.GuildMenu.SpellHall.05"))
                    : canOrder ? Loc.T("UI.GuildMenu.SpellHall.13", rule.Fee) : Loc.T("UI.GuildMenu.SpellHall.14");
                string details = $"{timing}\n{terms}\n{Learned(spell.Name)}\n{Arcana.Summary(g, spell)}";
                string label = spell.Name + Loc.T(kind == Kind.Book ? "UI.GuildMenu.SpellHall.15" : "UI.GuildMenu.SpellHall.16");
                choices.Add(new(reserved != null ? Loc.T("UI.GuildMenu.MarkReserved", label) : label, details,
                    canOrder ? () => Act(() => Guilds.Order(g, b, spell.Id, kind)) : null,
                    reserved != null ? Gold : canOrder ? Sky : Dim));
            }
            if (choices.Count == 0) choices.Add(new(Loc.T("UI.GuildMenu.NoSpells"), timing));
        }
        Open($"{rule.Name}    /    {names[tab]}    /    {P.Gold} G", choices, GuildMenu, 0,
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
                    (CreatureLore.Certain(g, person) ? Loc.T("UI.GuildMenu.ThievesHall.06", person.Attack + Society.Attack(person), person.Defense + Society.Defense(person), Sim.Speed(person), person.MaxHp.Sum()) : "") +
                    Loc.T("UI.GuildMenu.ThievesHall.07", basePrice, rule.Fee, total) +
                    Loc.T("UI.GuildMenu.ThievesHall.08") + DeliveryText(b);
                choices.Add(new($"{person.Name}    {total} G", details, () =>
                    Confirm(person.Name + Loc.T("UI.GuildMenu.ThievesHall.09"), details, () => Act(() => Guilds.Purchase(g, b, person)), Back), Gold));
            }
            if (choices.Count == 0) choices.Add(new(Loc.T("UI.GuildMenu.ThievesHall.10"), DeliveryText(b)));
        }
        Open($"{rule.Name}    /    {(captives ? Loc.T("UI.GuildMenu.ThievesHall.11") : Loc.T("UI.GuildMenu.ThievesHall.12"))}    /    {P.Gold} G", choices,
            GuildMenu, 0, Loc.T("UI.GuildMenu.ThievesHall.13"), () => ThievesHall(b, rule, !captives));
    }
}
