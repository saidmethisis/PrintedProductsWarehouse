using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.View.Console;

namespace PrintedProductsWarehouse.View.Factory;

/// <summary>
/// Provides the view to the application entry point.
/// </summary>
public interface IViewFactory
{
    /// <summary>Returns the view.</summary>
    IView CreateView();
}

/// <summary>
/// Creates a <see cref="ConsoleView"/> over the controller from the controller factory.
/// A ready view can be registered with <see cref="Configure"/>.
/// </summary>
public sealed class ViewFactory : IViewFactory
{
    private readonly IControllerFactory controllerFactory;
    private readonly IConsole console;
    private readonly ApplicationInfo info;
    private IView? configured;

    /// <summary>Creates the factory.</summary>
    public ViewFactory(IControllerFactory controllerFactory, IConsole console, ApplicationInfo info)
    {
        this.controllerFactory = controllerFactory ?? throw new ArgumentNullException(nameof(controllerFactory));
        this.console = console ?? throw new ArgumentNullException(nameof(console));
        this.info = info ?? throw new ArgumentNullException(nameof(info));
    }

    /// <summary>Registers the view to return from <see cref="CreateView"/>.</summary>
    public void Configure(IView view)
    {
        configured = view ?? throw new ArgumentNullException(nameof(view));
    }

    /// <inheritdoc />
    public IView CreateView() =>
        configured ?? new ConsoleView(controllerFactory.CreateController(), console, info);
}
