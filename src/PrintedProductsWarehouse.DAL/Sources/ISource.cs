using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources;

/// <summary>
/// Source of products of one type. Every enumeration reads the data again,
/// so changes in the underlying storage become visible.
/// </summary>
/// <typeparam name="T">Type of product the source contains.</typeparam>
/// <remarks>Enumeration throws <see cref="DaoException"/> when the data cannot be read.</remarks>
public interface ISource<out T> : IEnumerable<T>
    where T : PrintedProduct
{
    /// <summary>Human-readable location of the data, for example a file path.</summary>
    string Location { get; }
}
