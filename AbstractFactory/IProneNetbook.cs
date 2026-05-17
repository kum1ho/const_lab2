namespace Lab2.AbstractFactory;

public sealed class IProneNetbook : Device
{
    public IProneNetbook()
        : base("IProne", "Pocket Note", "Netbook", new[] { "Compact body", "12 hour battery", "Portable keyboard" })
    {
    }
}