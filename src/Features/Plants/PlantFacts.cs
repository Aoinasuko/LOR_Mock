namespace Resanagia;

// Null readers are used for a complete record. Tasting reveals effects,
// but never teaches propagation methods.
internal readonly record struct PlantFacts(Plant Plant, bool Effects, bool Ecology)
{
    internal static PlantFacts For(Plant plant, Actor? reader, bool tasted = false)
    {
        bool ecology = reader == null || PlantKnowledge.KnowsEcology(reader, plant);
        return new(plant, ecology || tasted || PlantKnowledge.KnowsEffect(reader!, plant), ecology);
    }

    internal string Habitat => Loc.T("Text.Flora.Describe.03", Loc.Label(Plant.Type),
        Loc.T(Plant.Fixed ? "Text.Flora.Describe.01" : "Text.Flora.Describe.02"),
        string.Join("・", Plant.Biomes.Select(b => BiomeData.Of(b).Name)));
    internal string Cultivation => Loc.T("Text.Flora.Describe.04", Plant.Days, Plant.Yield);
    internal string Habit => Ecology ? Flora.Habit(Plant) : Loc.T("Flora.UnknownHabit");
}
