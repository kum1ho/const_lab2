namespace Lab2.AbstractFactory;

public sealed class BalaxyLaptop : Device
{
    public BalaxyLaptop()
        : base("Balaxy", "Galaxy Book", "Laptop", new[] { "OLED panel", "Premium sound", "S pen support" })
    {
    }
}