using System.Xml.Linq;
using System.Text.Json.Serialization;

namespace Resanagia;

public partial class Actor
{
    // Persist the distinction through marriage, relocation and succession.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? UniqueNpcId;
}

internal static class UniqueNPC
{
    internal sealed record Profile(string Id, string Name, CreatureDefinition Species, string Description, string Background, int Color,
        int Age, Sex Sex, int Level, string[] Skills, Dictionary<string, int> PersonalityValues, string Greeting, string[] ExtraTraits, char Glyph,
        CreatureDefinitions.Offsets SkillOffsets, string AttackSet)
    {
        internal void Apply(Actor a)
        {
            a.UniqueNpcId = Id;
            a.Glyph = Glyph;
            a.AttackSet = AttackSet;
            SkillOffsets.ApplyCombat(a);
            a.Wits = Intellect.High;
            a.Sex = Sex;
            a.Ancestry = null;
            Family.SetRates(a);
            a.Skills = [.. Skills];
            a.Traits.UnionWith(ExtraTraits);
            foreach (var axis in Personality.Axes)
                a.PersonalityValues[axis.Id] = PersonalityValues.GetValueOrDefault(axis.Id);
        }
    }

    internal static string BossId { get; private set; } = "";
    static XElement[] residents = [];
    static readonly Dictionary<string, Profile> profiles = [];

    internal static Profile? Find(string id) => profiles.GetValueOrDefault(id);
    internal static string Greeting(Actor a) => a.UniqueNpcId is { } id && Find(id) is { } profile
        ? profile.Greeting + "\n" : "";

    // Boss anatomy must be registered before races and skills. Resident
    // profiles resolve their references once all of those tables are ready.
    internal static XElement ReadBoss(XElement root)
    {
        if (root.Elements("Boss").Count() != 1) throw root.Error(Loc.Text("Runtime.UniqueNPC.ReadBoss.01"));
        var boss = root.Element("Boss")!;
        BossId = boss.Required("id");
        if (BossId == "random") throw boss.Error(Loc.Text("Runtime.UniqueNPC.ReadBoss.02"));
        residents = root.Elements("Resident").ToArray();
        return boss;
    }

    internal static void LoadResidents()
    {
        profiles.Clear();
        foreach (var row in residents)
        {
            if (row.Name != "Resident" || row.Elements().Any(x => x.Name != "SkillOffset" || x.HasElements)) throw row.Error(Loc.Text("Runtime.UniqueNPC.LoadResidents.01"));
            row.Only("id", "glyph", "isUnique", "name", "species", "color", "age", "sex", "baseLevel", "skills", "attacks", "personalityValues", "traits", "description", "background", "greeting");
            string id = row.Required("id");
            string Label(string field) => Loc.Xml("UniqueNPC", id, field, row.Required(field));
            if (id == "random" || id == BossId || profiles.ContainsKey(id) || profiles.Values.Any(p => p.Name == Label("name")))
                throw row.Error(Loc.T("Runtime.UniqueNPC.LoadResidents.02", id));
            string kind = row.Required("species");
            var residentType = CreatureDefinitions.TownRaces.FirstOrDefault(p => p.Type.Name == kind)?.Type
                ?? throw row.Error(Loc.T("Runtime.UniqueNPC.LoadResidents.03", kind));
            string rgb = row.Required("color");
            if (!Util_Color.TryParseRgb(rgb, out int color)) throw row.Error(Loc.Text("Runtime.UniqueNPC.LoadResidents.04"));
            var skills = ((string?)row.Attribute("skills") ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (skills.Distinct().Count() != skills.Length ||
                skills.Any(s => !EnemySkills.Names.Contains(s) && !FixedFormulas.Is(Kind.Book, s)))
                throw row.Error(Loc.Text("Runtime.UniqueNPC.LoadResidents.05"));
            Dictionary<string, int> personalityValues = [];
            foreach (var part in ((string?)row.Attribute("personalityValues") ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                var pair = part.Split(':');
                if (pair.Length != 2 || !Personality.Axes.Any(a => a.Id == pair[0]) ||
                    !int.TryParse(pair[1], out int n) || n is < -100 or > 100 || !personalityValues.TryAdd(pair[0], n))
                    throw row.Error(Loc.T("Runtime.UniqueNPC.LoadResidents.06", part));
            }
            profiles.Add(id, new(id, Label("name"), residentType, Label("description"), Label("background"), color,
                row.Number("age", 18, 9999), row.Choice<Sex>("sex"), row.Number("baseLevel", 1, ItemLevels.MaxLevel),
                skills, personalityValues, Label("greeting"), Traits.Read(row), row.Attribute("glyph") == null ? residentType.Glyph : row.Glyph(),
                CreatureDefinitions.ReadOffsets(row, false), AttackMethods.SetId(row, residentType.Attacks)));
        }
    }
}
