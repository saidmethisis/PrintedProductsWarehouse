using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Service.Models;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Service;

[TestFixture]
public class ProductServiceTests
{
    private static readonly int TotalCount =
        TestProducts.Books().Count + TestProducts.Magazines().Count + TestProducts.Newspapers().Count;

    private InMemoryDaoFactory daoFactory = null!;
    private ProductService service = null!;

    [SetUp]
    public void SetUp()
    {
        daoFactory = new InMemoryDaoFactory();
        service = new ProductService(daoFactory);
    }

    [Test]
    public void GetAll_ReturnsProductsOfEveryType()
    {
        var all = service.GetAll(SortOptions.Default);

        Assert.That(all, Has.Count.EqualTo(TotalCount));
        Assert.That(all.Select(p => p.Type).Distinct(), Is.EquivalentTo(new[] { "Book", "Magazine", "Newspaper" }));
    }

    [Test]
    public void GetAll_DefaultSort_IsById()
    {
        var ids = service.GetAll(SortOptions.Default).Select(p => p.Id).ToList();

        Assert.That(ids, Is.Ordered.Using<string>(StringComparer.OrdinalIgnoreCase));
    }

    [Test]
    public void GetAll_SortByPriceDescending_OrdersByPrice()
    {
        var prices = service.GetAll(new SortOptions(SortField.Price, SortDirection.Descending)).Select(p => p.Price);

        Assert.That(prices, Is.Ordered.Descending);
    }

    [TestCase(SortField.Title)]
    [TestCase(SortField.Publisher)]
    [TestCase(SortField.Year)]
    [TestCase(SortField.Quantity)]
    [TestCase(SortField.Category)]
    [TestCase(SortField.Type)]
    public void GetAll_AnySortField_ReturnsEveryProduct(SortField field)
    {
        Assert.That(service.GetAll(new SortOptions(field)), Has.Count.EqualTo(TotalCount));
    }

    [Test]
    public void GetAll_EqualKeys_AreOrderedById()
    {
        daoFactory = new InMemoryDaoFactory(
            books: [TestProducts.Book("BK-0002", price: 10m), TestProducts.Book("BK-0001", price: 10m)],
            magazines: [],
            newspapers: []);
        service = new ProductService(daoFactory);

        var ids = service.GetAll(new SortOptions(SortField.Price)).Select(p => p.Id);

        Assert.That(ids, Is.EqualTo(new[] { "BK-0001", "BK-0002" }));
    }

    [Test]
    public void GetAll_EmptyInventory_ReturnsEmpty()
    {
        service = new ProductService(new InMemoryDaoFactory([], [], []));

        Assert.That(service.GetAll(SortOptions.Default), Is.Empty);
    }

    [Test]
    public void Search_ByTitle_IsCaseInsensitiveAcrossTypes()
    {
        var result = service.Search(new SearchCriteria { Title = "TIMES" }, SortOptions.Default);

        Assert.That(result.Select(p => p.Id), Is.EquivalentTo(new[] { "NP-0001", "NP-0002" }));
    }

    [Test]
    public void Search_CombinedCriteria_AppliesAll()
    {
        var criteria = new SearchCriteria
        {
            Category = ProductCategory.Science,
            Price = new Range<decimal>(10m, 20m),
        };

        var result = service.Search(criteria, SortOptions.Default);

        Assert.That(result.Select(p => p.Id), Is.EquivalentTo(new[] { "BK-0003", "MG-0003" }));
    }

    [Test]
    public void Search_ByTypeAndYear_ReturnsMatching()
    {
        var criteria = new SearchCriteria { Type = ProductType.Book, Year = new Range<int>(1900, 1999) };

        var result = service.Search(criteria, SortOptions.Default);

        Assert.That(result.Select(p => p.Id), Is.EquivalentTo(new[] { "BK-0002", "BK-0003" }));
    }

    [Test]
    public void Search_ByAuthor_ReturnsOnlyBooks()
    {
        var result = service.Search(new SearchCriteria { Author = "tolkien" }, SortOptions.Default);

        Assert.That(result.Single().Title, Is.EqualTo("The Hobbit"));
    }

    [Test]
    public void Search_InStockYes_ExcludesZeroQuantity()
    {
        var result = service.Search(new SearchCriteria { InStock = true }, SortOptions.Default);

        Assert.That(result.All(p => p.Quantity > 0), Is.True);
        Assert.That(result, Has.Count.EqualTo(TotalCount - 1));
    }

    [Test]
    public void Search_InStockNo_ReturnsOnlyOutOfStock()
    {
        var result = service.Search(new SearchCriteria { InStock = false }, SortOptions.Default);

        Assert.That(result.Select(p => p.Id), Is.EqualTo(new[] { "BK-0002" }));
    }

    [Test]
    public void Search_QuantityRange_FindsLowStock()
    {
        var result = service.Search(new SearchCriteria { Quantity = new Range<int>(1, 3) }, SortOptions.Default);

        Assert.That(result.Select(p => p.Id), Is.EquivalentTo(new[] { "BK-0003", "MG-0003" }));
    }

