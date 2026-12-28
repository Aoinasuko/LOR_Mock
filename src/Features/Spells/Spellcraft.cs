namespace Resanagia;

internal static class Spellcraft
{
    // Recipes and spell stock are sourced from spellbooks and elemental attacks.
    internal static IEnumerable<string> TraditionalSpells => ItemDefinitions.Spells
        .Where(id => id != Recall.Spell && !FixedFormulas.Has(id))
        .Concat(ElementData.Attacks.Values.Where(a => a.TraditionalSpell).Select(a => a.Name)).Distinct();

    public static bool Attack(string effect) => ElementData.Attacks.ContainsKey(effect);
    public static string Details(string effect, bool onHit = false)
    {
        if (effect == Recall.Spell) return Loc.T("Recall.Description");
        if (!ElementData.Attacks.TryGetValue(effect, out var skill)) return "";
        string text = onHit ? Loc.T("ItemPage.Impact", Loc.Label(skill.Element))
            : Loc.T("Text.Spellcraft.Details.01", Loc.Label(skill.Element));
        if (skill.Touch.Length > 0) text += Loc.T("Text.Spellcraft.Details.02") + string.Join("・", skill.Touch.Select(RuleDescription));
        if (skill.Cloud != "") text += Loc.T("Text.Spellcraft.Details.03", skill.Cloud, skill.Radius);
        if (skill.Inhale.Length > 0) text += Loc.T("Text.Spellcraft.Details.04") + string.Join("・", skill.Inhale.Select(RuleDescription));
        return text;
    }

    internal static string RuleDescription(EffectRule rule)
    {
        string result = rule.Op switch
        {
            EffectOp.Scorch => Loc.T("Text.Spellcraft.Describe.01"),
            EffectOp.Ignite => Loc.T("Text.Spellcraft.Describe.02"),
            EffectOp.BurnPaper => Loc.T("Text.Spellcraft.Describe.03"),
            EffectOp.Acid => Loc.T("Text.Spellcraft.Describe.04"),
            EffectOp.Venom => Loc.T("Text.Spellcraft.Describe.05", rule.Amount),
            EffectOp.Choke => Loc.T("Text.Spellcraft.Describe.06"),
            EffectOp.Soak => Loc.T("Text.Spellcraft.Describe.07"),
            EffectOp.Taint => Loc.T("Text.Spellcraft.Describe.08"),
            EffectOp.Frostbite => Loc.T("Text.Spellcraft.Describe.09"),
            EffectOp.Conduct => Loc.T("Text.Spellcraft.Describe.10"),
            EffectOp.Shatter => Loc.T("Text.Spellcraft.Describe.11"),
            EffectOp.Stun => Loc.T("Text.Spellcraft.Describe.12"),
            EffectOp.SlowPoison => Loc.T("Text.Spellcraft.Describe.13"),
            EffectOp.Nerve => Loc.T("Text.Spellcraft.Describe.14"),
            EffectOp.Dizzy => Loc.T("Text.Spellcraft.Describe.15"),
            EffectOp.Petrify => Loc.T("Text.Spellcraft.Describe.16"),
            EffectOp.HolyBurn => Loc.T("Text.Spellcraft.Describe.17"),
            EffectOp.Mutate => Loc.T("Text.Spellcraft.Describe.18"),
            EffectOp.Cut => Loc.T("Text.Spellcraft.Describe.19"),
            EffectOp.Drain => Loc.T("Text.Spellcraft.Describe.20", rule.Amount),
            EffectOp.Shared when rule.Effect is { } effect => Flora.Label(effect),
            _ => rule.Op.ToString()
        };
        if (rule.Threshold > 0) result += Loc.T("Text.Spellcraft.Describe.21", rule.Threshold);
        if (rule.Unguarded) result += Loc.T("Text.Spellcraft.Describe.22");
        if (rule.Chance < 100) result += $" {rule.Chance}%";
        return result;
    }

    public static Item Make(Game g, string skill, Kind kind, int rank) =>
        ItemDefinitions.Materialize(g, Inscribe(skill, kind, rank, g.Year, formula: Discipline.Spell(g, skill)));

    internal static Item Make(Game g, Formula spell, Kind kind, int rank) =>
        ItemDefinitions.Materialize(g, Inscribe(spell.Name, kind, rank, g.Year, formula: spell));

