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
        if (r.Shape is Pattern.Ray or Pattern.Projectile or Pattern.Gaze)
            TargetCells.TracePath(aim, g, a, foe.X, foe.Y, r.Shape == Pattern.Ray, r.Range);
        if (r.Shape == Pattern.Cone) aim.Cells.UnionWith(SpellShapes.Breath(g, a, foe.X, foe.Y));
        else if (r.Shape != Pattern.Ray)
            aim.Cells.UnionWith(TargetCells.Area(g, aim.X, aim.Y, a.Z, r.Radius));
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
