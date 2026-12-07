namespace PrintedProductsWarehouse.Service.Models;

/// <summary>
/// Field a product list can be sorted by.
/// </summary>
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

/// <summary>
/// Sort direction.
/// </summary>
public enum SortDirection
{
    Ascending,
    Descending,
}

/// <summary>
/// How a product list is ordered. Products with equal keys are ordered by ID.
/// </summary>
/// <param name="Field">Field to sort by.</param>
/// <param name="Direction">Sort direction.</param>
public sealed record SortOptions(SortField Field = SortField.Id, SortDirection Direction = SortDirection.Ascending)
{
    /// <summary>Sorting by ID, ascending.</summary>
    public static SortOptions Default { get; } = new();
}
