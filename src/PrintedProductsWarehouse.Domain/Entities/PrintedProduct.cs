using System.Globalization;

namespace PrintedProductsWarehouse.Domain.Entities;

public abstract class PrintedProduct : IEquatable<PrintedProduct>
{
    public const int MinYear = 1450;

    protected PrintedProduct(
        string id,
        string title,
        ProductCategory category,
        string publisher,
        int year,
        decimal price,
        int quantity)
    {
        Id = Guard.NotBlank(id, nameof(id));
        Title = Guard.NotBlank(title, nameof(title));
        Publisher = Guard.NotBlank(publisher, nameof(publisher));

        if (!Enum.IsDefined(category))
        {
            throw new ArgumentException($"Unknown category: {category}.", nameof(category));
        }

        if (year < MinYear || year > DateTime.Today.Year)
        {
            throw new ArgumentException(
                $"Year must be between {MinYear} and {DateTime.Today.Year}, but was {year}.", nameof(year));
        }

        if (price < 0)
        {
            throw new ArgumentException($"Price cannot be negative, but was {price}.", nameof(price));
        }

        if (quantity < 0)
        {
            throw new ArgumentException($"Quantity cannot be negative, but was {quantity}.", nameof(quantity));
        }

        Category = category;
        Year = year;
        Price = price;
        Quantity = quantity;
    }

    public string Id { get; }

    public string Title { get; }

    public ProductCategory Category { get; }

    public string Publisher { get; }

    public int Year { get; }

    public decimal Price { get; }

    public int Quantity { get; }

    public abstract ProductType Type { get; }

    public decimal StockValue => Price * Quantity;

    public bool IsInStock => Quantity > 0;

    public bool Equals(PrintedProduct? other) =>
        other is not null && string.Equals(Id, other.Id, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as PrintedProduct);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Type} {Id} \"{Title}\" ({Year}), {Price:0.00} x {Quantity}");
}
