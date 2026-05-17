namespace Lab2.FactoryMethod;

public abstract class SubscriptionCreator
{
    public Subscription BuySubscription(SubscriptionPlan plan)
    {
        var subscription = CreateSubscription(plan);
        Console.WriteLine($"{GetType().Name} created {subscription.Name}");
        return subscription;
    }

    protected abstract Subscription CreateSubscription(SubscriptionPlan plan);
}