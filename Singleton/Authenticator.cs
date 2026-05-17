namespace Lab2.Singleton;

public sealed class Authenticator
{
    private static readonly Lazy<Authenticator> InstanceHolder = new(() => new Authenticator(), LazyThreadSafetyMode.ExecutionAndPublication);

    private Authenticator()
    {
        InstanceId = Guid.NewGuid();
    }

    public static Authenticator Instance => InstanceHolder.Value;

    public Guid InstanceId { get; }

    public string Authenticate(string userName)
    {
        return $"Authenticated {userName} by singleton instance {InstanceId}";
    }
}