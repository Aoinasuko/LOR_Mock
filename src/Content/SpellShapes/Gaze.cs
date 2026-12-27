namespace Resanagia;

public static partial class Sim
{
    internal static bool GazeHits(Game g, Actor caster, Actor target)
    {
        static bool AwakeWithEyes(Actor a)
        {
            if (!a.Alive || a.Unconscious || a.Sleep > 0 || a.Hp[0] <= 0) return false;
            if (a.Parts == null) return true;
            int left = AnatomyRules.Index(a, BodySlot.LeftEye), right = AnatomyRules.Index(a, BodySlot.RightEye);
            return left >= 0 && a.Hp[left] > 0 || right >= 0 && a.Hp[right] > 0;
        }
        bool Sees(Actor a, Actor b) => !Perception.Hidden(a, b) &&
            (a == g.Player ? CanSee(g, b.X, b.Y, b.Z) :
            a.Distance(b) <= AnatomyRules.Sight(a) && Clear(g, a.X, a.Y, b.X, b.Y, a.Z));

        return caster != target && caster.Z == target.Z && AwakeWithEyes(caster) &&
            AwakeWithEyes(target) && Sees(caster, target) && Sees(target, caster);
    }
}
