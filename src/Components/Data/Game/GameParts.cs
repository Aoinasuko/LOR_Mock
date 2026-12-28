namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterGame()
    {
        Add("BGMDef", "Playlist", "AudioRule");
        Add("ScenarioDef", "Scenario", "Difficulty", "StartingKit");
        Add("CommandDef", "Action", "FishingRule");
    }
}
