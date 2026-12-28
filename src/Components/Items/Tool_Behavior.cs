namespace Resanagia;

public abstract class Tool_Behavior : DefinitionBehavior
{
    public virtual int Score(Game game, Actor worker, Item tool, string task, string? materialId, int score) => score;
    public virtual void OnUsed(Game game, Item tool, string task, int x, int y, int z) { }
}
