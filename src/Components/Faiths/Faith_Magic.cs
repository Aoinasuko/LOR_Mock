namespace Resanagia;

public sealed class Faith_Magic : Faith_Behavior
{
    public override FaithBlessing Blessing => new(ManaSaving: 50);
}
