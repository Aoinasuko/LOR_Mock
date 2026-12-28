using System.Xml.Linq;
using static Resanagia.DefinitionCatalog;
using static Resanagia.StatusXml;

namespace Resanagia;

internal sealed class StatusDefinition
{
    enum Stacking { Longest, Extend, Replace, PerElement }
    readonly Stacking stacking;
    readonly int basis, rate, divisor, limit;
    internal string Id { get; }
    internal string Label { get; }
    readonly StatusComponent[] parts;
    readonly Essence? immunity;
    internal bool BlocksActions { get; }
    internal bool ActionClock { get; }
    internal int OnsetTurns { get; }
    internal int SpreadRadius { get; }
    internal int SpreadDivisor { get; }

    internal StatusDefinition(XElement row)
    {
        Id = Value(row, "ID");
        Label = Loc.Xml("StatusDef", Id, "name", Value(row, "Label"));
        string mode = Value(row, "Stacking");
        if (!Enum.TryParse(mode, out stacking) || !Enum.IsDefined(stacking) || mode != stacking.ToString() ||
            (stacking == Stacking.PerElement) != (Id == "Miasma")) throw row.Error(Id + " / Stacking");
        if (row.Element("ImmunityEffect") is { } effect)
        {
            if (!Enum.TryParse<Essence>(effect.Value, out var kind) || kind.ToString() != effect.Value ||
                !Rows("EffectDef").Any(x => Value(x, "ID") == effect.Value))
                throw effect.Error(Id + " / ImmunityEffect");
            immunity = kind;
        }
        if (row.Element("BlocksActions") is { } blocks)
            BlocksActions = bool.TryParse(blocks.Value, out var value) ? value : throw blocks.Error("BlocksActions");
        ActionClock = (string?)row.Element("Clock") switch
        {
            null or "Turn" => false,
            "Action" when Id is not ("Miasma" or "Wet" or "Blind") => true,
            _ => throw row.Error(Id + " / Clock")
        };
        OnsetTurns = Number(row, "OnsetTurns", 1, 1);
        basis = Number(row, "BaseTurns", 0);
        rate = Number(row, "PowerRate", 1);
        divisor = Number(row, "PowerDivisor", 1, 1);
        limit = Number(row, "MaxTurns", int.MaxValue, 1, int.MaxValue);
        (parts, SpreadRadius, SpreadDivisor) = StatusComponentFactory.Read(row, Id);
    }

    internal int Duration(int power) => (int)Math.Clamp(basis + (long)power * rate / divisor, 1, limit);
    internal int Turns(Actor a) => Id switch
    {
        "Wet" => a.WetTurns, "Blind" => a.Blind,
        "Miasma" => a.BodyClock is { Miasmas.Count: > 0 } b ? b.Miasmas.Max(m => m.Remaining) : 0,
        "Poison" => a.Poison,
        _ => a.Timed(Id)
    };
    void Set(Actor a, int turns)
    {
        if (Id == "Wet") a.WetTurns = turns;
        else if (Id == "Blind") a.Blind = turns;
        else if (Id == "Poison") Sim.RemovePoison(ref a.Toxins, a.Poison - turns);
        else a.SetTimed(Id, turns);
    }

    internal bool Blocked(Actor target) => immunity is { } effect && Traits.Blocks(target, effect);

    internal bool Apply(Game g, Actor target, int power, int? sourceID = null)
    {
        if (!target.Alive || power < 0 || Blocked(target)) return false;
        if (stacking == Stacking.PerElement)
        {
            string element = SharedEffects.Of(Essence.Miasma).Element;
            if (MiasmaInfection.Infected(target, element)) return false;
            MiasmaInfection.Seed(g, target, Essence.Miasma, element, power, null, false);
            return MiasmaInfection.Infected(target, element);
        }
        return ApplyDuration(g, target, Duration(power), sourceID);
    }

