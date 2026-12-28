namespace Resanagia;

internal sealed class StatusMessages(string begin, string end) : StatusComponent
{
    public override void OnApplied(Game g, Actor target, StatusContext state)
    {
        if (target == g.Player) g.Log(Loc.T(begin));
    }
    public override void OnExpired(Game g, Actor target, StatusContext state)
    {
        if (target == g.Player) g.Log(Loc.T(end));
    }
}
