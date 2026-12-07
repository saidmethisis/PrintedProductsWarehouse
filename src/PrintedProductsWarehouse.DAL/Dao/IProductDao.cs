using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Data access object for products of one type.
/// </summary>
public interface IProductDao<out T>
    where T : PrintedProduct
{
    IReadOnlyList<T> FindAll();

    IReadOnlyList<T> Find(IPredicate<T> predicate);
}
