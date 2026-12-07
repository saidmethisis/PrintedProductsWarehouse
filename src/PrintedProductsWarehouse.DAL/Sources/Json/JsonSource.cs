using System.Text.Json;
using System.Text.Json.Serialization;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Json;

/// <summary>
/// Reads products from a JSON file that contains an array of objects.
/// Property names match the constructor parameters of the product type (case-insensitive);
/// enum values are written as names, dates as <c>yyyy-MM-dd</c>. Every property is required.
/// </summary>
/// <typeparam name="T">Type of product in the file.</typeparam>
public sealed class JsonSource<T> : FileSource<T>
    where T : PrintedProduct
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    /// <summary>
    /// Creates a JSON source.
    /// </summary>
    /// <param name="filePath">Path to the file.</param>
    public JsonSource(string filePath)
        : base(filePath)
    {
    }

    /// <inheritdoc />
    public override IEnumerator<T> GetEnumerator() => Load().GetEnumerator();

    private List<T> Load()
    {
        using var stream = Open(File.OpenRead);

        try
        {
            var items = JsonSerializer.Deserialize<List<T>>(stream, Options)
                ?? throw new DaoException($"{FileName}: the file must contain a JSON array.");

            if (items.Any(item => item is null))
            {
                throw new DaoException($"{FileName}: the array must not contain null elements.");
            }

            return items;
        }
        catch (JsonException ex)
        {
            throw new DaoException($"{FileName}: invalid JSON ({ex.Message})", ex);
        }
        catch (ArgumentException ex)
        {
            // Thrown by the product constructor when a value is missing or out of range.
            throw new DaoException($"{FileName}: invalid record ({ex.Message})", ex);
        }
        catch (IOException ex)
        {
            throw new DaoException($"Cannot read data file {FilePath}: {ex.Message}", ex);
        }
    }
}
