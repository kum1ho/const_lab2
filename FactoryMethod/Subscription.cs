namespace Lab2.FactoryMethod;

public abstract class Subscription
{
    protected Subscription(string name, decimal monthlyFee, int minimumPeriodMonths, IEnumerable<string> channels, IEnumerable<string> features)
    {
        Name = name;
        MonthlyFee = monthlyFee;
        MinimumPeriodMonths = minimumPeriodMonths;
        Channels = channels.Distinct().ToArray();
        Features = features.Distinct().ToArray();
    }

    public string Name { get; }

    public decimal MonthlyFee { get; }

    public int MinimumPeriodMonths { get; }

    public IReadOnlyList<string> Channels { get; }

    public IReadOnlyList<string> Features { get; }

    public string Describe()
    {
        return $"{Name}: {MonthlyFee:0.00} UAH/month, min period {MinimumPeriodMonths} month(s), channels [{string.Join(", ", Channels)}], features [{string.Join(", ", Features)}]";
    }
}