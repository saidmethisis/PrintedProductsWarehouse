using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.DAL.Factory;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Dal;

[TestFixture]
public class DaoFactoryTests
{
    [Test]
    public void GetDao_ConfiguredType_ReturnsSameInstanceEveryTime()
    {
        var factory = new DaoFactory();
        factory.ConfigureSource(new InMemorySource<Book>(TestProducts.Books()));

        var first = factory.GetDao<Book>();
        var second = factory.GetDao<Book>();

        Assert.That(second, Is.SameAs(first));
    }

    [Test]
    public void GetDao_NotConfiguredType_ThrowsDaoException()
    {
        var factory = new DaoFactory();

        Assert.Throws<DaoException>(() => factory.GetDao<Magazine>());
    }

    [Test]
    public void GetDao_CacheEnabled_ReturnsCachingDao()
    {
        var factory = new DaoFactory(useCache: true);
        factory.ConfigureSource(new InMemorySource<Book>([]));

        Assert.That(factory.GetDao<Book>(), Is.InstanceOf<CachingProductDao<Book>>());
    }

    [Test]
    public void GetDao_CacheDisabled_ReturnsPlainDao()
    {
        var factory = new DaoFactory(useCache: false);
        factory.ConfigureSource(new InMemorySource<Book>([]));

        Assert.That(factory.GetDao<Book>(), Is.InstanceOf<ProductDao<Book>>());
    }

    [Test]
    public void GetAllDaos_KeepsRegistrationOrder_AndReplacesReconfiguredType()
    {
        var factory = new DaoFactory();
        factory.ConfigureSource(new InMemorySource<Book>(TestProducts.Books()));
        factory.ConfigureSource(new InMemorySource<Magazine>(TestProducts.Magazines()));
        factory.ConfigureSource(new InMemorySource<Book>([TestProducts.Book()]));

        var daos = factory.GetAllDaos();

        Assert.That(daos, Has.Count.EqualTo(2));
        Assert.Multiple(() =>
        {
            Assert.That(daos[0].FindAll(), Has.Count.EqualTo(1));
            Assert.That(daos[1].FindAll(), Has.Count.EqualTo(TestProducts.Magazines().Count));
        });
    }

    [Test]
    public void InvalidateCaches_DropsCacheOfEveryDao()
    {
        var factory = new DaoFactory();
        var books = new InMemorySource<Book>(TestProducts.Books());
        var magazines = new InMemorySource<Magazine>(TestProducts.Magazines());
        factory.ConfigureSource(books);
        factory.ConfigureSource(magazines);
        foreach (var dao in factory.GetAllDaos())
        {
            dao.FindAll();
        }

        factory.InvalidateCaches();
        foreach (var dao in factory.GetAllDaos())
        {
            dao.FindAll();
        }

        Assert.Multiple(() =>
        {
            Assert.That(books.ReadCount, Is.EqualTo(2));
            Assert.That(magazines.ReadCount, Is.EqualTo(2));
        });
    }

    [Test]
    public void ConfigureSource_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new DaoFactory().ConfigureSource<Book>(null!));
    }
}
