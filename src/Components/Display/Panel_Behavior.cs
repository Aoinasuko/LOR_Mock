namespace Resanagia;

public abstract class Panel_Behavior : DefinitionBehavior
{
    public virtual string Status(Game game) => "";
    public virtual string Inspect(Game game, Actor known) => "";
}
