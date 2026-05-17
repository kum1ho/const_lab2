namespace Lab2.AbstractFactory;

public interface IDeviceFactory
{
    string Brand { get; }

    Device CreateLaptop();

    Device CreateNetbook();

    Device CreateEBook();

    Device CreateSmartphone();
}