    // Latent poison was checked against immunity and scaled at exposure.
    internal bool ApplyDuration(Game g, Actor target, int remaining, int? sourceID)
    {
        if (!target.Alive || remaining <= 0) return false;
        int current = Turns(target);
        if (stacking == Stacking.Extend) remaining = (int)Math.Min(limit, (long)remaining + current);
        else if (stacking == Stacking.Longest) remaining = Math.Max(current, remaining);
        if (current == remaining && (Id != "Poison" || stacking != Stacking.Replace)) return false;
        if (Id == "Poison")
        {
            if (stacking == Stacking.Replace) target.Toxins = null;
            Sim.QueueDose(ref target.Toxins, remaining - target.Poison, sourceID);
        }
        else Set(target, remaining);
        if (current == 0) Begin(g, target, new(Id, remaining) { SourceID = sourceID });
        return true;
    }

    internal void Shorten(Game g, Actor target, int amount)
    {
        if (amount <= 0 || stacking == Stacking.PerElement) return;
        int current = Turns(target);
        if (current == 0) return;
        Set(target, Math.Max(0, current - amount));
        if (current <= amount) End(g, target, new(Id, 0));
    }

    internal void LiftInfection(Game g, Actor target, MiasmaCurse infection)
    {
        if (target.BodyClock is not { } clock || !clock.Miasmas.Remove(infection)) return;
        End(g, target, new(Id, 0, infection with { Remaining = 0 }));
        if (clock.Empty && target.BodyClock == clock) target.BodyClock = null;
    }

    internal bool Clear(Game g, Actor target)
    {
        bool latent = Id == "Poison" && target.LatentToxins != null;
        if (latent) { target.LatentToxins = null; target.Onset = 0; }
        if (Turns(target) <= 0) return latent;
        if (stacking == Stacking.PerElement)
        {
            foreach (var infection in target.BodyClock!.Miasmas.ToArray())
                LiftInfection(g, target, infection);
        }
        else
        {
            Set(target, 0);
            End(g, target, new(Id, 0));
        }
        return true;
    }

    internal void Tick(Game g, Actor target)
    {
        int current = Turns(target);
        if (current <= 0) return;
        int? sourceID = Id == "Poison" ? target.Toxins![0].Source : null;
        Set(target, current - 1);
        Elapse(g, target, new(Id, current - 1) { SourceID = sourceID });
    }

    internal void Begin(Game g, Actor target, StatusContext state) =>
        Dispatch(g, target, Moment.Applied, state);

    internal void Elapse(Game g, Actor target, StatusContext state)
    {
        Dispatch(g, target, Moment.Elapsed, state);
        if (state.Remaining == 0 && target.Alive) End(g, target, state);
    }

    void End(Game g, Actor target, StatusContext state) => Dispatch(g, target, Moment.Expired, state);

    internal int Damage(Game g, Actor target, string element, int amount) =>
        Dispatch(g, target, Moment.Damage, default, element, amount);

    // A component may damage its owner or replace a condition. Do not re-enter
    // the same hook recursively, but still let another actor receive the effect.
    enum Moment { Applied, Elapsed, Expired, Damage }
    [ThreadStatic] static HashSet<(StatusComponent, Actor, Moment)>? invoking;

    int Dispatch(Game g, Actor target, Moment when, StatusContext state, string element = "", int amount = 0)
    {
        foreach (var part in parts)
        {
            if (!target.Alive) break;
            if (!ModHooks.Enabled(part) || !(invoking ??= []).Add((part, target, when))) continue;
            try
            {
                switch (when)
                {
                    case Moment.Applied: part.OnApplied(g, target, state); break;
                    case Moment.Elapsed: part.OnTimeElapsed(g, target, state); break;
                    case Moment.Expired: part.OnExpired(g, target, state); break;
                    case Moment.Damage: amount = Math.Max(0, part.ModifyDamage(g, target, element, amount)); break;
                }
            }
            catch (Exception ex) { ModHooks.Failed(g, part, ex); }
            finally { invoking.Remove((part, target, when)); }
        }
        return amount;
    }
}
