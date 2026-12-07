namespace PrintedProductsWarehouse.Service.Dto;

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

public sealed record ProductDetail(string Name, string Value);
