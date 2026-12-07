using PrintedProductsWarehouse.DAL.Factory;

namespace PrintedProductsWarehouse.Service.Factory;

/// <summary>
/// Creates the product service once and returns the same instance afterwards.
/// A ready instance can be registered with <see cref="Configure"/>.
/// </summary>
public sealed class ServiceFactory : IServiceFactory
{
    private readonly Lazy<IProductService> defaultService;
    private IProductService? configured;

    /// <summary>
    /// Creates a factory that builds a <see cref="ProductService"/> over the given DAO factory.
    /// </summary>
    public ServiceFactory(IDaoFactory daoFactory, int lowStockThreshold = ProductService.DefaultLowStockThreshold)
    {
        ArgumentNullException.ThrowIfNull(daoFactory);
        defaultService = new Lazy<IProductService>(() => new ProductService(daoFactory, lowStockThreshold));
    }

    /// <summary>
    /// Shared instance working over <see cref="DaoFactory.Instance"/>.
    /// </summary>
    public static ServiceFactory Instance { get; } = new(DaoFactory.Instance);

    /// <summary>
    /// Registers the service to return from <see cref="CreateProductService"/>.
    /// </summary>
    public void Configure(IProductService service)
    {
        configured = service ?? throw new ArgumentNullException(nameof(service));
    }

    /// <inheritdoc />
    public IProductService CreateProductService() => configured ?? defaultService.Value;
}
