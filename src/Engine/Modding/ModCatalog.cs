using System.Xml.Linq;

namespace Resanagia;

// Read manifests without loading any code. Both the startup loader and the title
// screen use the same resolver so that a preview cannot silently change on restart.
internal sealed class ModCatalog
{
    internal sealed record Requirement(string Id, Version? Minimum)
    {
        public override string ToString() => Minimum == null ? Id :
            $"{Id} >= {Minimum.ToString(Minimum.Revision > 0 ? 4 : Minimum.Build > 0 ? 3 : 2)}";
    }

    internal sealed class Entry(string directory, XElement mod, XElement? setting)
    {
        public string Id { get; } = mod.Required("id");
        public string Name => (string?)mod.Attribute("name") ?? Id;
        public string Revision { get; } = mod.Attribute("version") == null ? "1" : mod.Required("version");
        public string Directory { get; } = directory;
        public bool WithCode { get; } = HasLibrary(directory);
        public int? Api { get; } = mod.Attribute("apiVersion") == null ? null : mod.Number("apiVersion", 1, int.MaxValue);
        public int Order { get; } = setting?.Attribute("order") != null ? setting.Number("order", -100000, 100000) :
            mod.Attribute("order") != null ? mod.Number("order", -100000, 100000) : 0;
        readonly bool enabled = setting?.Attribute("enabled") != null ? setting.Flag("enabled") :
            mod.Attribute("enabled") == null || mod.Flag("enabled");
        readonly bool allowed = setting?.Flag("code") == true;
        bool? selected;
        public bool Enabled => selected ?? enabled;
        public bool Allowed => selected == null ? allowed : Enabled && WithCode;
        public bool Changed => enabled != Enabled || allowed != Allowed;
        public readonly List<Requirement> Requires = [];
        public readonly List<string> Conflicts = [];
        public ContentPack Pack => new(Id, Directory, Allowed) { Revision = Revision };

        static bool HasLibrary(string folder)
        {
            string path = Path.Combine(folder, "Assemblies");
            return System.IO.Directory.Exists(path) && System.IO.Directory.EnumerateFiles(path, "*.dll").Any();
        }

        public void SetEnabled(bool value, bool trustCode = false)
        {
            if (value && WithCode && !trustCode) throw new InvalidOperationException(Id);
            selected = value;
        }
    }

    readonly string core, path;
    readonly XElement settings;
    public readonly List<Entry> Entries = [];
    public bool Dirty => Entries.Any(e => e.Changed);