    internal static Item Inscribe(string skill, Kind kind, int rank, int year, int id = 0, Formula? formula = null)
    {
        formula ??= FixedFormulas.Template(skill);
        var defs = ItemDefinitions.All.Values.Where(d => d.Kind == kind).ToList();
        var def = defs.Find(d => d.Effect == skill);
        if (kind == Kind.Scroll)
        {
            if (formula != null) formula = Scrolls.Bind(formula);
            else if (def == null) throw new InvalidOperationException(Loc.T("Runtime.Spellcraft.Inscribe.02", skill));
        }
        def ??= defs.First(d => d.Effect == (kind == Kind.Scroll ? "heal" : "fireArrow"));
        var i = def.Create(id, def.Materials[0]);
        i.Effect = skill;
        i.Formula = formula;
        i.Power = rank;
        i.Price = EffectPrices.Base(kind, skill, formula, rank, def.Price) + (rank - 1) * 3;
        i.Rarity = Discipline.ScriptRarity(kind, formula);
        i.Year = year;
        string label = formula != null && !formula.Id.StartsWith("fixed-", StringComparison.Ordinal) ? formula.Name : Loc.Label(skill);
        i.Name = def.Effect == skill ? def.Name :
            formula?.ItemName(kind) ?? Loc.T("Magic.Written", label, ItemPrefixes.KindName(kind));
        i.Recipe = formula is not { Year: > 0 } ? Loc.T("Runtime.Spellcraft.Inscribe.03", label) : Loc.T("Runtime.Spellcraft.Inscribe.04", formula.Year, label);
        i.Appearance = Loc.Text("Runtime.Spellcraft.Inscribe.05");
        return i;
    }

    public static void AddStock(Game g, Actor mage, Random rng, int rareChance)
    {
        if (!ItemDefinitions.Spells.Any(mage.SpellRanks.ContainsKey))
        {
            foreach (var skill in ItemDefinitions.Spells.Where(s => !FixedFormulas.Has(s)).Concat(TraditionalSpells.Where(Attack).OrderBy(_ => rng.Next()).Take(2)))
            {
                if (!FixedFormulas.Stock(skill, Kind.Book)) continue;
                if (!mage.Skills.Contains(skill)) mage.Skills.Add(skill);
                mage.SpellRanks[skill] = rng.Next(1, 6);
            }
        }
        // Stock local editions without teaching a merchant every book on the shelf.
        var inventory = new Dictionary<string, int>(mage.SpellRanks);
        var school = new Random(unchecked(g.Seed + 7103 * mage.Id));
        var local = Discipline.Spells(g).OrderByDescending(Effect_Enhance.Targeted).ThenByDescending(f => f.SiteId == mage.SiteId)
            .ThenBy(f => f.SiteId == mage.SiteId ? -f.Year : school.Next()).Take(8);
        foreach (var f in local) inventory.TryAdd(f.Name, school.Next(1, 6));
        foreach (var (spell, rank) in inventory)
        {
            if (!Attack(spell) && Discipline.Spell(g, spell) == null) continue;
            if (FixedFormulas.Stock(spell, Kind.Book)) mage.Bag.Add(Make(g, spell, Kind.Book, rank));
            if (FixedFormulas.Stock(spell, Kind.Scroll) && Discipline.CanInscribe(g, spell, Kind.Scroll)) mage.Bag.Add(Make(g, spell, Kind.Scroll, rank));
        }
        if (rng.Next(100) < rareChance && Discipline.Spells(g).OrderByDescending(f => f.Year).Select(f => f.Name)
            .Concat(TraditionalSpells).Except(inventory.Keys).OrderBy(_ => rng.Next()).FirstOrDefault() is { } rare)
            mage.Bag.Add(Make(g, rare, Kind.Book, rng.Next(2, 6)));
    }

    public static bool Cast(Game g, Actor? target, string skill)
    {
        var p = g.Player;
        bool Fail(string message) { g.Log(message); return false; }
        if (Discipline.Spell(g, skill) is { } formula)
            return Arcana.Cast(g, p, target, formula);
        if (!p.Alive || p.Unconscious || !Attack(skill)) return false;
        if (!p.Skills.Contains(skill)) return Fail(Loc.T("Log.Spellcraft.Cast.01"));
        if (!SpellStock.Check(g, p, skill)) return false;
        if (!Mana.CanPay(g, p, Talents.Cost(p, skill))) return Fail(Loc.T("Log.Spellcraft.Cast.02"));
        if (target == null || target == p || !target.Alive || target.Distance(p) > 8 || !Sim.CanSee(g, target))
            return Fail(Loc.T("Log.Spellcraft.Cast.03"));
        if (ElementData.Attacks[skill].Gaze && !Sim.GazeHits(g, p, target)) return Fail(Loc.T("Aim.NoEyes"));
        int power = p.SpellRanks.GetValueOrDefault(skill, 1);
        int loss = Mana.Reserve(g, p, skill, Talents.Cost(p, skill));
        Sim.Provoke(g, target);
        int hit = SpellAmplification.Strength(p, skill, Talents.Power(p, power), false);
        if (Talents.AimSpell(g, p, skill))
        {
            CombatVisuals.Spell(g, p, target, skill);
            Sim.ElementHit(g, p, target, 1, Math.Max(1, hit), skill, skill, true);
        }
        return Mana.Complete(g, loss);
    }
}
