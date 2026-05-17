namespace Lab2.AbstractFactory;

public sealed class KiaomiLaptop : Device
{
    public KiaomiLaptop()
        : base("Kiaomi", "Book Pro", "Laptop", new[] { "Gaming GPU", "144 Hz display", "Fast charge" })
    {
    }
}