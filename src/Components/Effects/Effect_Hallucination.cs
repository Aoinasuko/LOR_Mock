namespace Resanagia;

public sealed class Effect_Hallucination : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed) =>
        StatusDefinitions.Hallucination.Apply(game, target, power, source?.Id);
}
