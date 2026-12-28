using static Resanagia.Ink;
namespace Resanagia;

internal sealed partial class Adventure
{
    void Interact()
    {
        string title = Loc.T("UI.Commands.Interact.01");
        ChooseSquare(title, (x, y) =>
            ResolveSquare(title, Visible(1).Where(a => a.X == x && a.Y == y)
                .Select(a => new Row(InteractionName(a, "   "), Profile(a), () => Meet(a), a.Color)), Interact), CloseMenu);
    }
    void Meet(Actor a)
    {
        if (Perception.Hidden(g, a)) { g.Log(Loc.T("Log.Commands.Meet.01")); return; }
        var menu = new List<Row>();
        string data = Profile(a);
        if (a.Detained) { CaptiveMenu(a); return; }
        if (a.Unconscious) menu.Add(new(Loc.T("UI.Commands.Meet.01"), data, null, Coral));
        else
        {
            RoadActions(a, menu);
            if (a.Role == Role.Animal && !a.Companion && a.CaravanId == 0)
                menu.Add(new(Loc.T("UI.Commands.Meet.02"), Loc.T("UI.Commands.Meet.03", Talents.Level(P, Talent.Taming), TameChance(a)) + data, () => Act(() => Society.Tame(g, a)), Moss));
            if (a.Companion && !a.Hostile && a.CanBePet)
                menu.Add(new(Loc.T("Interaction.NamePet"), Loc.T("Interaction.PetHint") + "\n\n" + data, () => NamePet(a), Aqua));
            if (!a.Hostile && Justice.Refuses(g, a))
                menu.Add(new(a.Flight != null ? Loc.T("UI.Commands.Meet.04") : Loc.T("UI.Commands.Meet.05"),
                    (a.Flight != null ? Loc.T("UI.Commands.Meet.06") : Loc.T("UI.Commands.Meet.07")) +
                    "\n\n" + data, null, Coral));
            else if (!a.Hostile && a.Role != Role.Beast)
            {
                if (a.Role == Role.Captive) menu.Add(new(Loc.T("UI.Commands.Meet.08"), data, () => Act(() => Society.Rescue(g, a)), Aqua));
                else if (a.Role != Role.Animal && !(a.Role == Role.Monster && Family.Child(a)))
                    menu.Add(new(Loc.T("UI.Commands.Meet.09"), UniqueNPC.Greeting(a) + Society.ConversationHint(g, a) + "\n\n" + data,
                        () => Act(() => Society.Talk(g, a)), Aqua));
                bool open = a.Facility == Facility.None || g.Site(a.SiteId)?.IsTown != true || Society.Serving(g, a);
                if (open) InformantActions(a, menu);
                bool closed = Resanagia.Doors.ShopClosed(g, a);
                if (!closed && open) menu.AddRange(ServiceRows(a, null));
                if (closed)
                    menu.Add(new(Loc.T("ShopHours.Closed"), ShopProfiles.For(g, a).Hours, null, Dim));
                else if (open && a.Role == Role.Merchant)
                {
                    MarketActions(a, menu);
                    if (a.Facility == Facility.Magic) MageCharge(a, menu);
                    menu.Add(new(Loc.T("UI.Commands.Meet.10"), data, () => Identify(false, () => Meet(a))));
                }
                if (open && a.Role == Role.Recruit && !a.Companion) menu.Add(new(Loc.T("UI.Commands.Meet.11"), data, () => Act(() => Society.Recruit(g, a)), Moss));
                TownServices(a, menu);
                if (a.Companion || a.Role != Role.Animal) menu.Add(new(Loc.T("UI.Commands.Meet.13"), data, () => Act(() => Society.Gift(g, a))));
            }
            if (!Justice.Refuses(g, a))
            {
                CookingLesson(a, menu);
                SmithingLesson(a, menu);
                ErrandActions(a, menu);
                ConstructionActions(a, menu);
                FamilyActions(a, menu);
            }
        }
        CaptureOptions(a, menu);
        Item? weapon = P.Weapon is { Durability: > 0 } ? P.Weapon :
            Gear.At(P, WearSlot.OffHand) is { Durability: > 0 } left ? left : null;
        string aim = CreatureLore.Certain(g, a) ? Loc.T("UI.Commands.Meet.14", Sim.PhysicalContest(P, a, weapon).Chance) : Loc.T("UI.Commands.Meet.15");
        menu.Add(new(Loc.T("UI.Commands.Meet.16"), aim + "\n\n" + data, () => Attack(a, false), Coral));
        Open(InteractionName(a, "   /   ") + "   " + FacilityLabel(a), menu);
    }
}
