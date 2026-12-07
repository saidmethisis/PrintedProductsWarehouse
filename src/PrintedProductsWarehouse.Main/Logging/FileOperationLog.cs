using PrintedProductsWarehouse.Service.Logging;

namespace PrintedProductsWarehouse.Main.Logging;

/// <summary>
/// Appends operation records to a text file, one per line. The folder is created when missing.
/// If the file cannot be written, logging is switched off and the problem is reported once
/// through <c>onFailure</c>; the user's command still completes.
/// </summary>
public sealed class FileOperationLog : IOperationLog
{
    private readonly string filePath;
    private readonly Action<string> onFailure;
    private bool disabled;

    /// <summary>
    /// Creates the log.
    /// </summary>
    /// <param name="filePath">File to append to.</param>
    /// <param name="onFailure">Receives a warning when the file cannot be written.</param>
    public FileOperationLog(string filePath, Action<string> onFailure)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Log file path must not be empty.", nameof(filePath));
        }

        this.filePath = filePath;
        this.onFailure = onFailure ?? throw new ArgumentNullException(nameof(onFailure));
    }

    /// <inheritdoc />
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
