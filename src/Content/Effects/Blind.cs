namespace Resanagia;

public partial class Actor
{
    public int Blind;
}

public sealed class Effect_Blind : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        if (target == game.Player && target.Blind == 0)
            game.Log(Loc.T("Blind.Begin"));
        target.Blind = Math.Max(target.Blind, power * 2);
    }
}