    internal ModCatalog(string root)
    {
        core = ContentPacks.CorePath(root);
        string mods = ContentPacks.ModsPath(root);
        path = Path.Combine(mods, "ModList.xml");
        settings = File.Exists(path) ? XmlData.ReadFile(path) : new XElement("Mods");
        if (settings.Name != "Mods") throw settings.Error(Loc.Text("Runtime.ModCatalog.Init.01"));
        settings.Only();
        var overrides = new Dictionary<string, XElement>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in Rows(settings))
        {
            row.Only("id", "enabled", "order", "code");
            if (!overrides.TryAdd(row.Required("id"), row)) throw row.Error(Loc.Text("Runtime.ModCatalog.Init.02"));
        }
        if (!Directory.Exists(mods)) return;

        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Core" };
        foreach (string folder in Directory.EnumerateDirectories(mods).Order(StringComparer.Ordinal))
        {
            string file = Path.Combine(folder, "Mod.xml");
            if (!File.Exists(file)) continue;
            var entry = XmlData.ReadFile(file);
            if (entry.Name != "Mod") throw entry.Error(Loc.Text("Runtime.ModCatalog.Init.03"));
            entry.Only("id", "order", "enabled", "version", "name", "apiVersion");
            string id = entry.Required("id");
            if (!id.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-') || !ids.Add(id))
                throw entry.Error(Loc.T("Runtime.ModCatalog.Init.04", id));
            var item = new Entry(folder, entry, overrides.GetValueOrDefault(id));
            HashSet<XName> sections = [];
            foreach (var section in entry.Elements())
            {
                if (section.Name != "Requires" && section.Name != "Conflicts")
                    throw section.Error(Loc.Text("Runtime.ModCatalog.Init.05"));
                if (!sections.Add(section.Name)) throw section.Error(Loc.T("Runtime.ModCatalog.Init.06", section.Name));
                section.Only();
                HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);
                foreach (var req in Rows(section))
                {
                    var target = req.Required("id");
                    if (!seen.Add(target)) throw req.Error(Loc.T("Runtime.ModCatalog.Init.07", target));
                    if (section.Name == "Conflicts")
                    {
                        req.Only("id");
                        item.Conflicts.Add(target);
                        continue;
                    }
                    req.Only("id", "minVersion");
                    Version? minimum = null;
                    if (req.Attribute("minVersion") != null)
                        minimum = ParseVersion(req.Required("minVersion")) ?? throw req.Error(Loc.Text("Runtime.ModCatalog.Init.08"));
                    item.Requires.Add(new(target, minimum));
                }
            }
            Entries.Add(item);
        }
        Entries.Sort((a, b) => a.Order == b.Order ? string.CompareOrdinal(a.Id, b.Id) : a.Order.CompareTo(b.Order));
    }

    static Version? ParseVersion(string value)
    {
        if (!Version.TryParse(value.Contains('.') ? value : value + ".0", out var v)) return null;
        return new Version(v.Major, v.Minor, Math.Max(0, v.Build), Math.Max(0, v.Revision));
    }

    // Catalog validation can run before Loc is loaded. Keep the boot error in
    // Japanese; when opened from the title screen the same errors follow Loc.
    static InvalidDataException Error(string key, string japanese, params object[] args) =>
        new(Loc.Keys.ContainsKey("Mods." + key) ? Loc.T("Mods." + key, args) : string.Format(japanese, args));

    static IEnumerable<XElement> Rows(XElement list)
    {
        foreach (var row in list.Elements())
        {
            if (row.Name != "li" || row.HasElements) throw row.Error(Loc.T("Runtime.ModCatalog.Rows.01", list.Name));
            yield return row;
        }
    }

    internal List<ContentPack> Resolve()
    {
        string xml = Path.Combine(core, "XML");
        if (!Directory.Exists(xml)) throw new InvalidDataException(Loc.T("Runtime.ModCatalog.Resolve.01", xml));
        var active = Entries.Where(m => m.Enabled).ToList();
        var versions = active.ToDictionary(m => m.Id, m => m.Revision, StringComparer.OrdinalIgnoreCase);
        versions.Add("Core", Store.Version);
        foreach (var mod in active)
        {
            if (mod.Api is int api && api != ModApi.Version)
                throw Error("BadApi", Loc.Text("Runtime.ModCatalog.Resolve.02"), mod.Id, api, ModApi.Version);
            if (!mod.Allowed && mod.WithCode)
                throw Error("Untrusted", Loc.Text("Runtime.ModCatalog.Resolve.03"), mod.Id);
            foreach (var req in mod.Requires)
            {
                if (!versions.TryGetValue(req.Id, out string? revision))
                    throw Error("Missing", Loc.Text("Runtime.ModCatalog.Resolve.04"), mod.Id, req.Id);
                if (req.Minimum != null && (ParseVersion(revision) is not { } v || v < req.Minimum))
                    throw Error("TooOld", Loc.Text("Runtime.ModCatalog.Resolve.05"), mod.Id, req.ToString(), revision);
            }
            foreach (var incompatible in mod.Conflicts)
                if (versions.ContainsKey(incompatible))
                    throw Error("Conflict", Loc.Text("Runtime.ModCatalog.Resolve.06"), mod.Id, incompatible);
        }

        List<ContentPack> result = [new("Core", core, false)];
        var loaded = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Core" };
        // Preserve order + ordinal ID as the tie breaker among ready mods.
        while (active.Count > 0)
        {
            int index = active.FindIndex(m => m.Requires.All(r => loaded.Contains(r.Id)));
            if (index < 0)
                throw Error("Cycle", Loc.Text("Runtime.ModCatalog.Resolve.07"), string.Join(", ", active.Select(m => m.Id)));
            result.Add(active[index].Pack);
            loaded.Add(active[index].Id);
            active.RemoveAt(index);
        }
        return result;
    }

    public void Save()
    {
        Resolve();
        if (!Dirty) return;
        var xml = new XElement(settings);
        if (!XNode.DeepEquals(settings, File.Exists(path) ? XmlData.ReadFile(path) : new XElement("Mods")))
            throw Error("Changed", Loc.Text("Runtime.ModCatalog.Save.01"));
        foreach (var item in Entries.Where(m => m.Changed))
        {
            var row = xml.Elements("li").FirstOrDefault(e => string.Equals(e.Required("id"), item.Id, StringComparison.OrdinalIgnoreCase));
            if (row == null)
            {
                row = new XElement("li", new XAttribute("id", item.Id));
                xml.Add(row);
            }
            row.SetAttributeValue("enabled", item.Enabled);
            row.SetAttributeValue("code", item.Allowed ? "true" : null);
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp = path + ".tmp";
        xml.Save(temp);
        if (File.Exists(path)) File.Replace(temp, path, path + ".bak");
        else File.Move(temp, path);
    }
}
