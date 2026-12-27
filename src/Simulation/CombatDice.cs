namespace Resanagia;

public static partial class Sim
{
    internal static int RollDice(Game g, int count, int sides, int bonus = 0, bool effect = false)
    {
        for (int i = 0; i < count; i++) bonus += 1 + (effect ? EffectRoll(g, sides) : g.Roll(sides));
        return bonus;
    }
}
