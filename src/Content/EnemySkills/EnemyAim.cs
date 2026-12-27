namespace Resanagia;

internal static partial class EnemySkills
{
    // The same footprint drives the AI's safety check, animation and impacts.
    private static Arcana.Aim Trace(Game g, Actor a, Actor foe, Technique r)
    {
        var target = r.Self || r.Shape == Pattern.Ring ? a : foe;
        var aim = new Arcana.Aim(target.X, target.Y);
        if (r.Shape == Pattern.Direct)
        {
            aim.Targets.Add(target);
            aim.Cells.Add((target.X,target.Y));
            return aim;
        }
        bool Open(int x, int y) => g.Inside(x, y, a.Z) && !g.At(x, y, a.Z).Opaque;
        if (r.Shape is Pattern.Ray or Pattern.Projectile or Pattern.Gaze)
        {
            foreach (var (x, y) in Sim.Line(a.X, a.Y, foe.X, foe.Y).Take(r.Range))
            {
                if (!Open(x, y)) break;
                aim.Path.Add((x, y));
                if (r.Shape == Pattern.Ray) aim.Cells.Add((x, y));
            }
        }
        if (r.Shape == Pattern.Cone) aim.Cells.UnionWith(SpellShapes.Breath(g,a,foe.X,foe.Y));
        else if (r.Shape != Pattern.Ray)
        {
            int cx = aim.X, cy = aim.Y, extent = r.Radius;
            for (int y = -extent; y <= extent; y++)
            for (int x = -extent; x <= extent; x++)
            {
                if (Open(cx + x, cy + y) && Sim.Clear(g, cx, cy, cx + x, cy + y, a.Z))
                    aim.Cells.Add((cx + x, cy + y));
            }
        }
        if (r.Shape is Pattern.Projectile or Pattern.Gaze && r.Radius == 0)
        {
            if (aim.Cells.Contains((foe.X, foe.Y))) aim.Targets.Add(foe);
            return aim;
        }
        foreach (var victim in g.Actors.Append(g.Player))
            if (victim.Alive && victim.Z == a.Z && (!r.Self && r.Shape != Pattern.Ring || victim != a) && aim.Cells.Contains((victim.X, victim.Y)))
                aim.Targets.Add(victim);
        return aim;
    }

    internal static bool Unsafe(Game g, Actor a, Actor foe, IEnumerable<Actor> targets)
    {
        if (a.Wits < Intellect.Human && !a.Companion) return false;
        return targets.Any(t => t != foe && (t == a || (t == g.Player ? a.Companion || !a.Hostile : t.Hostile == a.Hostile)));
    }
}
