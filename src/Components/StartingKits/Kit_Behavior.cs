namespace Resanagia;

public abstract class Kit_Behavior : DefinitionBehavior
{
    public virtual bool Eligible(Game game, string species, string background) => true;
    public virtual int HomeScore(Game game, Site town) => 0;
    public virtual void OnGranted(Game game, Actor hero) { }
}
