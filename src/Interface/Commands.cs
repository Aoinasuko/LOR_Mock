using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    IEnumerable<Actor> Visible(int distance = 20) => g.Actors.Where(a => a.Alive && a.Distance(P) <= distance &&
        Sim.CanSee(g, a)).OrderBy(a => a.Distance(P)).ThenByDescending(a => a.Hostile);
    static bool InspectKey(Keys key) => key is Keys.OemSemicolon or Keys.Oemplus or Keys.X;
    static bool LogKey(Keys key) => key is Keys.OemQuestion or Keys.Divide or Keys.L;

    void PlayKey(Keys k, bool shift)
    {
        var (dx, dy) = Direction(k);
        if (dx != 0 || dy != 0)
        {
            if (shift) { StartRun(dx, dy); return; }
            var a = g.Occupant(P.X + dx, P.Y + dy, P.Z);
            void Move() => Act(() => Sim.Move(g, dx, dy));
            if (a is not { Hostile: true } && g.At(P.X + dx, P.Y + dy, P.Z).Trap is { Found: true } trap)
                Confirm(Loc.T("UI.Commands.PlayKey.01"), TrapInfo(trap) + Loc.T("UI.Commands.PlayKey.02"), Move);
            else Move();
            return;
        }
        var command = k | (shift ? Keys.Shift : Keys.None);
        if (command == RetirementKey) command = Shortcuts.Civic;
        if (InspectKey(command)) command = Keys.X;
        if (LogKey(command)) command = Keys.L;
        if (command != Keys.None && !Settings.Bindings.ContainsValue(command) &&
            ActionDefinitions.All.Find(a => a.Key == command) is { } action)
        {
            RunAction(action);
            return;
        }
        ExecuteField(Shortcuts.Resolve(Settings.Bindings, command));
    }

    void ExecuteField(Keys command)
    {
        switch (command)
        {
            case Keys.PageUp: case Keys.Shift | Keys.Oemcomma: ChangeFloor(1); break;
            case Keys.PageDown: case Keys.Shift | Keys.OemPeriod: ChangeFloor(-1); break;
            case Keys.Decimal: case Keys.OemPeriod: Act(() => { Sim.Tick(g); return true; }, false); break;
            case Keys.NumPad5: case Keys.Space: Act(() => true); break;
            case Keys.I: Pack(); break;
            case Keys.A: UseItems(); break;
            case Keys.E: EatMenu(); break;
            case Keys.Q: DrinkMenu(); break;
            case Keys.Oemcomma: case Keys.G: GroundItems(); break;
            case Keys.Shift | Keys.J: ErrandMenu(); break;
            case Keys.D1: MiningMenu(); break;
            case Keys.H: Health(); break;
            case Keys.S: Act(() => Traps.Search(g)); break;
            case Keys.C: DisarmMenu(); break;
            case Keys.W: Equipment(); break;
            case Keys.Shift | Keys.T: TargetMenu(); break;
            case Keys.Shift | Keys.F: ThrowMenu(); break;
            case Keys.Shift | Keys.G: FishingMenu(); break;
            case Keys.F: ShootBow(); break;
            case Keys.Shift | Keys.O: Quiver(); break;
            case Keys.Shift | Keys.C: CraftMenu(); break;
            case Keys.Shift | Keys.Q: AskRetire(); break;
            case Keys.Shift | Keys.S: SaveAtExit(); break;
            case Keys.Y: Act(() => Sim.ToggleBoat(g)); break;
            case Keys.M: Spells(); break;
            case Keys.R: ReadMenu(); break;
            case Keys.Shift | Keys.R: RestOptions(); break;
            case Keys.Enter: ActionMenu(false); break;
            case Keys.Tab: ActionMenu(true); break;
            case Keys.T: TendMenu(); break;
            case Keys.Shift | Keys.I: Interact(); break;
            case Keys.V: Guide(); break;
            case Shortcuts.Civic: Civic(); break;
            case Keys.B: StartBuild(); break;
            case Keys.Shift | Keys.D: StartDig(); break;
            case Keys.Shift | Keys.B: DipMenu(); break;
            case Keys.D: DropMenu(); break;
            case Keys.Z: ZapMenu(); break;
            case Keys.Shift | Keys.M: Atlas(P.X, P.Y); break;
            case Keys.U: if (P.Z != 0) TowardSurface(); else if (g.MarkX >= 0) Travel(g.MarkX, g.MarkY); else g.Log(Loc.T("Log.Commands.ExecuteField.01")); break;
            case Keys.Shift | Keys.H: History(); break;
            case Keys.J: Journal(); break;
            case Keys.P: Worship(); break;
            case Keys.Shift | Keys.P: Party(); break;
            case Keys.N: Abilities(); break;
            case Keys.L: OpenLog(); break;
            case Keys.X: StartInspect(P.X, P.Y); break;
            case Keys.Escape: Pause(); break;
        }
    }
    // True only while a sequence of actions can continue without losing control.
    bool Act(Func<bool> command, bool tick = true, int cost = 1, bool prayer = false)
    {
        CloseMenu();
        var outcome = TurnFlow.Perform(g, command, tick, cost, prayer, route.Clear);
        if (!P.Alive) EndJourney(retired: false);
        else if (outcome.VictoryChanged)
        {
            route.Clear(); page = Page.End;
            SaveAtExit();
        }
        return outcome.CanContinue && page == Page.Play && !PendingInput;
    }
}
