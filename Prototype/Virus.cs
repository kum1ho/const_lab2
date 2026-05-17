namespace Lab2.Prototype;

public class Virus
{
    public Virus(double weight, int age, string name, string species, Virus[]? children = null)
    {
        Weight = weight;
        Age = age;
        Name = name;
        Species = species;
        Children = children ?? Array.Empty<Virus>();
    }

    public double Weight { get; set; }

    public int Age { get; set; }

    public string Name { get; set; }

    public string Species { get; set; }

    public Virus[] Children { get; set; }

    public Virus Clone()
    {
        return new Virus(
            Weight,
            Age,
            Name,
            Species,
            Children.Select(child => child.Clone()).ToArray());
    }

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}{Name} | species: {Species} | age: {Age} | weight: {Weight:0.##}");

        foreach (var child in Children)
        {
            child.Print(indent + "  ");
        }
    }
}