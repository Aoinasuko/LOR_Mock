namespace Resanagia;

// Core XML and installed XML go through exactly the same type and timing checks.
public sealed class Trait_IsFairy : TraitBase
{
    public override string? EquipRestriction(Actor owner, Item item) =>
        item is { Kind: Kind.Weapon or Kind.Armor, Weight: >= 1000 } ? Loc.T("Trait.Heavy") : null;
}
