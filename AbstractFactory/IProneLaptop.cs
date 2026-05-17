namespace Lab2.AbstractFactory;

public sealed class IProneLaptop : Device
{
    public IProneLaptop()
        : base("IProne", "ZenBook Air", "Laptop", new[] { "16 GB RAM", "1 TB SSD", "Retina display", "Thunderbolt docking" })
    {
    }
}