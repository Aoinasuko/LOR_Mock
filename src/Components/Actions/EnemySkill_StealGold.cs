namespace Resanagia;

public sealed class EnemySkill_StealGold : EnemySkill_Behavior
{
    public override bool CanCast(Game game, Actor caster, Actor target) =>
        caster != target && target.Gold > 0 && caster.Gold < int.MaxValue;

    public override void Cast(Game game, Actor caster, Actor target, int power)
    {
        int amount = Math.Min(Math.Min(target.Gold, int.MaxValue - caster.Gold), game.Roll(1, power + 1));
        if (amount <= 0) return;
        target.Gold -= amount;
        caster.ReceiveGold(game, amount);
        if (target == game.Player) game.Log(Loc.T("ArtsUI.Stolen", amount), LogTone.Danger);
    }
}
