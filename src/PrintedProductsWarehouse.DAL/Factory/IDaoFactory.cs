using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Factory;

/// <summary>
/// Provides DAOs to the service layer without exposing how they are built.
/// </summary>
public interface IDaoFactory
{
    /// <summary>
    /// Returns the DAO for products of type <typeparamref name="T"/>.
    /// </summary>
    /// <exception cref="DaoException">When no data source is configured for the type.</exception>
    IProductDao<T> GetDao<T>()
        where T : PrintedProduct;

    /// <summary>
    /// Returns the DAOs of every configured product type, in registration order.
    /// </summary>
    IReadOnlyList<IProductDao<PrintedProduct>> GetAllDaos();

    /// <summary>
    /// Drops cached data of every DAO, so the next read goes to the storage.
    /// </summary>
    void InvalidateCaches();
}
