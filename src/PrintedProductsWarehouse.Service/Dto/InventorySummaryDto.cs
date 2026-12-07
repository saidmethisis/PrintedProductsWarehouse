namespace PrintedProductsWarehouse.Service.Dto;

public sealed record InventorySummaryDto(
    int TotalTitles,
    int TotalUnits,
    decimal TotalValue,
    int OutOfStockCount,
    int LowStockCount,
    int LowStockThreshold,
    IReadOnlyList<TypeSummaryDto> ByType);

public sealed record TypeSummaryDto(string Type, int Titles, int Units, decimal Value);
