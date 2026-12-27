namespace Resanagia;

internal static partial class MartialArts
{
    internal static Item? MeleeWeapon(Actor actor)
    {
        foreach (var slot in new[] { WearSlot.MainHand, WearSlot.OffHand })
            if (Gear.At(actor, slot) is { Durability: > 0, Kind: Kind.Weapon } weapon &&
                !Gear.Bow(weapon) && Hands.CanHold(actor, slot, weapon)) return weapon;
        return null;
    }

    internal static bool ReadyGear(Actor actor, MartialArt art) =>
        art.Equipment == "natural" || EquipmentFor(actor, art) != null;

    internal static Item? EquipmentFor(Actor actor, MartialArt art)
    {
        bool Fits(WearSlot slot, Item? item) => item is { Durability: > 0 } && item.Level >= art.Level &&
            Hands.CanHold(actor, slot, item);
        if (art.Equipment == "weapon") return MeleeWeapon(actor);
        if (art.Equipment is "head" or "shield")
        {
            var slot = art.Equipment == "head" ? WearSlot.Head : WearSlot.Shield;
            var armor = Gear.At(actor, slot);
            return Fits(slot, armor) ? armor : null;
        }
        foreach (var hand in new[] { WearSlot.MainHand, WearSlot.OffHand })
            if (Gear.At(actor, hand) is { Kind: Kind.Weapon } weapon && weapon.BaseId == art.Equipment && Fits(hand, weapon))
                return weapon;
        return null;
    }

    internal static string Condition(Game g, MartialArt art)
    {
        var p = g.Player;
        if (!art.HasManual || !p.LearnedArts.Contains(art.Id) || !g.Arts.Contains(art)) return Loc.T("ArtsUI.Unknown");
        if (!p.Alive || Sim.Immobilized(p) || p.Sleep > 0) return Loc.T("ArtsUI.Inactive");
        int turns = Remaining(g, art);
        if (turns > 0) return Loc.T("ArtsUI.Ready", turns);
        return EquipmentFor(p, art) == null ? Loc.T("ArtsUI.Missing", Requirement(art)) : "";
    }

    internal static bool Guarding(Actor a) => a.GuardTurns > 0 && Hands.Left(a) &&
        Gear.At(a, WearSlot.Shield) is { Durability: > 0 } shield && shield.Id == a.GuardShieldId;

    internal static AttackMethod Method(MartialArt art, Item? weapon)
    {
        if (art.Form == ArtForm.Breath) return AttackMethods.Definition("exhale").Move;
        if (art.Form == ArtForm.Bash) return AttackMethods.Definition("shieldBash").Move;
        return AttackMethods.ForWeapon(weapon!)[0];
    }

    internal static void OnHit(Game g, Actor attacker, Actor target, int part, MartialArt art)
    {
        if (art.OnHit != "" && Sim.Applies(g, art.Chance, 0))
        {
            if (SharedEffects.Skill(art.OnHit, out var effect))
                Flora.Apply(g, target, effect, art.Strength, attacker, seed: SharedEffects.Seed(g, art.OnHit, art.Id), contactSlot: part);
            else Sim.ElementHit(g, attacker, target, part, art.Strength, art.OnHit, art.Name);
        }
        if (art.Form == ArtForm.Bash && target.Alive && attacker.Alive)
            Flora.Apply(g, target, Essence.Shove, 1, attacker);
    }

    internal sealed record Aim(string Error, Actor[] Targets, (int X, int Y)[] Cells, Actor? Selected = null);

    // Confirmation and execution use the same footprint. Neither preview nor cancellation rolls dice.
    internal static Aim Plan(Game g, MartialArt art, Actor? target)
    {
        if (Condition(g, art) is { Length: > 0 } reason) return new(reason, [], []);
        return AimAt(g, g.Player, art, target);
    }

