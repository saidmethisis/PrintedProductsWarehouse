using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Controller.Factory;

/// <summary>
/// Provides the controller to the view layer without exposing how it is built.
/// </summary>
public interface IControllerFactory
{
    IController CreateController();
}

public sealed class ControllerFactory : IControllerFactory
{
    private readonly Lazy<IController> defaultController;
    private IController? configured;

    public ControllerFactory(IServiceFactory serviceFactory)
    {
        ArgumentNullException.ThrowIfNull(serviceFactory);
        defaultController = new Lazy<IController>(() => new Controller(serviceFactory));
    }

    public static ControllerFactory Instance { get; } = new(ServiceFactory.Instance);

    public void Configure(IController controller)
    {
        configured = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    public IController CreateController() => configured ?? defaultController.Value;
}
