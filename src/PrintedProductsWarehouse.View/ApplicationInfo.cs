namespace PrintedProductsWarehouse.View;

/// <summary>
/// Information shown on the start screen.
/// </summary>
/// <param name="Name">Application name.</param>
/// <param name="Version">Application version.</param>
/// <param name="CreatedOn">Date the application was created.</param>
/// <param name="DeveloperName">Developer's name.</param>
/// <param name="DeveloperEmail">Developer's e-mail.</param>
public sealed record ApplicationInfo(
    string Name,
    string Version,
    DateOnly CreatedOn,
    string DeveloperName,
    string DeveloperEmail);
