using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Service factory that returns a given service.
/// </summary>
internal sealed class StubServiceFactory(IProductService service) : IServiceFactory
{
    public IProductService CreateProductService() => service;
}
