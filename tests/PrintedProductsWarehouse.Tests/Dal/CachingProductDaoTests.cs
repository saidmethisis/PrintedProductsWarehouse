using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Dal;

[TestFixture]
public class CachingProductDaoTests
{
    private InMemorySource<Book> source = null!;
    private CachingProductDao<Book> dao = null!;

    [SetUp]
    public void SetUp()
    {
        source = new InMemorySource<Book>(TestProducts.Books());
        dao = new CachingProductDao<Book>(new ProductDao<Book>(source));
    }

    [Test]
    public void RepeatedReads_HitSourceOnce()
    {
        dao.FindAll();
        dao.Find(new TypePredicate(ProductType.Book));
        dao.FindAll();

        Assert.Multiple(() =>
        {
            Assert.That(source.ReadCount, Is.EqualTo(1));
            Assert.That(dao.IsCached, Is.True);
        });
    }

    [Test]
    public void Invalidate_ForcesNextReadFromSource()
    {
        dao.FindAll();

        dao.Invalidate();
        dao.FindAll();

        Assert.That(source.ReadCount, Is.EqualTo(2));
    }

    [Test]
    public void FailedRead_IsNotCached()
    {
        source.FailWith = new DaoException("temporary failure");
        Assert.Throws<DaoException>(() => dao.FindAll());

        source.FailWith = null;

        Assert.Multiple(() =>
        {
            Assert.That(dao.FindAll(), Has.Count.EqualTo(TestProducts.Books().Count));
            Assert.That(source.ReadCount, Is.EqualTo(2));
        });
    }

    [Test]
    public void Find_FiltersCachedData()
    {
        var result = dao.Find(new InStockPredicate());

        Assert.That(result.Select(b => b.Id), Does.Not.Contain("BK-0002"));
    }

    [Test]
    public void Constructor_NullInner_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new CachingProductDao<Book>(null!));
    }
}
