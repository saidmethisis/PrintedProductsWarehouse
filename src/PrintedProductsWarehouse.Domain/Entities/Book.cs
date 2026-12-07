namespace PrintedProductsWarehouse.Domain.Entities;

/// <summary>
/// A book: has an author, an ISBN, a page count and a cover type.
/// </summary>
public sealed class Book : PrintedProduct
{
    /// <summary>
    /// Creates a book.
    /// </summary>
    /// <exception cref="ArgumentException">When any value is missing or out of range.</exception>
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

    /// <summary>Author or authors of the book.</summary>
    public string Author { get; }

    /// <summary>International Standard Book Number.</summary>
    public string Isbn { get; }

    /// <summary>Number of pages.</summary>
    public int PageCount { get; }

    /// <summary>Type of cover.</summary>
    public CoverType CoverType { get; }

    /// <inheritdoc />
    public override ProductType Type => ProductType.Book;
}
