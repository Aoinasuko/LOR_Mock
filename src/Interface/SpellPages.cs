namespace Resanagia;

internal sealed partial class Adventure
{
    // The same layout is used for both XML spells and discoveries. Keep casts,
    // reading previews and raw research values distinct when computing power.
    static string ArcText(string key, params object[] args) => Loc.T("ArcPage." + key, args);
    static string ArcLines(params string[] lines) => string.Join('\n', lines.Select(l => l.Trim()).Where(l => l.Length > 0));
    static string[] SpellPageNames() => [Ui("Overview"), Ui("Effects"), ArcText("Practice"), Ui("Origin")];
    static string SpellShape(string shape) => ArcText("Shape", shape);
    static string StepsText(int distance) => ArcText("Steps", distance);
    static string ScopeText(string range, string radius, int duration) =>
        ArcText("Scope", range, radius, duration > 0 ? ArcText("Turns", duration) : ArcText("Instant"));

    sealed record SpellView(string Shape, string Scope, string Target, string Traits, string Effects)
    {
        public string Overview(string resources, string warning = "") => ArcLines(SpellShape(Shape), resources, Scope, warning,
            ArcText("Target"), Target, Traits.Length == 0 ? "" : ArcText("Traits"), Traits);
    }

    string SpellWarning(string name, int cost)
    {
        if (!P.Skills.Contains(name)) return "";
        bool empty = SpellStock.Remaining(P, name) == 0;
        string alert = P.Silenced > 0 || !empty && P.Mp < cost ? CastWarning(cost) : "";
        return ArcLines(empty ? Loc.T("UI.SpellStocks.StockNotes.02") : "", alert);
    }

    string SpellSummary(string name, int? bookRank = null)
    {
        if (bookRank == null && SpellKnowledge.Unknown(P, name))
        {
            int hiddenCost = Talents.Cost(P, name);
            return ArcLines(ArcText("Cost", hiddenCost, StockLabel(name)), SpellWarning(name, hiddenCost), ArcText("Unknown"));
        }

        var f = Discipline.Spell(g, name);
        var skill = f == null ? SkillDefinitions.Spell(name) : Arcana.Skill(f);
        int rank = bookRank ?? P.SpellRanks.GetValueOrDefault(name, 1);
        int modifier = Talents.SpellBonus(P, skill);
        int strength = Math.Max(1, rank + modifier);
        var view = f == null
            ? StandardSpell(name, SpellAmplification.Strength(P, name, strength, false))
            : FormulaView(SpellAmplification.ForCast(P, f, strength, null), strength,
                Arcana.Aimed(f) ? Talents.SpellChance(P, skill) : null);

        if (bookRank != null) return ArcLines(view.Overview(""), view.Effects);
        int cost = f == null ? Talents.Cost(P, name) : Faiths.Cost(P, f.Cost);
        string resources = P.Skills.Contains(name) ? ArcText("Cost", cost, StockLabel(name)) : Loc.T("UI.Progression.Abilities.05");
        string overview = view.Overview(resources, SpellWarning(name, cost));
        int rate = name is "identify" or Recall.Spell ? 0 : SpellAmplification.Rate(P);
        string practice = ArcLines(
            $"Lv {skill.Level(P)}    {skill.Progress(P)}", skill.Describe(P),
            name is "identify" or Recall.Spell ? "" :
                Loc.T(f == null ? "UI.Progression.SpellSummary.12" : "UI.Progression.SpellSummary.04", rank, Signed(modifier), strength),
            rate == 0 ? "" : $"{Loc.T("Gear.CastAmplification")} {Signed(rate)}%");
        string pages = string.Join('\f', overview, view.Effects, practice);
        return f is { Year: > 0 } ? pages + "\f" + ResearchHistory(f) : pages;
    }

    string ScrollPreview(Item item)
    {
        int power = Talents.Power(P, item.Effect, item.EffectivePower);
        int amount = SpellAmplification.Strength(P, item.Effect, power, true);
        string details = item.Effect switch
        {
            "heal" => ArcText("ScrollHeal", amount * 2, amount),
            Recall.Spell => Loc.T("Recall.Description"),
            _ => StandardSpell(item.Effect, amount).Effects
        };
        return ArcLines(SpellShape(ArcText("Shape." + Shape.Self)), details);
    }

    SpellView StandardSpell(string name, int amount)
    {
        string zero = StepsText(0), dash = "―";
        string self = ArcText("Self"), item = ArcText("Item"), instant = ScopeText(dash, dash, 0);
        string cast = ArcText("OnCast");
        return name switch
        {
            "heal" => new(ArcText("Care"), ScopeText(zero, zero, 0), ArcText("HealTarget"),
                ArcText("HealTraits"), ArcText("HealEffects", 2 * amount, amount, 3 * amount)),
            "ward" => new(self, ScopeText(zero, zero, amount), ArcText("WardTarget"),
                ArcText("WardTraits"), ArcText("WardEffects")),
            "light" => new(ArcText("Shape.Self"), ScopeText(zero, StepsText(12), amount),
                ArcText("LightTarget"), ArcText("LightTraits"),
                ArcText("LightEffects", amount)),
            "identify" => new(item, instant, ArcText("IdentifyTarget"), ArcText("IdentifyTraits"),
                ArcLines(cast, Loc.T("UI.Commands.Spells.02"))),
            Wands.ChargeSpell => new(item, instant, ArcText("ChargeTarget"), ArcText("ChargeTraits"),
                ArcLines(cast, Loc.T("UI.Progression.SpellSummary.09", amount))),
            Recall.Spell => new(ArcText("Destination"), ScopeText(ArcText("Visited"), ArcText("PartyRange", 5), 0),
                ArcText("RecallTarget", 5), ArcText("RecallTraits", Recall.Turns), ArcText("RecallEffects", Recall.Turns)),
            _ => AttackSpell(name, amount)
        };
    }

