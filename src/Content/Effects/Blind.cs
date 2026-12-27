namespace Resanagia;

public partial class Actor
{
    public int Blind;
}

public sealed class Effect_Blind : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        StatusDefinitions.Blind.Apply(game, target, power);
    }
}
