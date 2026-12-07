namespace PrintedProductsWarehouse.Service.Factory;

/// <summary>
/// Provides services to the controller layer without exposing how they are built.
/// </summary>
public interface IServiceFactory
{
    /// <summary>Returns the product service.</summary>
    IProductService CreateProductService();
}
