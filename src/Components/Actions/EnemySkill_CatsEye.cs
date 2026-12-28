namespace Resanagia;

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
    }
}
