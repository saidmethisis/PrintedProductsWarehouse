using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.Main;
using PrintedProductsWarehouse.Main.Config;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Logging;
using PrintedProductsWarehouse.Service.Models;
using PrintedProductsWarehouse.View.Factory;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Main;

/// <summary>
/// Runs the fully wired application over the real data files shipped with it.
/// </summary>
[TestFixture]
public class IntegrationTests
{
    private static readonly string BaseDirectory = AppContext.BaseDirectory;

    private static AppConfiguration LoadConfiguration(string name) =>
        ConfigurationManager.Load(Path.Combine(BaseDirectory, "Resources", $"{name}.properties"));

    [TestCase("app")]
    [TestCase("app-json")]
    public void ShippedConfiguration_LoadsEveryDataFile(string configurationName)
    {
        var daoFactory = new Startup(LoadConfiguration(configurationName), BaseDirectory).CreateDaoFactory();

        var products = new ProductService(daoFactory).GetAll(SortOptions.Default);

        Assert.Multiple(() =>
        {
            Assert.That(products.Count(p => p.Type == "Book"), Is.EqualTo(18));
            Assert.That(products.Count(p => p.Type == "Magazine"), Is.EqualTo(9));
            Assert.That(products.Count(p => p.Type == "Newspaper"), Is.EqualTo(7));
        });
    }

    [Test]
    public void CsvAndJsonData_AreIdentical()
    {
        var fromCsv = new ProductService(new Startup(LoadConfiguration("app"), BaseDirectory).CreateDaoFactory());
        var fromJson = new ProductService(new Startup(LoadConfiguration("app-json"), BaseDirectory).CreateDaoFactory());

        var csvProducts = fromCsv.GetAll(SortOptions.Default);
        var jsonProducts = fromJson.GetAll(SortOptions.Default);

        Assert.That(jsonProducts.Select(Describe), Is.EqualTo(csvProducts.Select(Describe)));
    }

    [Test]
    public void CacheSetting_ControlsDaoType()
    {
        var cached = new Startup(LoadConfiguration("app"), BaseDirectory).CreateDaoFactory();
        var uncached = new Startup(LoadConfiguration("app") with { CacheEnabled = false }, BaseDirectory).CreateDaoFactory();

        Assert.Multiple(() =>
        {
            Assert.That(cached.GetAllDaos(), Is.All.InstanceOf<ICacheable>());
            Assert.That(uncached.GetAllDaos(), Has.None.InstanceOf<ICacheable>());
        });
    }

    [Test]
    public void FullSession_ProcessesCommandsEndToEnd()
    {
        var console = new FakeConsole(
            "find author=tolkien",
            "find type=newspaper language=uzbek",
            "find type=magazine price=;6 sort=price",
            "list type=book sort=year order=asc",
            "show np-0007",
            "stats",
            "reload",
            "exit");
        var view = new Startup(LoadConfiguration("app"), BaseDirectory).CreateView(console);

        view.Start();

        Assert.That(console.Output, Does.Contain("Found 1 product(s)")
            .And.Contain("The Hobbit")
            .And.Contain("Unknown parameter 'language'")
            .And.Contain("Wired")
            .And.Contain("18 product(s), sorted by year (ascending)")
            .And.Contain("Xalq so'zi [NP-0007]")
            .And.Contain("Titles:        34")
            .And.Contain("Inventory reloaded: 34 product(s).")
            .And.Contain("Goodbye!"));
    }

    [Test]
    public void MissingDataFile_IsReportedToUser()
    {
        var config = LoadConfiguration("app") with { BooksFile = "missing.csv" };
        var console = new FakeConsole("list", "exit");

        new Startup(config, BaseDirectory).CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("Error: Operation failed: Cannot read the inventory: Data file not found"));
    }

    [Test]
    public void LoggingEnabled_WritesOperationLog()
    {
        var logFile = Path.Combine(Path.GetTempPath(), $"ppw-ops-{Guid.NewGuid():N}.log");
        var config = LoadConfiguration("app") with { LogEnabled = true, LogFile = logFile };

        try
        {
            new Startup(config, BaseDirectory).CreateView(new FakeConsole("find author=tolkien", "show XX-1", "exit")).Start();

            var records = File.ReadAllLines(logFile);
            Assert.Multiple(() =>
            {
                Assert.That(records, Has.Length.EqualTo(2));
                Assert.That(records[0], Does.Contain("Search(author=tolkien; sort=Id Ascending) | OK, 1 result(s)"));
                Assert.That(records[1], Does.Contain("GetById(XX-1) | OK, not found"));
            });
        }
        finally
        {
            File.Delete(logFile);
        }
    }

    [TestCase(true)]
    [TestCase(false)]
    public void Container_ResolvesEveryLayer(bool logEnabled)
    {
        var config = LoadConfiguration("app") with { LogEnabled = logEnabled };
        var container = new Startup(config, BaseDirectory).CreateContainer(new FakeConsole());

        Assert.Multiple(() =>
        {
            Assert.That(container.Resolve<IProductService>(), logEnabled
                ? Is.InstanceOf<LoggingProductService>()
                : Is.InstanceOf<ProductService>());
            Assert.That(container.Resolve<IViewFactory>().CreateView(), Is.Not.Null);
            Assert.That(container.IsRegistered<IOperationLog>(), Is.EqualTo(logEnabled));
        });
    }

    private static string Describe(PrintedProductsWarehouse.Service.Dto.ProductDto p) =>
        $"{p.Id}|{p.Type}|{p.Title}|{p.Category}|{p.Publisher}|{p.Year}|{p.Price}|{p.Quantity}|" +
        string.Join(",", p.Details.Select(d => $"{d.Name}={d.Value}"));
}
