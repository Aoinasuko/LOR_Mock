namespace Resanagia;

// Keep the design's original name in Item.Name. Two recipes can have the same
// two leading effects without sharing knowledge, inventory slots or history.
internal static class ItemPrefixes
{
    internal static string Effect(Essence effect) => SharedEffects.Of(effect).ItemName;

    internal static string KindName(Kind kind) => kind is Kind.Book or Kind.Scroll or Kind.Potion
        ? Loc.T("Items.Formula." + kind) : Loc.T("Items.Kind." + kind);

    internal static string Label(Item item) => item.Cursed ? Loc.T("GearCurse.Label", Name(item)) : Name(item);

    static string Name(Item item)
    {
        if (item.PlantId != "" && item.FloraWorld is { } world && PlantKnowledge.Hidden(item) &&
            world.Plants.Find(p => p.Id == item.PlantId) is { ColorIndex: >= 0 } species)
        {
            string label = species.Display(world.Player);
            if (item.Kind == Kind.Seed) label = Loc.T("Plant.Seed", label);
            return item.Spoiled ? Loc.T("Freshness.RottenName", label) : label;
        }
        if (item.Kind == Kind.Gold) return Loc.T("Gold.Amount", item.Coins);
        if (item.Spoiled) return Loc.T("Freshness.RottenName", item.Identified ? IdentifiedName(item) : KindName(item.Kind));
        if (item.Identified) return IdentifiedName(item);

        // Neither a remembered recipe nor a previously seen copy appraises this one.
        string type = item.Kind switch
        {
            Kind.Weapon or Kind.Armor when ItemDefinitions.All.TryGetValue(item.BaseId, out var def) => def.Label,
            Kind.Food when Cooking.Food(item)?.Type == "Bread" => Loc.T("Items.Bread"),
            _ => KindName(item.Kind)
        };
        return Loc.T("Items.Unidentified", type);
    }

    static string IdentifiedName(Item item)
    {
        if (PotionMixing.Failed(item)) return Loc.T("Mix.Spoiled");
        var def = ItemDefinitions.All.GetValueOrDefault(item.BaseId);
        string Original() => def != null && item.Name == def.Name ? def.Label : Loc.Label(item.Name);

        if (item.Egg is { } egg)
            return Loc.T("Egg.Fertile", Original(), Loc.Label(egg.Species));
        if (item.Kind == Kind.Food && Cooking.Food(item)?.Type == "Egg") return Loc.T("Egg.Infertile", Original());
        if (item.Kind == Kind.Manual && item.ArtId != 0)
            return Loc.T("Manual.Title", def?.Label ?? KindName(item.Kind), item.Name);
        if (item.Kind == Kind.Potion && item.Effect is "water" or "venom")
            return Loc.T(item.Effect == "water" ? "Water.Plain" : "Water.Tainted");
        if (item.Kind is Kind.Book or Kind.Scroll or Kind.Wand or Kind.Potion &&
            def is { Effect.Length: > 0 } && def.Effect == item.Effect && !Wonders.IsArtifact(item) &&
            (item.Formula == null || item.Formula.Id.StartsWith("fixed-", StringComparison.Ordinal)))
            return def.Label;
        if (item.Formula is { Spell: true } spell && item.Kind is Kind.Scroll or Kind.Book or Kind.Wand && !Wonders.IsArtifact(item))
            return Loc.T("Magic.Written", Loc.Label(spell.Name), KindName(item.Kind));
        if (item.Formula is { Spell: false } potion && item.Kind == Kind.Potion && potion.Id.StartsWith("potion-"))
            return potion.Name;
        if (item.Rarity >= Rarity.Legendary || item.Effect == "Blank") return Original();
        switch (item.Kind)
        {
            case Kind.Weapon or Kind.Armor:
                string basis = def != null && MaterialDefinitions.Of(item) is { } m ? def.FullName(m, 2) : Original();
                return Compose(basis, Gear.Prefixes(item));
            case Kind.Potion or Kind.Book or Kind.Scroll or Kind.Wand:
                if (item.Formula == null && item.Effect.Length == 0) return Original();
                return Compose(KindName(item.Kind), Magic(item, item.Effect));
            case Kind.Arrow when item.Coating.Length > 0:
                var material = Loc.Xml("Materials", item.MaterialId, "name", item.Material);
                return Compose(Loc.T("Items.ArrowBundle", material, item.ArrowCount), Magic(item, item.Coating));
            case Kind.Food when !PlantKnowledge.Hidden(item) && Cooking.Food(item) is { } food && (food.Poison > 0 || food.Doses is { Length: > 0 }):
                return Compose(food.Type == "Bread" ? Loc.T("Items.Bread") : Original(), Food(food));
            default:
                return Original();
        }
    }

    static string Compose(string basis, IEnumerable<string> candidates)
    {
        using var names = candidates.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.Ordinal).GetEnumerator();
        if (!names.MoveNext()) return basis;
        string first = names.Current;
        return names.MoveNext() ? Loc.T("Items.TwoEffects", first, names.Current, basis)
            : Loc.T("Items.OneEffect", first, basis);
    }

    static IEnumerable<string> Food(Portion food)
    {
        if (food.Poison > 0) yield return Effect(Essence.Poison);
        if (food.Doses == null) yield break;
        foreach (var dose in food.Doses) yield return Effect(dose.Effect);
    }

    static IEnumerable<string> Magic(Item item, string skill)
    {
        if (item.Formula is { } formula)
        {
            foreach (var dose in formula.Effects)
                if (dose.Chance > 0) yield return Effect(dose.Effect);
            yield break;
        }

        if (SharedEffects.Skill(skill, out var shared) || SharedEffects.TryResolve(skill, out shared))
        {
            yield return Effect(shared);
            yield break;
        }

        // Elemental scrolls and coated arrows can carry an attack instead of a formula.
        bool found = false;
        foreach (var id in SharedEffects.AttackEffects(skill))
        {
            found = true;
            yield return Effect(id);
        }
        if (found) yield break;

        yield return skill switch
        {
            "fireArrow" => Loc.T("Items.FireArrow"),
            "fireOil" => Loc.T("Items.FireOil"),
            "stormOil" => Loc.T("Items.StormOil"),
            _ => SharedEffects.Traditional(skill) is { } id ? Effect(id) : Loc.Label(skill)
        };
    }
}
