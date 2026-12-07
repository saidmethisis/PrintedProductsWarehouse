using System.Globalization;

namespace PrintedProductsWarehouse.Domain.Entities;

/// <summary>
/// Base class for every printed product stored in the warehouse.
/// Holds the attributes that all products share; concrete types add their own.
/// </summary>
public abstract class PrintedProduct : IEquatable<PrintedProduct>
{
    /// <summary>Earliest publication year the warehouse accepts.</summary>
    public const int MinYear = 1450;

    /// <summary>
    /// Creates a product and validates the shared attributes.
    /// </summary>
    /// <exception cref="ArgumentException">When any value is missing or out of range.</exception>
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

    /// <summary>Unique warehouse identifier, for example <c>BK-0001</c>.</summary>
    public string Id { get; }

    /// <summary>Title of the product.</summary>
    public string Title { get; }

    /// <summary>Subject category of the product.</summary>
    public ProductCategory Category { get; }

    /// <summary>Publishing house.</summary>
    public string Publisher { get; }

    /// <summary>Year of publication.</summary>
    public int Year { get; }

    /// <summary>Price of one unit.</summary>
    public decimal Price { get; }

    /// <summary>Number of units in stock.</summary>
    public int Quantity { get; }

    /// <summary>Kind of printed product.</summary>
    public abstract ProductType Type { get; }

    /// <summary>Total value of the units in stock.</summary>
    public decimal StockValue => Price * Quantity;

    /// <summary>Whether at least one unit is in stock.</summary>
    public bool IsInStock => Quantity > 0;

    /// <inheritdoc />
    public bool Equals(PrintedProduct? other) =>
        other is not null && string.Equals(Id, other.Id, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as PrintedProduct);

    /// <inheritdoc />
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    /// <inheritdoc />
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{Type} {Id} \"{Title}\" ({Year}), {Price:0.00} x {Quantity}");
}
