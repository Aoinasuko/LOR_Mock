namespace Resanagia;

public abstract class Plant_Behavior : DefinitionBehavior
{
    public virtual bool Suitable(Germination site) => true;
    public virtual void OnRooted(Game game, Plant species, int x, int y, int day) { }
}
