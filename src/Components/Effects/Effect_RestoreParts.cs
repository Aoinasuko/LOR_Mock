namespace Resanagia;

public sealed class Effect_RestoreParts : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        int healed = AnatomyRules.Regrow(target, game, power);
        if (healed > 0 && Sim.Witnessed(game, source, target))
            game.Log(Loc.T("Core.Regrow.Part", target.DisplayName(game)));
        else if (target == game.Player) game.Log(Loc.T("Core.Regrow.None"));
    }
}
