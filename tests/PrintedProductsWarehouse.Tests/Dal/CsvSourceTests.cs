using PrintedProductsWarehouse.DAL;
using PrintedProductsWarehouse.DAL.Sources.Csv;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Tests.TestDoubles;

namespace PrintedProductsWarehouse.Tests.Dal;

[TestFixture]
public class CsvSourceTests
{
    private const string BookHeader = "Id;Title;Category;Publisher;Price;Quantity;Year;Author;Isbn;Pages;Cover\n";

    [Test]
    public void Enumerate_ValidBooks_ParsesAllFields()
    {
        using var file = new TempFile(BookHeader +
            "BK-0001;Clean Code;Technology;Prentice Hall;35.50;12;2008;Robert C. Martin;978-0132350884;464;Paperback\n" +
            "BK-0002; The Hobbit ;fiction;HarperCollins;15;0;1937;J. R. R. Tolkien;978-0261102217;310;HARDCOVER\n");
        var source = new CsvSource<Book>(file.Path, new BookRecordParser());

        var books = source.ToList();

        Assert.That(books, Has.Count.EqualTo(2));
        Assert.Multiple(() =>
        {
            Assert.That(books[0].Price, Is.EqualTo(35.50m));
            Assert.That(books[0].PageCount, Is.EqualTo(464));
            Assert.That(books[1].Title, Is.EqualTo("The Hobbit"));
            Assert.That(books[1].Category, Is.EqualTo(ProductCategory.Fiction));
            Assert.That(books[1].CoverType, Is.EqualTo(CoverType.Hardcover));
        });
    }

    [Test]
    public void Enumerate_BlankAndCommentLines_AreSkipped()
    {
        using var file = new TempFile(BookHeader +
            "\n# discontinued items below\n   \n" +
            "BK-0001;Clean Code;Technology;Prentice Hall;35.50;12;2008;Robert C. Martin;978-0132350884;464;Paperback\n");
        var source = new CsvSource<Book>(file.Path, new BookRecordParser());

        Assert.That(source.Count(), Is.EqualTo(1));
    }

    [Test]
    public void Enumerate_HeaderOnly_ReturnsEmpty()
    {
        using var file = new TempFile(BookHeader);
        var source = new CsvSource<Book>(file.Path, new BookRecordParser());

        Assert.That(source, Is.Empty);
    }

    [Test]
    public void Enumerate_MissingFile_ThrowsDaoException()
    {
        var source = new CsvSource<Book>(Path.Combine(Path.GetTempPath(), "no-such-file.csv"), new BookRecordParser());

        var ex = Assert.Throws<DaoException>(() => source.ToList());
        Assert.That(ex!.Message, Does.Contain("not found"));
    }

    [TestCase("BK-0001;Clean Code;Technology;Prentice Hall;abc;12;2008;Robert C. Martin;978;464;Paperback", "Price")]
    [TestCase("BK-0001;Clean Code;Technology;Prentice Hall;35.50;many;2008;Robert C. Martin;978;464;Paperback", "Quantity")]
    [TestCase("BK-0001;Clean Code;Cooking;Prentice Hall;35.50;12;2008;Robert C. Martin;978;464;Paperback", "Category")]
    [TestCase("BK-0001;Clean Code;Technology;Prentice Hall;35.50;12;2008;Robert C. Martin;978;464", "Expected 11 fields")]
    [TestCase("BK-0001;Clean Code;Technology;Prentice Hall;35.50;-1;2008;Robert C. Martin;978;464;Paperback", "Quantity cannot be negative")]
    [TestCase("BK-0001;;Technology;Prentice Hall;35.50;12;2008;Robert C. Martin;978;464;Paperback", "title")]
    [TestCase("BK-0001;Clean Code;5;Prentice Hall;35.50;12;2008;Robert C. Martin;978;464;Paperback", "Category")]
    [TestCase("BK-0001;Clean Code;Science,Education;Prentice Hall;35.50;12;2008;Robert C. Martin;978;464;Paperback", "Category")]
    public void Enumerate_MalformedLine_ThrowsDaoExceptionWithLineNumber(string line, string expectedReason)
    {
        using var file = new TempFile(BookHeader + "\n" + line + "\n");
        var source = new CsvSource<Book>(file.Path, new BookRecordParser());

        var ex = Assert.Throws<DaoException>(() => source.ToList());
        Assert.That(ex!.Message, Does.Contain("line 3").And.Contain(expectedReason));
    }

    [Test]
    public void Enumerate_Magazines_ParsesSpecificFields()
    {
        using var file = new TempFile("header\nMG-0001;Forbes;Business;Forbes Media;9.50;25;2026;11;Monthly\n");
        var source = new CsvSource<Magazine>(file.Path, new MagazineRecordParser());

        var magazine = source.Single();

        Assert.Multiple(() =>
        {
            Assert.That(magazine.IssueNumber, Is.EqualTo(11));
            Assert.That(magazine.Periodicity, Is.EqualTo(Periodicity.Monthly));
            Assert.That(magazine.Year, Is.EqualTo(2026));
        });
    }

    [Test]
    public void Enumerate_Newspapers_ParsesDate()
    {
        using var file = new TempFile("header\nNP-0001;The Times;News;Times Media;2.50;100;2026-11-02;Daily;English\n");
        var source = new CsvSource<Newspaper>(file.Path, new NewspaperRecordParser());

        var newspaper = source.Single();

        Assert.Multiple(() =>
        {
            Assert.That(newspaper.IssueDate, Is.EqualTo(new DateOnly(2026, 11, 2)));
            Assert.That(newspaper.Language, Is.EqualTo("English"));
        });
    }

    [Test]
    public void Enumerate_NewspaperWithBadDate_ThrowsDaoException()
    {
        using var file = new TempFile("header\nNP-0001;The Times;News;Times Media;2.50;100;02.11.2026;Daily;English\n");
        var source = new CsvSource<Newspaper>(file.Path, new NewspaperRecordParser());

        var ex = Assert.Throws<DaoException>(() => source.ToList());
        Assert.That(ex!.Message, Does.Contain("yyyy-MM-dd"));
    }

    [Test]
    public void Enumerate_FileIsReleasedAfterReading()
    {
        var file = new TempFile(BookHeader);
        var source = new CsvSource<Book>(file.Path, new BookRecordParser());

        _ = source.ToList();

        Assert.DoesNotThrow(file.Dispose);
    }

    [Test]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentException>(() => _ = new CsvSource<Book>(" ", new BookRecordParser()));
            Assert.Throws<ArgumentNullException>(() => _ = new CsvSource<Book>("books.csv", null!));
        });
    }
}
