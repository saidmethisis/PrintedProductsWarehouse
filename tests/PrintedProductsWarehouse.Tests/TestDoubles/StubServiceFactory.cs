using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

internal sealed class StubServiceFactory(IProductService service) : IServiceFactory
{
    public IProductService CreateProductService() => service;
}
