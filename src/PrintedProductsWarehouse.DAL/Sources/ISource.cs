using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources;

/// <summary>
/// Source of products of one type. Every enumeration reads the data again,
/// so changes in the underlying storage become visible.
/// </summary>
public interface ISource<out T> : IEnumerable<T>
    where T : PrintedProduct
{
    string Location { get; }
}
