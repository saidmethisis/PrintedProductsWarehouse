namespace PrintedProductsWarehouse.Main.Config;

/// <summary>
/// Format of the data files.
/// </summary>
public enum DataFormat
{
    Csv,
    Json,
}

/// <summary>
/// Application settings. Every property has a default, so a configuration file only needs
/// the values that differ.
/// </summary>
public sealed record AppConfiguration
{
    /// <summary>Application name shown on the start screen.</summary>
    public string AppName { get; init; } = "Printed Products Warehouse";

    /// <summary>Application version.</summary>
    public string AppVersion { get; init; } = "1.0.0";

    /// <summary>Date the application was created.</summary>
    public DateOnly CreatedOn { get; init; } = new(2026, 12, 7);

    /// <summary>Developer's name.</summary>
    public string DeveloperName { get; init; } = "Saidjon Alimov";

    /// <summary>Developer's e-mail.</summary>
    public string DeveloperEmail { get; init; } = "abdulsayidjon_alimov@student.itpu.uz";

    /// <summary>Format of the data files.</summary>
    public DataFormat DataFormat { get; init; } = DataFormat.Csv;

    /// <summary>Folder with the data files; relative paths start at the application folder.</summary>
    public string DataDirectory { get; init; } = "Data";

    /// <summary>File with books.</summary>
    public string BooksFile { get; init; } = "books.csv";

    /// <summary>File with magazines.</summary>
    public string MagazinesFile { get; init; } = "magazines.csv";

    /// <summary>File with newspapers.</summary>
    public string NewspapersFile { get; init; } = "newspapers.csv";

    /// <summary>Whether data is kept in memory after the first read.</summary>
    public bool CacheEnabled { get; init; } = true;

    /// <summary>Quantity at or below which a product counts as low on stock.</summary>
    public int LowStockThreshold { get; init; } = 5;

    /// <summary>Whether every service operation is recorded in <see cref="LogFile"/>.</summary>
    public bool LogEnabled { get; init; }

    /// <summary>File for the operation log; relative paths start at the application folder.</summary>
    public string LogFile { get; init; } = "logs/operations.log";
}
