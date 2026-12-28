namespace Resanagia;

internal static class Util_Grid
{
    // Only planar distances. Elevation, line of sight and obstacles depend on the caller.
    internal static int Chebyshev(int dx, int dy) => Math.Max(Math.Abs(dx), Math.Abs(dy));
    internal static int Chebyshev(int x1, int y1, int x2, int y2) => Chebyshev(x1 - x2, y1 - y2);
    internal static double Manhattan(double x1, double y1, double x2, double y2) => Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    internal static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
}
