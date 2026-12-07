using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Base for DAOs: filtering is the same for every DAO, so subclasses only implement <see cref="FindAll"/>.
/// </summary>
/// <typeparam name="T">Type of product.</typeparam>
public abstract class ProductDaoBase<T> : IProductDao<T>
    where T : PrintedProduct
{
    /// <inheritdoc />
    public abstract IReadOnlyList<T> FindAll();

    /// <inheritdoc />
    public IReadOnlyList<T> Find(IPredicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return FindAll().Where(predicate.Test).ToList();
    }
}
