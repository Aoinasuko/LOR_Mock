namespace Resanagia;

internal static partial class EnemySkills
{
    internal static string Label(string name) => FixedFormulas.Is(Kind.Book, name) ? Loc.Label(name) :
        Loc.Xml("EnemySkills", name, "name", Loc.Label(SharedEffects.SkillName(name)));

    // Planning and execution both resolve a book action before consulting the world's generated names.
    internal static Formula? SpellFor(Game game, Actor caster, string id)
    {
        if (FixedFormulas.Is(Kind.Book, id)) return FixedFormulas.Spell(game, id);
        if (Custom(id) || !caster.SpellRanks.ContainsKey(id) && caster.Schools?.ContainsKey(id) != true) return null;
        return Discipline.Spell(game, id);
    }

    internal static IEnumerable<string> KnownMoves(Game g, Actor a)
    {
        foreach (string name in a.Skills) yield return Label(name);
        if (a.LearnedArts.Count > 0)
            foreach (var art in g.Arts)
                if (a.LearnedArts.Contains(art.Id)) yield return art.Name;
    }

    internal static void LearnHistory(Game g, Actor a, int spells, int arts)
    {
        if (a == g.Player || spells <= 0 && arts <= 0) return;
        // Sample independently from the world generation stream. Ancient manuals
        // remain undiscovered until somebody actually finds and reads one.
        if (spells > 0)
        {
            var rng = ModApi.RandomFor(g, "Core.EnemySkills.Spells", a.Id, g.Year);
            var pool = Discipline.Spells(g).DistinctBy(f => f.Name)
                .Where(f => !a.Skills.Contains(f.Name))
                .OrderByDescending(f => Faiths.Cost(a, f.Cost) <= a.MaxMp)
                .ThenByDescending(f => f.Offensive || Arcana.Heals(f))
                .ThenByDescending(f => f.SiteId == a.SiteId).ThenBy(_ => rng.Next());
            foreach (var f in pool.Take(rng.Next(spells + 1)))
            {
                Arcana.Study(a, f);
                a.Skills.Add(f.Name);
                a.SpellRanks[f.Name] = Math.Clamp(1 + (a.Level - 1) / 10, 1, 5);
            }
        }
        if (arts > 0)
        {
            var rng = ModApi.RandomFor(g, "Core.EnemySkills.Arts", a.Id, g.Year);
            var pool = g.Arts.Where(t => t.Ability == null && !t.Ancient && t.Year <= g.Year && !a.LearnedArts.Contains(t.Id))
                .OrderByDescending(t => MartialArts.ReadyGear(a, t))
                .ThenByDescending(t => t.SiteId == a.SiteId).ThenBy(_ => rng.Next());
            foreach (var art in pool.Take(rng.Next(arts + 1))) a.LearnedArts.Add(art.Id);
        }
    }
}
