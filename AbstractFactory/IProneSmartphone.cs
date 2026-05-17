namespace Lab2.AbstractFactory;

public sealed class IProneSmartphone : Device
{
    public IProneSmartphone()
        : base("IProne", "Phone Max", "Smartphone", new[] { "Pro camera", "Face unlock", "5G", "Wireless charging" })
    {
    }
}