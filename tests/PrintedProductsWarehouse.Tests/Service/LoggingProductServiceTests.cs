using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Service.Logging;
using PrintedProductsWarehouse.Service.Models;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Service;

[TestFixture]
public class LoggingProductServiceTests
{
    private static readonly FixedTimeProvider Clock = new(new DateTimeOffset(2026, 12, 7, 14, 30, 5, TimeSpan.Zero));

    private MemoryOperationLog log = null!;
    private LoggingProductService service = null!;

    [SetUp]
    public void SetUp()
    {
        log = new MemoryOperationLog();
        service = new LoggingProductService(new ProductService(new InMemoryDaoFactory()), log, Clock);
    }

    [Test]
    public void Search_ReturnsInnerResultAndRecordsCall()
    {
        var criteria = new SearchCriteria { Category = ProductCategory.Science, Price = new Range<decimal>(10m, 30m) };

        var result = service.Search(criteria, new SortOptions(SortField.Price, SortDirection.Descending));

        Assert.Multiple(() =>
        {
            Assert.That(result.Select(p => p.Id), Is.EqualTo(new[] { "BK-0003", "MG-0003" }));
            Assert.That(log.Records, Is.EqualTo(new[]
            {
                "2026-12-07 14:30:05 | Search(category=Science, price=10;30; sort=Price Descending) | OK, 2 result(s) | 0 ms",
            }));
        });
    }

    [Test]
    public void EveryOperation_IsRecorded()
    {
        service.GetAll(SortOptions.Default);
        service.GetById("BK-0001");
        service.GetById("XX-0000");
        service.GetSummary();
        service.Reload();

        Assert.That(log.Records.Select(r => r.Split(" | ")[1] + " | " + r.Split(" | ")[2]), Is.EqualTo(new[]
        {
            "GetAll(sort=Id Ascending) | OK, 9 result(s)",
            "GetById(BK-0001) | OK, found",
            "GetById(XX-0000) | OK, not found",
            "GetSummary() | OK, 9 title(s)",
            "Reload() | OK, 9 product(s) loaded",
        }));
    }

    [Test]
    public void Search_OpenRange_IsWrittenLikeUserInput()
    {
        service.Search(new SearchCriteria { Price = new Range<decimal>(10m, decimal.MaxValue), Year = new Range<int>(1990, 2000) }, SortOptions.Default);

        Assert.That(log.Records.Single(), Does.Contain("Search(price=10;, year=1990;2000; sort=Id Ascending)"));
    }

    [Test]
    public void Search_WithoutFilters_SaysSo()
    {
        service.Search(new SearchCriteria(), SortOptions.Default);

        Assert.That(log.Records.Single(), Does.Contain("Search(no filters; sort=Id Ascending)"));
    }

    [Test]
    public void Failure_IsRecordedAndRethrownUnchanged()
    {
        var failure = new ServiceException("Cannot read the inventory: disk is gone");
        var failing = new LoggingProductService(new ThrowingProductService(failure), log, Clock);

        var thrown = Assert.Throws<ServiceException>(() => failing.GetAll(SortOptions.Default));

        Assert.Multiple(() =>
        {
            Assert.That(thrown, Is.SameAs(failure));
            Assert.That(log.Records.Single(), Does.Contain("GetAll(sort=Id Ascending) | FAILED, ServiceException: Cannot read the inventory: disk is gone"));
        });
    }

    [Test]
    public void ValidationFailure_IsRecordedAndRethrown()
    {
        Assert.Throws<ValidationException>(() => service.GetById(" "));

        Assert.That(log.Records.Single(), Does.Contain("FAILED, ValidationException"));
    }

    [Test]
    public void Constructor_NullArguments_Throw()
    {
        var inner = new ProductService(new InMemoryDaoFactory());

        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => _ = new LoggingProductService(null!, log));
            Assert.Throws<ArgumentNullException>(() => _ = new LoggingProductService(inner, null!));
        });
    }
}
