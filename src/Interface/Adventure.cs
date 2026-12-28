using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    enum Page { Title, Create, Play, Pause, Options, RunDirection, DigDirection, BuildDirection, SquareDirection, List, Atlas, Aim, Inspect, Actions, Log, Floors, Dead, End, Museum, Mods }
    Page page;
    readonly Store store;
    Game g = null!;
    Actor P => g.Player;
    Tile Here => g.At(P.X, P.Y, P.Z);
    Site? Local => g.Site(Here.SiteId);
    int cursor;
    string notice = "";
    bool active;
    bool succession;
    internal bool NoMusic;
    internal BgmContext MusicContext()
    {
        if (page == Page.Create || active && g.AwaitingHeir) return new(BgmScene.Creation, null, false);
        if (!active) return new(BgmScene.Title, null, false);
        if (page == Page.Dead || !P.Alive) return new(BgmScene.GameOver, g, false);
        bool fighting = g.Turn < g.BattleUntil || g.Actors.Any(a => a.Hostile && !a.Companion && a.Alive &&
            !Sim.Immobilized(a) && a.Sleep <= 0 && a.Distance(P) <= 8 && Sim.CanSee(g, a));
        return new(BgmScene.World, g, fighting);
    }
    public bool Exit, Editing;
    public Adventure(Store storage)
    {
        store = storage;
        cursor = store.Exists ? 0 : 1;
        Settings = Preferences.Load(store.PreferencesPath, out notice);
        DisplayRules.Use(Settings);
        if (ContentPacks.RecoveryError != null) OpenMods();
    }
    static int Cycle(int i, int length) => (i % length + length) % length;
    static (int X, int Y) Direction(Keys k) => k switch
    {
        Keys.Left or Keys.NumPad4 => (-1, 0),
        Keys.Right or Keys.NumPad6 => (1, 0),
        Keys.Up or Keys.NumPad8 => (0, -1),
        Keys.Down or Keys.NumPad2 => (0, 1),
        Keys.NumPad7 => (-1, -1),
        Keys.NumPad9 => (1, -1),
        Keys.NumPad1 => (-1, 1),
        Keys.NumPad3 => (1, 1),
        _ => (0, 0)
    };
    public void Key(Keys k, bool shift = false)
    {
        if (Editing) return;
        // Prompts use literal keys, before shortcuts, menu letters or movement.
        if (PendingInput) { Answer(k | (shift ? Keys.Shift : Keys.None)); return; }
        shift |= k.HasFlag(Keys.Shift);
        k &= Keys.KeyCode;
        notice = "";
        if (Walking)
        {
            StopWalking(Loc.T("UI.Adventure.Key.01"));
            if (k != Keys.Escape) return;
        }
        if (page == Page.Options && captureKey) { CaptureShortcut(k, shift); return; }
        if (page == Page.List && (sorting || shift && k == Keys.S && canSort))
        {
            SortKey(k, shift);
            return;
        }
        if (page == Page.List && markedPickups != null && PickupKey(k, shift)) return;
        // Both A and Shift+A select the printed row. Direction and binding modes own their keys.
        if (k is >= Keys.A and <= Keys.Z &&
            (page is Page.Title or Page.List or Page.Actions or Page.Pause or Page.Create or Page.Mods or Page.Museum
                or Page.Dead or Page.End or Page.Floors || page == Page.Options && k != Keys.R ||
             page == Page.Atlas && MenuLetters.Index(k, AtlasSiteLimit, AtlasReserved) >= 0)) shift = false;
        if (shift && page is not (Page.Play or Page.SquareDirection) && k != Keys.Tab &&
            !(page == Page.Create && k == Keys.Enter) && !(page == Page.Options && k == Keys.R) &&
            !(page == Page.List && k is Keys.PageUp or Keys.PageDown) &&
            !(page == Page.Atlas && k == Keys.M) && !(page is Page.Aim or Page.Inspect or Page.Atlas && Direction(k) != (0, 0))) return;
        if (page == Page.List && inspectingDetails && InspectKey(k) &&
            (k != Keys.X || (listReserved.Length == 0 && LetterRow(k) < 0))) { CloseMenu(); return; }
        if (!shift && k == Keys.F1 && page is Page.Play or Page.Title or Page.Pause) { Help(); return; }
        switch (page)
        {
            case Page.Title:
                if (k is Keys.Up or Keys.Down or Keys.NumPad2 or Keys.NumPad8)
                    cursor = Cycle(cursor + Direction(k).Y, TitleItems.Length);
                int option = MenuLetters.Index(k, TitleItems.Length);
                if (option >= 0) { cursor = option; k = Keys.Enter; }
                if (k == Keys.N) { cursor = 1; k = Keys.Enter; }
                if (k == Keys.M) { cursor = 2; k = Keys.Enter; }

                if (k != Keys.Enter) break;
                switch (cursor)
                {
                    case 0:
                        if (!store.Exists) { notice = Loc.T("UI.Adventure.Key.02"); break; }
                        try
                        {
                            g = store.Load(); active = true;
                            if (g.AwaitingHeir) SelectHeir();
                            else if (g.Retired) { page = Page.Play; pausePoint = PausePoint.Retired; }
                            else if (!P.Alive) page = Page.Dead;
                            else { page = Page.Play; g.Log(Loc.T("Log.Adventure.Key.01")); }
                        }
                        catch (Exception ex) { notice = Loc.T("UI.Adventure.Key.03") + ex.Message; active = false; }
                        break;
                    case 1: Registration(false); break;
                    case 2: VisitMuseum(); break;
                    case 3: OpenMods(); break;
                    case 4: optionDetail = 0; page = Page.Options; break;
                    case 5: Help(); break;
                    case 6: Exit = true; break;
                }
                break;
            case Page.Create: CreateKey(k, shift); break;
            case Page.Museum: MuseumKey(k, shift); break;
            case Page.Mods: ModsKey(k, shift); break;
            case Page.Play: PlayKey(k, shift); break;
            case Page.Pause: PauseKey(k); break;
            case Page.Options: OptionsKey(k, shift); break;
            case Page.RunDirection:
                if (k == Keys.Escape) { page = Page.Actions; break; }
                var (dx, dy) = Direction(k);
                if (dx != 0 || dy != 0) { CloseMenu(); StartRun(dx, dy); }
                break;
            case Page.DigDirection:
            case Page.BuildDirection: WorkDirection(k); break;
            case Page.SquareDirection: SquareKey(k); break;
            case Page.Floors: FloorKey(k, shift); break;
            case Page.List: MenuKey(k, shift); break;
            case Page.Atlas: AtlasKey(k, shift); break;
            case Page.Aim: AimKey(k, shift); break;
            case Page.Inspect: LookKey(k, shift); break;
            case Page.Actions: ActionKey(k, shift); break;
            case Page.Log: ScrollLog(k); break;
            case Page.Dead:
                if (k is Keys.Enter or Keys.A) NextGeneration();
                if (k is Keys.Escape or Keys.B) ToTitle();
                break;
            case Page.End:
                if (k is Keys.Enter or Keys.A) page = Page.Play;
                if (k is Keys.Escape or Keys.B) ToTitle();
                break;
        }
    }
    void ToTitle()
    {
        if (!SaveAtExit()) return;
        active = false; page = Page.Title; cursor = store.Exists ? 0 : 1;
    }
    public bool SaveAtExit()
    {
        if (!active) return true;
        bool saved;
        try
        {
            store.Save(g);
            notice = "";
            g.Log(Loc.T("UI.Adventure.SaveAtExit.01"), LogTone.Saved);
            saved = true;
        }
        catch (Exception e) { notice = Loc.T("UI.Adventure.SaveAtExit.02") + e.Message; saved = false; }
        if (Settings.SaveSound) Signal?.Invoke(!saved);
        return saved;
    }
    public (int X, int Y, int Width, int Max, string Value, bool Numeric) InputBox =>
        prompt != null ? (12, 21, Grid.W - 24, prompt.Max, prompt.Initial, prompt.Numeric) :
        page == Page.Actions ? (27, 21, 80, 40, actionQuery, false) :
        signEditor != null ? (26, 23, 82, 40, signEditor.Inscription, false) :
        (CreateValueX, CreateY(cursor), 66 - CreateValueX, cursor switch { NameField => 16, AgeField => 48, BackgroundField => 240, _ => 10 },
            Value(cursor), cursor is AgeField or SeedField);
    public void CommitText(string input)
    {
        if (prompt is { } current)
        {
            prompt = null;
            Editing = false;
            current.Accept(new string(input.Where(c => !char.IsControl(c) && !char.IsSurrogate(c)).Take(current.Max).ToArray()).Trim());
            return;
        }
        if (page == Page.Actions) { SubmitQuery(input); return; }
        if (signEditor != null) { CommitInscription(input); return; }
        string s = new(input.Where(c => !char.IsControl(c) && !char.IsSurrogate(c)).ToArray());
        s = s.Trim();
        if (s.Length == 0) { notice = Loc.T("UI.Adventure.CommitText.01"); return; }
        if (cursor is AgeField or SeedField)
        {
            s = s.Normalize(System.Text.NormalizationForm.FormKC);
            if (!s.All(char.IsAsciiDigit) || cursor == SeedField && (!int.TryParse(s, out int seed) || seed < 1))
            { notice = cursor == SeedField ? Loc.T("UI.Adventure.CommitText.02") : Loc.T("UI.Adventure.CommitText.03"); return; }
        }
        options[cursor][0] = s;
    }
    void Start()
    {
        if (succession) { StartTraveler(); return; }
        StartLoading(new("World", 0, 3), report =>
        {
            g = WorldCreation.Generate(int.Parse(Value(SeedField)), Scenarios.All[storyIndex].Id,
                DamageSteps[choices[DamageField]], DensitySteps[choices[StructureField]], YearSteps[choices[HistoryField]], report);
            report?.Invoke(new("Departure", 0, 2));
            StartTraveler(report);
            report?.Invoke(new("Departure", 2, 2));
        });
    }
    void StartTraveler(Action<GenerationProgress>? report = null)
    {
        TravelerCreation.Begin(g, SelectedRace, Value(NameField), Value(AgeField), Value(BackgroundField),
            appearance, Value(FaithField), choices[SexField] == 0 ? Sex.Female : Sex.Male);
        active = true;
        report?.Invoke(new("Departure", 1, 2));
        page = Page.Play;
        SaveAtExit();
    }

    void NextGeneration() => StartLoading(new("History", 0, 2), AdvanceGeneration);

    void AdvanceGeneration(Action<GenerationProgress>? report)
    {
        TravelerSuccession.Advance(g, Location, report);
        SaveAtExit(); SelectHeir();
        report?.Invoke(new("Succession", 4, 4));
    }
}
