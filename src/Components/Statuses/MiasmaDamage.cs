namespace Resanagia;

internal sealed class MiasmaDamage(int divisor) : StatusComponent
{
    public override void OnTimeElapsed(Game g, Actor carrier, StatusContext state) =>
        Sim.HarmCarrier(g, carrier, state.Infection!, divisor);
}
