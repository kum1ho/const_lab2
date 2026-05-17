namespace Lab2.FactoryMethod;

public sealed class ManagerCall : SubscriptionCreator
{
    protected override Subscription CreateSubscription(SubscriptionPlan plan)
    {
        return plan switch
        {
            SubscriptionPlan.Domestic => new DomesticSubscription(new[] { "Manual onboarding by manager", "Paper receipt" }),
            SubscriptionPlan.Educational => new EducationalSubscription(new[] { "Bulk institution billing", "Priority support line" }),
            SubscriptionPlan.Premium => new PremiumSubscription(new[] { "Personal manager setup", "VIP onboarding session" }),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), plan, "Unsupported subscription plan")
        };
    }
}