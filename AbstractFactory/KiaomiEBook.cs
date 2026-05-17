namespace Lab2.AbstractFactory;

public sealed class KiaomiEBook : Device
{
    public KiaomiEBook()
        : base("Kiaomi", "Reader S", "EBook", new[] { "Warm light", "32 GB storage", "Cloud notes" })
    {
    }
}