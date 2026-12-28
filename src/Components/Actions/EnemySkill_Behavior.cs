namespace Resanagia;

public abstract class EnemySkill_Behavior : DefinitionBehavior
{
    public virtual int Score(Game game, Actor caster, Actor target, int score) => score;
    public virtual bool CanCast(Game game, Actor caster, Actor target) => true;
    public virtual void Cast(Game game, Actor caster, Actor target, int power) { }
    public virtual void Interrupted(Game game, Actor caster) { }
}
