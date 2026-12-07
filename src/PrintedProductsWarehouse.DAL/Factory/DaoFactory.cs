using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.DAL.Sources;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Factory;

/// <summary>
/// Builds one DAO per configured product type and returns the same instance on every request.
/// Sources are registered at startup with <see cref="ConfigureSource{T}"/>.
/// </summary>
public sealed class DaoFactory : IDaoFactory
{
    private readonly bool useCache;
    private readonly Lock sync = new();
    private readonly Dictionary<Type, IProductDao<PrintedProduct>> daos = [];
    private readonly List<IProductDao<PrintedProduct>> registrationOrder = [];

    /// <summary>
    /// Creates a factory.
    /// </summary>
    /// <param name="useCache">Whether DAOs keep data in memory after the first read.</param>
    public DaoFactory(bool useCache = true)
    {
        this.useCache = useCache;
    }

    /// <summary>
    /// Shared instance with caching enabled, used when nothing else is configured.
    /// </summary>
    public static DaoFactory Instance { get; } = new();

    /// <summary>
    /// Registers the data source for products of type <typeparamref name="T"/>.
    /// Registering a type again replaces its source.
    /// </summary>
    public void ConfigureSource<T>(ISource<T> source)
        where T : PrintedProduct
    {
        ArgumentNullException.ThrowIfNull(source);

        IProductDao<T> dao = new ProductDao<T>(source);
        if (useCache)
        {
            dao = new CachingProductDao<T>(dao);
        }

        lock (sync)
        {
            if (daos.TryGetValue(typeof(T), out var existing))
            {
                registrationOrder[registrationOrder.IndexOf(existing)] = dao;
            }
            else
            {
                registrationOrder.Add(dao);
            }

            daos[typeof(T)] = dao;
        }
    }

    /// <inheritdoc />
    public IProductDao<T> GetDao<T>()
        where T : PrintedProduct
    {
        lock (sync)
        {
            return daos.TryGetValue(typeof(T), out var dao)
                ? (IProductDao<T>)dao
                : throw new DaoException($"No data source is configured for {typeof(T).Name}.");
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<IProductDao<PrintedProduct>> GetAllDaos()
    {
        lock (sync)
        {
            return registrationOrder.ToList();
        }
    }

    /// <inheritdoc />
    public void InvalidateCaches()
    {
        foreach (var cacheable in GetAllDaos().OfType<ICacheable>())
        {
            cacheable.Invalidate();
        }
    }
}
