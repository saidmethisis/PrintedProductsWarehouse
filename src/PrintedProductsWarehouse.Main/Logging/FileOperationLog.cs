using PrintedProductsWarehouse.Service.Logging;

namespace PrintedProductsWarehouse.Main.Logging;

public sealed class FileOperationLog : IOperationLog
{
    private readonly string filePath;
    private readonly Action<string> onFailure;
    private bool disabled;

    public FileOperationLog(string filePath, Action<string> onFailure)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Log file path must not be empty.", nameof(filePath));
        }

        this.filePath = filePath;
        this.onFailure = onFailure ?? throw new ArgumentNullException(nameof(onFailure));
    }

    public void Write(string message)
    {
        if (disabled)
        {
            return;
        }

        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.AppendAllText(filePath, message + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            disabled = true;
            onFailure($"Operation log disabled, cannot write to {filePath}: {ex.Message}");
        }
    }
}
