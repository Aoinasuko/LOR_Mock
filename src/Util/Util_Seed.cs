namespace Resanagia;

internal static class Util_Seed
{
    internal static uint Cell(int x, int y) => unchecked((uint)x * 73856093u ^ (uint)y * 19349663u);
    internal static uint Mix(uint state, uint value) => unchecked((state ^ value) * 16777619u);
}
