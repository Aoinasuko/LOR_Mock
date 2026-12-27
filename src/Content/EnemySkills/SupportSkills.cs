namespace Resanagia;

internal static partial class EnemySkills
{
    internal static bool Friends(Game g, Actor a, Actor b)
    {
        if (a == b) return true;
        if (a == g.Player || a.Companion) return b == g.Player || b.Companion;
        if (b == g.Player || b.Companion || a.Hostile != b.Hostile) return false;
        return a.Hostile || a.SiteId == b.SiteId && a.SiteId != 0;
    }
}

public sealed class EnemySkill_CatsEye : EnemySkill_Behavior
{
    public override bool CanCast(Game game, Actor caster, Actor target) =>
        caster.BodyClock is not { CatsEye: > 0 } && AnatomyRules.Sight(caster) > 1;

    public override void Cast(Game game, Actor caster, Actor target, int power)
    {
        int radius = EnemySkills.Get(Id).Range;
        void Bless(Actor ally)
        {
            var clock = ally.BodyClock ??= new();
            clock.CatsEye = Math.Max(clock.CatsEye, power);
        }
        Bless(caster);
        foreach (var ally in game.Actors.Append(game.Player))
            if (ally != caster && ally.Alive && caster.Distance(ally) <= radius && EnemySkills.Friends(game, caster, ally) &&
                Sim.Clear(game, caster.X, caster.Y, ally.X, ally.Y, caster.Z)) Bless(ally);
        Talents.TrainSpell(game, caster, Id);
    }
}

public sealed class EnemySkill_ShatterHex : EnemySkill_Behavior
{
    public override bool CanCast(Game game, Actor caster, Actor target) => target.BodyClock is { CurseCount: > 0 };

    public override void Cast(Game game, Actor caster, Actor target, int power)
    {
        int count = target.BodyClock?.CurseCount ?? 0;
        if (count == 0) return;
        BodyEffects.ClearCurses(target);
        bool Enemy(Actor other) => !EnemySkills.Friends(game, caster, other) &&
            (other == target || (other == game.Player || other.Companion ? caster.Hostile : caster.Hostile != other.Hostile));
        bool Visible(int x, int y) => Sim.Clear(game, target.X, target.Y, x, y, target.Z);
        var victims = game.Actors.Append(game.Player).Where(a => a.Alive && target.Distance(a) <= 1 &&
            Enemy(a) && Visible(a.X, a.Y)).ToArray();
        CombatVisuals.Impact(game, target, Id, Visible);
        Talents.TrainSpell(game, caster, Id);
        for (int i = 0; i < count && caster.Alive; i++)
            foreach (var enemy in victims)
                if (enemy.Alive && caster.Alive)
                    Sim.ElementHit(game, caster, enemy, Sim.HitLocation(game, enemy), power, "holy", Id, true);
    }
}
