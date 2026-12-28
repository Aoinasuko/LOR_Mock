namespace Resanagia;

// A combat target for this attack only. The furnishing remains the sole world object.
internal sealed class TrainingTarget : Actor
{
    internal TrainingTarget(Furnishing dummy)
    {
        Id = -dummy.StationItem!.Id;
        (X, Y, Z) = (dummy.X, dummy.Y, dummy.Z);
        Name = dummy.Name;
        Description = dummy.Description;
        Glyph = dummy.Glyph;
        Color = dummy.Color;
        Role = Role.Monster;
        Hostile = true;
        DefenceValue = 0;
    }

    internal static Furnishing? At(Game g, int x, int y, int z)
    {
        var furniture = Construction.At(g, x, y, z);
        return TreeFurniture.Of(furniture?.StationItem)?.Use == TreeUse.Dummy ? furniture : null;
    }

    internal static bool Accepts(Formula f) => f.Form != Shape.Gaze && !Arcana.Ground(f) &&
        f.Effects.Any(d => d.Effect is Essence.Damage or Essence.Sword);

    internal void Record(Game g, int damage, string element, bool critical)
    {
        string line = element is "" or "physical" ? Loc.T("Crown.Hit", Name, damage)
            : Loc.T("Crown.ElementHit", Name, Loc.Label(element), damage);
        g.Log(line, critical ? LogTone.Notice : LogTone.Normal);
    }

    internal static IEnumerable<TrainingTarget> InRange(Game g, int range)
    {
        foreach (var f in g.Furnishings.Values)
        {
            int distance = g.Player.Distance(f.X, f.Y, f.Z);
            if (distance > 0 && distance <= range && TreeFurniture.Of(f.StationItem)?.Use == TreeUse.Dummy &&
                g.Occupant(f.X, f.Y, f.Z) == null)
                yield return new TrainingTarget(f);
        }
    }
}
