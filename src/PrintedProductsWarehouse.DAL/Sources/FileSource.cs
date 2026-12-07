using System.Collections;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources;

public abstract class FileSource<T> : ISource<T>
    where T : PrintedProduct
{
    protected FileSource(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path must not be empty.", nameof(filePath));
        }

        FilePath = filePath;
    }

    public string Location => FilePath;

    protected string FilePath { get; }

    protected string FileName => Path.GetFileName(FilePath);

    public abstract IEnumerator<T> GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    protected TStream Open<TStream>(Func<string, TStream> open)
        where TStream : IDisposable
    {
        if (!File.Exists(FilePath))
        {
            throw new DaoException($"Data file not found: {FilePath}");
        }

        try
        {
            return open(FilePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DaoException($"Cannot open data file {FilePath}: {ex.Message}", ex);
        }
    }
}
