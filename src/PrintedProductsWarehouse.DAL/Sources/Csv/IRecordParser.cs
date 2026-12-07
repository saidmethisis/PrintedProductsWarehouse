using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

/// <summary>
/// Converts the fields of one text record into a product.
/// </summary>
public interface IRecordParser<out T>
    where T : PrintedProduct
{
    T Parse(IReadOnlyList<string> fields);
}
