using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Service.Sorting;

/// <summary>
/// Orders products by the requested field. Ties are broken by ID so the order is always stable.
/// </summary>
public static class ProductSorter
{
    private static readonly StringComparer TextComparer = StringComparer.OrdinalIgnoreCase;

    /// <summary>
    /// Returns the products in the requested order.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">When the sort field is not supported.</exception>
    public static IReadOnlyList<PrintedProduct> Sort(IEnumerable<PrintedProduct> products, SortOptions options)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(options);

        var ordered = options.Field switch
        {
            SortField.Id => Order(products, p => p.Id, TextComparer, options.Direction),
            SortField.Title => Order(products, p => p.Title, TextComparer, options.Direction),
            SortField.Publisher => Order(products, p => p.Publisher, TextComparer, options.Direction),
            SortField.Type => Order(products, p => p.Type.ToString(), TextComparer, options.Direction),
            SortField.Category => Order(products, p => p.Category.ToString(), TextComparer, options.Direction),
            SortField.Year => Order(products, p => p.Year, Comparer<int>.Default, options.Direction),
            SortField.Price => Order(products, p => p.Price, Comparer<decimal>.Default, options.Direction),
            SortField.Quantity => Order(products, p => p.Quantity, Comparer<int>.Default, options.Direction),
            _ => throw new ArgumentOutOfRangeException(nameof(options), options.Field, "Unsupported sort field."),
        };

        return ordered.ThenBy(p => p.Id, TextComparer).ToList();
    }

    private static IOrderedEnumerable<PrintedProduct> Order<TKey>(
        IEnumerable<PrintedProduct> products,
        Func<PrintedProduct, TKey> key,
        IComparer<TKey> comparer,
        SortDirection direction) =>
        direction == SortDirection.Descending
            ? products.OrderByDescending(key, comparer)
            : products.OrderBy(key, comparer);
}
