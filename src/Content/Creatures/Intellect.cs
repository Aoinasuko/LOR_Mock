namespace Resanagia;

public enum Intellect { None, Low, Human, High }

public partial class Actor
{
    // Tactical judgement is independent of the trainable Intellect attribute.
    public Intellect Wits = Intellect.Human;
}
