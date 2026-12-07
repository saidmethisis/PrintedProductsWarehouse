using System.Globalization;
using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Service.Dto;

namespace PrintedProductsWarehouse.Service.Mapping;

/// <summary>
/// Converts domain entities into DTOs for the upper layers.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Maps a product with its type-specific details.
    /// </summary>
    public static ProductDto ToDto(PrintedProduct product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDto(
            product.Id,
            product.Type.ToString(),
            product.Title,
            product.Category.ToString(),
            product.Publisher,
            product.Year,
            product.Price,
            product.Quantity,
            product.StockValue,
            GetDetails(product));
    }

    private static IReadOnlyList<ProductDetail> GetDetails(PrintedProduct product) => product switch
    {
        Book book =>
        [
            new("Author", book.Author),
            new("ISBN", book.Isbn),
            new("Pages", book.PageCount.ToString(CultureInfo.InvariantCulture)),
            new("Cover", book.CoverType.ToString()),
        ],
        Magazine magazine =>
        [
            new("Issue", magazine.IssueNumber.ToString(CultureInfo.InvariantCulture)),
            new("Periodicity", magazine.Periodicity.ToString()),
        ],
        Newspaper newspaper =>
        [
            new("Issue date", newspaper.IssueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new("Periodicity", newspaper.Periodicity.ToString()),
            new("Language", newspaper.Language),
        ],
        _ => [],
    };
}
