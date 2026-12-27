namespace Resanagia;

internal sealed partial class Adventure
{
    static string[] PlantPageNames() => [Ui("Overview"), Ui("Effects"), ArcText("Ecology")];

    string PlantPages(Plant plant, string notes = "")
    {
        string biomes = string.Join("・", plant.Biomes.Select(b => BiomeData.Of(b).Name));
        string info = ArcLines(
            Loc.T("Text.Flora.Describe.03", Loc.Label(plant.Type), Loc.T(plant.Fixed ? "Text.Flora.Describe.01" : "Text.Flora.Describe.02"), biomes),
            Loc.T("Text.Flora.Describe.04", plant.Days, plant.Yield),
            notes);
        if (!PlantKnowledge.KnowsEffect(P, plant))
            return ArcLines(info, Loc.T("Flora.UnknownEffect"), Loc.T("Flora.UnknownHabit"), Loc.T("Flora.Study"));

        // Use a preview only: browsing a field guide must not allocate item IDs,
        // roll effects or teach the reader the plant's propagation strategy.
        var food = Flora.Harvest(g, plant, preview: true);
        string cooked = plant.Effect == Essence.Poison && !plant.Detox ? Loc.T("Text.Flora.Describe.07") : "";
        string effects = ArcLines(PlantContacts(plant), Loc.T("ItemPage.Eat"), FoodEffects(food),
            cooked.Length == 0 ? "" : ArcText("Cooked"), cooked);
        if (!PlantKnowledge.KnowsEcology(P, plant))
            return ArcLines(info, Loc.T("Flora.UnknownHabit")) + "\f" + effects;
        return string.Join('\f', info, effects, ArcLines(ArcText("Spread"), Flora.Habit(plant),
            ArcText("Cultivation"), Loc.T("Text.Flora.Describe.04", plant.Days, plant.Yield)));
    }

    string PlantContacts(Plant plant)
    {
        if (!PlantKnowledge.KnowsEffect(P, plant)) return "";
        var lines = new List<string>();
        if (plant.OnUse) lines.Add(Loc.T("Tend.Use") + "\n" + Flora.Amount(plant.Effect, plant.Power));
        string last = "";
        foreach (var d in plant.Reactions)
        {
            string via = Loc.Label(d.Method.ToString());
            string heading = d.When switch
            {
                Trigger.Inhaled => ArcText("Inhale", via),
                Trigger.Wound => ArcText("Wound", via),
                Trigger.Heat => ArcText("Hot", via),
                Trigger.Wet => ArcText("Wet", via),
                Trigger.Internal when d.Method == Delivery.Sap => ArcText("Wound", via),
                Trigger.Internal => ArcText("Internal", via),
                _ when Exposure.Air(d.Method) => ArcText("TouchAir", via),
                _ => ArcText("Handle")
            };
            if (last != heading) lines.Add(heading);
            last = heading;
            lines.Add(ReactionText(d));
        }
        return string.Join('\n', lines);
    }
}
