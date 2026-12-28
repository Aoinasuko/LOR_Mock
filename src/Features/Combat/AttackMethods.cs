using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Resanagia;

public enum AttackForm { Cut, Pierce, Blunt }

// Save the individual roll, never the localized labels or references to a live XML table.
public sealed record AttackMethod(string Id, int Weight, string Effect, int Chance, int Power)
{
    // Added to the actor's die sides, independently of the contact effect.
    public int? AttackDiceBonus { get; init; }
    public string Element { get; init; } = "physical";
    public HitSpell? OnHit { get; init; }
    [JsonInclude] internal AttackMethods.Part? RequiredPart { get; init; }
    [JsonIgnore] internal AttackMethods.Part Part => RequiredPart ?? AttackMethods.Definition(Id).Part;
    [JsonIgnore] public string Name => AttackMethods.Definition(Id).Name;
    [JsonIgnore] public string Active => AttackMethods.Definition(Id).Active;
    [JsonIgnore] public string Passive => AttackMethods.Definition(Id).Passive;
    [JsonIgnore] public AttackForm Form => AttackMethods.Definition(Id).Form;
    [JsonIgnore] public int Percent => AttackMethods.Definition(Id).Percent;
    [JsonIgnore] public bool Cuts => Form is AttackForm.Cut or AttackForm.Pierce;
}

public partial class Actor
{
    public string AttackSet = "unarmed";
    public AttackMethod[]? NaturalAttacks;
}

internal static class AttackMethods
{
    internal enum Part { Weapon, Core, Head, Eyes, Front, Rear, Wing, Tail, Fangs, Teeth, TailTip }
    internal sealed record Method(string Name, string Active, string Passive, AttackForm Form,
        int Percent, Part Part, AttackMethod Move);
    static readonly Dictionary<string, Method> methods = [];
    static readonly Dictionary<string, AttackMethod[]> sets = [];
    static readonly Dictionary<string, AttackMethod[]> weapons = [];
    internal static Method Definition(string id) => methods[id];

    public static void Load()
    {
        methods.Clear();
        sets.Clear();
        weapons.Clear();
        var root = XmlData.Root("AttackMethods.xml", "AttackMethods");
        root.Only();
        foreach (var e in root.Elements())
        {
            if (e.Name == "Set") continue;
            if (e.HasElements || e.Name != "Method")
                throw e.Error(Loc.Text("Runtime.AttackMethods.Load.01"));
            e.Only("id", "name", "active", "passive", "form", "part", "percent", "effect", "chance", "power",
                "element", "onHitEffect", "onHitShape", "onHitPower", "onHitElement", "onHitWound");
            string id = e.Required("id");
            string Label(string key) => Loc.Xml("AttackMethods", id, key, e.Required(key));
            string effect = e.Attribute("effect") == null ? "" : e.Required("effect");
            if (effect.Length == 0 && (e.Attribute("chance") != null || e.Attribute("power") != null))
                throw e.Error(Loc.Text("Runtime.AttackMethods.Load.02"));
            if (effect is not ("" or "Bleed" or "Concussion") && !ElementData.Attacks.ContainsKey(effect)
                && !SharedEffects.Skill(effect, out _)) throw e.Error(Loc.T("Runtime.AttackMethods.Load.03", effect));
            var form = e.Choice<AttackForm>("form");
            if (effect == "Bleed" && form == AttackForm.Blunt)
                throw e.Error(Loc.Text("Runtime.AttackMethods.Load.04"));
            var move = new AttackMethod(id, 1, effect, effect == "" ? 0 : e.Number("chance", 1, 100),
                effect == "" ? 0 : e.Number("power", 1, effect == "Bleed" ? 1 : 999))
            {
                Element = e.IfPresent("element") ?? "physical",
                OnHit = HitSpells.Read(e)
            };
            if (id.Any(c => char.IsWhiteSpace(c) || c == ':') ||
                !methods.TryAdd(id, new(Label("name"), Label("active"), Label("passive"),
                    form, e.IntOr("percent", 100, 1, 500), e.Choice<Part>("part"), move)))
                throw e.Error(Loc.T("Runtime.AttackMethods.Load.05", id));
        }
        foreach (var e in root.Elements("Set"))
        {
            e.Only("id");
            string id = e.Required("id");
            var list = new List<AttackMethod>();
            foreach (var entry in e.Elements())
            {
                var move = ReadAttack(entry);
                if (list.Any(m => m.Id == move.Id && m.Part == move.Part))
                    throw entry.Error(Loc.T("Runtime.AttackMethods.Load.06", move.Id));
                if (list.Count != 0 && (list[0].Part == Part.Weapon) != (move.Part == Part.Weapon))
                    throw entry.Error(Loc.T("Runtime.AttackMethods.SetId.01", id));
                list.Add(move);
            }
            if (list.Count == 0) throw e.Error(Loc.T("Runtime.AttackMethods.SetId.01", id));
            if (!sets.TryAdd(id, list.ToArray())) throw e.Error(Loc.Text("Runtime.AttackMethods.Load.07"));
        }
        foreach (string id in new[] { "struggle", "bite", "headbutt", "slam", "exhale" }) CheckMethod(root, id);
        foreach (string id in new[] { "shieldBash", "thrust" })
            if (!methods.TryGetValue(id, out var method) || method.Part != Part.Weapon)
                throw root.Error(Loc.T("Runtime.AttackMethods.Load.08", id));
        foreach (string id in new[] { "unarmed", "sword", "mace", "arrows", "bowBash" })
            SetId(root, id, id != "unarmed");
        foreach (var e in XmlData.Root("Weapons.xml", "Weapons").Elements())
        {
            string id = e.Required("id");
            var style = e.Choice<WeaponStyle>("style");
            string fallback = style switch { WeaponStyle.Blade => "sword", WeaponStyle.Bow => "arrows", _ => "mace" };
            weapons.Add(id, sets[SetId(e, fallback, weapon: true)]);
        }
    }

