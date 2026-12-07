using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.DAL.Factory;
using PrintedProductsWarehouse.DAL.Sources.Csv;
using PrintedProductsWarehouse.DAL.Sources.Json;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Main.Config;
using PrintedProductsWarehouse.Main.DependencyInjection;
using PrintedProductsWarehouse.Main.Logging;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Factory;
using PrintedProductsWarehouse.Service.Logging;
using PrintedProductsWarehouse.View;
using PrintedProductsWarehouse.View.Console;
using PrintedProductsWarehouse.View.Factory;

namespace PrintedProductsWarehouse.Main;

public sealed class Startup
{
    private readonly AppConfiguration configuration;
    private readonly string baseDirectory;

    public Startup(AppConfiguration configuration, string baseDirectory)
    {
        this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        this.baseDirectory = baseDirectory ?? throw new ArgumentNullException(nameof(baseDirectory));
    }

    public IView CreateView(IConsole console) => CreateContainer(console).Resolve<IViewFactory>().CreateView();

    public DependencyContainer CreateContainer(IConsole console)
    {
        ArgumentNullException.ThrowIfNull(console);

        var container = new DependencyContainer()
            .AddInstance(console)
            .AddInstance(CreateApplicationInfo())
            .AddSingleton<IDaoFactory>(_ => CreateDaoFactory())
            .AddSingleton<IProductService>(CreateProductService)
            .AddSingleton<IServiceFactory>(c => ConfiguredServiceFactory(c.Resolve<IDaoFactory>(), c.Resolve<IProductService>()))
            .AddSingleton<IControllerFactory>(c => new ControllerFactory(c.Resolve<IServiceFactory>()))
            .AddSingleton<IViewFactory>(c => new ViewFactory(
                c.Resolve<IControllerFactory>(),
                c.Resolve<IConsole>(),
                c.Resolve<ApplicationInfo>()));

        if (configuration.LogEnabled)
        {
            container.AddSingleton<IOperationLog>(c => new FileOperationLog(
                AppPath(configuration.LogFile),
                warning => c.Resolve<IConsole>().WriteLine(warning, OutputStyle.Muted)));
        }

        return container;
    }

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

    private IProductService CreateProductService(DependencyContainer container)
    {
        var service = new ProductService(container.Resolve<IDaoFactory>(), configuration.LowStockThreshold);

        return configuration.LogEnabled
            ? new LoggingProductService(service, container.Resolve<IOperationLog>())
            : service;
    }

    private static ServiceFactory ConfiguredServiceFactory(IDaoFactory daoFactory, IProductService service)
    {
        var factory = new ServiceFactory(daoFactory);
        factory.Configure(service);
        return factory;
    }

    private ApplicationInfo CreateApplicationInfo() => new(
        configuration.AppName,
        configuration.AppVersion,
        configuration.CreatedOn,
        configuration.DeveloperName,
        configuration.DeveloperEmail);

    private string DataPath(string fileName) => AppPath(Path.Combine(configuration.DataDirectory, fileName));

    private string AppPath(string relativePath) => Path.GetFullPath(Path.Combine(baseDirectory, relativePath));
}
