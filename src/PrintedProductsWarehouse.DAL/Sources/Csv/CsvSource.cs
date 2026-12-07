using System.Collections;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

/// <summary>
/// Reads products from a text file with one record per line and fields separated by <c>;</c>.
/// The first line is a header. Blank lines and lines starting with <c>#</c> are ignored.
/// The file is read lazily, line by line, and closed when the enumeration ends.
/// </summary>
/// <typeparam name="T">Type of product in the file.</typeparam>
public sealed class CsvSource<T> : ISource<T>
    where T : PrintedProduct
{
    /// <summary>Field separator.</summary>
    public const char Delimiter = ';';

    private const string CommentPrefix = "#";

    private readonly string filePath;
    private readonly IRecordParser<T> parser;

    /// <summary>
    /// Creates a CSV source.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    /// <param name="parser">Converts the fields of a line into a product.</param>
    public CsvSource(string filePath, IRecordParser<T> parser)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path must not be empty.", nameof(filePath));
        }

        this.filePath = filePath;
        this.parser = parser ?? throw new ArgumentNullException(nameof(parser));
    }

    /// <inheritdoc />
    public string Location => filePath;

    /// <inheritdoc />
    /// <exception cref="DaoException">When the file is missing, unreadable or a line is malformed.</exception>
    public IEnumerator<T> GetEnumerator()
    {
        using var reader = OpenReader();
        var lineNumber = 1;

        // The header only documents the columns; it is skipped.
        ReadLine(reader, lineNumber);

        while (ReadLine(reader, ++lineNumber) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith(CommentPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            yield return ParseLine(line, lineNumber);
        }
    }

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private StreamReader OpenReader()
    {
        if (!File.Exists(filePath))
        {
            throw new DaoException($"Data file not found: {filePath}");
        }

        try
        {
            return new StreamReader(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DaoException($"Cannot open data file {filePath}: {ex.Message}", ex);
        }
    }

    private string? ReadLine(StreamReader reader, int lineNumber)
    {
        try
        {
            return reader.ReadLine();
        }
        catch (IOException ex)
        {
            throw new DaoException($"Cannot read line {lineNumber} of {filePath}: {ex.Message}", ex);
        }
    }

    private T ParseLine(string line, int lineNumber)
    {
        var fields = line.Split(Delimiter).Select(field => field.Trim()).ToArray();

        try
        {
            return parser.Parse(fields);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            throw new DaoException($"{Path.GetFileName(filePath)}, line {lineNumber}: {ex.Message}", ex);
        }
    }
}
