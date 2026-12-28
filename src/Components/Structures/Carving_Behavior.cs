namespace Resanagia;

public abstract class Carving_Behavior : DefinitionBehavior
{
    public virtual void Validate(IReadOnlyList<int> arguments) { }
    public abstract void Generate(CarvingContext context, IReadOnlyList<int> arguments, FloorBrush brush);
}
