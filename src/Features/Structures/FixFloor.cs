using System.Xml.Linq;

namespace Resanagia;

internal sealed partial class FixBuild
{
    internal Dictionary<int, string[]> Floors { get; } = [];

    internal void ReadFloor(XElement row)
    {
        // Floor is a text grid. Unlike an attribute-only definition it has a
        // meaningful body, with indentation allowed around (not in) each row.
        if (row.Name != "Floor" || row.HasElements || row.Attributes().Any(a => a.Name != "z"))
            throw row.Error(Loc.T("Runtime.FixFloor.ReadFloor.01", Id));
        int z = row.Number("z", Game.MinZ, Game.MaxZ);
        int width = RadiusX * 2 + 1, height = RadiusY * 2 + 1;
        string[] lines = row.Value.ReplaceLineEndings("\n").Trim(' ', '\t', '\n').Split('\n');
        if (lines.Length != height)
            throw row.Error(Loc.T("Runtime.FixFloor.ReadFloor.02", Id, z, height, lines.Length));
        for (int y = 0; y < height; y++)
        {
            string line = lines[y] = lines[y].Trim(' ', '\t');
            if (line.Length != width)
                throw row.Error(Loc.T("Runtime.FixFloor.ReadFloor.03", Id, z, y + 1, width, line.Length));
            for (int x = 0; x < width; x++)
                if (!".=#XoOP+R^g,Y:?v_".Contains(line[x]))
                    throw row.Error(Loc.T("Runtime.FixFloor.ReadFloor.04", Id, z, y + 1, x + 1, line[x]));
        }
        if (!Floors.TryAdd(z, lines)) throw row.Error(Loc.T("Runtime.FixFloor.ReadFloor.05", Id, z));
    }

    internal void Paint(Game g, Site site, Biome biome, Heritage.Suite? decor)
    {
        int ground = g.At(site.X, site.Y).Height;
        foreach (var (z, lines) in Floors.OrderBy(f => f.Key))
        {
            for (int j = 0; j < lines.Length; j++)
                for (int i = 0; i < lines[j].Length; i++)
                {
                    char symbol = lines[j][i];
                    if (symbol == '_') continue;
                    int x = site.X - RadiusX + i, y = site.Y - RadiusY + j;
                    if (symbol == 'v')
                    {
                        // Stop a shaft above a room, a closed landing or solid
                        // rock. Lots on the lower storey have already been painted.
                        var landing = g.At(x, y, z - 1 - g.DropDepth(x, y, z - 1));
                        if (!landing.Passable || landing.Facility != Facility.None || landing.Terrain == Terrain.Door)
                            continue;
                    }
                    var tile = new Tile
                    {
                        Biome = biome, SiteId = site.Id, Height = ground + 4 * z,
                        Terrain = symbol switch
                        {
                            '#' => Terrain.Wall, '^' => Terrain.Rock, 'R' => Terrain.Road,
                            '+' => Terrain.Door, 'g' => Terrain.Ground, ',' => Terrain.Grass,
                            'Y' => Terrain.Tree, ':' => Terrain.Berry, 'v' => Terrain.Chasm,
                            '?' or 'P' => (WorldGen.Sample(g.Seed, x, y) % 12) switch
                            {
                                0 or 1 => Terrain.Tree, 2 => Terrain.Berry, _ => Terrain.Grass
                            },
                            _ => Terrain.Floor
                        }
                    };
                    long key = Game.Index(x, y, z);
                    if (z == 0) g.Surface[key] = tile;
                    else g.Levels.Add(key, tile);

                    if (symbol == '=' || z > 0 && symbol is 'X' or 'O' or '+')
                    {
                        tile.Terrain = z > 0 ? Terrain.Chasm : Terrain.Ground;
                        Storeys.SturdyFloor(g, x, y, z);
                        if (symbol == '+') tile.Terrain = Terrain.Door;
                    }
                    switch (symbol)
                    {
                        case 'X': Storeys.TreeWall(g, x, y, z); break;
                        case 'O' or 'P': Storeys.TreePillar(g, x, y, z); break;
                        case 'o': tile.Pillar = "granite"; break;
                    }
                }
            PaintLots(g, site, z, decor);
        }
    }
}
