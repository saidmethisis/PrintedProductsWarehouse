using PrintedProductsWarehouse.Controller;
using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Tests.TestDoubles;
using PrintedProductsWarehouse.View.Rendering;

namespace PrintedProductsWarehouse.Tests.View;

[TestFixture]
public class ResponseRendererTests
{
    [TestCase(5, "(1–5 units)")]
    [TestCase(1, "(1 unit)")]
    [TestCase(0, "(threshold 0: not tracked)")]
    public void Summary_DescribesLowStockThreshold(int threshold, string expected)
    {
        var console = new FakeConsole();
        var summary = new InventorySummaryDto(
            TotalTitles: 2,
            TotalUnits: 10,
            TotalValue: 1234.5m,
            OutOfStockCount: 0,
            LowStockCount: 0,
            LowStockThreshold: threshold,
            ByType: []);

        new ResponseRenderer(console).Render(Response.SummaryOf(summary));

        Assert.Multiple(() =>
        {
            Assert.That(console.Output, Does.Contain(expected));
            Assert.That(console.Output, Does.Contain("1,234.50"));
        });
    }
}
