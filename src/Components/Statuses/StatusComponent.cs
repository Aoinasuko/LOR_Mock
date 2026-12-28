namespace Resanagia;

// Components are shared, state belongs to the recipient. An infection has an
// element and an originator in addition to its remaining lifetime.
public readonly record struct StatusContext(string StatusID, int Remaining, MiasmaCurse? Infection = null)
{
    public int? SourceID { get; init; }
}

public abstract class StatusComponent : DefinitionBehavior
{
    public string ComponentID { get; internal set; } = "";
    public virtual void OnApplied(Game game, Actor target, StatusContext state) { }
    public virtual void OnTimeElapsed(Game game, Actor target, StatusContext state) { }
    public virtual void OnExpired(Game game, Actor target, StatusContext state) { }
    public virtual int ModifyDamage(Game game, Actor target, string element, int amount) => amount;
}
