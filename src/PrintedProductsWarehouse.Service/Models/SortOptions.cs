namespace PrintedProductsWarehouse.Service.Models;

public enum SortField
{
    Id,
    Title,
    Type,
    Category,
    Publisher,
    Year,
    Price,
    Quantity,
}

public enum SortDirection
{
    Ascending,
    Descending,
}

public sealed record SortOptions(SortField Field = SortField.Id, SortDirection Direction = SortDirection.Ascending)
{
    public static SortOptions Default { get; } = new();
}
