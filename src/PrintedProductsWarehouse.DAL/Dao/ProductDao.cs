using PrintedProductsWarehouse.DAL.Sources;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Predicates;

namespace PrintedProductsWarehouse.DAL.Dao;

/// <summary>
/// DAO that reads products from an <see cref="ISource{T}"/> and checks that identifiers are unique.
/// </summary>
/// <typeparam name="T">Type of product.</typeparam>
public sealed class ProductDao<T> : IProductDao<T>
    where T : PrintedProduct
{
    private readonly ISource<T> source;

    /// <summary>Creates a DAO over the source.</summary>
    public ProductDao(ISource<T> source)
    {
        this.source = source ?? throw new ArgumentNullException(nameof(source));
    }

    /// <inheritdoc />
    public IReadOnlyList<T> FindAll()
    {
        var products = new List<T>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var product in source)
        {
            if (!ids.Add(product.Id))
            {
                throw new DaoException($"Duplicate product ID '{product.Id}' in {source.Location}.");
            }

            products.Add(product);
        }

        return products;
    }

    /// <inheritdoc />
    public IReadOnlyList<T> Find(IPredicate<T> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        return FindAll().Where(predicate.Test).ToList();
    }
}