    SpellView AttackSpell(string name, int amount)
    {
        string id = name == "fireArrow" ? "fire" : name;
        string hit = ArcText("Attack", Talents.SpellChance(P, name), amount);
        var lines = new List<string> { ArcText("OnHit") };
        if (ElementData.Attacks.TryGetValue(id, out var data))
        {
            lines.Add(ArcText("Element", Loc.Label(data.Element), amount));
            lines.AddRange(data.Touch.Select(Spellcraft.RuleDescription));
            if (data.Cloud.Length > 0)
            {
                lines.Add(ArcText("AfterHit"));
                lines.Add(ArcText("Cloud", Loc.Label(data.Cloud), data.Radius, data.Turns));
                if (data.Inhale.Length > 0)
                {
                    lines.Add(ArcText("Inhale", Loc.Label(data.Cloud)));
                    lines.AddRange(data.Inhale.Select(Spellcraft.RuleDescription));
                }
            }
        }
        else lines.Add(ArcText("Element", Loc.Label(name), amount));
        return new(ArcText("Single"), ScopeText(StepsText(8), StepsText(0), 0), ArcText("OneVisible"),
            ArcLines(name == "fireArrow" ? ArcText("FlameTraits") : "", hit), string.Join('\n', lines));
    }

    static SpellView FormulaView(Formula f, int bonus, int? hit = null)
    {
        bool item = Effect_Enhance.Targeted(f);
        string shape = item ? ArcText("Item") : ArcText("Shape." + f.Form);
        string range = item ? "―" : StepsText(Arcana.Centered(f) ? 0 : f.Range);
        string target = item ? ArcText("EnhanceTarget") : Arcana.AimHint(f);
        string traits = ArcLines(Loc.Label(f.Effects[0].Element.Length == 0 ? SharedEffects.Of(f.Effects[0].Effect).Element : f.Effects[0].Element),
            hit is int chance ? ArcText("HitRate", chance) : "",
            f.Effects.Any(d => d.Effect == Essence.Blast) ? Loc.T("Text.Arcana.Summary.04") : "");
        return new(shape, ScopeText(range, item ? "―" : StepsText(f.Radius), f.Duration), target, traits, FormulaEffects(f, bonus));
    }

    static string SpellTiming(Formula f) => f.Form switch
    {
        Shape.Trap => ArcText("OnTrap"),
        Shape.Mist => ArcText("OnMist"),
        Shape.Sigil or Shape.Spore => ArcText("OnField"),
        Shape.Projectile or Shape.Gaze => ArcText("OnHit"),
        Shape.Beam => ArcText("OnRay"),
        Shape.Touch => ArcText("OnContact"),
        _ => ArcText("OnCast")
    };

    static string FormulaEffects(Formula f, int bonus)
    {
        var parts = new List<string>();
        if (f.Spell)
        {
            f = Arcana.Impact(f, bonus, 0);
            bonus = 0;
        }
        if (f.Form == Shape.Trap) parts.Add(ArcText("OnSet"));
        string heading = SpellTiming(f);
        if (f.Effects.Any(d => d.When != Trigger.Stay))
        {
            parts.Add(heading);
            foreach (var d in f.Effects.Where(d => d.When != Trigger.Stay))
                parts.Add(ReactionText(d, bonus));
        }
        if (f.Duration >= SpellShapes.Delay(f) && f.Effects.Any(d => d.When == Trigger.Stay))
        {
            parts.Add(ArcText(f.Form == Shape.Mist ? "MistDelay" : "Delay", SpellShapes.Delay(f)));
            foreach (var d in f.Effects.Where(d => d.When == Trigger.Stay))
                parts.Add(ReactionText(d, bonus));
            parts.Add(ArcText("Reenter"));
        }
        foreach (var d in f.Effects)
            if (d.Effect != Essence.Tick && d.OnHit != null && (d.When != Trigger.Stay || f.Duration >= SpellShapes.Delay(f)))
                parts.Add(HitSpells.Describe(d));
        return string.Join('\n', parts);
    }

    static string ReactionText(Dose d, int bonus = 0, Encounter encounter = Encounter.Spell)
    {
        int power = Math.Clamp(d.Power + bonus, 1, 35);
        var effect = SharedEffects.Of(d.Effect);
        // Flora.Amount already includes the text for extended effects.
        string result = d.Effect >= Essence.Air
            ? Loc.T("ItemPage.Power", power, Loc.Xml("EffectDef", SharedEffects.Key(d.Effect), "name", Loc.Label(effect.Name)))
            : Flora.Amount(d.Effect, power);
        string description = d.Effect != Essence.Heal ? Loc.Label(effect.Description) :
            encounter == Encounter.Swallow ? Loc.T("Potion.InternalHeal", 2 * power, power) :
            Exposure.LocalHealing(d, encounter) ? Loc.T("ItemPage.ContactHealing", power, 2 * power) :
            Loc.T("ItemPage.Healing", 2 * power, power);
        if (d.Effect == Essence.Tick && (d.OnHit != null || d.Seed != 0))
        {
            var hit = HitSpells.Delay(power, d.Seed, d.OnHit) with { Power = power };
            description = HitSpells.Describe(d.Effect, hit);
        }
        return ArcLines(Exposure.DeliveryText(d, result), description);
    }
}
