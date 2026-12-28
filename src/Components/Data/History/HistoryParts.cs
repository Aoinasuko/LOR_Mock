namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterHistory()
    {
        Add("HistoryEventDef", "HistoryEvent",
            "Dynasty", "RelicIncident", "RelicEvent", "Landmark", "RelicOrigin");
        Add("FactionDef", "Law");
        Add("DialogueDef", "DialogueLine", "Secret");
    }
}
