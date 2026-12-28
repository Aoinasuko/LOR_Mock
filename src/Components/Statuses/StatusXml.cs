using System.Xml.Linq;

namespace Resanagia;

internal static class StatusXml
{
    internal static int Number(XElement row, string key, int fallback, int min = 0, int max = 100000)
    {
        if (row.Element(key) is not { } e) return fallback;
        return int.TryParse(e.Value, out int value) && value >= min && value <= max ? value : throw e.Error(key);
    }
}
