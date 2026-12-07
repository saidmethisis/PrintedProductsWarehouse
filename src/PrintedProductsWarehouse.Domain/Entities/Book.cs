namespace PrintedProductsWarehouse.Domain.Entities;

public sealed class Book : PrintedProduct
{
    public Book(
        string id,
        string title,
        ProductCategory category,
        string publisher,
        int year,
        decimal price,
        int quantity,
        string author,
        string isbn,
        int pageCount,
        CoverType coverType)
        : base(id, title, category, publisher, year, price, quantity)
    {
        Author = Guard.NotBlank(author, nameof(author));
        Isbn = Guard.NotBlank(isbn, nameof(isbn));

        if (pageCount <= 0)
        {
            throw new ArgumentException($"Page count must be positive, but was {pageCount}.", nameof(pageCount));
        }

        if (!Enum.IsDefined(coverType))
        {
            throw new ArgumentException($"Unknown cover type: {coverType}.", nameof(coverType));
        }

        PageCount = pageCount;
        CoverType = coverType;
    }

    public string Author { get; }

    public string Isbn { get; }

    public int PageCount { get; }

    public CoverType CoverType { get; }

    public override ProductType Type => ProductType.Book;
}
