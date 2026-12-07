namespace PrintedProductsWarehouse.Main.Config;

public enum DataFormat
{
    Csv,
    Json,
}

public sealed record AppConfiguration
{
    public string AppName { get; init; } = "Printed Products Warehouse";

    public string AppVersion { get; init; } = "1.0.0";

    public DateOnly CreatedOn { get; init; } = new(2026, 12, 7);

    public string DeveloperName { get; init; } = "Saidjon Alimov";

    public string DeveloperEmail { get; init; } = "abdulsayidjon_alimov@student.itpu.uz";

    public DataFormat DataFormat { get; init; } = DataFormat.Csv;

    public string DataDirectory { get; init; } = "Data";

    public string BooksFile { get; init; } = "books.csv";

    public string MagazinesFile { get; init; } = "magazines.csv";

    public string NewspapersFile { get; init; } = "newspapers.csv";

    public bool CacheEnabled { get; init; } = true;

    public int LowStockThreshold { get; init; } = 5;

    public bool LogEnabled { get; init; }

    public string LogFile { get; init; } = "logs/operations.log";
}
