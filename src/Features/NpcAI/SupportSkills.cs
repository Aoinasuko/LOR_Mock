namespace Resanagia;

internal static partial class EnemySkills
{
    internal static bool Friends(Game g, Actor a, Actor b)
    {
        if (a == b) return true;
        if (a == g.Player || a.Companion) return b == g.Player || b.Companion;
        if (b == g.Player || b.Companion || a.Hostile != b.Hostile) return false;
        return a.Hostile || a.SiteId == b.SiteId && a.SiteId != 0;
    }
}
