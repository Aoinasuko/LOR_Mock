namespace Resanagia;

internal sealed partial class Adventure
{
    static string ItemSuffix(Item item)
    {
        if (item.Identified && LightSources.IsSource(item) && !Wonders.EternalLamp(item))
            return "  " + LightSources.Description(item);
        if (item.MaxReads > 0) return " " + Loc.T("ItemPage.Reads", item.ReadsLeft);
        return Journals.IsPage(item) && Journals.Count(item) is { Length: > 0 } count ? " " + count : "";
    }

    int ItemDefense(Item item)
    {
        if (item.Kind is not (Kind.Weapon or Kind.Armor) || item.Durability <= 0) return 0;
        int bonus = Gear.SkillBonus(item, "Status:DefenceValue");
        int defense = bonus + Stats.DefenseContribution(P, item);
        if (item.Kind == Kind.Armor && Gear.Slot(item) == WearSlot.Shield) defense += Society.EquipmentPower(item);
        return defense;
    }

    Actor PreviewWeapon(Item i) => Gear.Equipped(P).Contains(i) ? P : P.ProjectGear(Gear.PreferredSlot(P, i), i);

    static string ItemAttribute(Stat stat) => stat == Stat.Intelligence ? Loc.T("ItemPage.Intellect") : Stats.Label(stat);

    static string ResistanceLabel(string element) => Loc.T("ItemPage.Resistance", element == "cold" ?
        Loc.T("ItemPage.Cold") : Loc.Xml("Elements", element, "name", element));

    static IEnumerable<string> ResistanceLines(Item item, bool whole)
    {
        var effects = item.GearEffects.Where(f => f.Kind == AffixKind.Resist && f.Whole == whole);
        foreach (var group in effects.GroupBy(f => f.Target))
        {
            int total = group.Sum(f => f.Value);
            if (whole)
            {
                var line = EnchantDisplay.Total(item, AffixKind.Resist, group.Key, ResistanceLabel(group.Key), total);
                if (line.Length > 0) yield return line;
            }
            else if (total != 0) yield return $"{ResistanceLabel(group.Key)} {total:+0;-0}";
        }
    }

    static IEnumerable<string> EquipmentBonuses(Item item)
    {
        // Include the item-level attribute just once, together with its affixes.
        foreach (var stat in Stats.All)
        {
            int amount = Stats.Contribution(item, stat);
            var line = EnchantDisplay.Total(item, AffixKind.Skill, Stats.Keys[(int)stat], ItemAttribute(stat), amount);
            if (line.Length > 0) yield return line;
        }
        foreach (var kind in new[] { AffixKind.Bonus, AffixKind.Skill })
            foreach (var group in item.GearEffects.Where(f => f.Kind == kind && !EnchantDisplay.Flag(f)).GroupBy(f => f.Target))
            {
                if (kind == AffixKind.Skill && Stats.Keys.Contains(group.Key)) continue;
                int amount = group.Sum(f => f.Value);
                string label = kind == AffixKind.Skill ? Gear.SkillLabel(group.Key) : Gear.BonusLabel(group.Key);
                var line = EnchantDisplay.Total(item, kind, group.Key, label, amount);
                if (line.Length > 0) yield return line;
            }
        foreach (string line in ResistanceLines(item, whole: true)) yield return line;
    }

