namespace Resanagia;

public static partial class Sim
{
    internal static bool OnRoad(Tile t) => t.BridgeMaterial != null || t.Terrain is Terrain.Stairs or Terrain.Bridge or Terrain.Road;
    static int Drop(Tile from, Tile to) =>
        OnRoad(from) || OnRoad(to) || from.Aquatic || to.Aquatic ? 0 : Math.Max(0, from.Height - to.Height - 2);

    internal static bool WouldFall(Actor actor, Tile from, Tile to) =>
        Drop(from, to) > 0 && !CanFly(actor);
}
