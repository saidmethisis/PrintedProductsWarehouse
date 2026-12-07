namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Component that keeps data in memory and can drop it on request.
/// </summary>
public interface ICacheable
{
    bool IsCached { get; }

    void Invalidate();
}
