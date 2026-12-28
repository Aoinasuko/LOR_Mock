namespace Resanagia;

internal sealed class PoisonDamage(int divisor) : StatusComponent
{
    public override void OnTimeElapsed(Game game, Actor target, StatusContext state)
    {
        if (target.Alive) Sim.PoisonDamage(game, target, state.SourceID, 1 + state.Remaining / divisor);
    }
}
