namespace PrintedProductsWarehouse.Service.Factory;

/// <summary>
/// Provides services to the controller layer without exposing how they are built.
/// </summary>
public interface IServiceFactory
{
    IProductService CreateProductService();
}
