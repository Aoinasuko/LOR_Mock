namespace Resanagia;

internal static partial class EnemySkills
{
    internal static Dose Contact(Game g, Actor a, Technique r, int power, Delivery method = Delivery.Direct)
    {
        var effect = r.Effect!.Value;
        return new Dose(effect, power, r.Chance, method)
        {
            Element = r.Element.Length > 0 ? r.Element : SharedEffects.Of(effect).Element,
            Wound = r.Wound ?? "", Seed = SharedEffects.Seed(g, r.Id, a.Id), OnHit = r.OnHit
        };
    }

    internal static bool Fiery(Technique r) =>
        r.Attack != null && ElementData.Attacks[r.Attack].Element == "fire" ||
        r.Effect is { } effect && (r.Element == "fire" || r.Element == "" && SharedEffects.Of(effect).Element == "fire");

    // Preserve the contact effects of the source skill on every flammable square in the footprint.
    static void Ignite(Game g, Actor a, int z, Technique r, Arcana.Aim aim, int power)
    {
        foreach (var (x, y) in aim.Cells)
        {
            int distance = Math.Max(Math.Abs(x - aim.X), Math.Abs(y - aim.Y));
            int Scale(int value) => SpellShapes.Strength(Form(r), value, distance);
            List<Dose> contact = [];
            if (r.Attack != null)
            {
                var element = ElementData.Attacks[r.Attack];
                contact.Add(new(Essence.Damage, Scale(power), 100) { Element = element.Element, Wound = element.Wound });
            }
            if (r.Effect != null && r.Chance > 0)
                contact.Add(Contact(g, a, r, Scale(r.EffectPower > 0 ? r.EffectPower : power)));
            Sim.Ignite(g, x, y, z, a, contact.ToArray(), r.Magic);
        }
    }

    internal static void Mist(Game g, Actor caster, Actor target, string name, Dose contact, bool magic = false)
    {
        // Physical mists use the same drift, end-of-action and source attribution as spells.
        var field = new Formula("skill-" + name, name, 0, 0, "", "", [contact], "", magic, true,
            0, 6, 2, Shape.Mist) { Profile = "mist" };
        Discipline.Spread(g, field, 0, caster, target.X, target.Y, target.Z);
    }
}

public sealed class EnemySkill_StealGold : EnemySkill_Behavior
{
    public override bool CanCast(Game game, Actor caster, Actor target) =>
        caster != target && target.Gold > 0 && caster.Gold < int.MaxValue;

    public override void Cast(Game game, Actor caster, Actor target, int power)
    {
        int amount = Math.Min(Math.Min(target.Gold, int.MaxValue - caster.Gold), game.Roll(1, power + 1));
        if (amount <= 0) return;
        target.Gold -= amount;
        caster.ReceiveGold(game, amount);
        Talents.TrainSpell(game, caster, Id);
        if (target == game.Player) game.Log(Loc.T("ArtsUI.Stolen", amount), LogTone.Danger);
    }
}