    internal static string CheckMethod(XElement e, string id) =>
        methods.TryGetValue(id, out var method) && method.Part != Part.Weapon ? id :
            throw e.Error(Loc.T("Runtime.AttackMethods.CheckMethod.01", id));

    internal static AttackMethod ReadAttack(XElement e)
    {
        if (e.Name != "Attack" || e.HasElements) throw e.Error(Loc.Text("Runtime.AttackMethods.Load.01"));
        e.Only("method", "weight", "part", "attackDiceBonus");
        string id = e.Required("method");
        if (!methods.TryGetValue(id, out var def)) throw e.Error(Loc.T("Runtime.AttackMethods.Load.06", id));
        Part? part = e.Attribute("part") == null ? null : e.Choice<Part>("part");
        int? bonus = e.Attribute("attackDiceBonus") == null ? null : e.Number("attackDiceBonus", -999, 999);
        // A method may be assigned to another body part, never converted to or from a weapon.
        if (part == Part.Weapon || def.Part == Part.Weapon && (part != null || bonus != null))
            throw e.Error(Loc.Text("Runtime.AttackMethods.ReadAttack.01"));
        return def.Move with
        {
            RequiredPart = part,
            AttackDiceBonus = bonus,
            Weight = e.IntOr("weight", 1, 1, 10000)
        };
    }

    internal static string LimbMethod(XElement e, bool wings = false)
    {
        Part part = e.Name == "Rear" ? Part.Rear : wings ? Part.Wing : Part.Front;
        string id = e.Attribute("method") != null ? e.Required("method") :
            part switch { Part.Rear => "kick", Part.Wing => "wing", _ => "punch" };
        if (!methods.TryGetValue(id, out var method) || method.Part != part)
            throw e.Error(Loc.T("Runtime.AttackMethods.LimbMethod.01", id, part), "method");
        return id;
    }

    internal static string SetId(XElement e, string fallback, bool weapon = false)
    {
        string id = e.Attribute("attacks") == null ? fallback : e.Required("attacks");
        if (!sets.TryGetValue(id, out var pool) || (pool[0].Part == Part.Weapon) != weapon)
            throw e.Error(Loc.T("Runtime.AttackMethods.SetId.01", id), "attacks");
        return id;
    }

