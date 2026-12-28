using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    sealed record SpellAim(Formula Formula, Item? Item, Action Cancel);
    SpellAim aiming = null!;
    Arcana.Aim trace = null!;

    void AimPotion(Item vial, int index) => AimSpell(Society.Missile(g, vial), vial, () => ItemMenu(vial, index));

    void AimSpell(Formula f, Item? item, Action cancel)
    {
        if (f.Spell && Effect_Enhance.Targeted(f))
        {
            Infuse(f, item, cancel);
            return;
        }
        targetChoices = null;
        aiming = new(f, item, cancel);
        page = Page.Aim;
        var first = Arcana.Nearest(g, f) ?? P;
        (lookX, lookY) = (first.X, first.Y);
        trace = Arcana.Trace(g, P, f, lookX, lookY);
    }

    void AppraiseSpell(Formula f, Item? item, Action cancel, bool concealed = false)
    {
        string header = concealed ? Loc.T("UI.Commands.ChooseSpell.04") : Loc.Label(f.Name);
        var choices = Appraisable().Where(i => i != item).Select(i =>
            CarriedItem(i, () => Act(() => item?.Kind == Kind.Scroll ? Society.Use(g, item, i)
                : Arcana.CastAt(g, P, f, P.X, P.Y, item, appraisal: i))));
        Open(header, choices.DefaultIfEmpty(new Row(Loc.T("UI.Commands.ChooseSpell.07"), "", cancel, Dim)), cancel);
    }

    void AimKey(Keys k, bool shift)
    {
        if (targetChoices != null) { TargetKey(k, shift); return; }
        var (f, item, cancel) = aiming;
        if (k == Keys.Escape) { cancel(); return; }
        if (k is Keys.Enter or Keys.Space)
        {
            if (trace.Error.Length != 0) return;
            bool concealed = item == null ? SpellKnowledge.Unknown(P, f.Name) : !item.Identified;
            void Back() => page = Page.Aim;
            void Perform()
            {
                if (f.Spell && trace.Targets.Contains(P) && f.Effects.Any(d => d.Effect == Essence.Identify))
                {
                    AppraiseSpell(f, item, Back, concealed);
                }
                else if (f.Spell && f.Form == Shape.Touch && trace.Targets.FirstOrDefault() is { } patient && Arcana.CanDirect(P, patient))
                    SelectPart(patient, slot => Act(() => Arcana.CastAt(g, P, f, lookX, lookY, item, slot)), Back);
                else Act(() => f.Spell ? Arcana.CastAt(g, P, f, lookX, lookY, item) : Society.Hurl(g, item!, lookX, lookY));
            }
            var risk = new AttackRisk(g);
            int bonus = EffectRisk.Bonus(P, f, item);
            var preview = SpellAmplification.ForCast(P, f, bonus, item);
            foreach (var target in trace.Targets)
            {
                if (f.Offensive || item != null && !f.Spell && item.Kind != Kind.Potion) risk.Direct(target);
                risk.Dose(target, preview, Arcana.Ground(f) ? Encounter.Drift : Encounter.Spell, bonus);
            }
            string title = !f.Spell ? item!.Label + Loc.T("UI.ArcaneAim.AimKey.03") :
                concealed ? (item?.Label ?? SpellKnowledge.Label(P, f.Name)) + Loc.T("UI.ArcaneAim.AimKey.01") :
                Loc.Label(f.Name) + Loc.T("UI.ArcaneAim.AimKey.02");
            risk.Resolve(this, title, Perform, Back, !f.Spell && f.Effects.Any(d => Discipline.Harmful(d.Effect)), concealed);
            return;
        }

        if (Arcana.Centered(f)) return;
        if (k == Keys.Tab)
        {
            var choices = Visible(f.Range).Where(a => f.Offensive || f.Effects.Any(d => d.Effect == Essence.Identify) || Arcana.CanDirect(P, a) || !f.Spell)
                .Concat(TrainingTarget.Accepts(f) ? TrainingTarget.InRange(g, f.Range).Where(a => Sim.CanSee(g, a)) : [])
                .OrderByDescending(a => a.Hostile == f.Offensive).Append(P).ToList();
            int current = choices.FindIndex(a => a.X == lookX && a.Y == lookY);
            var next = choices[Cycle(current + (shift ? -1 : 1), choices.Count)];
            (lookX, lookY) = (next.X, next.Y);
        }
        else if (k == Keys.Home) (lookX, lookY) = (P.X, P.Y);
        else
        {
            var (dx, dy) = Direction(k);
            lookX = ClampX(Math.Clamp(lookX + dx * (shift ? 5 : 1), P.X - f.Range, P.X + f.Range));
            lookY = ClampY(Math.Clamp(lookY + dy * (shift ? 5 : 1), P.Y - f.Range, P.Y + f.Range));
        }
        trace = Arcana.Trace(g, P, f, lookX, lookY);
    }

    void DrawAim(Grid c)
    {
        if (targetChoices != null) { DrawTarget(c); return; }
        var (f, item, _) = aiming;
        bool concealed = item == null ? SpellKnowledge.Unknown(P, f.Name) : !item.Identified;
        string mode = !f.Spell ? Loc.T("Throw.Action") :
            item != null && Wonders.InfiniteWand(item) ? Loc.T("Eternal.Aiming") :
            item?.Kind == Kind.Wand ? Loc.T("UI.ArcaneAim.DrawAim.02", item.Charges, item.MaxCharges) :
            Loc.T("UI.ArcaneAim.DrawAim.04", CastPrice(Faiths.Cost(P, f.Cost)));
        string action = concealed ? Loc.T("UI.ArcaneAim.DrawAim.05") : !f.Spell ? Loc.T("UI.ArcaneAim.DrawAim.06") : f.Form == Shape.Trap ? Loc.T("UI.ArcaneAim.DrawAim.07") : Loc.T("UI.ArcaneAim.DrawAim.08");
        int color = trace.Error.Length != 0 ? Coral : Aqua;
        c.Print(103, 20, Grid.Cut(concealed ? mode : $"{mode}   /   {SpellShapes.Title(f.Form)}", 30), Gold);
        c.Print(103, 21, Grid.Cut(!f.Spell ? item!.Label : concealed ? item?.Label ?? SpellKnowledge.Label(P, f.Name) : Loc.Label(f.Name), 30), White);
        if (item == null && f.Spell) c.Print(103, 22, Loc.T("UI.ArcaneAim.DrawAim.09") + StockLabel(f.Name), Sky);
        c.Print(103, 23, Loc.T("UI.ArcaneAim.DrawAim.10", P.Distance(lookX, lookY), f.Range, f.Radius), Paper);
        if (trace.Error.Length != 0) c.Paragraph(103, 24, 30, trace.Error, Coral, 3);
        else
        {
            var seen = trace.Targets.Where(a => Sim.CanSee(g, a)).ToArray();
            c.Print(103, 24, Loc.T("UI.ArcaneAim.DrawAim.14", seen.Length), Aqua);
            int y = 25;
            foreach (var a in seen.Take(5))
            {
                string who = a == P ? Loc.T("UI.ArcaneAim.DrawAim.15") : (a.Companion ? Loc.T("UI.ArcaneAim.DrawAim.16") : "") + TargetName(a);
                c.Print(103, y++, Grid.Cut(who, 30), a.Hostile ? Coral : Paper);
            }
        }
        string move = Arcana.Centered(f) ? "" : Loc.T("UI.ArcaneAim.DrawAim.17");
        c.Print(2, 43, Loc.T("UI.ArcaneAim.DrawAim.18", move, action), color);
        if (concealed)
        {
            if (f.Spell) c.Print(3, 35, Loc.T("UI.ArcaneAim.DrawAim.19"), Gold);
            return;
        }
        int line = 35;
        int power = EffectRisk.Bonus(P, f, item);
        var preview = SpellAmplification.ForCast(P, f, power, item);
        if (f.Spell)
        {
            preview = Arcana.Impact(preview, power, 0);
            power = 0;
        }
        string chance = item == null && f.Spell ? ArcText("CastRate", Talents.SpellChance(P, Talents.Difficulty(f))) + "    " :
            item?.Kind == Kind.Wand && Arcana.Aimed(f) ? Loc.T("UI.ArcaneAim.DrawAim.21", Wands.Accuracy(P, f)) : "";
        string linger = f.Duration > 0 ? Loc.T("UI.ArcaneAim.DrawAim.22", f.Duration) : "";
        if (chance.Length + linger.Length > 0) c.Print(3, line++, chance + linger, Paper);
        foreach (var dose in preview.Effects.OrderBy(d => d.When == Trigger.Stay).Take(5))
        {
            string when = dose.When == Trigger.Stay ? ArcText("Delay", SpellShapes.Delay(f)) :
                f.Spell ? SpellTiming(f) : ArcText("Splash");
            string follow = dose.OnHit == null ? "" : "   " + HitSpells.Describe(dose with { Power = dose.Power + power }).Replace('\n', ' ');
            c.Print(3, line++, Grid.Cut(when + Exposure.Description(dose, power), Math.Max(0, 128 - Grid.Width(follow))) + Grid.Cut(follow, 128),
                Discipline.Harmful(dose.Effect) ? Coral : Moss);
        }
        if (f.Effects.Any(d => d.Effect == Essence.Blast))
            c.Print(3, line++, Loc.T("UI.ArcaneAim.DrawAim.24"), Coral);
        if (f.Effects.Any(d => d.When == Trigger.Stay))
            c.Print(3, line, ArcText("Reenter"), Gold);
    }
}
