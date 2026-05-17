namespace Lab2.AbstractFactory;

public sealed class BalaxyFactory : IDeviceFactory
{
    public string Brand => "Balaxy";

    public Device CreateLaptop() => new BalaxyLaptop();

    public Device CreateNetbook() => new BalaxyNetbook();

    public Device CreateEBook() => new BalaxyEBook();

    public Device CreateSmartphone() => new BalaxySmartphone();
}