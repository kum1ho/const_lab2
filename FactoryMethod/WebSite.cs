namespace Lab2.FactoryMethod;

public sealed class WebSite : SubscriptionCreator
{
    protected override Subscription CreateSubscription(SubscriptionPlan plan)
    {
        return plan switch
        {
            SubscriptionPlan.Domestic => new DomesticSubscription(new[] { "Instant web activation" }),
            SubscriptionPlan.Educational => new EducationalSubscription(new[] { "Online student verification" }),
            SubscriptionPlan.Premium => new PremiumSubscription(new[] { "Web-based account management" }),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), plan, "Unsupported subscription plan")
        };
    }
}