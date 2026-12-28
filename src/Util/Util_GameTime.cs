namespace Resanagia;

internal static class Util_GameTime
{
    internal const int MinutesPerHour = 60;
    internal const int HoursPerDay = 24;
    internal const int MinutesPerDay = HoursPerDay * MinutesPerHour;
    internal static long TotalMinutes(long days, int minutes) => days * MinutesPerDay + minutes;
    internal static int Hour(long minutes) => (int)(minutes / MinutesPerHour % HoursPerDay);
    internal static int Minute(long minutes) => (int)(minutes % MinutesPerHour);
}
