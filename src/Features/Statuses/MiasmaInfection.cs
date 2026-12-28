namespace Resanagia;

internal static class MiasmaInfection
{
    internal static bool Infected(Actor target, string element) =>
        target.BodyClock?.Miasmas.Exists(m => m.Element == element) == true;

    internal static void Seed(Game g, Actor target, Essence effect, string element, int power, Actor? source, bool magic)
    {
        if (Infected(target, element) || Traits.Blocks(target, effect)) return;
        power = Math.Max(1, power);
        Infect(g, target, new(effect, element, power, StatusDefinitions.Miasma.Duration(power), -1, source?.Id, magic));
    }

    internal static void Infect(Game g, Actor target, MiasmaCurse curse)
    {
        (target.BodyClock ??= new()).Miasmas.Add(curse);
        StatusDefinitions.Miasma.Begin(g, target, new("Miasma", curse.Remaining, curse));
        if (Sim.Witnessed(g, null, target))
            g.Log(Loc.T("Miasma.Begin", target == g.Player ? Loc.T("Text.SimCombat.Who.01") : target.DisplayName(g),
                Loc.Label(curse.Element) + Loc.Label(Flora.Label(Essence.Miasma))),
                target == g.Player || target.Companion ? LogTone.Danger : LogTone.Normal);
    }

    internal static IEnumerable<Actor> Nearby(Game g, Actor carrier, Essence effect, string element)
    {
        int radius = StatusDefinitions.Miasma.SpreadRadius;
        if (radius <= 0) yield break;
        foreach (var a in g.Actors.Append(g.Player))
        {
            if (!a.Alive || a == carrier || a.Distance(carrier) > radius || a.Z != carrier.Z ||
                Infected(a, element) || Traits.Blocks(a, effect)) continue;
            if (Sim.Clear(g, carrier.X, carrier.Y, a.X, a.Y, carrier.Z)) yield return a;
        }
    }
}
