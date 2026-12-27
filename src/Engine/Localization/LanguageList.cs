using System.Xml.Linq;

namespace Resanagia;

internal static class LanguageList
{
    // Connectors can be empty or just a space. Names and references cannot.
    public static string Text(XElement row, bool connector = false, params string[] attributes)
    {
        if (row.Name != "li" || row.HasElements || row.Attributes().Any(a => !attributes.Contains(a.Name.ToString())))
            throw row.Error("li に候補を1つずつ指定してください。");
        if (connector) return row.Value;
        var value = row.Value.Trim();
        return value.Length != 0 ? value : throw row.Error("空の候補は指定できません。");
    }

    public static string[] Values(XElement field, bool connectors = false)
    {
        field.Only();
        if (!field.HasElements) throw field.Error("li に候補を指定してください。");
        return field.Elements().Select(row => Text(row, connectors)).ToArray();
    }
}
