using System.Runtime.InteropServices;
using static Resanagia.Ink;

namespace Resanagia;

internal sealed partial class Adventure
{
    // These are transient input states. They never advance the simulation or
    // leave stale questions in the saved message history.
    sealed record Question(string Heading, string[] Lines, string Prompt, Action Yes, Action No);
    enum PausePoint { None, Death, Signature, Retired }
    Question? question;
    PausePoint pausePoint;
    int warningPage;
    const int WarningLines = 6;
    bool confirming => question != null;
    bool awaitingDeath => pausePoint == PausePoint.Death;
    bool awaitingRetirement => pausePoint == PausePoint.Retired;
    bool PendingInput => confirming || pausePoint != PausePoint.None;
    int PromptHeight => question == null ? 1 : Math.Min(WarningLines, question.Lines.Length) + 2;

    void Confirm(string heading, string warning, Action yes, Action? no = null, string? promptText = null)
    {
        // The creation and options screens have no field log of their own.
        // Keep their context and use the same bottom rows for the question.
        if (page is not (Page.Create or Page.Options or Page.Museum)) CloseMenu();
        route.Clear();
        notice = "";
        warningPage = 0;
        var lines = Grid.Lines(warning.Replace('\f', '\n'), Grid.W - 6)
            .Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
        question = new(heading, lines, promptText ?? Loc.T("Prompt.Confirm"), yes, no ?? CloseMenu);
    }

    void AskRetire() => Confirm(Loc.T("Prompt.RetireTitle"), Loc.T("Prompt.RetireHint"),
        () => pausePoint = PausePoint.Signature, promptText: Loc.T("Prompt.Retire"));

    // Resolve the character with the active keyboard layout (e.g. JIS @ or US Shift+2).
    [DllImport("user32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    static extern short VkKeyScanW(char ch);

    static Keys CharacterKey(char ch, Keys fallback)
    {
        int key = VkKeyScanW(ch);
        return key == -1 ? fallback : (Keys)((key & 0xff) | ((key & 0x700) << 8));
    }

    static Keys RetirementKey => CharacterKey('@', Keys.Shift | Keys.D2);

    internal bool IsSignature(Keys keys) => pausePoint == PausePoint.Signature && keys == RetirementKey;

    void EndJourney(bool retired)
    {
        route.Clear();
        CloseMenu();
        g.Retired = retired;
        pausePoint = retired ? PausePoint.Retired : PausePoint.Death;
        if (SaveAtExit()) notice = "";
    }

    void Answer(Keys keys)
    {
        var k = keys & Keys.KeyCode;
        if (question is { } q)
        {
            if (k is Keys.PageUp or Keys.PageDown)
            {
                warningPage = Math.Clamp(warningPage + (k == Keys.PageUp ? -1 : 1),
                    0, Math.Max(0, (q.Lines.Length - 1) / WarningLines));
                return;
            }
            if (k is not (Keys.Y or Keys.N or Keys.Escape)) return;
            question = null; // The callback may immediately ask a second question.
            MenuSignal();
            if (k == Keys.Y) q.Yes(); else q.No();
            return;
        }
        if (pausePoint == PausePoint.Signature)
        {
            if (IsSignature(keys)) EndJourney(retired: true);
            else if (k is Keys.Escape or Keys.N) pausePoint = PausePoint.None;
            return;
        }
        if (keys != Keys.Enter) return;
        bool retired = awaitingRetirement;
        pausePoint = PausePoint.None;
        notice = "";
        if (retired) NextGeneration();
        else page = Page.Dead;
    }

    void DrawPrompt(Grid c)
    {
        int y = Grid.H - PromptHeight;
        c.Fill(0, y, Grid.W, PromptHeight, Ink.Void);
        if (question is { } q)
        {
            string pages = q.Lines.Length > WarningLines ? Loc.T("Prompt.Pages", warningPage + 1,
                (q.Lines.Length + WarningLines - 1) / WarningLines) : "";
            c.Print(3, y++, Grid.Cut(q.Heading, Grid.W - 6), Gold);
            foreach (string line in q.Lines.Skip(warningPage * WarningLines).Take(WarningLines))
                c.Print(3, y++, line, Paper);
            c.Print(3, Grid.H - 1, q.Prompt + pages, Sun);
        }
        else
        {
            string key = awaitingDeath ? "Prompt.Death" : awaitingRetirement ? "Prompt.Retired" : "Prompt.Signature";
            c.Print(3, y, Loc.T(key), awaitingDeath ? Coral : Sun);
        }
    }
}
