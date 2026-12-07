using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Service;

/// <summary>
/// Business operations on the warehouse inventory.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Returns every product in the requested order.
    /// </summary>
    /// <exception cref="ServiceException">When the inventory cannot be read.</exception>
    IReadOnlyList<ProductDto> GetAll(SortOptions sort);

    /// <summary>
    /// Returns the products that satisfy all set conditions, in the requested order.
    /// </summary>
    /// <exception cref="ValidationException">When the criteria break a business rule.</exception>
    /// <exception cref="ServiceException">When the inventory cannot be read.</exception>
    IReadOnlyList<ProductDto> Search(SearchCriteria criteria, SortOptions sort);

    /// <summary>
    /// Returns the product with the given ID, or <c>null</c> when there is none.
    /// </summary>
    /// <exception cref="ValidationException">When the ID is blank.</exception>
    /// <exception cref="ServiceException">When the inventory cannot be read.</exception>
    ProductDto? GetById(string id);

    /// <summary>
    /// Returns totals for the whole stock.
    /// </summary>
    /// <exception cref="ServiceException">When the inventory cannot be read.</exception>
    InventorySummaryDto GetSummary();

    /// <summary>
    /// Drops cached data and reads the inventory again.
    /// </summary>
    /// <returns>Number of products loaded.</returns>
    /// <exception cref="ServiceException">When the inventory cannot be read.</exception>
    int Reload();
}
