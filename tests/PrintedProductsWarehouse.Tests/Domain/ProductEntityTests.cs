using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Domain;

[TestFixture]
public class ProductEntityTests
{
    [Test]
    public void Book_ValidValues_StoresTrimmedValues()
    {
        var book = TestProducts.Book(id: "  BK-0100 ", title: " Dune ", author: " Frank Herbert ");

        Assert.Multiple(() =>
        {
            Assert.That(book.Id, Is.EqualTo("BK-0100"));
            Assert.That(book.Title, Is.EqualTo("Dune"));
            Assert.That(book.Author, Is.EqualTo("Frank Herbert"));
            Assert.That(book.Type, Is.EqualTo(ProductType.Book));
        });
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Book_BlankTitle_Throws(string title)
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(title: title));
    }

    [Test]
    public void Book_NegativePrice_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(price: -0.01m));
    }

    [Test]
    public void Book_NegativeQuantity_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(quantity: -1));
    }

    [Test]
    public void Book_ZeroPrice_IsAllowed()
    {
        Assert.That(TestProducts.Book(price: 0m).Price, Is.Zero);
    }

    [TestCase(1449)]
    [TestCase(3000)]
    public void Book_YearOutOfRange_Throws(int year)
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(year: year));
    }

    [Test]
    public void Book_ZeroPages_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(pageCount: 0));
    }

    [Test]
    public void Book_UndefinedCategory_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Book(category: (ProductCategory)999));
    }

    [Test]
    public void Magazine_NonPositiveIssue_Throws()
    {
        Assert.Throws<ArgumentException>(() => TestProducts.Magazine(issueNumber: 0));
    }

    [Test]
    public void Newspaper_YearIsTakenFromIssueDate()
    {
        var newspaper = TestProducts.Newspaper(issueDate: new DateOnly(2024, 2, 29));

        Assert.That(newspaper.Year, Is.EqualTo(2024));
    }

    [Test]
    public void Newspaper_FutureIssueDate_Throws()
    {
        var tomorrow = DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Assert.Throws<ArgumentException>(() => TestProducts.Newspaper(issueDate: tomorrow));
    }

    [Test]
    public void StockValue_IsPriceTimesQuantity()
    {
        var book = TestProducts.Book(price: 2.5m, quantity: 4);

        Assert.That(book.StockValue, Is.EqualTo(10m));
    }

    [TestCase(0, false)]
    [TestCase(1, true)]
    public void IsInStock_DependsOnQuantity(int quantity, bool expected)
    {
        Assert.That(TestProducts.Book(quantity: quantity).IsInStock, Is.EqualTo(expected));
    }

    [Test]
    public void Equals_SameIdDifferentCase_AreEqual()
    {
        var first = TestProducts.Book(id: "BK-0001");
        var second = TestProducts.Book(id: "bk-0001", title: "Other");

        Assert.Multiple(() =>
        {
            Assert.That(first, Is.EqualTo(second));
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        });
    }
}
