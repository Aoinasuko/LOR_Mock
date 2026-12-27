using System.Text.Json.Serialization;
using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;

namespace Resanagia;

// The definition is shared. CurrentAIJob and actor.ModData belong to one NPC.
public abstract class NpcJob_Behavior : DefinitionBehavior
{
    public virtual bool Eligible(Game game, Actor actor, Actor? target) => true;
    public virtual void OnStart(Game game, Actor actor, Actor? target) { }
    // One action per call. Return true when the job has finished.
    public abstract bool Perform(Game game, Actor actor, Actor? target);
    public virtual void OnEnd(Game game, Actor actor, Actor? target, bool interrupted) { }
}

public sealed record NpcJobState(string JobId, int? TargetId);

public partial class Actor
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NpcJobState? CurrentAIJob;
}

public static partial class Sim
{
    internal static void LoadNpcAI() => Neighborhood.LoadTrees();

    sealed partial class Neighborhood
    {
        delegate bool Execute(Neighborhood scene, Actor actor, Actor? target);
        sealed record Job(bool? Combat, Execute Act);
        sealed record Branch(Role? Role, Condition When, Job? Job, Tree? Subtree);
        sealed record Tree(bool Combat, Branch[] Nodes, Tree? CombatTree);
        enum Condition { Always, Companion, Hostile, Wildlife, Free, Hungry, Hurt, Alert, Night, Day }
        static Tree standard = null!, defaultCombat = null!, wildlifeTree = null!;
        static Dictionary<string, Tree> actorTrees = new(StringComparer.Ordinal);
        static Dictionary<Role, Tree> professionTrees = [];
        static Dictionary<string, NpcJob_Behavior> handlers = new(StringComparer.Ordinal);

        internal static void LoadTrees()
        {
            var jobs = new Dictionary<string, Job>(StringComparer.Ordinal);
            var external = new Dictionary<string, NpcJob_Behavior>(StringComparer.Ordinal);
            foreach (var row in Rows("NPCAIJobDef"))
            {
                if (row.Element("JobClass") == null && row.Element("Components") != null) continue;
                CheckFields(row, "ID", "JobClass", "ModSettings", "Components");
                string id = Value(row, "ID"), name = Value(row, "JobClass");
                if (Builtins.TryGetValue(name, out var job)) jobs.Add(id, job);
                else
                {
                    var binding = new XElement("Job", new XAttribute("id", id), new XAttribute("class", name));
                    CopyOrigin(row, binding);
                    binding.AddAnnotation(new ModHooks.Source(row));
                    var handler = ModHooks.Bind<NpcJob_Behavior>(binding)!;
                    external.Add(id, handler);
                    jobs.Add(id, new Job(null, (s, a, target) => s.PerformJob(handler, a, target)));
                }
            }

            var source = Rows("NPCAITreeDef").ToDictionary(x => Value(x, "ID"), StringComparer.Ordinal);
            var ready = new Dictionary<string, Tree>(StringComparer.Ordinal);
            var active = new HashSet<string>(StringComparer.Ordinal);
            Tree Resolve(string id, XElement? reference = null)
            {
                if (ready.TryGetValue(id, out var tree)) return tree;
                if (!source.TryGetValue(id, out var row) || !active.Add(id) || active.Count > 32)
                    throw reference?.Error($"NPCAITreeDef/{id}") ?? new InvalidDataException($"NPCAITreeDef/{id}");
                CheckFields(row, "ID", "Combat", "Nodes", "CombatTreeID");
                bool combat = row.Element("Combat") is { } flag && (bool)flag;
                var children = row.Element("Nodes") ?? throw row.Error($"{id}/Nodes");
                var branches = new List<Branch>();
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (var child in DefinitionLists.Entries(children))
                {
                    CheckFields(child, "ID", "Role", "Condition", "JobID", "TreeID");
                    if (!seen.Add(Value(child, "ID"))) throw child.Error($"{id}/Nodes/ID");
                    var when = ReadChoice<Condition>(child, "Condition") ?? Condition.Always;
                    var role = ReadChoice<Role>(child, "Role");
                    if ((child.Element("JobID") == null) == (child.Element("TreeID") == null))
                        throw child.Error($"{id}/JobID | TreeID");
                    if (child.Element("JobID") != null)
                    {
                        string key = Value(child, "JobID");
                        if (!jobs.TryGetValue(key, out var job) || job.Combat != null && job.Combat != combat)
                            throw child.Error($"{id}/JobID → {key}");
                        branches.Add(new(role, when, job, null));
                    }
                    else
                    {
                        var sub = Resolve(Value(child, "TreeID"), child);
                        if (sub.Combat != combat) throw child.Error($"{id}/TreeID/Combat");
                        branches.Add(new(role, when, null, sub));
                    }
                }
                if (branches.Count == 0) throw children.Error($"{id}/Nodes");
                var fight = row.Element("CombatTreeID") != null ? Resolve(Value(row, "CombatTreeID"), row) : null;
                if (fight != null && (combat || !fight.Combat)) throw row.Error($"{id}/CombatTreeID");
                active.Remove(id);
                return ready[id] = new Tree(combat, branches.ToArray(), fight);
            }

            foreach (string key in source.Keys) Resolve(key);
            Tree Entry(string id, XElement? row = null)
            {
                var tree = Resolve(id, row);
                if (tree.Combat) throw (row ?? source[id]).Error($"{id}/Combat");
                return tree;
            }

            var npc = new Dictionary<string, Tree>(StringComparer.Ordinal);
            foreach (var row in Rows("NPCDef").Where(x => x.Element("AITreeID") != null))
                npc.Add(DomainRows.Key("Creature", Value(row, "ID")), Entry(Value(row, "AITreeID"), row));
            var roles = new Dictionary<Role, Tree>();
            foreach (var row in Rows("ProfessionDef").Where(x => x.Element("AITreeID") != null))
                roles.Add(ReadChoice<Role>(row, "ID")!.Value, Entry(Value(row, "AITreeID"), row));
            standard = Entry("Standard");
            wildlifeTree = Entry("Wildlife");
            defaultCombat = Resolve("Combat");
            if (!defaultCombat.Combat) throw source["Combat"].Error("Combat/Combat");
            actorTrees = npc;
            professionTrees = roles;
            handlers = external;
        }

