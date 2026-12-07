using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Controller.Commands;
using PrintedProductsWarehouse.Controller.Factory;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Tests.TestDoubles;
using MainController = PrintedProductsWarehouse.Controller.Controller;

namespace PrintedProductsWarehouse.Tests.Controller;

[TestFixture]
public class ControllerTests
{
    private MainController controller = null!;

    [SetUp]
    public void SetUp()
    {
        var service = new ProductService(new InMemoryDaoFactory());
        controller = new MainController(new StubServiceFactory(service));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void GetRequest_BlankInput_ReturnsEmptyRequest(string? input)
    {
        var request = controller.GetRequest(input);

        Assert.Multiple(() =>
        {
            Assert.That(request.IsEmpty, Is.True);
            Assert.That(request.Parameters, Is.Empty);
        });
    }

    [Test]
    public void GetRequest_CommandOnly_HasNoParameters()
    {
        var request = controller.GetRequest("list");

        Assert.Multiple(() =>
        {
            Assert.That(request.Command, Is.EqualTo("list"));
            Assert.That(request.Parameters, Is.Empty);
        });
    }

    [Test]
    public void GetRequest_SplitsCommandAndParameters()
    {
        var request = controller.GetRequest("  find  type=book  price=1;5 ");

        Assert.Multiple(() =>
        {
            Assert.That(request.Command, Is.EqualTo("find"));
            Assert.That(request.Parameters, Is.EqualTo(new[] { "type=book", "price=1;5" }));
        });
    }

    [TestCase("LIST")]
    [TestCase("List")]
    [TestCase("list")]
    public void Execute_CommandNameIsCaseInsensitive(string input)
    {
        Assert.That(controller.Execute(input).Kind, Is.EqualTo(ResponseKind.ProductList));
    }

    [Test]
    public void Execute_EmptyInput_ReturnsHint()
    {
        var response = controller.Execute("   ");

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("help"));
        });
    }

    [Test]
    public void Execute_UnknownCommand_ReturnsError()
    {
        Assert.That(controller.Execute("sell BK-0001").Success, Is.False);
    }

    [Test]
    public void Execute_UnclosedQuote_ReturnsErrorInsteadOfThrowing()
    {
        var response = controller.Execute("find title=\"clean");

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("quote"));
        });
    }

    [Test]
    public void Execute_QuotedTitle_FindsProduct()
    {
        var response = controller.Execute("find title=\"brief history\"");

        Assert.That(response.Products.Single().Id, Is.EqualTo("BK-0003"));
    }

    [Test]
    public void Execute_UnexpectedException_ReturnsErrorInsteadOfThrowing()
    {
        var failing = new MainController(new StubServiceFactory(
            new ThrowingProductService(new InvalidOperationException("boom"))));

        var response = failing.Execute("stats");

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.False);
            Assert.That(response.Message, Does.Contain("boom"));
        });
    }

    [Test]
    public void Execute_Help_ListsAllCommandsInOrder()
    {
        var names = controller.Execute("help").Commands.Select(c => c.Name);

        Assert.That(names, Is.EqualTo(new[] { "help", "list", "find", "show", "stats", "reload", "exit" }));
    }

    [Test]
    public void Execute_Exit_SignalsExit()
    {
        Assert.That(controller.Execute("exit").IsExit, Is.True);
    }

    [Test]
    public void CommandProvider_UnknownOrNullName_ReturnsFallback()
    {
        var provider = new CommandProvider(new StubServiceFactory(new ThrowingProductService(new Exception())));

        Assert.Multiple(() =>
        {
            Assert.That(provider.GetCommand("nope"), Is.InstanceOf<UnknownCommand>());
            Assert.That(provider.GetCommand(null), Is.InstanceOf<UnknownCommand>());
            Assert.That(provider.GetCommand("FIND"), Is.InstanceOf<FindCommand>());
        });
    }

    [Test]
    public void ControllerFactory_ReturnsSameOrConfiguredController()
    {
        var factory = new ControllerFactory(new StubServiceFactory(new ThrowingProductService(new Exception())));
        var first = factory.CreateController();
        var second = factory.CreateController();

        factory.Configure(controller);

        Assert.Multiple(() =>
        {
            Assert.That(second, Is.SameAs(first));
            Assert.That(factory.CreateController(), Is.SameAs(controller));
        });
    }

    [Test]
    public void Constructors_NullArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => _ = new MainController((CommandProvider)null!));
            Assert.Throws<ArgumentNullException>(() => controller.Execute((Request)null!));
        });
    }
}
