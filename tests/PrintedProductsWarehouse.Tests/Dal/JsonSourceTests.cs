using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Sources.Json;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Dal;

[TestFixture]
public class JsonSourceTests
{
    [Test]
    public void Enumerate_ValidBooks_ParsesAllFields()
    {
        using var file = new TempFile("""
            [
              {
                "id": "BK-0001", "title": "Clean Code", "category": "Technology",
                "publisher": "Prentice Hall", "year": 2008, "price": 35.50, "quantity": 12,
                "author": "Robert C. Martin", "isbn": "978-0132350884", "pageCount": 464, "coverType": "Paperback"
              }
            ]
            """, ".json");
        var source = new JsonSource<Book>(file.Path);

        var book = source.Single();

        Assert.Multiple(() =>
        {
            Assert.That(book.Id, Is.EqualTo("BK-0001"));
            Assert.That(book.Category, Is.EqualTo(ProductCategory.Technology));
            Assert.That(book.Price, Is.EqualTo(35.50m));
            Assert.That(book.CoverType, Is.EqualTo(CoverType.Paperback));
        });
    }

    [Test]
    public void Enumerate_Newspapers_ParsesDateOnly()
    {
        using var file = new TempFile("""
            [{ "id": "NP-0001", "title": "The Times", "category": "News", "publisher": "Times Media",
               "price": 2.5, "quantity": 100, "issueDate": "2026-11-02", "periodicity": "Daily", "language": "English" }]
            """, ".json");

        var newspaper = new JsonSource<Newspaper>(file.Path).Single();

        Assert.That(newspaper.IssueDate, Is.EqualTo(new DateOnly(2026, 11, 2)));
    }

    [Test]
    public void Enumerate_EmptyArray_ReturnsEmpty()
    {
        using var file = new TempFile("[]", ".json");

        Assert.That(new JsonSource<Book>(file.Path), Is.Empty);
    }

    [Test]
    public void Enumerate_MissingFile_ThrowsDaoException()
    {
        var source = new JsonSource<Book>(Path.Combine(Path.GetTempPath(), "no-such-file.json"));

        Assert.Throws<DaoException>(() => source.ToList());
    }

    [TestCase("{ not json", "invalid JSON")]
    [TestCase("{}", "invalid JSON")]
    [TestCase("null", "JSON array")]
    [TestCase("[null]", "null elements")]
    [TestCase("""[{ "id": "BK-1", "title": "", "category": "Fiction", "publisher": "P", "year": 2000, "price": 1, "quantity": 1, "author": "A", "isbn": "I", "pageCount": 1, "coverType": "Paperback" }]""", "invalid record")]
    [TestCase("""[{ "id": "BK-1", "title": "T", "category": "Cooking", "publisher": "P", "year": 2000, "price": 1, "quantity": 1, "author": "A", "isbn": "I", "pageCount": 1, "coverType": "Paperback" }]""", "invalid JSON")]
    [TestCase("""[{ "id": "BK-1", "title": "T", "category": "Fiction" }]""", "invalid JSON")]
    [TestCase("""[{ "id": "BK-1", "title": "T", "category": "Fiction", "publisher": "P", "year": 2000, "quantity": 1, "author": "A", "isbn": "I", "pageCount": 1, "coverType": "Paperback" }]""", "invalid JSON")]
    public void Enumerate_InvalidContent_ThrowsDaoException(string json, string expectedReason)
    {
        using var file = new TempFile(json, ".json");
        var source = new JsonSource<Book>(file.Path);

        var ex = Assert.Throws<DaoException>(() => source.ToList());
        Assert.That(ex!.Message, Does.Contain(expectedReason));
    }
}
