namespace Resanagia;

public abstract class Facility_Behavior : DefinitionBehavior
{
    public virtual int PlacementChance(Game game, Site town, int chance) => chance;
}
