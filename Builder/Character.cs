namespace Lab2.Builder;

public sealed class Character
{
    public string Name { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public int HeightCm { get; set; }

    public string BuildType { get; set; } = string.Empty;

    public string HairColor { get; set; } = string.Empty;

    public string EyeColor { get; set; } = string.Empty;

    public List<string> Clothing { get; } = new();

    public List<string> Inventory { get; } = new();

    public List<string> GoodDeeds { get; } = new();

    public List<string> EvilDeeds { get; } = new();

    public override string ToString()
    {
        return $"{Role}: {Name}; height {HeightCm} cm; build {BuildType}; hair {HairColor}; eyes {EyeColor}; clothes [{string.Join(", ", Clothing)}]; inventory [{string.Join(", ", Inventory)}]; good deeds [{string.Join(", ", GoodDeeds)}]; evil deeds [{string.Join(", ", EvilDeeds)}]";
    }
}