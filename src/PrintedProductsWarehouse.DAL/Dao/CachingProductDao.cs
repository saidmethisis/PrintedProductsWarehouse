using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Dao;

public sealed class CachingProductDao<T> : ProductDaoBase<T>, ICacheable
    where T : PrintedProduct
{
    private readonly IProductDao<T> inner;
    private readonly Lock sync = new();
    private IReadOnlyList<T>? cache;

    public CachingProductDao(IProductDao<T> inner)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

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

    public override IReadOnlyList<T> FindAll()
    {
        lock (sync)
        {
            return cache ??= inner.FindAll();
        }
    }

    public void Invalidate()
    {
        lock (sync)
        {
            cache = null;
        }
    }
}
