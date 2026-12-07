using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.DAL.Sources;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Factory;

public sealed class DaoFactory : IDaoFactory
{
    private readonly bool useCache;
    private readonly Lock sync = new();
    private readonly Dictionary<Type, IProductDao<PrintedProduct>> daos = [];
    private readonly List<IProductDao<PrintedProduct>> registrationOrder = [];

    public DaoFactory(bool useCache = true)
    {
        this.useCache = useCache;
    }

    public static DaoFactory Instance { get; } = new();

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

    public IReadOnlyList<IProductDao<PrintedProduct>> GetAllDaos()
    {
        lock (sync)
        {
            return registrationOrder.ToList();
        }
    }

    public void InvalidateCaches()
    {
        foreach (var cacheable in GetAllDaos().OfType<ICacheable>())
        {
            cacheable.Invalidate();
        }
    }
}
