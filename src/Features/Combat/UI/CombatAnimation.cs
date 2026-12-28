namespace Resanagia;

internal sealed partial class Adventure
{
    int frameTop;
    internal void BeginVisuals()
    {
        if (g == null) return;
        if (!active) g.Frames = null;
        else if (page != Page.Play) SkipFrames();
        else g.Frames ??= new();
    }
    internal bool Animating => g?.Frames?.Count > 0;
    internal void SkipFrames() => g?.Frames?.Clear();

    internal bool NextFrame(Grid grid)
    {
        while (g?.Frames?.TryDequeue(out var frame) == true)
        {
            if (frame.Z != P.Z) continue;
            bool drew = false;
            foreach (var point in frame.Marks)
            {
                int col = point.X - P.X + 24, row = point.Y - frameTop;
                if (col is < 0 or >= 49 || row is < 0 or >= MapHeight || !Sim.CanSee(g, point.X, point.Y)) continue;
                grid.Put(1 + col * 2, row, point.Glyph, frame.Tint, Ink.Mix(Ink.Void, frame.Tint, .24), 2);
                drew = true;
            }
            if (drew) return true;
        }
        return false;
    }
}
