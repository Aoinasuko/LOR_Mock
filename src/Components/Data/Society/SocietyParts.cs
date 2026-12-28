namespace Resanagia;

internal sealed partial class ComponentSchemas
{
    void RegisterSociety()
    {
        Add("ShopDef", "Shop", "TradeDemand");
        Add("ServiceDef", "Service", "Informant");
        Add("GuildDef", "Guild");
        Add("QuestDef", "Request", "RequestBoard");
        Add("FaithDef", "Faith");
    }
}
