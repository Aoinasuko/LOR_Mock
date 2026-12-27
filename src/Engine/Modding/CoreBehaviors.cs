namespace Resanagia;

// Core XML and installed XML go through exactly the same type and timing checks.
public sealed class Trait_IsFairy : TraitBase
{
    public override string? EquipRestriction(Actor owner, Item item) =>
        item is { Kind: Kind.Weapon or Kind.Armor, Weight: >= 1000 } ? Loc.T("Trait.Heavy") : null;
}

public sealed class Trait_Regenerate : TraitBase
{
    public override void OnTick(Game game, Actor owner)
    {
        if (game.Turn % 6 == 0) Sim.NaturalHeal(owner);
    }
}

public sealed class Trait_FastMind : TraitBase
{
    public override void OnTick(Game game, Actor owner)
    {
        if (game.Turn % 3 == 0) owner.Mp = Math.Min(owner.MaxMp, owner.Mp + 1);
    }
}

public sealed class Item_Torch : Item_Usable
{
    public override UseResult OnUse(Game game, Actor user, Item item)
    {
        user.Torch += item.EffectivePower;
        game.Log(Loc.T("Core.Torch.Lit", user.Torch));
        return UseResult.Consume;
    }
}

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
