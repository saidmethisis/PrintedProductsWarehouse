using PrintedProductsWarehouse.Service.Mapping;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Service;

[TestFixture]
public class ProductMapperTests
{
    [Test]
    public void ToDto_Book_MapsCommonFieldsAndDetails()
    {
        var dto = ProductMapper.ToDto(TestProducts.Book());

        Assert.Multiple(() =>
        {
            Assert.That(dto.Id, Is.EqualTo("BK-0001"));
            Assert.That(dto.Type, Is.EqualTo("Book"));
            Assert.That(dto.Category, Is.EqualTo("Technology"));
            Assert.That(dto.Price, Is.EqualTo(35.50m));
            Assert.That(dto.Details.Single(d => d.Name == "Pages").Value, Is.EqualTo("464"));
        });
    }

    [Test]
    public void ToDto_Magazine_HasIssueAndPeriodicity()
    {
        var dto = ProductMapper.ToDto(TestProducts.Magazine());

        Assert.That(dto.Details.Select(d => d.Name), Is.EqualTo(new[] { "Issue", "Periodicity" }));
    }

    [Test]
    public void ToDto_Newspaper_FormatsIssueDate()
    {
        var dto = ProductMapper.ToDto(TestProducts.Newspaper(issueDate: new DateOnly(2026, 1, 5)));

        Assert.That(dto.Details.Single(d => d.Name == "Issue date").Value, Is.EqualTo("2026-01-05"));
    }

    [Test]
    public void ToDto_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => ProductMapper.ToDto(null!));
    }
}
