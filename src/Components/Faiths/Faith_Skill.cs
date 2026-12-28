namespace Resanagia;

public sealed class Faith_Skill : Faith_Behavior
{
    public override FaithBlessing Blessing => new(BargainChance: 15, Discount: 20);
}
