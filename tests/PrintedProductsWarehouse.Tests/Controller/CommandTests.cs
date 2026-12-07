using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Controller;

[TestFixture]
public class CommandTests
{
    private ProductService service = null!;

    [SetUp]
    public void SetUp()
    {
        service = new ProductService(new InMemoryDaoFactory());
    }

    [Test]
    public void List_NoParameters_ReturnsAllProducts()
    {
        var response = new ListCommand(service).Execute(new Request("list"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(response.Kind, Is.EqualTo(ResponseKind.ProductList));
            Assert.That(response.Products, Has.Count.EqualTo(9));
        });
    }

    [Test]
    public void List_SortedByPriceDescending()
    {
        var response = new ListCommand(service).Execute(new Request("list", ["sort=price", "order=desc"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Products.Select(p => p.Price), Is.Ordered.Descending);
            Assert.That(response.Message, Does.Contain("price (descending)"));
        });
    }

    [Test]
    public void List_ByType_ReturnsOnlyThatType()
    {
        var response = new ListCommand(service).Execute(new Request("list", ["type=magazine"]));

        Assert.That(response.Products.Select(p => p.Type), Is.All.EqualTo("Magazine"));
    }

    [Test]
    public void List_FilterOtherThanType_IsRejected()
    {
        var response = new ListCommand(service).Execute(new Request("list", ["title=x"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("Unknown parameter").And.Contain("Usage: list"));
        });
    }

    [Test]
    public void List_TypeWithNoProducts_SaysNothingMatches()
    {
        var noNewspapers = new ProductService(new InMemoryDaoFactory(newspapers: []));

        var response = new ListCommand(noNewspapers).Execute(new Request("list", ["type=newspaper"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Products, Is.Empty);
            Assert.That(response.Message, Does.Contain("No products match"));
        });
    }

    [Test]
    public void Find_OutOfStock_ReturnsOnlyEmptyStock()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["instock=no"]));

        Assert.That(response.Products.Select(p => p.Id), Is.EqualTo(new[] { "BK-0002" }));
    }

    [Test]
    public void List_EmptyInventory_SaysSo()
    {
        var empty = new ProductService(new InMemoryDaoFactory([], [], []));

        var response = new ListCommand(empty).Execute(new Request("list"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(response.Products, Is.Empty);
            Assert.That(response.Message, Does.Contain("empty"));
        });
    }

    [Test]
    public void Find_CombinedFilters_ReturnsMatches()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["category=science", "price=10;20"]));

        Assert.That(response.Products.Select(p => p.Id), Is.EquivalentTo(new[] { "BK-0003", "MG-0003" }));
    }

    [Test]
    public void Find_NoMatches_IsSuccessWithMessage()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["title=unknown"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(response.Products, Is.Empty);
            Assert.That(response.Message, Is.EqualTo("No products match the search."));
        });
    }

    [Test]
    public void Find_NoFilters_IsRejected()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["sort=price"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("at least one filter"));
        });
    }

    [Test]
    public void Find_InvalidRange_IsRejected()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["price=50;10"]));

        Assert.That(response.Success, Is.False);
    }

    [Test]
    public void Find_BusinessRuleViolation_ReturnsValidationMessage()
    {
        var response = new FindCommand(service).Execute(new Request("find", ["author=x", "type=newspaper"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.StartWith("Invalid request"));
        });
    }

    [Test]
    public void Show_ExistingId_ReturnsDetails()
    {
        var response = new ShowCommand(service).Execute(new Request("show", ["mg-0002"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Kind, Is.EqualTo(ResponseKind.ProductDetails));
            Assert.That(response.Products.Single().Title, Is.EqualTo("Forbes"));
        });
    }

    [Test]
    public void Show_MissingId_ReturnsError()
    {
        var response = new ShowCommand(service).Execute(new Request("show", ["XX-1"]));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("not found"));
        });
    }

    [Test]
    public void Show_IdGivenAsFilter_IsAccepted()
    {
        var response = new ShowCommand(service).Execute(new Request("show", ["id=mg-0002"]));

        Assert.That(response.Products.Single().Title, Is.EqualTo("Forbes"));
    }

    [TestCase]
    [TestCase("a", "b")]
    public void Show_WrongParameterCount_ReturnsError(params string[] parameters)
    {
        var response = new ShowCommand(service).Execute(new Request("show", parameters));

        Assert.That(response.Success, Is.False);
    }

    [Test]
    public void Stats_ReturnsSummary()
    {
        var response = new StatsCommand(service).Execute(new Request("stats"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Kind, Is.EqualTo(ResponseKind.Summary));
            Assert.That(response.Summary!.TotalTitles, Is.EqualTo(9));
        });
    }

    [Test]
    public void Reload_ReportsCount()
    {
        var response = new ReloadCommand(service).Execute(new Request("reload"));

        Assert.That(response.Message, Does.Contain("9 product(s)"));
    }

    [Test]
    public void StatsAndReload_RejectParameters()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new StatsCommand(service).Execute(new Request("stats", ["x"])).Success, Is.False);
            Assert.That(new ReloadCommand(service).Execute(new Request("reload", ["x"])).Success, Is.False);
        });
    }

    [Test]
    public void ServiceFailure_BecomesErrorResponse()
    {
        var failing = new ThrowingProductService(new ServiceException("Cannot read the inventory: books.csv, line 3"));

        var response = new ListCommand(failing).Execute(new Request("list"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("Operation failed").And.Contain("line 3"));
        });
    }

    [Test]
    public void DaoFailure_ReachesUserAsErrorResponse()
    {
        var daoFactory = new InMemoryDaoFactory();
        daoFactory.Books.FailWith = new DaoException("books.csv, line 7: Price must be a number");

        var response = new FindCommand(new ProductService(daoFactory)).Execute(new Request("find", ["title=x"]));

        Assert.That(response.Message, Does.Contain("line 7"));
    }

    [Test]
    public void Help_ListsGivenCommands()
    {
        CommandInfo[] infos = [new("a", "a", "first"), new("b", "b", "second")];

        var response = new HelpCommand(() => infos).Execute(new Request("help"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Kind, Is.EqualTo(ResponseKind.Help));
            Assert.That(response.Commands, Is.EqualTo(infos));
        });
    }

    [Test]
    public void Exit_SignalsExit()
    {
        var response = new ExitCommand().Execute(new Request("exit"));

        Assert.Multiple(() =>
        {
            Assert.That(response.IsExit, Is.True);
            Assert.That(response.Success, Is.True);
        });
    }

    [Test]
    public void Unknown_ReturnsErrorWithCommandName()
    {
        var response = new UnknownCommand().Execute(new Request("fly"));

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("'fly'"));
        });
    }

    [Test]
    public void ServiceCommands_NullService_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new FindCommand(null!));
    }
}
