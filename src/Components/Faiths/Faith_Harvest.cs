namespace Resanagia;

public sealed class Faith_Harvest : Faith_Behavior
{
    public override FaithBlessing Blessing => new(Fishing: 15, Gathering: 15, ExtraCrops: 1);
}
