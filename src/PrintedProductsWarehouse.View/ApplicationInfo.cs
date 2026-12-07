namespace PrintedProductsWarehouse.View;

public sealed record ApplicationInfo(
    string Name,
    string Version,
    DateOnly CreatedOn,
    string DeveloperName,
    string DeveloperEmail);
