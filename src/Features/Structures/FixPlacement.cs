namespace Resanagia;

internal sealed partial class FixBuild
{
    internal void Build(Game g, Site site, Biome biome, Heritage.Suite? decor)
    {
        site.FixedPlanId = Id;
        (site.RadiusX, site.RadiusY, site.MinZ, site.MaxZ) = (RadiusX, RadiusY, MinZ, MaxZ);
        Paint(g, site, biome, decor);
        int sx = site.X, sy = site.Y;
        foreach (var field in fields)
            Farming.VillageField(g, site, sx + field.X, sy + field.Y, field.Width, field.Height);
        foreach (var l in Links)
        {
            if (l.Lift) Storeys.Lift(g, sx + l.X, sy + l.Y, l.Low, l.High);
            else WorldGen.ConnectLevels(g, sx + l.X, sy + l.Y, l.Low, 1);
        }
        if (decor != null)
            foreach (var d in decorations)
            {
                var design = d.Kind switch
                {
                    Style.Emblem => decor.Emblem, Style.Plant => decor.Plant,
                    Style.Rug => decor.Rug, Style.Table => decor.Table,
                    Style.Seat => decor.Seat, _ => decor.Bed
                };
                g.Interiors.Add(Game.Index(sx + d.X, sy + d.Y, d.Z), design.Id);
            }
        foreach (var f in Fixtures)
        {
            if (Workshop.Benches.Values.FirstOrDefault(b => b.BaseId == f.Item) is { } bench)
                Workstations.Install(g, bench.Create(g), sx + f.X, sy + f.Y, f.Z, 0, site.Id);
            else if (!TreeFurniture.Place(g, site, f.X, f.Y, f.Z, f.Item))
                throw new InvalidDataException(Loc.T("Runtime.FixPlacement.Build.01", Id, f.Item, f.X, f.Y, f.Z));
        }
    }

    void PaintLots(Game g, Site site, int z, Heritage.Suite? decor)
    {
        foreach (var lot in Lots.Where(l => l.Z == z))
        {
            var p = lot.Plot;
            long zone = lot.Guild == null ? 0 : Guilds.AssignRoom(site, p, z, lot.Guild);
            for (int y = p.Top; y < p.Top + p.Height; ++y)
                for (int x = p.Left; x < p.Left + p.Width; ++x)
                {
                    var tile = g.At(site.X + x, site.Y + y, z);
                    if (Rim(p, x, y))
                    {
                        if (lot.Open) continue;
                        if (x == p.DoorX && y == p.DoorY) tile.Terrain = Terrain.Door;
                        else if (lot.TreeWall) Storeys.TreeWall(g, site.X + x, site.Y + y, z);
                        else tile.Terrain = Terrain.Wall;
                        continue;
                    }
                    tile.Facility = lot.Facility;
                    tile.Terrain = Terrain.Floor;
                    tile.Stall = lot.Stall;
                    tile.StockProfile = lot.Stock;
                    if (zone != 0) tile.ShopZone = zone;
                }
            if (decor == null) continue;
            if (!lot.Stall)
            {
                Heritage.Furnish(g, site, decor, lot.Facility, p, z);
                continue;
            }
            // The back corners carry the town's heraldry and a local furnishing.
            for (int side = 0; side <= 1; side++)
            {
                int left = p.Left + 1, right = p.Left + p.Width - 2;
                int top = p.Top + 1, bottom = p.Top + p.Height - 2;
                int x = p.DoorX < left ? right : p.DoorX > right ? left : side == 0 ? left : right;
                int y = p.DoorY < top ? bottom : p.DoorY > bottom ? top : side == 0 ? top : bottom;
                if (IsReserved(x, y, z) || HasSpawn(x, y, z)) continue;
                var decoration = side == 0 ? decor.Emblem : lot.Facility == Facility.Tavern ? decor.Table : decor.Plant;
                g.Interiors.Add(Game.Index(site.X + x, site.Y + y, z), decoration.Id);
            }
        }
    }
}
