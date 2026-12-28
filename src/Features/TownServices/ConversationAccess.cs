namespace Resanagia;

internal static class ConversationAccess
{
    // Assigned posts, quest turn-ins and casual speech deliberately have
    // different restrictions. Keep the board independent of the speaker.
    static bool InReach(Game g, Actor npc) => npc.Distance(g.Player) <= 1 && npc.Sleep <= 0;

    internal static bool WithinSpeakingRange(Game g, Actor npc) =>
        !g.Player.Unconscious && npc.Alive && !npc.Hostile && !npc.Unconscious && InReach(g, npc);

    internal static bool CanDiscuss(Game g, Actor npc) => InReach(g, npc) &&
        !Perception.Hidden(g.Player, npc) && !Sim.Immobilized(npc) && !Justice.Refuses(g, npc);

    internal static bool CanServe(Game g, Actor npc) =>
        g.Player.Alive && !g.Player.Unconscious && npc.Alive && !npc.Hostile &&
        !npc.Detained && !npc.Companion && CanDiscuss(g, npc) && Society.AtPost(g, npc) && Sim.CanSee(g, npc);

    internal static bool CanServe(Game g, Actor npc, Facility facility) =>
        npc.Facility == facility && CanServe(g, npc);
}
