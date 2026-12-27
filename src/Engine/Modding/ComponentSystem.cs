using System.Xml.Linq;
namespace Resanagia;

public enum ComponentEvent { Damage, Death, Effect, ItemUsed, Equipped, Unequipped, Created, TurnStarted, TurnEnded, DayStarted, AgeContents, ActorTick, ActionCast }

public sealed record ComponentContext(Game Game, ComponentEvent Event, Actor? Target = null,
    Actor? Source = null, Item? Item = null, int Part = -1, string? EffectID = null, WearSlot? Slot = null,
    string? ActionID = null);

// Instances are shared by one resolved definition. Per-instance state belongs to the affected entity.
public abstract class GameComponent : DefinitionBehavior
{
    public string ComponentID { get; internal set; } = "";
    public abstract IEnumerable<ComponentEvent> Events { get; }
    public abstract void Handle(ComponentContext context, ref int amount);
}

internal static class ComponentSystem
{
    static readonly Dictionary<ComponentEvent,Dictionary<(string,string),List<(int Order,GameComponent Handler)>>> handlers = [];
    internal static bool Active => handlers.Count > (Has(ComponentEvent.AgeContents) ? 1 : 0);
    static readonly Dictionary<(string, string), string> actionIDs = [];
    internal static void Reset()
    {
        handlers.Clear();
        actionIDs.Clear();
    }

    internal static void IndexActions()
    {
        if (!Has(ComponentEvent.ActionCast)) return;
        foreach (string type in new[] { "Formula", "Ability" })
        foreach (var row in DomainRows.For(type))
        {
            string key = type == "Formula" ? DefinitionReferences.Formula(row) : DefinitionCatalog.Value(row, "ID");
            actionIDs.Add((type, key), DefinitionCatalog.Value(DomainRows.Definition(row), "ID"));
        }
    }

    internal static void Cast(Game g, Actor caster, Actor? target, string type, string key)
    {
        if (actionIDs.TryGetValue((type,key), out var id))
            Fire(new(g, ComponentEvent.ActionCast, target, caster, ActionID:id));
    }
    internal static void Bind(XElement def,XElement part)
    {
        string type=def.Name.LocalName, id=DefinitionCatalog.Value(def,"ID");
        string cls=DefinitionCatalog.Value(part,"Class");
        string domain=type switch
        {
            "ItemDef"=>"Item", "NPCDef"=>"Creature", "TraitDef"=>"Trait",
            "EffectDef"=>"Effect", "ScenarioDef"=>"Scenario", "ActionDef"=>"Action",
            _ => throw part.Error($"Unsupported component {type} / {cls}")
        };
        if (cls=="KeepFresh")
        {
            if (type!="ItemDef" || !DomainRows.Components(def).Any(c=>c.Element("Class")?.Value=="Container"))
                throw part.Error("KeepFresh requires Container");
            cls=typeof(KeepFresh).FullName!;
        }
        var entry=new XElement("Component",new XAttribute("class",cls),new XAttribute("id",id));
        DefinitionCatalog.CopyOrigin(part,entry);
        entry.AddAnnotation(new ModHooks.Source(part));
        var handler=ModHooks.Bind<GameComponent>(entry)!;
        string runtimeID = domain switch
        {
            "Action" => id,
            "Item" => ModApi.ItemKey(id),
            _ => DomainRows.Key(domain,id)
        };
        var address=(domain,runtimeID);
        int priority=(int?)part.Element("Priority")??0;
        foreach(var when in handler.Events.Distinct())
        {
            if (!handlers.TryGetValue(when,out var bindings)) handlers[when]=bindings=[];
            if (!bindings.TryGetValue(address,out var list)) bindings[address]=list=[];
            int index=list.FindIndex(p=>p.Order>priority);
            list.Insert(index==-1?list.Count:index,(priority,handler));
        }
    }

    internal static bool Has(ComponentEvent when)=>handlers.ContainsKey(when);
    [ThreadStatic] static HashSet<GameComponent>? active;
    internal static int Fire(ComponentContext context,int amount=0)
    {
        if(!handlers.TryGetValue(context.Event,out var bindings))return amount;
        void FireOn(string type,string? key,Item? equipped=null)
        {
            if(key==null || !bindings.TryGetValue((type,key),out var entries))return;
            foreach(var (_,handler) in entries)
            {
                if(!ModHooks.Enabled(handler) || !(active??=[]).Add(handler))continue;
                try
                {
                    int next=amount;
                    handler.Handle(equipped == null ? context : context with { Item=equipped },ref next);
                    amount=Math.Max(0,next);
                }
                catch(Exception e){ModHooks.Failed(context.Game,handler,e);}
                finally{active.Remove(handler);}
            }
        }
        FireOn("Scenario",context.Game.ScenarioId);
        FireOn("Item",context.Item?.BaseId);
        FireOn("Effect",context.EffectID);
        FireOn("Action",context.ActionID);
        var owner = context.Event==ComponentEvent.ActionCast ? context.Source : context.Target;
        if(owner is {} target)
        {
            if (context.Event is ComponentEvent.Damage or ComponentEvent.Death or ComponentEvent.Effect
                or ComponentEvent.ActorTick or ComponentEvent.ActionCast)
                foreach (var worn in Society.Equipped(target).ToArray()) FireOn("Item",worn.BaseId,worn);
            FireOn("Creature",CreatureDefinitions.ForActor(target)?.Id);
            foreach(var trait in target.Traits.ToArray()) FireOn("Trait",trait);
        }
        return amount;
    }
}
