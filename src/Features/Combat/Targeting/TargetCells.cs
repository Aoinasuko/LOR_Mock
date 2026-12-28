namespace Resanagia;

// A footprint only describes terrain. Each action decides which actors and
// training targets can be affected and in which order to resolve them.
internal static class TargetCells
{
    internal static bool Open(Game g, int x, int y, int z) =>
        g.Inside(x, y, z) && !g.At(x, y, z).Opaque;

    internal static void TracePath(Arcana.Aim aim, Game g, Actor source, int x, int y,
        bool beam, int? stopAfter = null)
    {
        // A spell has already checked visibility and validated the end tile.
        // Innate attacks trace only as far as their first obstruction.
        foreach (var cell in Sim.Line(source.X, source.Y, x, y))
        {
            if (stopAfter is int limit && (aim.Path.Count >= limit || !Open(g, cell.x, cell.y, source.Z))) break;
            aim.Path.Add(cell);
            if (beam) aim.Cells.Add(cell);
        }
    }

    internal static IEnumerable<(int X, int Y)> Area(Game g, int x, int y, int z, int radius,
        Formula? spell = null, bool excludeCenter = false)
    {
        // Spells walk columns, innate and martial techniques walk rows. Keep
        // both orders deterministic even with custom shape callbacks.
        for (int outer = -radius; outer <= radius; outer++)
        for (int inner = -radius; inner <= radius; inner++)
        {
            var (dx, dy) = spell == null ? (inner, outer) : (outer, inner);
            if (excludeCenter && dx == 0 && dy == 0) continue;
            if (spell != null && !SpellShapes.Contains(g, spell, dx, dy)) continue;
            int tx = x + dx, ty = y + dy;
            if (Open(g, tx, ty, z) && Sim.Clear(g, x, y, tx, ty, z)) yield return (tx, ty);
        }
    }
}
