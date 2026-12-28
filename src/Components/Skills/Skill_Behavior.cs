namespace Resanagia;

public abstract class Skill_Behavior : DefinitionBehavior
{
    public virtual bool CanLearn(Game game, Actor actor) => true;
    public virtual int Training(Game game, Actor actor, int thousandths) => thousandths;
    public virtual int Chance(Game game, Actor actor, int chance) => chance;
    public virtual void OnLevel(Game game, Actor actor, int previous, int level) { }
}
