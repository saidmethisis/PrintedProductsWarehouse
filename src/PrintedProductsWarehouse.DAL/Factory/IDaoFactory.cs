using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Factory;

/// <summary>
/// Provides DAOs to the service layer without exposing how they are built.
/// </summary>
public interface IDaoFactory
{
    IProductDao<T> GetDao<T>()
        where T : PrintedProduct;

    IReadOnlyList<IProductDao<PrintedProduct>> GetAllDaos();

    void InvalidateCaches();
}
