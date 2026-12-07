namespace PrintedProductsWarehouse.Main.DependencyInjection;

/// <summary>
/// Minimal dependency injection container. Each service type is registered once with a factory
/// that receives the container, so a service can resolve what it depends on. Singletons are
/// created on first use and then shared; transient services are created on every request.
/// Missing registrations and dependency cycles are reported with the chain of types involved.
/// </summary>
/// <remarks>Intended for setting up the application on one thread; it is not thread-safe.</remarks>
public sealed class DependencyContainer
{
    private readonly Dictionary<Type, Registration> registrations = [];
    private readonly List<Type> resolving = [];

    private enum Lifetime
    {
        Singleton,
        Transient,
    }

    /// <summary>
    /// Registers a service that is created once, on first request, and shared afterwards.
    /// </summary>
    /// <exception cref="DependencyResolutionException">When the service is already registered.</exception>
    public DependencyContainer AddSingleton<TService>(Func<DependencyContainer, TService> factory)
        where TService : class =>
        Add(factory, Lifetime.Singleton);

    /// <summary>
    /// Registers a service that is created anew on every request.
    /// </summary>
    /// <exception cref="DependencyResolutionException">When the service is already registered.</exception>
    public DependencyContainer AddTransient<TService>(Func<DependencyContainer, TService> factory)
        where TService : class =>
        Add(factory, Lifetime.Transient);

    /// <summary>
    /// Registers an existing object as a singleton.
    /// </summary>
    /// <exception cref="DependencyResolutionException">When the service is already registered.</exception>
    public DependencyContainer AddInstance<TService>(TService instance)
        where TService : class
    {
        ArgumentNullException.ThrowIfNull(instance);
        return AddSingleton(_ => instance);
    }

    /// <summary>Whether a service of this type is registered.</summary>
    public bool IsRegistered<TService>() => registrations.ContainsKey(typeof(TService));

    /// <summary>
    /// Returns the service, creating it and its dependencies when needed.
    /// </summary>
    /// <exception cref="DependencyResolutionException">When the service or one of its dependencies
    /// is not registered, or the dependencies form a cycle.</exception>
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
