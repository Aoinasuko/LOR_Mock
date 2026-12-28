namespace Resanagia;

internal sealed class KeepFresh : GameComponent
{
    public override IEnumerable<ComponentEvent> Events => [ComponentEvent.AgeContents];
    public override void Handle(ComponentContext context, ref int amount) => amount = 0;
}
