using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Domain.Predicates;

/// <summary>
/// Matches the product with the given identifier (case-insensitive).
/// </summary>
public sealed class IdPredicate(string id) : IPredicate<PrintedProduct>
{
    private readonly string id = Guard.NotBlank(id, nameof(id));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Matches products whose title contains the given text (case-insensitive).
/// </summary>
public sealed class TitleContainsPredicate(string text) : IPredicate<PrintedProduct>
{
    private readonly string text = Guard.NotBlank(text, nameof(text));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.Title.Contains(text, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Matches products whose publisher contains the given text (case-insensitive).
/// </summary>
public sealed class PublisherContainsPredicate(string text) : IPredicate<PrintedProduct>
{
    private readonly string text = Guard.NotBlank(text, nameof(text));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.Publisher.Contains(text, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Matches books whose author contains the given text (case-insensitive). Other products never match.
/// </summary>
public sealed class AuthorContainsPredicate(string text) : IPredicate<PrintedProduct>
{
    private readonly string text = Guard.NotBlank(text, nameof(text));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) =>
        item is Book book && book.Author.Contains(text, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Matches products of the given category.
/// </summary>
public sealed class CategoryPredicate(ProductCategory category) : IPredicate<PrintedProduct>
{
    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.Category == category;
}

/// <summary>
/// Matches products of the given type.
/// </summary>
public sealed class TypePredicate(ProductType type) : IPredicate<PrintedProduct>
{
    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.Type == type;
}

/// <summary>
/// Matches products whose unit price lies in the range.
/// </summary>
public sealed class PriceRangePredicate(Range<decimal> range) : IPredicate<PrintedProduct>
{
    private readonly Range<decimal> range = range ?? throw new ArgumentNullException(nameof(range));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => range.Contains(item.Price);
}

/// <summary>
/// Matches products whose stock quantity lies in the range.
/// </summary>
public sealed class QuantityRangePredicate(Range<int> range) : IPredicate<PrintedProduct>
{
    private readonly Range<int> range = range ?? throw new ArgumentNullException(nameof(range));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => range.Contains(item.Quantity);
}

/// <summary>
/// Matches products whose publication year lies in the range.
/// </summary>
public sealed class YearRangePredicate(Range<int> range) : IPredicate<PrintedProduct>
{
    private readonly Range<int> range = range ?? throw new ArgumentNullException(nameof(range));

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => range.Contains(item.Year);
}

/// <summary>
/// Matches products that have at least one unit in stock.
/// </summary>
public sealed class InStockPredicate : IPredicate<PrintedProduct>
{
    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.IsInStock;
}
