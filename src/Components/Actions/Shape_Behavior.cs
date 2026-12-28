namespace Resanagia;

// Coordinates are relative to impact. The host always applies bounds, walls and the primary impact first.
public abstract class Shape_Behavior : DefinitionBehavior
{
    public abstract bool Contains(int dx, int dy, int radius);
}
