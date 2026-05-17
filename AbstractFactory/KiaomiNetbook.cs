namespace Lab2.AbstractFactory;

public sealed class KiaomiNetbook : Device
{
    public KiaomiNetbook()
        : base("Kiaomi", "Mini Go", "Netbook", new[] { "Ultra lightweight", "Budget friendly", "USB-C only" })
    {
    }
}