    static Aim AimAt(Game g, Actor p, MartialArt art, Actor? target)
    {
        if (art.Form is ArtForm.Guard or ArtForm.Self) return new("", [], []);
        Aim Empty() => new(Loc.T("ArtsUI.None"), [], []);
        bool Visible(Actor t) => p == g.Player ? Sim.CanSee(g, t) :
            !Perception.Hidden(p, t) && Sim.Clear(g, p.X, p.Y, t.X, t.Y, p.Z);
        bool Open(int x, int y) => g.Inside(x, y, p.Z) && !g.At(x, y, p.Z).Opaque;
        List<(int X, int Y)> cells = [];
        if (art.Form != ArtForm.Sweep)
        {
            if (target == null || !target.Alive || target.Z != p.Z || target != g.Player && !g.Actors.Contains(target) ||
                p.Distance(target) < 1 || p.Distance(target) > art.Range || !Visible(target)) return Empty();
            if (art.Form == ArtForm.Gaze)
                return Sim.GazeHits(g, p, target) ? new("", [target], [(target.X, target.Y)], target) : Empty();
        }
        if (art.Form == ArtForm.Breath) cells.AddRange(SpellShapes.Breath(g, p, target!.X, target.Y));
        else if (art.Form == ArtForm.Sweep)
        {
            for (int y = -art.Range; y <= art.Range; ++y)
            for (int x = -art.Range; x <= art.Range; ++x)
            {
                if (x == 0 && y == 0) continue;
                if (Open(p.X + x, p.Y + y) && Sim.Clear(g, p.X, p.Y, p.X + x, p.Y + y, p.Z))
                    cells.Add((p.X + x, p.Y + y));
            }
        }
        else if (art.Form == ArtForm.Mist)
        {
            for (int y = target!.Y - 2; y <= target.Y + 2; y++)
            for (int x = target.X - 2; x <= target.X + 2; x++)
                if (Open(x, y) && Sim.Clear(g, target.X, target.Y, x, y, p.Z)) cells.Add((x, y));
        }
        else if (Open(target!.X, target.Y)) cells.Add((target.X, target.Y));
        var footprint = cells.ToHashSet();
        var victims = g.Actors.Append(g.Player).Where(a => a.Alive && a != p && a.Z == p.Z && footprint.Contains((a.X, a.Y)))
            .OrderBy(p.Distance).ToArray();
        if (!victims.Any(Visible)) return Empty();
        return new("", victims, cells.ToArray(), target);
    }

    internal static bool Use(Game g, MartialArt art, Actor? target = null)
    {
        var aim = Plan(g, art, target);
        if (aim.Error != "") { g.Log(aim.Error); return false; }
        return Execute(g, g.Player, art, aim);
    }

    internal static bool TryNpcArt(Game g, Actor a, Actor foe)
    {
        if (a.LearnedArts.Count == 0 || a == g.Player || !a.Alive || a.Sleep > 0 || Sim.Immobilized(a) ||
            !foe.Alive || a.Z != foe.Z || Perception.Hidden(a, foe) || !Sim.Clear(g, a.X, a.Y, foe.X, foe.Y, a.Z))
            return false;
        int distance = a.Distance(foe);
        foreach (int id in a.LearnedArts)
        {
            if (a.ArtReadyAt.GetValueOrDefault(id) > g.Turn) continue;
            var art = g.Arts.Find(t => t.Id == id);
            if (art == null || art.Year > g.Year || !ReadyGear(a, art)) continue;
            bool guard = art.Form is ArtForm.Guard or ArtForm.Self;
            if (art.Form == ArtForm.Mist && (a.Wits >= Intellect.Human || a.Companion) && distance <= 2) continue;
            if (guard ? Guarding(a) || distance > 3 : distance > art.Range) continue;
            var aim = AimAt(g, a, art, foe);
            if (aim.Error != "" || !guard && !aim.Targets.Contains(foe) ||
                EnemySkills.Unsafe(g, a, foe, aim.Targets)) continue;
            return Execute(g, a, art, aim);
        }
        return false;
    }

