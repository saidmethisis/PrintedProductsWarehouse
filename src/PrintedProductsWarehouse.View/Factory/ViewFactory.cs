using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.View.Console;

namespace PrintedProductsWarehouse.View.Factory;

/// <summary>
/// Provides the view to the application entry point.
/// </summary>
public interface IViewFactory
{
    IView CreateView();
}

public sealed class ViewFactory : IViewFactory
{
    private readonly IControllerFactory controllerFactory;
    private readonly IConsole console;
    private readonly ApplicationInfo info;
    private IView? configured;

    public ViewFactory(IControllerFactory controllerFactory, IConsole console, ApplicationInfo info)
    {
        this.controllerFactory = controllerFactory ?? throw new ArgumentNullException(nameof(controllerFactory));
        this.console = console ?? throw new ArgumentNullException(nameof(console));
        this.info = info ?? throw new ArgumentNullException(nameof(info));
    }

    public void Configure(IView view)
    {
        configured = view ?? throw new ArgumentNullException(nameof(view));
    }

    public IView CreateView() =>
        configured ?? new ConsoleView(controllerFactory.CreateController(), console, info);
}
