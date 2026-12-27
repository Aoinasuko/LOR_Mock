using Resanagia;

namespace SunCharm;

public sealed class Gift : GameMod
{
    string itemId = "";
    public override void RegisterDefinitions(ModRegistry registry) =>
        registry.Table("SunCharmOfferingDef", offerings =>
        {
            var row = offerings.Single(e => (string?)e.Element("ID") == "First");
            var id = (string?)row.Element("ItemID") ?? throw new InvalidDataException("ItemID");
            itemId = ModApi.ItemKey(id);
            if (!ModApi.Items.Contains(itemId)) throw new InvalidDataException(itemId);
        });

    public override void OnHeroStarted(Game game)
    {
        var hero = game.Player;
        var flags = hero.ModData ??= [];
        if (flags.ContainsKey("SunCharm.Gift")) return;
        var gift = ModApi.CreateItem(game, itemId);
        if (!Society.CanCarry(hero, [gift])) return;
        hero.ReceiveItem(gift);
        flags["SunCharm.Gift"] = "1";
        game.Log(Loc.T("SunCharm.Gift", gift.Label));
    }
}

public sealed class Action_Bask : Action_Behavior
{
    public override string Unavailable(Game game)
    {
        var p = game.Player;
        return p.HasTrait("SunCharmSunTouched") && game.Minute is >= 360 and < 1080 &&
            p.Z == 0 && p.Mp < p.MaxMp ? "" : Loc.T("SunCharm.BaskUnavailable");
    }

    public override bool Execute(Game game)
    {
        game.Player.Mp++;
        return true;
    }
}

public sealed class Item_SunCharm : Item_Usable
{
    public override int NpcScore(Game game, Actor user, Actor? foe, Item item) =>
        user.Mp < 4 && user.Mp < user.MaxMp ? 45 : 0;

    public override UseResult OnUse(Game game, Actor user, Item item)
    {
        if (user == game.Player) game.Log(Loc.T("SunCharm.Use", item.Label));
        ModApi.ApplyEffect(game, user, "SunCharmSunlight", item.Power, user);
        return UseResult.Consume;
    }
}

public sealed class LearnTrait : GameComponent
{
    public override IEnumerable<ComponentEvent> Events => [ComponentEvent.ItemUsed];
    string trait = "";
    string? message;

    public override void Configure(System.Xml.Linq.XElement component)
    {
        trait = (string?)component.Element("TraitID") ?? throw new InvalidDataException("TraitID");
        message = (string?)component.Element("MessageKey");
    }

    public override void Handle(ComponentContext context, ref int amount)
    {
        if (context.Target is not { } user || !ModApi.GrantTrait(user, trait)) return;
        if (message != null && user == context.Game.Player) context.Game.Log(Loc.T(message));
    }
}

public sealed class Effect_Sunlight : Effect_Behavior
{
    public override void Apply(Game game, Actor target, int power, Actor? source, bool magic, int seed)
    {
        target.Mp = Math.Min(target.MaxMp, target.Mp + power);
        target.Torch = Math.Max(target.Torch, power * 2);
    }
}

public sealed class Trait_SunTouched : TraitBase
{
    int interval;
    public override void Configure(System.Xml.Linq.XElement definition)
    {
        interval = (int?)definition.Element("ModSettings")?.Element("Interval") ?? 0;
        if (interval < 1) throw new InvalidDataException("ModSettings/Interval");
    }

    public override void OnTick(Game game, Actor owner)
    {
        if (owner.Z == 0 && game.Minute is >= 360 and < 1080 && game.Turn % interval == 0 &&
            game.At(owner.X, owner.Y).Facility == Facility.None)
            owner.Mp = Math.Min(owner.MaxMp, owner.Mp + 1);
    }
}
