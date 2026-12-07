using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Tests.TestDoubles;
using PrintedProductsWarehouse.View;
using PrintedProductsWarehouse.View.Console;
using PrintedProductsWarehouse.View.Factory;
using MainController = PrintedProductsWarehouse.Controller.Controller;

namespace PrintedProductsWarehouse.Tests.View;

[TestFixture]
public class ConsoleViewTests
{
    private static readonly ApplicationInfo Info =
        new("Printed Products Warehouse", "1.0.0", new DateOnly(2026, 12, 7), "Saidjon Alimov", "dev@example.com");

    private static ConsoleView CreateView(FakeConsole console)
    {
        var service = new ProductService(new InMemoryDaoFactory());
        var controller = new MainController(new StubServiceFactory(service));
        return new ConsoleView(controller, console, Info);
    }

    [Test]
    public void Start_ShowsBannerWithDeveloperAndMenu()
    {
        var console = new FakeConsole("exit");

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("Printed Products Warehouse v1.0.0")
            .And.Contain("07 December 2026")
            .And.Contain("Saidjon Alimov <dev@example.com>")
            .And.Contain("Available commands:")
            .And.Contain("find <filter=value>"));
    }

    [Test]
    public void Start_ExitCommand_StopsLoop()
    {
        var console = new FakeConsole("exit", "list");

        CreateView(console).Start();

        Assert.Multiple(() =>
        {
            Assert.That(console.Output, Does.Contain("Goodbye!"));
            Assert.That(console.Output, Does.Not.Contain("product(s), sorted"));
        });
    }

    [Test]
    public void Start_EndOfInput_StopsLoop()
    {
        var console = new FakeConsole();

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("Input ended"));
    }

    [Test]
    public void Start_BlankLines_AreIgnored()
    {
        var console = new FakeConsole("", "   ", "exit");

        CreateView(console).Start();

        Assert.That(console.Writes.Where(w => w.Style == OutputStyle.Error), Is.Empty);
    }

    [Test]
    public void Start_List_PrintsTableWithProducts()
    {
        var console = new FakeConsole("list sort=price order=desc", "exit");

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("ID").And.Contain("Price")
            .And.Contain("The Pragmatic Programmer")
            .And.Contain("42.00"));
    }

    [Test]
    public void Start_FindWithoutResults_PrintsMessage()
    {
        var console = new FakeConsole("find title=zzz", "exit");

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("No products match the search."));
    }

    [Test]
    public void Start_Show_PrintsDetailCard()
    {
        var console = new FakeConsole("show BK-0002", "exit");

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("The Hobbit [BK-0002]")
            .And.Contain("J. R. R. Tolkien")
            .And.Contain("out of stock"));
    }

    [Test]
    public void Start_Stats_PrintsSummary()
    {
        var console = new FakeConsole("stats", "exit");

        CreateView(console).Start();

        Assert.That(console.Output, Does.Contain("Inventory summary").And.Contain("Out of stock:  1"));
    }

    [Test]
    public void Start_Error_IsPrintedInErrorStyle()
    {
        var console = new FakeConsole("fly away", "exit");

        CreateView(console).Start();

        Assert.That(console.Writes, Has.Some.Matches<(string Text, OutputStyle Style)>(
            w => w.Style == OutputStyle.Error && w.Text.Contains("Unknown command 'fly'")));
    }

    [Test]
    public void Constructor_NullArguments_Throw()
    {
        var controller = new MainController(new StubServiceFactory(new ProductService(new InMemoryDaoFactory())));

        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => _ = new ConsoleView(null!, new FakeConsole(), Info));
            Assert.Throws<ArgumentNullException>(() => _ = new ConsoleView(controller, null!, Info));
            Assert.Throws<ArgumentNullException>(() => _ = new ConsoleView(controller, new FakeConsole(), null!));
        });
    }

    [Test]
    public void ViewFactory_CreatesConsoleViewOrConfiguredOne()
    {
        var controllerFactory = new ControllerFactory(new StubServiceFactory(new ProductService(new InMemoryDaoFactory())));
        var factory = new ViewFactory(controllerFactory, new FakeConsole(), Info);
        var created = factory.CreateView();
        var custom = CreateView(new FakeConsole());

        factory.Configure(custom);

        Assert.Multiple(() =>
        {
            Assert.That(created, Is.InstanceOf<ConsoleView>());
            Assert.That(factory.CreateView(), Is.SameAs(custom));
        });
    }
}
