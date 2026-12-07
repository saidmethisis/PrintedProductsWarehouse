using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Factory;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Service;

[TestFixture]
public class ServiceFactoryTests
{
    [Test]
    public void CreateProductService_ReturnsSameInstance()
    {
        var factory = new ServiceFactory(new InMemoryDaoFactory());

        var first = factory.CreateProductService();
        var second = factory.CreateProductService();

        Assert.Multiple(() =>
        {
            Assert.That(first, Is.InstanceOf<ProductService>());
            Assert.That(second, Is.SameAs(first));
        });
    }

    [Test]
    public void Configure_ReplacesDefaultService()
    {
        var factory = new ServiceFactory(new InMemoryDaoFactory());
        var custom = new ProductService(new InMemoryDaoFactory([], [], []));

        factory.Configure(custom);

        Assert.That(factory.CreateProductService(), Is.SameAs(custom));
    }

    [Test]
    public void InvalidArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => _ = new ServiceFactory(null!));
            Assert.Throws<ArgumentNullException>(() => new ServiceFactory(new InMemoryDaoFactory()).Configure(null!));
        });
    }
}
