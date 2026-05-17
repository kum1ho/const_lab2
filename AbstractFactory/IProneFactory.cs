namespace Lab2.AbstractFactory;

public sealed class IProneFactory : IDeviceFactory
{
    public string Brand => "IProne";

    public Device CreateLaptop() => new IProneLaptop();

    public Device CreateNetbook() => new IProneNetbook();

    public Device CreateEBook() => new IProneEBook();

    public Device CreateSmartphone() => new IProneSmartphone();
}