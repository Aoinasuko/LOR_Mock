namespace Resanagia;

public sealed class Effect_Miasma : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        if (SharedEffects.TryResolve(Id, out var effect))
            MiasmaInfection.Seed(game, target, effect, SharedEffects.Of(effect).Element, power, source, magic);
    }
}
