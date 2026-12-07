using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Domain.Predicates;

public sealed class IdPredicate(string id) : IPredicate<PrintedProduct>
{
    private readonly string id = Guard.NotBlank(id, nameof(id));

    public bool Test(PrintedProduct item) => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase);
}

public abstract class TextContainsPredicate : IPredicate<PrintedProduct>
{
    private readonly string text;

    protected TextContainsPredicate(string text)
    {
        this.text = Guard.NotBlank(text, nameof(text));
    }

    public bool Test(PrintedProduct item) =>
        SelectText(item)?.Contains(text, StringComparison.OrdinalIgnoreCase) == true;

    protected abstract string? SelectText(PrintedProduct item);
}

public sealed class TitleContainsPredicate(string text) : TextContainsPredicate(text)
{
    protected override string SelectText(PrintedProduct item) => item.Title;
}

public sealed class PublisherContainsPredicate(string text) : TextContainsPredicate(text)
{
    protected override string SelectText(PrintedProduct item) => item.Publisher;
}

public sealed class AuthorContainsPredicate(string text) : TextContainsPredicate(text)
{
    protected override string? SelectText(PrintedProduct item) => (item as Book)?.Author;
}

public sealed class CategoryPredicate(ProductCategory category) : IPredicate<PrintedProduct>
{
    public bool Test(PrintedProduct item) => item.Category == category;
}

public sealed class TypePredicate(ProductType type) : IPredicate<PrintedProduct>
{
    public bool Test(PrintedProduct item) => item.Type == type;
}

public abstract class RangePredicate<TValue> : IPredicate<PrintedProduct>
    where TValue : IComparable<TValue>
{
    private readonly Range<TValue> range;

    protected RangePredicate(Range<TValue> range)
    {
        this.range = range ?? throw new ArgumentNullException(nameof(range));
    }

    public bool Test(PrintedProduct item) => range.Contains(SelectValue(item));

    protected abstract TValue SelectValue(PrintedProduct item);
}

public sealed class PriceRangePredicate(Range<decimal> range) : RangePredicate<decimal>(range)
{
    protected override decimal SelectValue(PrintedProduct item) => item.Price;
}

public sealed class QuantityRangePredicate(Range<int> range) : RangePredicate<int>(range)
{
    protected override int SelectValue(PrintedProduct item) => item.Quantity;
}

public sealed class YearRangePredicate(Range<int> range) : RangePredicate<int>(range)
{
    protected override int SelectValue(PrintedProduct item) => item.Year;
}

public sealed class InStockPredicate : IPredicate<PrintedProduct>
{
    public bool Test(PrintedProduct item) => item.IsInStock;
}
