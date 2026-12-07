using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;
using PrintedProductsWarehouse.Domain.ValueObjects;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Domain;

[TestFixture]
public class PredicateTests
{
    private static readonly Book CleanCode = TestProducts.Book();
    private static readonly Magazine Geographic = TestProducts.Magazine();

    [Test]
    public void IdPredicate_IgnoresCase()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new IdPredicate("bk-0001").Test(CleanCode), Is.True);
            Assert.That(new IdPredicate("BK-0002").Test(CleanCode), Is.False);
        });
    }

    [Test]
    public void TitleContainsPredicate_MatchesSubstringIgnoringCase()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new TitleContainsPredicate("CLEAN").Test(CleanCode), Is.True);
            Assert.That(new TitleContainsPredicate("dirty").Test(CleanCode), Is.False);
        });
    }

    [TestCase("")]
    [TestCase("  ")]
    public void TextPredicates_BlankText_Throw(string text)
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentException>(() => _ = new IdPredicate(text));
            Assert.Throws<ArgumentException>(() => _ = new TitleContainsPredicate(text));
            Assert.Throws<ArgumentException>(() => _ = new PublisherContainsPredicate(text));
            Assert.Throws<ArgumentException>(() => _ = new AuthorContainsPredicate(text));
        });
    }

    [Test]
    public void AuthorContainsPredicate_NeverMatchesNonBooks()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new AuthorContainsPredicate("martin").Test(CleanCode), Is.True);
            Assert.That(new AuthorContainsPredicate("national").Test(Geographic), Is.False);
        });
    }

    [Test]
    public void PublisherContainsPredicate_MatchesSubstring()
    {
        Assert.That(new PublisherContainsPredicate("prentice").Test(CleanCode), Is.True);
    }

    [Test]
    public void CategoryAndTypePredicates_MatchExactValue()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new CategoryPredicate(ProductCategory.Technology).Test(CleanCode), Is.True);
            Assert.That(new CategoryPredicate(ProductCategory.Fiction).Test(CleanCode), Is.False);
            Assert.That(new TypePredicate(ProductType.Magazine).Test(Geographic), Is.True);
            Assert.That(new TypePredicate(ProductType.Book).Test(Geographic), Is.False);
        });
    }

    [Test]
    public void RangePredicates_UseInclusiveBounds()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new PriceRangePredicate(new Range<decimal>(35.50m, 40m)).Test(CleanCode), Is.True);
            Assert.That(new PriceRangePredicate(new Range<decimal>(0m, 35.49m)).Test(CleanCode), Is.False);
            Assert.That(new QuantityRangePredicate(new Range<int>(12, 12)).Test(CleanCode), Is.True);
            Assert.That(new YearRangePredicate(new Range<int>(2000, 2007)).Test(CleanCode), Is.False);
        });
    }

    [Test]
    public void InStockPredicate_RejectsZeroQuantity()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new InStockPredicate().Test(CleanCode), Is.True);
            Assert.That(new InStockPredicate().Test(TestProducts.Book(quantity: 0)), Is.False);
        });
    }

    [Test]
    public void And_RequiresBoth()
    {
        IPredicate<PrintedProduct> isBook = new TypePredicate(ProductType.Book);
        IPredicate<PrintedProduct> isCheap = new PriceRangePredicate(new Range<decimal>(0m, 10m));

        var combined = isBook.And(isCheap);

        Assert.Multiple(() =>
        {
            Assert.That(combined.Test(CleanCode), Is.False);
            Assert.That(combined.Test(TestProducts.Book(price: 5m)), Is.True);
        });
    }

    [Test]
    public void Or_RequiresAny()
    {
        IPredicate<PrintedProduct> isBook = new TypePredicate(ProductType.Book);
        IPredicate<PrintedProduct> isMagazine = new TypePredicate(ProductType.Magazine);

        var combined = isBook.Or(isMagazine);

        Assert.Multiple(() =>
        {
            Assert.That(combined.Test(CleanCode), Is.True);
            Assert.That(combined.Test(Geographic), Is.True);
            Assert.That(combined.Test(TestProducts.Newspaper()), Is.False);
        });
    }

    [Test]
    public void Not_InvertsResult()
    {
        IPredicate<PrintedProduct> isBook = new TypePredicate(ProductType.Book);

        Assert.That(isBook.Not().Test(CleanCode), Is.False);
    }

    [Test]
    public void EmptyAnd_IsAlwaysTrue_EmptyOr_IsAlwaysFalse()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new AndPredicate<PrintedProduct>([]).Test(CleanCode), Is.True);
            Assert.That(new OrPredicate<PrintedProduct>([]).Test(CleanCode), Is.False);
            Assert.That(new AnyPredicate<PrintedProduct>().Test(CleanCode), Is.True);
        });
    }

    [Test]
    public void ProductPredicate_CanBeUsedForSubtype()
    {
        // IPredicate is contravariant: a predicate over all products works for books.
        IPredicate<Book> forBooks = new TitleContainsPredicate("clean");

        Assert.That(forBooks.Test(CleanCode), Is.True);
    }
}
