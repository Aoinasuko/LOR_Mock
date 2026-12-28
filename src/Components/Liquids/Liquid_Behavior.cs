namespace Resanagia;

public abstract class Liquid_Behavior : DefinitionBehavior
{
    public virtual bool CanCarry(Game game, FlowHead from, FlowHead to, Actor passenger) => true;
    public virtual void OnAdvanced(Game game, FlowHead from, FlowHead to) { }
    public virtual void OnMixed(Game game, FlowHead arriving, FlowHead other) { }
    public virtual void OnEvaporated(Game game, FlowHead cell) { }
}
