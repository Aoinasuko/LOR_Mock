namespace Resanagia;

internal static class Shortcuts
{
    // A layout-independent command ID for @, also used by saved bindings and favorites.
    public const Keys Civic = Keys.Shift | Keys.D2;

    // These immutable logical codes identify handlers in ExecuteField, the
    // action menu, saved shortcuts and favorites. Physical keys come from XML.
    enum BuiltinCommand
    {
        Inventory = (int)(Keys.I),
        Use = (int)(Keys.A),
        Pickup = (int)(Keys.G),
        Inspect = (int)(Keys.X),
        Tend = (int)(Keys.T),
        Throw = (int)(Keys.Shift | Keys.F),
        Interact = (int)(Keys.Shift | Keys.I),
        Eat = (int)(Keys.E),
        Drink = (int)(Keys.Q),
        Read = (int)(Keys.R),
        Rest = (int)(Keys.Shift | Keys.R),
        Wait = (int)(Keys.Space),
        Spells = (int)(Keys.M),
        Shoot = (int)(Keys.F),
        Quiver = (int)(Keys.Shift | Keys.O),
        Health = (int)(Keys.H),
        Search = (int)(Keys.S),
        Disarm = (int)(Keys.C),
        Equipment = (int)(Keys.W),
        Abilities = (int)(Keys.N),
        Party = (int)(Keys.Shift | Keys.P),
        Worship = (int)(Keys.P),
        Atlas = (int)(Keys.Shift | Keys.M),
        Travel = (int)(Keys.U),
        Guide = (int)(Keys.V),
        Boat = (int)(Keys.Y),
        Civic = (int)(Shortcuts.Civic),
        Requests = (int)(Keys.Shift | Keys.J),
        Ascend = (int)(Keys.PageUp),
        Descend = (int)(Keys.PageDown),
        Actions = (int)(Keys.Enter),
        Nearby = (int)(Keys.Tab),
        Dig = (int)(Keys.Shift | Keys.D),
        Dip = (int)(Keys.Shift | Keys.B),
        Drop = (int)(Keys.D),
        Zap = (int)(Keys.Z),
        Mining = (int)(Keys.D1),
        Build = (int)(Keys.B),
        Craft = (int)(Keys.Shift | Keys.C),
        Journal = (int)(Keys.J),
        History = (int)(Keys.Shift | Keys.H),
        Log = (int)(Keys.L),
        Fish = (int)(Keys.Shift | Keys.G),
        Target = (int)(Keys.Shift | Keys.T),
        Retire = (int)(Keys.Shift | Keys.Q),
        Save = (int)(Keys.Shift | Keys.S),
    }

    public static (string Name, Keys Command)[] Actions { get; private set; } = [];
    public static string Allowed => Loc.T("UI.Shortcuts.Allowed.01");

    static Dictionary<Keys, string> names = [];
    static Dictionary<Keys, Keys> defaults = [];
    static Dictionary<Keys, Keys> commands = [];

    public static Keys Default(Keys command) => defaults.GetValueOrDefault(command, command);

    static Keys Parse(string text)
    {
        if (text is "@" or ";" or "/") return text switch { "@" => Civic, ";" => Keys.X, _ => Keys.L };
        if (text is "Space" or "Tab" or "Enter" or "PageUp" or "PageDown") return Enum.Parse<Keys>(text);
        if (text.Length == 1 && char.IsAsciiDigit(text[0])) return Keys.D0 + (text[0] - '0');
        bool shift = text.StartsWith("Shift+", StringComparison.Ordinal);
        string letter = shift ? text[6..] : text;
        return letter.Length == 1 && char.IsAsciiLetter(letter[0])
            ? (Keys.A + (char.ToUpperInvariant(letter[0]) - 'A')) | (shift ? Keys.Shift : Keys.None)
            : Keys.None;
    }

    internal static void Load(System.Xml.Linq.XElement root)
    {
        Dictionary<Keys,string> labels = [];
        Dictionary<Keys,Keys> byKey = [], byCommand = [];
        foreach (var row in root.Elements().Where(e => e.Flag("builtin")))
        {
            row.Only("id", "builtin", "key", "labelKey");
            string id = row.Required("id");
            if (row.HasElements || !Enum.TryParse<BuiltinCommand>(id, true, out var action) ||
                !string.Equals(action.ToString(), id, StringComparison.OrdinalIgnoreCase) || !Enum.IsDefined(action))
                throw row.Error(Loc.T("Runtime.ActionDefinitions.Load.01", id));
            var command = (Keys)action;
            if (!labels.TryAdd(command, Loc.T(row.Required("labelKey"))))
                throw row.Error(Loc.T("Runtime.ActionDefinitions.Load.01", id));
            var key = Parse(row.Required("key"));
            if (key == Keys.None || !byKey.TryAdd(key, command))
                throw row.Error(Loc.T("Runtime.ActionDefinitions.Load.02", row.Required("key")), "key");
            byCommand.Add(command, key);
        }
        foreach (var action in Enum.GetValues<BuiltinCommand>())
            if (!labels.ContainsKey((Keys)action)) throw root.Error(Loc.T("Runtime.ActionDefinitions.Load.01", action));
        Actions = labels.Select(pair => (pair.Value, pair.Key)).ToArray();
        names = labels;
        defaults = byCommand;
        commands = byKey;
    }

    // Both custom bindings and XML actions use free shifted letters or digits.
    internal static bool Available(Keys key)
    {
        if (commands.ContainsKey(key)) return false;
        if (key >= Keys.D0 && key <= Keys.D9) return true;
        var letter = key & Keys.KeyCode;
        return (key & Keys.Modifiers) == Keys.Shift && letter >= Keys.A && letter <= Keys.Z;
    }

    public static string Label(Keys key)
    {
        if (key == Keys.None) return Loc.T("UI.Shortcuts.Label.01");
        if (key == Civic) return "@";
        if (key == Keys.X) return ";";
        if (key == Keys.L) return "/";
        if (key is Keys.T or Keys.D or Keys.Z or Keys.S or Keys.C or Keys.H or Keys.G or Keys.F or Keys.E or Keys.Q or Keys.M or Keys.P or Keys.R) return key.ToString().ToLowerInvariant();
        if (key == Keys.PageUp) return "PgUp";
        if (key == Keys.PageDown) return "PgDn";
        var code = key & Keys.KeyCode;
        var name = code >= Keys.D0 && code <= Keys.D9 ? (code - Keys.D0).ToString() : code.ToString();
        return (key & Keys.Shift) != 0 ? "Shift+" + name : name;
    }

    public static string Assign(Dictionary<Keys, Keys> bindings, Keys command, Keys shortcut)
    {
        if (!names.ContainsKey(command)) return Loc.T("UI.Shortcuts.Assign.01");
        if (commands.TryGetValue(shortcut, out var action)) return Loc.T("UI.Shortcuts.Assign.02", names[action]);
        if (!Available(shortcut)) return Loc.T("UI.Shortcuts.Assign.03");
        foreach (var (other, key) in bindings)
            if (key == shortcut && names.TryGetValue(other, out var name))
                return Loc.T("UI.Shortcuts.Assign.04", Label(key), name);
        bindings[command] = shortcut;
        return "";
    }

    public static Keys Resolve(Dictionary<Keys, Keys> bindings, Keys input)
    {
        if (bindings.Count > 0 && Available(input))
            foreach (var (command, shortcut) in bindings)
                if (shortcut == input && names.ContainsKey(command)) return command;
        if (commands.TryGetValue(input, out var assigned)) return assigned;
        return names.ContainsKey(input) ? Keys.None : input;
    }
}
