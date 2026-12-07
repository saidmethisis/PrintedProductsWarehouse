using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Decorator that keeps the products of another DAO in memory after the first read,
/// so repeated searches do not read the storage again. <see cref="Invalidate"/> drops the cache.
/// A failed read is not cached.
/// </summary>
/// <typeparam name="T">Type of product.</typeparam>
public sealed class CachingProductDao<T> : IProductDao<T>, ICacheable
    where T : PrintedProduct
{
    private readonly IProductDao<T> inner;
    private readonly Lock sync = new();
    private IReadOnlyList<T>? cache;

    /// <summary>Wraps <paramref name="inner"/> with a cache.</summary>
    public CachingProductDao(IProductDao<T> inner)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    /// <inheritdoc />
    public bool IsCached
    {
        get
        {
            lock (sync)
            {
                return cache is not null;
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<T> FindAll()
    {
        lock (sync)
        {
            return cache ??= inner.FindAll();
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<T> Find(IPredicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return FindAll().Where(predicate.Test).ToList();
    }

    /// <inheritdoc />
    public void Invalidate()
    {
        lock (sync)
        {
            cache = null;
        }
    }
}
