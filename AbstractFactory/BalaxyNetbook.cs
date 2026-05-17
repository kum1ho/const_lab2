namespace Lab2.AbstractFactory;

public sealed class BalaxyNetbook : Device
{
    public BalaxyNetbook()
        : base("Balaxy", "Cloud Note", "Netbook", new[] { "All-day battery", "Cloud workspace", "Rugged shell" })
    {
    }
}