namespace Lab2.FactoryMethod;

public sealed class EducationalSubscription : Subscription
{
    public EducationalSubscription(IEnumerable<string>? extraFeatures = null)
        : base(
            "Educational Subscription",
            99.00m,
            3,
            new[] { "Documentaries", "Lectures", "Science", "Language Learning" },
            new[] { "Ad-free content", "Classroom mode", "Teacher recommendations" }.Concat(extraFeatures ?? Array.Empty<string>()))
    {
    }
}