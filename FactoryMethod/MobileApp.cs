namespace Lab2.FactoryMethod;

public sealed class MobileApp : SubscriptionCreator
{
    protected override Subscription CreateSubscription(SubscriptionPlan plan)
    {
        return plan switch
        {
            SubscriptionPlan.Domestic => new DomesticSubscription(new[] { "Mobile push notifications", "One-tap renewals" }),
            SubscriptionPlan.Educational => new EducationalSubscription(new[] { "Campus login integration", "Offline lecture queue" }),
            SubscriptionPlan.Premium => new PremiumSubscription(new[] { "Offline downloads from the app", "Cast to TV from phone" }),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), plan, "Unsupported subscription plan")
        };
    }
}