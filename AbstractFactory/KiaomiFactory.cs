namespace Lab2.AbstractFactory;

public sealed class KiaomiFactory : IDeviceFactory
{
    public string Brand => "Kiaomi";

    public Device CreateLaptop() => new KiaomiLaptop();

    public Device CreateNetbook() => new KiaomiNetbook();

    public Device CreateEBook() => new KiaomiEBook();

    public Device CreateSmartphone() => new KiaomiSmartphone();
}