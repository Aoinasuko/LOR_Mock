using System.Globalization;

namespace Resanagia;

internal static class Util_Color
{
    internal static bool TryParseRgb(string text, out int rgb, bool allowWhitespace = false)
    {
        rgb = 0;
        var style = allowWhitespace ? NumberStyles.HexNumber : NumberStyles.AllowHexSpecifier;
        return text.Length == 6 && int.TryParse(text, style, CultureInfo.InvariantCulture, out rgb);
    }
}
