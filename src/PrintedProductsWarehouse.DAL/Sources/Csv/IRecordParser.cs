using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

/// <summary>
/// Converts the fields of one text record into a product.
/// </summary>
/// <typeparam name="T">Type of product produced.</typeparam>
public interface IRecordParser<out T>
    where T : PrintedProduct
{
    /// <summary>
    /// Parses the fields.
    /// </summary>
    /// <exception cref="FormatException">When a field has the wrong format or the field count is wrong.</exception>
    /// <exception cref="ArgumentException">When a value is out of the allowed range.</exception>
    T Parse(IReadOnlyList<string> fields);
}
