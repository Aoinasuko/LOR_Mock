using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Resanagia;

public partial class Site
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FixedPlanId;
    internal FixBuild? FixedPlan => FixedPlanId == null ? null : FixBuild.Get(FixedPlanId);
}

internal sealed partial class FixBuild
{
    internal sealed record Lot(int Z, Facility Facility, WorldGen.Plot Plot, bool Stall, bool Open, bool TreeWall, string? Stock);
    internal sealed record Link(int X, int Y, int Low, int High, bool Lift);
    internal sealed record Fixture(string Item, int X, int Y, int Z);
    sealed record Field(int X, int Y, int Width, int Height);
    enum Style { Plant, Emblem, Rug, Seat, Table, Bed }
    sealed record Decoration(int X, int Y, int Z, Style Kind);

    static readonly Dictionary<string, FixBuild> plans = [];
    internal static IEnumerable<FixBuild> Plans => plans.Values;
    internal static FixBuild Get(string id) => plans.TryGetValue(id, out var plan) ? plan :
        throw new InvalidDataException($"FixBuildDef に配置「{id}」がありません。");

    internal string Id { get; }
    internal int RadiusX { get; }
    internal int RadiusY { get; }
    internal int MinZ { get; }
    internal int MaxZ { get; }
    internal List<Lot> Lots { get; } = [];
    internal List<Link> Links { get; } = [];
    internal List<Fixture> Fixtures { get; } = [];
    readonly List<Field> fields = [];
    readonly List<Decoration> decorations = [];
    readonly HashSet<(int X, int Y, int Z)> reserved = [];
    internal bool IsReserved(int x, int y, int z) => reserved.Contains((x, y, z));

    internal static void Load()
    {
        var root = XmlData.Root("FixBuild.xml", "FixBuild");
        root.Only();
        plans.Clear();
        foreach (var row in root.Elements())
            if (row.Name != "Build" || !plans.TryAdd(row.Required("id"), new(row)))
                throw row.Error("Build 要素と一意のIDが必要です。");
    }

    internal bool UsesTownDecor => decorations.Count > 0 || Lots.Count > 0;

    internal static void ValidateAll()
    {
        foreach (var plan in Plans)
        {
            foreach (var f in plan.Fixtures)
                if (ItemDefinitions.All.GetValueOrDefault(f.Item)?.Behavior is not Item_TreeFurniture &&
                    !Workshop.Benches.Values.Any(b => b.BaseId == f.Item))
                    throw new InvalidDataException($"FixBuildDef の {plan.Id} に未定義の家具「{f.Item}」があります。");
            plan.ValidateSpawns();
        }
    }

