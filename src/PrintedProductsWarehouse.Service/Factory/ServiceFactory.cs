using PrintedProductsWarehouse.DAL.Factory;

namespace PrintedProductsWarehouse.Service.Factory;

public sealed class ServiceFactory : IServiceFactory
{
    private readonly Lazy<IProductService> defaultService;
    private IProductService? configured;

    public ServiceFactory(IDaoFactory daoFactory, int lowStockThreshold = ProductService.DefaultLowStockThreshold)
    {
        ArgumentNullException.ThrowIfNull(daoFactory);
        defaultService = new Lazy<IProductService>(() => new ProductService(daoFactory, lowStockThreshold));
    }

    public static ServiceFactory Instance { get; } = new(DaoFactory.Instance);

    public void Configure(IProductService service)
    {
        configured = service ?? throw new ArgumentNullException(nameof(service));
    }

    public IProductService CreateProductService() => configured ?? defaultService.Value;
}
