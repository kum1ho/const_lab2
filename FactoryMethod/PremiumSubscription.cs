namespace Lab2.FactoryMethod;

public sealed class PremiumSubscription : Subscription
{
    public PremiumSubscription(IEnumerable<string>? extraFeatures = null)
        : base(
            "Premium Subscription",
            299.00m,
            12,
            new[] { "All channels", "Exclusive premieres", "Live events", "4K catalog" },
            new[] { "4K streaming", "Family sharing", "Priority support", "Downloads on all devices" }.Concat(extraFeatures ?? Array.Empty<string>()))
    {
    }
}