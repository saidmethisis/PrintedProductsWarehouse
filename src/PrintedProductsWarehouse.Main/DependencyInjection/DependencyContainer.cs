namespace PrintedProductsWarehouse.Main.DependencyInjection;

public sealed class DependencyContainer
{
    private readonly Dictionary<Type, Registration> registrations = [];
    private readonly List<Type> resolving = [];

    private enum Lifetime
    {
        Singleton,
        Transient,
    }

    public DependencyContainer AddSingleton<TService>(Func<DependencyContainer, TService> factory)
        where TService : class =>
        Add(factory, Lifetime.Singleton);

    public DependencyContainer AddTransient<TService>(Func<DependencyContainer, TService> factory)
        where TService : class =>
        Add(factory, Lifetime.Transient);

    public DependencyContainer AddInstance<TService>(TService instance)
        where TService : class
    {
        ArgumentNullException.ThrowIfNull(instance);
        return AddSingleton(_ => instance);
    }

    public bool IsRegistered<TService>() => registrations.ContainsKey(typeof(TService));

    public TService Resolve<TService>()
        where TService : class
    {
        var type = typeof(TService);

        if (!registrations.TryGetValue(type, out var registration))
        {
            throw new DependencyResolutionException(
                $"No registration for {type.Name}{DescribeChain()}.");
        }

        if (registration.Instance is not null)
        {
            return (TService)registration.Instance;
        }

        if (resolving.Contains(type))
        {
            throw new DependencyResolutionException(
                $"Circular dependency: {string.Join(" -> ", resolving.Select(t => t.Name))} -> {type.Name}.");
        }

        resolving.Add(type);
        try
        {
            var instance = (TService)registration.Factory(this);
            if (registration.Lifetime == Lifetime.Singleton)
            {
                registration.Instance = instance;
            }

            return instance;
        }
        finally
        {
            resolving.RemoveAt(resolving.Count - 1);
        }
    }

    private DependencyContainer Add<TService>(Func<DependencyContainer, TService> factory, Lifetime lifetime)
        where TService : class
    {
        ArgumentNullException.ThrowIfNull(factory);

        if (!registrations.TryAdd(typeof(TService), new Registration(c => factory(c), lifetime)))
        {
            throw new DependencyResolutionException($"{typeof(TService).Name} is already registered.");
        }

        return this;
    }

    private string DescribeChain() =>
        resolving.Count == 0 ? string.Empty : $" (needed by {string.Join(" -> ", resolving.Select(t => t.Name))})";

    private sealed class Registration(Func<DependencyContainer, object> factory, Lifetime lifetime)
    {
        public Func<DependencyContainer, object> Factory { get; } = factory;

        public Lifetime Lifetime { get; } = lifetime;

        public object? Instance { get; set; }
    }
}
