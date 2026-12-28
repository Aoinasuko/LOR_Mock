namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterActions()
    {
        Add("AttackMethodDef", "AttackMethod");
        Add("AttackSetDef", "AttackSet");
        Add("ElementDef", "Element", "ElementAttack");
        Add("EffectDef", "Effect", "ExposureRule");
        Add("StatusDef", null);
        Add("ActionDef", "Formula", "Ability", "AbilityRule", "CombatStyle");
        Add("ActionShapeDef", "SpellShape", "ExposurePath");
        Add("ActionGenDef", null, "AlchemyRule", "TechniqueStyle", "TechniqueGeneration");
    }
}
