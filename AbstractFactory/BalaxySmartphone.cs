namespace Lab2.AbstractFactory;

public sealed class BalaxySmartphone : Device
{
    public BalaxySmartphone()
        : base("Balaxy", "StarPhone", "Smartphone", new[] { "Infinity display", "Satellite call readiness", "Secure folder" })
    {
    }
}