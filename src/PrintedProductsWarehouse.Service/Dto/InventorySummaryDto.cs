namespace PrintedProductsWarehouse.Service.Dto;

/// <summary>
/// Overview of the whole stock.
/// </summary>
/// <param name="TotalTitles">Number of distinct products.</param>
/// <param name="TotalUnits">Number of units in stock.</param>
/// <param name="TotalValue">Value of all units in stock.</param>
/// <param name="OutOfStockCount">Products with zero units.</param>
/// <param name="LowStockCount">Products with at least one but no more than <paramref name="LowStockThreshold"/> units.</param>
/// <param name="LowStockThreshold">Quantity at or below which a product counts as low on stock.</param>
/// <param name="ByType">Totals per product type.</param>
public sealed record InventorySummaryDto(
    int TotalTitles,
    int TotalUnits,
    decimal TotalValue,
    int OutOfStockCount,
    int LowStockCount,
    int LowStockThreshold,
    IReadOnlyList<TypeSummaryDto> ByType);

/// <summary>
/// Totals for one product type.
/// </summary>
public sealed record TypeSummaryDto(string Type, int Titles, int Units, decimal Value);
