using PrintedProductsWarehouse.DAL.Sources;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Dao;

public sealed class ProductDao<T> : ProductDaoBase<T>
    where T : PrintedProduct
{
    private readonly ISource<T> source;

    public ProductDao(ISource<T> source)
    {
        this.source = source ?? throw new ArgumentNullException(nameof(source));
    }

    public override IReadOnlyList<T> FindAll()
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
}
