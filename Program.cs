using Lab2.AbstractFactory;
using Lab2.Builder;
using Lab2.FactoryMethod;
using Lab2.Prototype;
using Lab2.Singleton;

Console.OutputEncoding = System.Text.Encoding.UTF8;

RunFactoryMethodDemo();
RunAbstractFactoryDemo();
RunSingletonDemo();
RunPrototypeDemo();
RunBuilderDemo();

static void RunFactoryMethodDemo()
{
    Console.WriteLine("=== Factory Method ===");

    var creators = new SubscriptionCreator[]
    {
        new WebSite(),
        new MobileApp(),
        new ManagerCall()
    };

    foreach (var creator in creators)
    {
        Console.WriteLine($"Channel: {creator.GetType().Name}");

        foreach (var plan in Enum.GetValues<SubscriptionPlan>())
        {
            var subscription = creator.BuySubscription(plan);
            Console.WriteLine(subscription.Describe());
        }

        Console.WriteLine();
    }
}

static void RunAbstractFactoryDemo()
{
    Console.WriteLine("=== Abstract Factory ===");

    IDeviceFactory[] factories =
    {
        new IProneFactory(),
        new KiaomiFactory(),
        new BalaxyFactory()
    };

    foreach (var factory in factories)
    {
        Console.WriteLine($"Brand: {factory.Brand}");
        Console.WriteLine(factory.CreateLaptop().Describe());
        Console.WriteLine(factory.CreateNetbook().Describe());
        Console.WriteLine(factory.CreateEBook().Describe());
        Console.WriteLine(factory.CreateSmartphone().Describe());
        Console.WriteLine();
    }
}

static void RunSingletonDemo()
{
    Console.WriteLine("=== Singleton ===");

    var instances = new List<Guid>();
    var lockObject = new object();

    Parallel.For(0, 8, index =>
    {
        var authenticator = Authenticator.Instance;
        lock (lockObject)
        {
            instances.Add(authenticator.InstanceId);
        }

        Console.WriteLine($"Task {index}: {authenticator.Authenticate($"user{index}")}");
    });

    Console.WriteLine($"Unique instance ids: {instances.Distinct().Count()}");
    Console.WriteLine();
}

static void RunPrototypeDemo()
{
    Console.WriteLine("=== Prototype ===");

    var family = new Virus(
        120.5,
        15,
        "Ancestor-X",
        "Retrovirus",
        new[]
        {
            new Virus(
                64.2,
                8,
                "Parent-Y",
                "Retrovirus",
                new[]
                {
                    new Virus(31.7, 2, "Child-Z", "Retrovirus")
                })
        });

    var clonedFamily = family.Clone();
    clonedFamily.Children[0].Name = "Parent-Y Clone";
    clonedFamily.Children[0].Children[0].Name = "Child-Z Clone";

    Console.WriteLine("Original family:");
    family.Print();
    Console.WriteLine("Cloned family:");
    clonedFamily.Print();
    Console.WriteLine($"Deep clone check (parent reference equal): {ReferenceEquals(family.Children[0], clonedFamily.Children[0])}");
    Console.WriteLine();
}

static void RunBuilderDemo()
{
    Console.WriteLine("=== Builder ===");

    var director = new GameDirector();
    var hero = director.CreateDreamHero(new HeroBuilder());
    var enemy = director.CreateWorstEnemy(new EnemyBuilder());

    Console.WriteLine(hero);
    Console.WriteLine(enemy);
}