    string ItemOverview(Item i)
    {
        var lines = new List<string> { $"{Symbol(i)} {i.Label}{ItemSuffix(i)}" };
        if (i.Identified) lines.Add(Loc.T("ItemPage.Rank", Rarities[(int)i.Rarity], i.Level));
        lines.Add(Loc.T("ItemPage.Price", i.Kind == Kind.Gold ? i.Coins : i.Price, Inventory.Kg(Inventory.Mass(i))));
        if (Markets.Tag(i).Trim() is { Length: > 0 } mark) lines.Add(mark);
        if (i.Cursed) lines.Add(Loc.T("GearCurse.Hint"));
        if (i.Trap is { Found: true } trap) lines.Add(TrapInfo(trap));
        if (i.Identified)
        {
            if (i.Kind is Kind.Book or Kind.Scroll or Kind.Wand or Kind.Potion &&
                i.Effect is not ("Blank" or "venom" or "water") && Discipline.SummaryLine(i.Formula) is { Length: > 0 } summary)
                lines.Add(summary);
            if (i.Durability < 100) lines.Add(Loc.T("ItemPage.Condition", i.Durability));
            if (i.Kind == Kind.Weapon)
                lines.Add(Loc.T("ItemPage.DamageRoll", i.Durability > 0
                    ? PhysicalAttack.Preview(PreviewWeapon(i), i).Expression : "—"));
            if (i.Kind == Kind.Arrow) lines.Add(Loc.T("ItemPage.ArrowBonus", i.Power));
            int defense = ItemDefense(i);
            if (i is { Kind: Kind.Armor, Durability: > 0 })
            {
                int local = CombatValues.Armor(i);
                lines.Add(Loc.T("Combat.Armor", Loc.Label(SkillDefinitions.Action(Society.ArmorSkill(i)).Name), local, Society.ArmorEvasion(i) + Gear.SkillBonus(i, "Status:DodgeValue")));
            }
            if (defense != 0) lines.Add(Loc.T("Combat.Global", defense));
            if (i.Kind is Kind.Weapon or Kind.Armor && i.Durability > 0) lines.AddRange(EquipmentBonuses(i));
            if (i.Kind == Kind.Weapon && i.CoatHits > 0)
                lines.Add(Loc.T("ItemPage.CoatHits", i.CoatHits));
            if (i.Kind == Kind.Food && !PlantKnowledge.Hidden(i))
            {
                lines.Add(Loc.T("ItemPage.Hunger", Math.Min(i.Power, 100)));
                if (Nutrition.Preview(P, i).Trim() is { Length: > 0 } portion) lines.Add(portion);
            }
        }
        if ((i.Identified || i.Kind != Kind.Container) && Freshness.Description(i) is { Length: > 0 } freshness)
            lines.Add(freshness);
        lines.Add(Loc.T("ItemPage.Basic"));
        lines.Add(Loc.T("ItemPage.Type", ItemCategories.DisplayName(i)));
        if (i.Identified && TreeFurniture.Of(i) != null)
        {
            if (i.FurnitureReady > g.Turn) lines.Add(Loc.T("Crown.Wait", i.FurnitureReady - g.Turn));
            else if (i.FurnitureProduct != null) lines.Add(Loc.T("Crown.Complete", i.FurnitureProduct.Label));
        }
        if (i.Oiled) lines.Add(Loc.T("Dip.Oiled"));
        if (i.Identified && i.Waterproof) lines.Add(Loc.T("Dip.Waterproof"));
        if (i.Identified && i.Kind == Kind.Manual)
            lines.Add(Loc.T(P.LearnedArts.Contains(i.ArtId) ? "Manual.Known" : "Manual.Hint"));
        if (i.Identified && MaterialDefinitions.Of(i) is { } m)
        {
            bool vulnerable = i.Rarity != Rarity.Unique;
            bool fireproof = !vulnerable || !m.Burns;
            bool coldproof = !vulnerable || i.Waterproof ||
                i.Kind is not (Kind.Weapon or Kind.Armor or Kind.Container) &&
                (!m.WaterWeak || i.Kind is not (Kind.Potion or Kind.Scroll or Kind.Book));
            lines.Add(Loc.T("ItemPage.Material", Loc.Xml("Materials", m.Id, "name", m.Name)));
            if (fireproof || coldproof)
                lines.Add(Loc.T(fireproof && coldproof ? "ItemPage.BothProof" : fireproof ? "ItemPage.Fireproof" : "ItemPage.Coldproof"));
            if (vulnerable && m.Brittle) lines.Add(Loc.T("ItemPage.Fragile"));
            if (vulnerable && m.Corrodes) lines.Add(Loc.T("ItemPage.Corrodes"));
            if (m.Conductive) lines.Add(Loc.T("ItemPage.Conducts"));
            if (vulnerable && ItemDefinitions.Behavior(i) is Item_Expedition { Wear: > 0 } tool)
                lines.Add(Loc.T("Daily.Uses", (i.Durability + tool.Wear - 1) / tool.Wear + (i.Durability > 0 ? i.Enhancement : 0)));
        }
        if (i.Identified && i.Kind == Kind.Potion && i.WonderId.Length == 0)
            lines.AddRange(PotionOverview(i));
        if (!i.Identified || PlantKnowledge.Hidden(i)) lines.Add(Loc.T("ItemPage.Unknown"));
        return string.Join("\n", lines);
    }

