namespace Lab2.AbstractFactory;

public sealed class IProneEBook : Device
{
    public IProneEBook()
        : base("IProne", "ReadFlow", "EBook", new[] { "E-ink display", "Backlight", "Library sync" })
    {
    }
}