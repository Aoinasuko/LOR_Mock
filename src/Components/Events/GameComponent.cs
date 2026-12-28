namespace Resanagia;

public enum ComponentEvent { Damage, Death, Effect, ItemUsed, Equipped, Unequipped, Created, TurnStarted, TurnEnded, DayStarted, AgeContents, ActorTick, ActionCast }

public sealed record ComponentContext(Game Game, ComponentEvent Event, Actor? Target = null,
    Actor? Source = null, Item? Item = null, int Part = -1, string? EffectID = null, WearSlot? Slot = null,
    string? ActionID = null);

// Instances are shared by one resolved definition. Per-instance state belongs to the affected entity.
public abstract class GameComponent : DefinitionBehavior
{
    public string ComponentID { get; internal set; } = "";
    public abstract IEnumerable<ComponentEvent> Events { get; }
    public abstract void Handle(ComponentContext context, ref int amount);
}