    string ItemHistory(Item i)
    {
        // A relic's find site is not necessarily where it was created.
        bool dated = i.Year > 0 || i.Rarity == Rarity.Unique || i.Kind == Kind.Manual;
        string unknown = Loc.T("ItemPage.Missing");
        string where = i.WorkshopName;
        var source = i.Identified && i.Effect is not ("Blank" or "venom" or "water") && i.Formula is { Year: > 0 } f ? f : null;
        bool formulaOrigin = source != null && where.Length == 0 && i.Rarity != Rarity.Unique &&
            i.Kind is Kind.Potion or Kind.Scroll or Kind.Book;
        int year = formulaOrigin ? source!.Year : i.Year;
        if (formulaOrigin) where = g.Site(source!.SiteId)?.Name ?? unknown;
        var lines = new List<string>
        {
            Loc.T("ItemPage.Date", dated || formulaOrigin ? Society.HistoryDate(year) : unknown, where.Length == 0 ? unknown : where)
        };
        if (i.Identified)
        {
            bool intact = i.Effect is not ("Blank" or "venom" or "water") && !PlantKnowledge.Hidden(i);
            if (i.Kind != Kind.Manual)
                lines.Add(Loc.T("ItemPage.Recipe", intact && i.Recipe.Length > 0 ? i.Recipe : unknown));
            if (!formulaOrigin && source != null)
                lines.Add(Loc.T("ItemPage.Research", source.Name, Society.HistoryDate(source.Year), g.Site(source.SiteId)?.Name ?? unknown));
        }
        lines.Add(Loc.T("ItemPage.History"));
        int heading = lines.Count;
        if (i.Origin.Length > 0) lines.Add(i.Origin);
        if (i.Identified && i.WorkshopStory.Length > 0 && i.WorkshopStory != i.Origin) lines.Add(i.WorkshopStory);
        if (lines.Count == heading) lines.Add(unknown);
        return string.Join("\n", lines);
    }

    string ItemPages(Item i, bool carried = false)
    {
        List<string> pages = [ItemOverview(i)];
        if (!i.Identified)
        {
            if (i.MaxReads > 0) pages[0] += "\n" + ReadingNotes(i).Trim();
            if (Journals.Reference(i) is { Length: > 0 } entry && !PlantKnowledge.Hidden(i)) pages.Add(entry.Trim());
            if (carried && i.Origin.Length > 0) pages.Add(ItemHistory(i));
            return string.Join('\f', pages);
        }

        if (i.Kind == Kind.Manual && g.Arts.Find(a => a.Id == i.ArtId) is { } art)
            pages.Add(MartialArts.Describe(g, art, includeHistory: false));
        else pages.AddRange(ItemEffectPages(ItemEffects(i)));
        if (i.Year > 0 || i.Origin.Length > 0 || i.WorkshopStory.Length > 0 || i.Rarity == Rarity.Unique ||
            !PlantKnowledge.Hidden(i) && (i.Recipe.Length > 0 || i.Formula is { Year: > 0 }))
            pages.Add(ItemHistory(i));
        return string.Join('\f', pages);
    }

    // Each entry is a complete dose or action. Repeat its heading if the
    // column fills, even when the trigger continues on the following page.
    static IEnumerable<string> ItemEffectPages(IEnumerable<(string Heading, string Text)> sections)
    {
        string text = "", previous = "";
        foreach (var (heading, description) in sections)
        {
            if (string.IsNullOrWhiteSpace(description)) continue;
            string body = string.Join('\n', description.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            string title = heading switch
            {
                "Coated" or "Drink" or "Splash" => ArcText(heading),
                "" => "",
                _ when heading.StartsWith('#') => heading[1..],
                _ => Loc.T("ItemPage." + heading)
            };
            string titled = title.Length == 0 ? body : title + "\n" + body;
            string candidate = text.Length == 0 ? titled : text + "\n" + (title == previous ? body : titled);
            if (text.Length > 0 && Grid.Lines(candidate, DetailWidth).Count() > DetailHeight)
            {
                yield return text;
                candidate = titled;
            }
            text = candidate;
            previous = title;
        }
        if (text.Length > 0) yield return text;
    }
}