    FixBuild(XElement row)
    {
        row.Only("id", "radiusX", "radiusY");
        Id = row.Required("id");
        RadiusX = row.Number("radiusX", 1, 23);
        RadiusY = row.Number("radiusY", 1, 18);
        foreach (var floor in row.Elements("Floor")) ReadFloor(floor);
        if (!Floors.ContainsKey(0)) throw row.Error($"「{Id}」に地表がありません。");
        MinZ = Floors.Keys.Min();
        MaxZ = Floors.Keys.Max();
        if (MaxZ - MinZ + 1 != Floors.Count) throw row.Error("階を飛ばして配置できません。");

        HashSet<string> ids = [];
        foreach (var e in row.Elements().Where(e => e.Name != "Floor"))
        {
            if (e.HasElements || !ids.Add(e.Required("id"))) throw e.Error("配置IDや子要素を確認してください。");
            int x = e.Number("x", -RadiusX, RadiusX), y = e.Number("y", -RadiusY, RadiusY);
            int z = e.Number("z", MinZ, MaxZ);
            void Reserve(int u, int v, int height, bool field = false, bool stair = false)
            {
                char symbol = Floors[height][v + RadiusY][u + RadiusX];
                if (!field && symbol is not ('.' or '=') && !(stair && symbol == 'R') ||
                    field && symbol is not (',' or 'g') ||
                    !reserved.Add((u, v, height)))
                    throw e.Error($"「{Id}」の ({u},{v},{height}) の床や重複を確認してください。");
            }
            switch (e.Name.LocalName)
            {
                case "Stall":
                case "House":
                    ReadLot(e, x, y, z);
                    break;
                case "Fixture":
                    e.Only("id", "item", "x", "y", "z");
                    Reserve(x, y, z);
                    Fixtures.Add(new(e.Required("item"), x, y, z));
                    break;
                case "Decor":
                    e.Only("id", "kind", "x", "y", "z");
                    Reserve(x, y, z);
                    decorations.Add(new(x, y, z, e.Choice<Style>("kind")));
                    break;
                case "Field":
                    e.Only("id", "x", "y", "z", "width", "height");
                    if (z != 0) throw e.Error("畑は地表に置きます。");
                    int w = e.Number("width", 1, RadiusX - x + 1), h = e.Number("height", 1, RadiusY - y + 1);
                    for (int j = y; j < y + h; j++)
                        for (int i = x; i < x + w; i++) Reserve(i, j, 0, true);
                    fields.Add(new(x, y, w, h));
                    break;
                case "Stair":
                case "Lift":
                    bool lift = e.Name == "Lift";
                    if (lift) e.Only("id", "x", "y", "z", "to");
                    else e.Only("id", "x", "y", "z");
                    if (z == MaxZ) throw e.Error("階段と昇降機の z は下側の階です。");
                    int to = lift ? e.Number("to", z + 1, MaxZ) : z + 1;
                    for (int i = z; i <= to; i++)
                    {
                        if (!lift && Links.Any(l => !l.Lift && l.X == x && l.Y == y && (l.High == z || l.Low == to) &&
                            (l.High == i || l.Low == i))) continue;
                        Reserve(x, y, i, stair: true);
                    }
                    Links.Add(new(x, y, z, to, lift));
                    break;
                case "Spawn":
                    ReadSpawn(e);
                    break;
                default: throw e.Error("不明な配置指定です。");
            }
        }
        for (int z = MinZ; z < MaxZ; ++z)
            if (!Links.Any(l => l.Low <= z && z < l.High))
                throw row.Error($"「{Id}」の {z} 階とその上階を結ぶ階段か昇降機が必要です。");
        foreach (var lot in Lots.Where(l => !l.Open))
            foreach (var (x, y, z) in reserved)
                if (lot.Z == z && Rim(lot.Plot, x, y)) throw row.Error($"「{Id}」の建物の外壁に配置が重なっています。");
    }

    static bool Rim(WorldGen.Plot p, int x, int y)
    {
        int i = x - p.Left, j = y - p.Top;
        return i >= 0 && j >= 0 && i < p.Width && j < p.Height &&
            (i == 0 || j == 0 || i == p.Width - 1 || j == p.Height - 1);
    }

    void ReadLot(XElement row, int x, int y, int z)
    {
        row.Only("id", "z", "kind", "x", "y", "width", "height", "door", "shopID", "open", "wall");
        bool stall = row.Name == "Stall";
        var shop = row.IfPresent("shopID");
        if (shop != null && row.Attribute("kind") != null)
            throw row.Error("店舗の FacilityID は ShopDef で指定してください。");
        var kind = shop == null ? row.Choice<Facility>("kind") : ShopProfiles.Resolve(row, shop);
        bool open = stall || row.Flag("open");
        if (kind == Facility.None || stall && kind is not (Facility.Market or Facility.Magic or Facility.Smith or Facility.Tavern) ||
            open && !stall && kind != Facility.Home || (string?)row.Attribute("wall") is not (null or "tree" or "normal"))
            throw row.Error("施設の種類・外壁を確認してください。");
        int w = row.Number("width", 6, RadiusX - x + 1), h = row.Number("height", 6, RadiusY - y + 1);
        int right = x + w - 1, bottom = y + h - 1;
        if (Lots.Any(p => p.Z == z && x < p.Plot.Left + p.Plot.Width && right >= p.Plot.Left &&
            y < p.Plot.Top + p.Plot.Height && bottom >= p.Plot.Top))
            throw row.Error("区画が重なっています。");
        for (int j = y; j <= bottom; j++)
            for (int i = x; i <= right; i++)
                if (Floors[z][j + RadiusY][i + RadiusX] is not ('.' or '='))
                    throw row.Error($"「{Id}」の区画 ({i},{j},{z}) に床がありません。");
        var (dx, dy) = row.Required("door") switch
        {
            "North" => (x + w / 2, y), "South" => (x + w / 2, bottom),
            "East" => (right, y + h / 2), "West" => (x, y + h / 2),
            _ => throw row.Error("door は North / South / East / West です。")
        };
        Lots.Add(new(z, kind, new(x, y, w, h, dx, dy), stall, open, (string?)row.Attribute("wall") == "tree",
            shop));
    }
}
