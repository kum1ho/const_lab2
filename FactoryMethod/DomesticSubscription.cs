namespace Lab2.FactoryMethod;

public sealed class DomesticSubscription : Subscription
{
    public DomesticSubscription(IEnumerable<string>? extraFeatures = null)
        : base(
            "Domestic Subscription",
            149.00m,
            1,
            new[] { "News", "Sports", "Local Movies", "Kids" },
            new[] { "HD streaming", "Single screen", "Offline viewing on selected plans" }.Concat(extraFeatures ?? Array.Empty<string>()))
    {
    }
}