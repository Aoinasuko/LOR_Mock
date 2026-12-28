namespace Resanagia;

public sealed class Structure_Mountain : Structure_Behavior
{
    public override bool CanPlace(StructureContext site) => site.Steep && site.Height >= 8;

    public override void CarveFloor(CarvingContext floor, FloorBrush brush)
    {
        // A side gallery runs back from the first underground landing.
        if (floor.Level != 1) return;
        int side = (WorldGen.Sample(floor.Seed, floor.SiteId, floor.Z) & 1) == 0 ? -1 : 1;
        brush.Room(3 * side, 0, 1, 1);
    }
}
