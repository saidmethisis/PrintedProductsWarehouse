using System.Collections;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources;

/// <summary>
/// Base for sources that read products from a file: keeps the path, checks that the file exists
/// and turns I/O failures into <see cref="DaoException"/>. Subclasses only describe the file format.
/// </summary>
/// <typeparam name="T">Type of product in the file.</typeparam>
public abstract class FileSource<T> : ISource<T>
    where T : PrintedProduct
{
    /// <summary>
    /// Creates the source.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    /// <exception cref="ArgumentException">When the path is empty.</exception>
    protected FileSource(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path must not be empty.", nameof(filePath));
        }

        FilePath = filePath;
    }

    /// <inheritdoc />
    public string Location => FilePath;

    /// <summary>Full path to the file.</summary>
    protected string FilePath { get; }

    /// <summary>File name without folders, for short error messages.</summary>
    protected string FileName => Path.GetFileName(FilePath);

    /// <inheritdoc />
    /// <exception cref="DaoException">When the file is missing, unreadable or contains invalid data.</exception>
    public abstract IEnumerator<T> GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Opens the file with <paramref name="open"/>, reporting a missing or unreadable file as <see cref="DaoException"/>.
    /// </summary>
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
