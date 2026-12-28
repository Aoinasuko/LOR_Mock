namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterCreatures()
    {
        Add("RaceDef", "Race", "FamilyRule");
        Add("NPCDef", "Creature", "RoleSpeed");
        Add("NPCGenDef", null,
            "SpawnRule", "BeastGeneration", "CreatureMutation", "BeastLimb", "Clan",
            "Encounter", "Caravan");
        Add("EcologyDef", "Ecology");
        Add("ProfessionDef", "Job");
        Add("PersonalityAxisDef", "PersonalityAxis");
        Add("NPCAITreeDef", null);
        Add("NPCAIJobDef", null, "NpcAction");
    }
}
