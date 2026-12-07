namespace PrintedProductsWarehouse.Service.Dto;

/// <summary>
/// Product data prepared for display. Type-specific attributes are listed in <see cref="Details"/>.
/// </summary>
public sealed record ProductDto(
    string Id,
    string Type,
    string Title,
    string Category,
    string Publisher,
    int Year,
    decimal Price,
    int Quantity,
    decimal StockValue,
    IReadOnlyList<ProductDetail> Details);

/// <summary>
/// A named type-specific attribute, for example <c>Author</c> of a book.
/// </summary>
public sealed record ProductDetail(string Name, string Value);
