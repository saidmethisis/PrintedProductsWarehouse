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
/// Base for predicates that look for text inside one text property of a product (case-insensitive).
/// </summary>
public abstract class TextContainsPredicate : IPredicate<PrintedProduct>
{
    private readonly string text;

    /// <summary>Creates the predicate for the text to look for.</summary>
    protected TextContainsPredicate(string text)
    {
        this.text = Guard.NotBlank(text, nameof(text));
    }

    /// <inheritdoc />
    public bool Test(PrintedProduct item) =>
        SelectText(item)?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;

    /// <summary>Returns the property to search in, or <c>null</c> when the product has no such property.</summary>
    protected abstract string? SelectText(PrintedProduct item);
}

/// <summary>
/// Matches products whose title contains the given text.
/// </summary>
public sealed class TitleContainsPredicate(string text) : TextContainsPredicate(text)
{
    /// <inheritdoc />
    protected override string SelectText(PrintedProduct item) => item.Title;
}

/// <summary>
/// Matches products whose publisher contains the given text.
/// </summary>
public sealed class PublisherContainsPredicate(string text) : TextContainsPredicate(text)
{
    /// <inheritdoc />
    protected override string SelectText(PrintedProduct item) => item.Publisher;
}

/// <summary>
/// Matches books whose author contains the given text. Other products never match.
/// </summary>
public sealed class AuthorContainsPredicate(string text) : TextContainsPredicate(text)
{
    /// <inheritdoc />
    protected override string? SelectText(PrintedProduct item) => (item as Book)?.Author;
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
/// Base for predicates that check whether one property of a product lies in a range.
/// </summary>
/// <typeparam name="TValue">Type of the property.</typeparam>
public abstract class RangePredicate<TValue> : IPredicate<PrintedProduct>
    where TValue : IComparable<TValue>
{
    private readonly Range<TValue> range;

    /// <summary>Creates the predicate for the range.</summary>
    protected RangePredicate(Range<TValue> range)
    {
        this.range = range ?? throw new ArgumentNullException(nameof(range));
    }

    /// <inheritdoc />
    public bool Test(PrintedProduct item) => range.Contains(SelectValue(item));

    /// <summary>Returns the property to check.</summary>
    protected abstract TValue SelectValue(PrintedProduct item);
}

/// <summary>
/// Matches products whose unit price lies in the range.
/// </summary>
public sealed class PriceRangePredicate(Range<decimal> range) : RangePredicate<decimal>(range)
{
    /// <inheritdoc />
    protected override decimal SelectValue(PrintedProduct item) => item.Price;
}

/// <summary>
/// Matches products whose stock quantity lies in the range.
/// </summary>
public sealed class QuantityRangePredicate(Range<int> range) : RangePredicate<int>(range)
{
    /// <inheritdoc />
    protected override int SelectValue(PrintedProduct item) => item.Quantity;
}

/// <summary>
/// Matches products whose publication year lies in the range.
/// </summary>
public sealed class YearRangePredicate(Range<int> range) : RangePredicate<int>(range)
{
    /// <inheritdoc />
    protected override int SelectValue(PrintedProduct item) => item.Year;
}

/// <summary>
/// Matches products that have at least one unit in stock.
/// </summary>
public sealed class InStockPredicate : IPredicate<PrintedProduct>
{
    /// <inheritdoc />
    public bool Test(PrintedProduct item) => item.IsInStock;
}
