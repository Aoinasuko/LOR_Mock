namespace Resanagia;

public sealed class EnemySkill_ShatterHex : EnemySkill_Behavior
{
    public override bool CanCast(Game game, Actor caster, Actor target) =>
        target.BodyClock is { CurseCount: > 0 } && EnemySkills.Friends(game, caster, target);

    public override void Cast(Game game, Actor caster, Actor target, int power)
    {
        int count = target.BodyClock?.CurseCount ?? 0;
        if (count == 0 || !EnemySkills.Friends(game, caster, target)) return;
        BodyEffects.ClearCurses(game, target);
        bool Enemy(Actor other) => !EnemySkills.Friends(game, caster, other) &&
            (other == game.Player || other.Companion ? caster.Hostile : caster.Hostile != other.Hostile);
        bool Visible(int x, int y) => Sim.Clear(game, target.X, target.Y, x, y, target.Z);
        var victims = game.Actors.Append(game.Player).Where(a => a.Alive && target.Distance(a) <= 1 &&
            Enemy(a) && Visible(a.X, a.Y)).ToArray();
        CombatVisuals.Impact(game, target, Id, Visible);
        for (int i = 0; i < count && caster.Alive; i++)
            foreach (var enemy in victims)
                if (enemy.Alive && caster.Alive)
                    Sim.ElementHit(game, caster, enemy, Sim.HitLocation(game, enemy), power, "holy", Id, true);
    }
}