    static Dose NaturalDose(Game g, MartialArt art)
    {
        bool shared = SharedEffects.Skill(art.OnHit, out var effect);
        int seed = SharedEffects.Seed(g, art.OnHit, art.Id);
        string element = shared ? SharedEffects.Of(effect).Element : ElementData.Attacks[art.OnHit].Element;
        var op = shared ? effect : Essence.Damage;
        return new Dose(op, art.Strength, art.Chance, art.Form == ArtForm.Mist ? Delivery.Mist : Delivery.Direct)
        {
            Element = element, Seed = seed, Wound = op == Essence.Damage ? WoundDefinitions.ForElement(element, seed) : ""
        };
    }

    static bool Execute(Game g, Actor p, MartialArt art, Aim aim)
    {
        var gear = EquipmentFor(p, art);
        p.ArtReadyAt[art.Id] = g.Turn + art.Cooldown;
        if (p == g.Player) g.Log(Loc.T(art.Form == ArtForm.Guard ? "ArtsUI.Brace" : "ArtsUI.Invoke", art.Name));
        else if (Sim.Witnessed(g, p, aim.Targets.FirstOrDefault() ?? p))
            g.Log(Loc.T("Log.SimCombat.Skill.01", p.DisplayName(g), art.Name),
                aim.Targets.Contains(g.Player) ? LogTone.Danger : LogTone.Normal);
        if (art.Ability != null)
        {
            EnemySkills.Cast(g, p, aim.Selected ?? p, EnemySkills.Get(art.Ability), art);
            return true;
        }
        if (SharedEffects.Skill(art.OnUse, out var effect))
            Flora.Apply(g, p, effect, art.Strength, p, seed: SharedEffects.Seed(g, art.OnUse, art.Id));
        switch (art.Form)
        {
            case ArtForm.Guard:
                p.GuardTurns = art.Duration;
                p.GuardPercent = art.Power;
                p.GuardShieldId = gear!.Id;
                return true;
            case ArtForm.Gaze or ArtForm.Mist:
                var selected = aim.Selected!;
                var dose = NaturalDose(g, art);
                if (art.Form == ArtForm.Mist)
                {
                    CombatVisuals.Burst(g, p.Z, aim.Cells, Ink.Aqua);
                    EnemySkills.Mist(g, p, selected, art.Name, dose);
                }
                else
                {
                    CombatVisuals.Flight(g, p, Sim.Line(p.X, p.Y, selected.X, selected.Y), false, Ink.Aqua);
                    Exposure.Apply(g, selected, dose, Encounter.Arrow, source: p, hitSlot: Sim.HitLocation(g, selected));
                    if (dose.Element == "fire") Sim.Ignite(g, selected.X, selected.Y, p.Z, p, [dose]);
                }
                return true;
            case ArtForm.Breath:
                CombatVisuals.Breath(g, p.Z, aim.Cells);
                if (art.OnHit.Length > 0 && NaturalDose(g, art) is { Element: "fire" } breath)
                    foreach (var (x, y) in aim.Cells) Sim.Ignite(g, x, y, p.Z, p, [breath]);

                break;
            case ArtForm.Sweep:
                CombatVisuals.Burst(g, p.Z, aim.Cells, Ink.Aqua);
                break;
        }
        foreach (var victim in aim.Targets)
        for (int i = 0; i < art.Hits; ++i)
        {
            if (!p.Alive || Sim.Immobilized(p) || p.Sleep > 0 || EquipmentFor(p, art) != gear)
                return true;
            if (!victim.Alive || victim.Distance(p) > art.Range || !aim.Cells.Contains((victim.X, victim.Y))) break;
            Sim.Blow(g, p, victim, gear!.Kind == Kind.Weapon ? gear : null, false, art: art);
        }
        return true;
    }
}