    // The original limb, diet and form rolls determine the repertoire. A separate stream
    // gives each individual its own preferences and imbues one limb with its native ward.
    internal static void Generate(Game g, Actor a, string front, string rear, string? form)
    {
        var rng = ModApi.RandomFor(g, "Core.NaturalAttacks", a.Id, (int)a.Role);
        string feeding = a.Diet == Diet.Herbivore ? "headbutt" : a.Role == Role.Giant ? "slam" : "bite";
        var pool = new List<AttackMethod>();
        var templates = sets[a.AttackSet];
        foreach (string? id in new[] { front, rear, form, feeding })
        {
            if (id == null || pool.Any(m => m.Id == id)) continue;
            // Mutated limbs replace the species' normal attacks. A pincer cannot also punch.
            var exact = templates.FirstOrDefault(m => m.Id == id);
            var move = exact ?? methods[id].Move;
            if (!Usable(a, move.Part)) continue;
            var template = exact ?? templates.FirstOrDefault(m => m.Part == move.Part);
            int weight = (template?.Weight ?? 30) * rng.Next(15, 46) / 30;
            pool.Add(move with { Weight = Math.Max(1, weight), AttackDiceBonus = template?.AttackDiceBonus });
        }
        if (pool.Count > 0 && a.Resist != "physical" && ElementData.Attacks.ContainsKey(a.Resist))
        {
            int limb = rng.Next(Math.Min(pool.Count, 2));
            pool[limb] = pool[limb] with { Effect = a.Resist, Chance = rng.Next(12, 26), Power = rng.Next(1, 4) };
        }
        a.NaturalAttacks = pool.ToArray();
    }

    static bool Usable(Actor a, Part part)
    {
        bool Intact(BodySlot slot)
        {
            int index = AnatomyRules.Index(a, slot);
            return (uint)index < (uint)a.Hp.Length && a.Hp[index] > 0;
        }
        bool Forelimb() => Intact(BodySlot.LeftArm) && !AnatomyRules.Lost(a, BodySlot.LeftHand)
            || Intact(BodySlot.RightArm) && !AnatomyRules.Lost(a, BodySlot.RightHand);
        return part switch
        {
            Part.Core => Intact(BodySlot.Core),
            Part.Head => Intact(BodySlot.Head),
            Part.Eyes => Intact(BodySlot.Head) && (Intact(BodySlot.LeftEye) || Intact(BodySlot.RightEye)),
            Part.Front => Forelimb(),
            Part.Rear => Intact(BodySlot.LeftLeg) && !AnatomyRules.Lost(a, BodySlot.LeftFoot)
                || Intact(BodySlot.RightLeg) && !AnatomyRules.Lost(a, BodySlot.RightFoot),
            Part.Wing => Intact(BodySlot.LeftWing) || Intact(BodySlot.RightWing),
            Part.Tail => Intact(BodySlot.Tail),
            Part.Fangs => Intact(BodySlot.Head) && Forelimb(),
            Part.Teeth => Intact(BodySlot.Head) && Intact(BodySlot.LeftLeg),
            Part.TailTip => Intact(BodySlot.LeftLeg) && Intact(BodySlot.RightLeg),
            _ => false
        };
    }

    public static AttackMethod[] ForWeapon(Item weapon, bool ranged = false) =>
        Gear.Bow(weapon) && !ranged ? sets["bowBash"] : ranged && !Gear.Bow(weapon) ? sets["arrows"] :
            weapons.GetValueOrDefault(weapon.BaseId, sets["mace"]);

    public static AttackMethod[] ForActor(Actor actor) => actor.NaturalAttacks ?? sets[actor.AttackSet];

    public static AttackMethod[] Available(Actor actor, Item? weapon, bool ranged = false)
    {
        var pool = weapon != null ? ForWeapon(weapon, ranged) : ranged ? sets["arrows"] : ForActor(actor);
        bool natural = weapon == null && !ranged;
        bool Allowed(AttackMethod m) => !natural || Usable(actor, m.Part);
        for (int i = 0; i < pool.Length; i++)
            if (!Allowed(pool[i]))
            {
                pool = pool.Where(Allowed).ToArray();
                break;
            }
        return pool.Length == 0 ? [methods["struggle"].Move] : pool;
    }

    public static AttackMethod Pick(Game g, Actor actor, Item? weapon, bool ranged = false, Actor? target = null)
    {
        var pool = Available(actor, weapon, ranged);
        if (target != null && weapon == null && !ranged && Array.Exists(pool, m => m.Part == Part.Eyes) &&
            !Sim.GazeHits(g, actor, target))
        {
            pool = Array.FindAll(pool, m => m.Part != Part.Eyes);
            if (pool.Length == 0) return methods["struggle"].Move;
        }
        if (pool.Length == 1) return pool[0];
        int roll = Sim.EffectRoll(g, pool.Sum(m => m.Weight));
        foreach (var move in pool)
            if ((roll -= move.Weight) < 0) return move;
        throw new InvalidOperationException(Loc.Text("Runtime.AttackMethods.Pick.01"));
    }
}
