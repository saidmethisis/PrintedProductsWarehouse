using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Builders and a fixed data set used across the tests.
/// </summary>
internal static class TestProducts
{
    public static Book Book(
        string id = "BK-0001",
        string title = "Clean Code",
        ProductCategory category = ProductCategory.Technology,
        string publisher = "Prentice Hall",
        int year = 2008,
        decimal price = 35.50m,
        int quantity = 12,
        string author = "Robert C. Martin",
        string isbn = "978-0132350884",
        int pageCount = 464,
        CoverType coverType = CoverType.Paperback) =>
        new(id, title, category, publisher, year, price, quantity, author, isbn, pageCount, coverType);

    public static Magazine Magazine(
        string id = "MG-0001",
        string title = "National Geographic",
        ProductCategory category = ProductCategory.Science,
        string publisher = "National Geographic Partners",
        int year = 2025,
        decimal price = 7.99m,
        int quantity = 40,
        int issueNumber = 3,
        Periodicity periodicity = Periodicity.Monthly) =>
        new(id, title, category, publisher, year, price, quantity, issueNumber, periodicity);

    public static Newspaper Newspaper(
        string id = "NP-0001",
        string title = "The Times",
        ProductCategory category = ProductCategory.News,
        string publisher = "Times Media",
        decimal price = 2.50m,
        int quantity = 100,
        DateOnly? issueDate = null,
        Periodicity periodicity = Periodicity.Daily,
        string language = "English") =>
        new(id, title, category, publisher, price, quantity, issueDate ?? new DateOnly(2026, 11, 2), periodicity, language);

    public static IReadOnlyList<Book> Books() =>
    [
        Book(),
        Book("BK-0002", "The Hobbit", ProductCategory.Fiction, "HarperCollins", 1937, 15.00m, 0, "J. R. R. Tolkien", "978-0261102217", 310, CoverType.Hardcover),
        Book("BK-0003", "A Brief History of Time", ProductCategory.Science, "Bantam", 1988, 18.20m, 3, "Stephen Hawking", "978-0553380163", 212),
        Book("BK-0004", "The Pragmatic Programmer", ProductCategory.Technology, "Addison-Wesley", 2019, 42.00m, 7, "Andrew Hunt, David Thomas", "978-0135957059", 352, CoverType.Hardcover),
    ];

    public static IReadOnlyList<Magazine> Magazines() =>
    [
        Magazine(),
        Magazine("MG-0002", "Forbes", ProductCategory.Business, "Forbes Media", 2026, 9.50m, 25, 11),
        Magazine("MG-0003", "Science Weekly", ProductCategory.Science, "Nature Group", 2026, 12.00m, 2, 45, Periodicity.Weekly),
    ];

    public static IReadOnlyList<Newspaper> Newspapers() =>
    [
        Newspaper(),
        Newspaper("NP-0002", "Financial Times", ProductCategory.Business, "Nikkei", 4.00m, 60, new DateOnly(2026, 11, 3)),
    ];
}
