namespace Lab2.AbstractFactory;

public abstract class Device
{
    protected Device(string brand, string name, string category, IEnumerable<string> features)
    {
        Brand = brand;
        Name = name;
        Category = category;
        Features = features.Distinct().ToArray();
    }

    public string Brand { get; }

    public string Name { get; }

    public string Category { get; }

    public IReadOnlyList<string> Features { get; }

    public string Describe()
    {
        return $"{Brand} {Name} ({Category}): {string.Join(", ", Features)}";
    }
}