namespace Resanagia;

public abstract class Furniture_Behavior : DefinitionBehavior
{
    public virtual bool CanUse(Game game, Furnishing furniture, Actor user) => true;
    public virtual void OnBuilt(Game game, Furnishing furniture) { }
    public virtual void OnEntered(Game game, Furnishing furniture, Actor visitor) { }
    public virtual void OnUsed(Game game, Furnishing furniture, Actor user) { }
    public virtual void OnRemoved(Game game, Furnishing furniture, bool destroyed) { }
}
