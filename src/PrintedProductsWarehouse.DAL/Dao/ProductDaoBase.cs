using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

public abstract class ProductDaoBase<T> : IProductDao<T>
    where T : PrintedProduct
{
    public abstract IReadOnlyList<T> FindAll();

    public IReadOnlyList<T> Find(IPredicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return FindAll().Where(predicate.Test).ToList();
    }
}
