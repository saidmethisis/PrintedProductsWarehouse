namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// Component that keeps data in memory and can drop it on request.
/// </summary>
public interface ICacheable
{
    /// <summary>Whether data is currently held in memory.</summary>
    bool IsCached { get; }

    /// <summary>Drops the cached data; the next read goes to the storage.</summary>
    void Invalidate();
}
