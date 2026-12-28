namespace Resanagia;

public abstract class Request_Behavior : DefinitionBehavior
{
    public virtual bool CanPost(Game game, Site town, Actor client) => true;
    // Prepare runs on a private draft. Return false to free the posting slot.
    public virtual bool Prepare(Game game, Site town, Actor client, Errand request, Random random) => true;
    public virtual bool Valid(Game game, Errand request) => true;
    public virtual bool Begin(Game game, Errand request) => true;
    public virtual void Arrived(Game game, Errand request, Site? site, int z) { }
    public abstract bool Ready(Game game, Errand request);
    public virtual void Changed(Game game, Errand request) { }
}
