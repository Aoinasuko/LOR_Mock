namespace Resanagia;

public sealed class Effect_Charm : Effect_Behavior
{
    internal static bool Immune(Actor a) =>
        a.Role is Role.Boss or Role.Demon or Role.Giant || a.IsBoss || a.UniqueNpcId != null ||
        Justice.Citizen(a) || a.CharmRecovery > 0 || Sim.Controlled(a);

    internal static bool CanTame(Game game, Actor target, Actor? source, int power) =>
        source == target || source != game.Player && source is not { Companion: true } ||
        !target.CanBePet || target.Companion || target.Level <= 6 * Math.Clamp(power, 1, 35);

    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        if (Immune(target) || !CanTame(game, target, source, power)) return;
        bool party = source == game.Player || source is { Companion: true };
        bool directed = source is { Alive: true } && source != target;
        if (directed && party && target.CanBePet && !target.Companion && target.BandId == 0 &&
            target.CaravanId == 0 && !target.Detained)
        {
            target.CharmTurns = target.Alert = 0;
            target.CharmerId = null;
            target.Pursuit = null;
            target.ChargingSkill = null;
            Society.Join(game, target);
            return;
        }

        if (directed)
        {
            target.CharmTurns = Math.Clamp(power + 1, 2, 6);
            target.CharmerId = source!.Id;
            target.ChargingSkill = null;
        }
        else
        {
            target.CharmTurns = Math.Max(target.CharmTurns, Math.Clamp(power * 2, 2, 12));
            if (target == game.Player) target.CharmerId = target.Id;
        }

        if (Sim.Witnessed(game, source, target))
            game.Log(Loc.T(directed ? "Charm.Control" : "Charm.Daze",
                target == game.Player ? Loc.T("Text.SimCombat.Who.01") : target.DisplayName(game)));
    }
}
