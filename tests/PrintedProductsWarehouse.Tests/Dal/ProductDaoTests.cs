using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Dao;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;
using PrintedProductsWarehouse.Domain.ValueObjects;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Dal;

[TestFixture]
public class ProductDaoTests
{
    [Test]
    public void FindAll_ReturnsEveryProduct()
    {
        var dao = new ProductDao<Book>(new InMemorySource<Book>(TestProducts.Books()));

        Assert.That(dao.FindAll(), Is.EquivalentTo(TestProducts.Books()));
    }

    [Test]
    public void Find_PriceRange_ReturnsOnlyMatching()
    {
        var dao = new ProductDao<Book>(new InMemorySource<Book>(TestProducts.Books()));

        var result = dao.Find(new PriceRangePredicate(new Range<decimal>(15m, 20m)));

        Assert.That(result.Select(b => b.Id), Is.EquivalentTo(new[] { "BK-0002", "BK-0003" }));
    }

    [Test]
    public void Find_CombinedPredicate_AppliesAllConditions()
    {
        var dao = new ProductDao<Book>(new InMemorySource<Book>(TestProducts.Books()));
        var predicate = new CategoryPredicate(ProductCategory.Technology).And(new YearRangePredicate(new Range<int>(2010, 2030)));

        var result = dao.Find(predicate);

        Assert.That(result.Single().Id, Is.EqualTo("BK-0004"));
    }

    [Test]
    public void Find_NoMatches_ReturnsEmptyList()
    {
        var dao = new ProductDao<Book>(new InMemorySource<Book>(TestProducts.Books()));

        Assert.That(dao.Find(new IdPredicate("XX-9999")), Is.Empty);
    }

    [Test]
    public void Find_NullPredicate_Throws()
    {
        var dao = new ProductDao<Book>(new InMemorySource<Book>([]));

        Assert.Throws<ArgumentNullException>(() => dao.Find(null!));
    }

    [Test]
    public void FindAll_DuplicateIds_ThrowsDaoException()
    {
        var source = new InMemorySource<Book>([TestProducts.Book(id: "BK-1"), TestProducts.Book(id: "bk-1")]);
        var dao = new ProductDao<Book>(source);

        var ex = Assert.Throws<DaoException>(() => dao.FindAll());
        Assert.That(ex!.Message, Does.Contain("Duplicate"));
    }

    [Test]
    public void FindAll_SourceFails_PropagatesDaoException()
    {
        var source = new InMemorySource<Book>([]) { FailWith = new DaoException("disk error") };
        var dao = new ProductDao<Book>(source);

        Assert.Throws<DaoException>(() => dao.FindAll());
    }

    [Test]
    public void FindAll_ReadsSourceEveryTime()
    {
        var source = new InMemorySource<Book>(TestProducts.Books());
        var dao = new ProductDao<Book>(source);

        dao.FindAll();
        dao.FindAll();

        Assert.That(source.ReadCount, Is.EqualTo(2));
    }

    [Test]
    public void Dao_IsCovariant()
    {
        IProductDao<PrintedProduct> dao = new ProductDao<Book>(new InMemorySource<Book>(TestProducts.Books()));

        Assert.That(dao.FindAll(), Has.Count.EqualTo(TestProducts.Books().Count));
    }
}