    [Test]
    public void Search_NoMatches_ReturnsEmpty()
    {
        var result = service.Search(new SearchCriteria { Title = "no such title" }, SortOptions.Default);

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void Search_EmptyCriteria_ReturnsEverything()
    {
        Assert.That(service.Search(new SearchCriteria(), SortOptions.Default), Has.Count.EqualTo(TotalCount));
    }

    [Test]
    public void Search_ResultIsSorted()
    {
        var result = service.Search(
            new SearchCriteria { Type = ProductType.Book },
            new SortOptions(SortField.Year, SortDirection.Ascending));

        Assert.That(result.Select(p => p.Year), Is.Ordered);
    }

    [Test]
    public void Search_NegativePrice_ThrowsValidationException()
    {
        var criteria = new SearchCriteria { Price = new Range<decimal>(-5m, 10m) };

        Assert.Throws<ValidationException>(() => service.Search(criteria, SortOptions.Default));
    }

    [Test]
    public void Search_NegativeQuantity_ThrowsValidationException()
    {
        var criteria = new SearchCriteria { Quantity = new Range<int>(-1, 10) };

        Assert.Throws<ValidationException>(() => service.Search(criteria, SortOptions.Default));
    }

    [Test]
    public void Search_BlankTextFilter_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => service.Search(new SearchCriteria { Title = "  " }, SortOptions.Default));
    }

    [Test]
    public void Search_AuthorWithNonBookType_ThrowsValidationException()
    {
        var criteria = new SearchCriteria { Author = "Martin", Type = ProductType.Magazine };

        var ex = Assert.Throws<ValidationException>(() => service.Search(criteria, SortOptions.Default));
        Assert.That(ex!.Message, Does.Contain("Only books"));
    }

    [Test]
    public void Search_NullArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => service.Search(null!, SortOptions.Default));
            Assert.Throws<ArgumentNullException>(() => service.Search(new SearchCriteria(), null!));
        });
    }

    [Test]
    public void GetById_Existing_ReturnsProductWithDetails()
    {
        var product = service.GetById("bk-0001");

        Assert.That(product, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(product!.Title, Is.EqualTo("Clean Code"));
            Assert.That(product.Details.Select(d => d.Name), Is.EqualTo(new[] { "Author", "ISBN", "Pages", "Cover" }));
            Assert.That(product.StockValue, Is.EqualTo(35.50m * 12));
        });
    }

    [Test]
    public void GetById_Missing_ReturnsNull()
    {
        Assert.That(service.GetById("XX-0000"), Is.Null);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void GetById_Blank_ThrowsValidationException(string id)
    {
        Assert.Throws<ValidationException>(() => service.GetById(id));
    }

    [Test]
    public void GetSummary_CountsTotals()
    {
        // Expected values are worked out by hand from the TestProducts data set.
        var summary = new ProductService(daoFactory, lowStockThreshold: 3).GetSummary();

        Assert.Multiple(() =>
        {
            Assert.That(summary.TotalTitles, Is.EqualTo(9));
            Assert.That(summary.TotalUnits, Is.EqualTo(249));
            Assert.That(summary.TotalValue, Is.EqualTo(1845.70m));
            Assert.That(summary.OutOfStockCount, Is.EqualTo(1));
            Assert.That(summary.LowStockCount, Is.EqualTo(2));
            Assert.That(summary.LowStockThreshold, Is.EqualTo(3));
            Assert.That(summary.ByType.Select(t => t.Type), Is.EqualTo(new[] { "Book", "Magazine", "Newspaper" }));
            Assert.That(summary.ByType.Select(t => t.Titles), Is.EqualTo(new[] { 4, 3, 2 }));
            Assert.That(summary.ByType.Select(t => t.Units), Is.EqualTo(new[] { 22, 67, 160 }));
            Assert.That(summary.ByType.Select(t => t.Value), Is.EqualTo(new[] { 774.60m, 581.10m, 490.00m }));
        });
    }

    [Test]
    public void Reload_InvalidatesCachesAndReturnsCount()
    {
        var count = service.Reload();

        Assert.Multiple(() =>
        {
            Assert.That(count, Is.EqualTo(TotalCount));
            Assert.That(daoFactory.InvalidationCount, Is.EqualTo(1));
        });
    }

    [Test]
    public void DaoFailure_IsWrappedInServiceException()
    {
        daoFactory.Magazines.FailWith = new DaoException("magazines.csv, line 4: bad price");

        var ex = Assert.Throws<ServiceException>(() => service.GetAll(SortOptions.Default));
        Assert.Multiple(() =>
        {
            Assert.That(ex, Is.Not.InstanceOf<ValidationException>());
            Assert.That(ex!.Message, Does.Contain("line 4"));
            Assert.That(ex.InnerException, Is.InstanceOf<DaoException>());
        });
    }

    [Test]
    public void DuplicateIdAcrossTypes_ThrowsServiceException()
    {
        daoFactory = new InMemoryDaoFactory(
            books: [TestProducts.Book(id: "X-1")],
            magazines: [TestProducts.Magazine(id: "x-1")],
            newspapers: []);
        service = new ProductService(daoFactory);

        var ex = Assert.Throws<ServiceException>(() => service.GetAll(SortOptions.Default));
        Assert.That(ex!.Message, Does.Contain("X-1"));
    }

    [Test]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => _ = new ProductService(null!));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new ProductService(daoFactory, -1));
        });
    }
}
