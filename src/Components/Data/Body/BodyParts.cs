namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterBody()
    {
        Add("BodyDef", "Body", "HitDistribution", "ArmorCoverage");
        Add("BodyPartDef", "BodyPart");
        Add("WoundDef", "Wound");
        Add("TraitDef", "Trait", "TraitRoll");
        Add("SkillDef", "Skill", "SkillGrowth");
        Add("MutationDef", "Mutation");
    }
}
