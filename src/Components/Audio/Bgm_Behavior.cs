namespace Resanagia;

// As with item and combat behaviors, one DLL instance belongs to each XML row.
// Called on the UI thread. A condition should only observe the world.
public abstract class Bgm_Behavior : DefinitionBehavior
{
    public abstract bool CanPlay(BgmContext context);
}
