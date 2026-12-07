using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Controller.Factory;

/// <summary>
/// Provides the controller to the view layer without exposing how it is built.
/// </summary>
public interface IControllerFactory
{
    /// <summary>Returns the controller.</summary>
    IController CreateController();
}

/// <summary>
/// Creates the controller once and returns the same instance afterwards.
/// A ready instance can be registered with <see cref="Configure"/>.
/// </summary>
public sealed class ControllerFactory : IControllerFactory
{
    private readonly Lazy<IController> defaultController;
    private IController? configured;

    /// <summary>Creates a factory that builds a <see cref="Controller"/> over the service factory.</summary>
    public ControllerFactory(IServiceFactory serviceFactory)
    {
        ArgumentNullException.ThrowIfNull(serviceFactory);
        defaultController = new Lazy<IController>(() => new Controller(serviceFactory));
    }

    /// <summary>Shared instance working over <see cref="ServiceFactory.Instance"/>.</summary>
    public static ControllerFactory Instance { get; } = new(ServiceFactory.Instance);

    /// <summary>Registers the controller to return from <see cref="CreateController"/>.</summary>
    public void Configure(IController controller)
    {
        configured = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    /// <inheritdoc />
    public IController CreateController() => configured ?? defaultController.Value;
}
