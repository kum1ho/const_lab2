namespace Lab2.AbstractFactory;

public sealed class BalaxyEBook : Device
{
    public BalaxyEBook()
        : base("Balaxy", "Page One", "EBook", new[] { "Paper-like screen", "Reading statistics", "Water resistant" })
    {
    }
}