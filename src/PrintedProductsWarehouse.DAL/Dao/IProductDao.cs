using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Data access object for products of one type.
/// </summary>
/// <typeparam name="T">Type of product. The interface is covariant, so an
/// <c>IProductDao&lt;Book&gt;</c> can be used as an <c>IProductDao&lt;PrintedProduct&gt;</c>.</typeparam>
public interface IProductDao<out T>
    where T : PrintedProduct
{
    /// <summary>
    /// Returns every product.
    /// </summary>
    /// <exception cref="DaoException">When the data cannot be read.</exception>
    IReadOnlyList<T> FindAll();

    /// <summary>
    /// Returns the products that satisfy the predicate.
    /// </summary>
    /// <exception cref="DaoException">When the data cannot be read.</exception>
    IReadOnlyList<T> Find(IPredicate<T> predicate);
}
