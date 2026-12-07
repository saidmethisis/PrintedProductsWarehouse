using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.DAL.Factory;
using PrintedProductsWarehouse.DAL.Sources.Csv;
using PrintedProductsWarehouse.DAL.Sources.Json;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Main.Config;
using PrintedProductsWarehouse.Service.Factory;
using PrintedProductsWarehouse.View;
using PrintedProductsWarehouse.View.Console;
using PrintedProductsWarehouse.View.Factory;

namespace PrintedProductsWarehouse.Main;

/// <summary>
/// Composition root: wires the layers together according to the configuration.
/// This is the only place that knows the concrete classes of every layer.
/// </summary>
public sealed class Startup
{
    private readonly AppConfiguration configuration;
    private readonly string baseDirectory;

    /// <summary>
    /// Creates the startup.
    /// </summary>
    /// <param name="configuration">Application settings.</param>
    /// <param name="baseDirectory">Folder that relative data paths start from.</param>
    public Startup(AppConfiguration configuration, string baseDirectory)
    {
        this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        this.baseDirectory = baseDirectory ?? throw new ArgumentNullException(nameof(baseDirectory));
    }

    /// <summary>
    /// Builds every layer and returns the view, ready to start.
    /// </summary>
    public IView CreateView(IConsole console)
    {
        ArgumentNullException.ThrowIfNull(console);

        var daoFactory = CreateDaoFactory();
        var serviceFactory = new ServiceFactory(daoFactory, configuration.LowStockThreshold);
        var controllerFactory = new ControllerFactory(serviceFactory);
        var viewFactory = new ViewFactory(controllerFactory, console, CreateApplicationInfo());

        return viewFactory.CreateView();
    }

    /// <summary>
    /// Creates the DAO factory with a data source for every product type.
    /// </summary>
    /// <exception cref="ConfigurationException">When the data format is not supported.</exception>
    public DaoFactory CreateDaoFactory()
    {
        var factory = new DaoFactory(configuration.CacheEnabled);

        switch (configuration.DataFormat)
        {
            case DataFormat.Csv:
                factory.ConfigureSource(new CsvSource<Book>(DataPath(configuration.BooksFile), new BookRecordParser()));
                factory.ConfigureSource(new CsvSource<Magazine>(DataPath(configuration.MagazinesFile), new MagazineRecordParser()));
                factory.ConfigureSource(new CsvSource<Newspaper>(DataPath(configuration.NewspapersFile), new NewspaperRecordParser()));
                break;

            case DataFormat.Json:
                factory.ConfigureSource(new JsonSource<Book>(DataPath(configuration.BooksFile)));
                factory.ConfigureSource(new JsonSource<Magazine>(DataPath(configuration.MagazinesFile)));
                factory.ConfigureSource(new JsonSource<Newspaper>(DataPath(configuration.NewspapersFile)));
                break;

            default:
                throw new ConfigurationException($"Unsupported data format: {configuration.DataFormat}.");
        }

        return factory;
    }

    private ApplicationInfo CreateApplicationInfo() => new(
        configuration.AppName,
        configuration.AppVersion,
        configuration.CreatedOn,
        configuration.DeveloperName,
        configuration.DeveloperEmail);

    private string DataPath(string fileName) =>
        Path.GetFullPath(Path.Combine(baseDirectory, configuration.DataDirectory, fileName));
}
