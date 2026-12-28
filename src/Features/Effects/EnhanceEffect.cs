namespace Resanagia;

public partial class Actor
{
    // A single invocation may be routed through the common effect pipeline.
    // This is transient, like CareSlot, and is cleared before time advances.
    internal Item? InfusionTarget;
}
