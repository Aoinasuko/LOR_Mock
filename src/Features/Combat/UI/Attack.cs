using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Attack(Actor a, bool spell, Action? cancel = null)
    {
        void Hit() => Act(() => spell ? Sim.Cast(g, a) : Sim.Attack(g, a));
        cancel ??= a.Hostile ? CloseMenu : () => Meet(a);
        CheckStrike(a, Hit, cancel, spell ? "fireArrow" : null, spell && SpellKnowledge.Unknown(P, "fireArrow"));
    }
}
