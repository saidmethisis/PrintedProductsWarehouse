using System.Collections;
using System.Text.Json;
using System.Text.Json.Serialization;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Json;

/// <summary>
/// Reads products from a JSON file that contains an array of objects.
/// Property names match the constructor parameters of the product type (case-insensitive);
/// enum values are written as names, dates as <c>yyyy-MM-dd</c>.
/// </summary>
/// <typeparam name="T">Type of product in the file.</typeparam>
public sealed class JsonSource<T> : ISource<T>
    where T : PrintedProduct
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    private readonly string filePath;

    /// <summary>
    /// Creates a JSON source.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    public JsonSource(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path must not be empty.", nameof(filePath));
        }

        this.filePath = filePath;
    }

    /// <inheritdoc />
    public string Location => filePath;

    /// <inheritdoc />
    /// <exception cref="DaoException">When the file is missing, unreadable or contains invalid data.</exception>
    public IEnumerator<T> GetEnumerator() => Load().GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private List<T> Load()
    {
        if (!File.Exists(filePath))
        {
            throw new DaoException($"Data file not found: {filePath}");
        }

        try
        {
            using var stream = File.OpenRead(filePath);
            var items = JsonSerializer.Deserialize<List<T>>(stream, Options)
                ?? throw new DaoException($"{Path.GetFileName(filePath)}: the file must contain a JSON array.");

            if (items.Any(item => item is null))
            {
                throw new DaoException($"{Path.GetFileName(filePath)}: the array must not contain null elements.");
            }

            return items;
        }
        catch (JsonException ex)
        {
            throw new DaoException($"{Path.GetFileName(filePath)}: invalid JSON ({ex.Message})", ex);
        }
        catch (ArgumentException ex)
        {
            // Thrown by the product constructor when a value is missing or out of range.
            throw new DaoException($"{Path.GetFileName(filePath)}: invalid record ({ex.Message})", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DaoException($"Cannot read data file {filePath}: {ex.Message}", ex);
        }
    }
}
