namespace Resanagia;

internal sealed class MiasmaSpread(int divisor) : StatusComponent
{
    public override void OnTimeElapsed(Game g, Actor carrier, StatusContext state) =>
        Sim.SpreadMiasma(g, carrier, state.Infection!, divisor);
}
