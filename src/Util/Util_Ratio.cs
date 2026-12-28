namespace Resanagia;

internal static class Util_Ratio
{
    // Nonnegative amounts. Apply minimums and caps at the point of use.
    internal static int RoundPercent(int amount, int percent) => (int)(((long)amount * percent + 50) / 100);
    internal static int CeilingPercent(int amount, int percent) => (int)(((long)amount * percent + 99) / 100);
}