        static T? ReadChoice<T>(XElement row, string field) where T : struct, Enum
        {
            if (row.Element(field) == null) return null;
            string key = Value(row, field);
            return Enum.TryParse<T>(key, out var result) && Enum.IsDefined(result) && result.ToString() == key
                ? result : throw row.Error($"{field}/{key}");
        }

        static void CheckFields(XElement row, params string[] fields)
        {
            UniqueFields(row);
            foreach (var child in row.Elements())
                if (!fields.Contains(child.Name.LocalName)) throw child.Error($"{row.Name}/{child.Name}");
        }

        static Tree TreeFor(Actor actor)
        {
            if (actor.UniqueNpcId is { } unique && actorTrees.TryGetValue(unique, out var named)) return named;
            var type = CreatureDefinitions.ForActor(actor) ?? CreatureDefinitions.Special.GetValueOrDefault(actor.Role);
            if (type != null && actorTrees.TryGetValue(type.Id, out var specific)) return specific;
            return professionTrees.GetValueOrDefault(actor.Role, standard);
        }

        bool RunTree(Tree tree, Actor a, Actor? target)
        {
            foreach (var node in tree.Nodes)
            {
                if (node.Role != null && node.Role != a.Role) continue;
                bool eligible = node.When switch
                {
                    Condition.Hostile => a.Hostile,
                    Condition.Companion => a.Companion,
                    Condition.Wildlife => a.Role is Role.Animal or Role.Beast,
                    Condition.Free => a.Role != Role.Captive,
                    Condition.Hungry => a.Hunger < 55,
                    Condition.Hurt => Tactics.Hurt(a),
                    Condition.Alert => a.Alert > 0,
                    Condition.Day => !night,
                    Condition.Night => night,
                    _ => true
                };
                if (!eligible) continue;
                if (node.Job is { } job ? job.Act(this, a, target) : RunTree(node.Subtree!, a, target)) return true;
            }
            return false;
        }

        Actor? continuedJob;

        bool PerformJob(NpcJob_Behavior job, Actor a, Actor? target)
        {
            if (!WorldMod.Try(g, job, false, () => job.Eligible(g, a, target))) return false;
            if (a.CurrentAIJob?.JobId != job.Id || a.CurrentAIJob.TargetId != target?.Id)
            {
                FinishJob(g, a, true);
                a.CurrentAIJob = new(job.Id, target?.Id);
                WorldMod.Notify(g, job, () => job.OnStart(g, a, target));
            }
            if (WorldMod.Try(g, job, true, () => job.Perform(g, a, target))) FinishJob(g, a, false);
            else continuedJob = a;
            return true;
        }

        internal static void FinishJob(Game g, Actor a, bool interrupted)
        {
            if (a.CurrentAIJob is not { } current) return;
            a.CurrentAIJob = null;
            if (!handlers.TryGetValue(current.JobId, out var job)) return;
            Actor? target = current.TargetId == null ? null : current.TargetId == g.Player.Id ? g.Player : g.Actors.Find(b => b.Id == current.TargetId);
            WorldMod.Notify(g, job, () => job.OnEnd(g, a, target, interrupted));
        }
    }
}
