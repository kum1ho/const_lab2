namespace Lab2.AbstractFactory;

public sealed class KiaomiSmartphone : Device
{
    public KiaomiSmartphone()
        : base("Kiaomi", "MiStar", "Smartphone", new[] { "108 MP camera", "Fast charging", "AI battery saving" })
    {
    }
}