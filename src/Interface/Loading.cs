namespace Resanagia;

internal delegate void GenerationTask(Action<GenerationProgress>? report);

internal readonly record struct GenerationProgress(string Stage, int Completed, int Total)
{
    internal void Draw(Grid grid)
    {
        const int slots = 25;
        int filled = Math.Clamp(Completed * slots / Total, 0, slots);
        string label = Loc.T("Loading." + Stage, Completed, Total);
        grid.Clear();
        grid.Center(0, Grid.H / 2 - 1, Grid.W, label, Ink.Sun);
        int x = (Grid.W - 2 - slots * Grid.Width('■')) / 2, y = Grid.H / 2;
        grid.Print(x++, y, "[", Ink.Paper);
        grid.Print(x, y, new string('■', filled), Ink.Aqua);
        grid.Print(x + filled * Grid.Width('■'), y, new string('□', slots - filled), Ink.Dim);
        grid.Print(x + slots * Grid.Width('■'), y, "]", Ink.Paper);
    }
}

internal sealed partial class Adventure
{
    // Headless callers can generate a world without a window or a message loop.
    internal Action<GenerationProgress, GenerationTask> StartLoading = static (_, work) => work(null);

    internal void GenerationFailed(Exception error)
    {
        // Do not save an incomplete world over the last successful checkpoint.
        active = false;
        g = null!;
        page = Page.Title;
        cursor = store.Exists ? 0 : 1;
        notice = Loc.T("Loading.Failed", error.GetBaseException().Message);
    }
}

internal sealed partial class GameWindow
{
    GenerationProgress? loading;
    bool closeAfterLoading;

    void ShowProgress(GenerationProgress progress)
    {
        loading = progress;
        Redraw();
        Update();
    }

    async void RunGeneration(GenerationProgress initial, GenerationTask work)
    {
        StopHeld();
        ShowProgress(initial);
        try
        {
            // During generation only the worker accesses the session. The UI
            // renders immutable snapshots, including when the window resizes.
            await Task.Run(() =>
            {
                string stage = initial.Stage;
                long next = Environment.TickCount64 + 40;
                work(progress =>
                {
                    long now = Environment.TickCount64;
                    if (stage == progress.Stage && progress.Completed < progress.Total &&
                        progress.Total > 2 && now < next) return;
                    stage = progress.Stage;
                    next = now + 40;
                    Invoke(() => ShowProgress(progress));
                });
            });
        }
        catch (Exception error)
        {
            session.GenerationFailed(error);
        }
        finally
        {
            loading = null;
            Redraw();
            if (closeAfterLoading) { closeAfterLoading = false; Close(); }
        }
    }
}
