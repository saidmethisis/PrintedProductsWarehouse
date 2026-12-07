using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Service.Exceptions;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Service;

/// <summary>
/// Business operations on the warehouse inventory.
/// </summary>
public interface IProductService
{
    IReadOnlyList<ProductDto> GetAll(SortOptions sort);

    IReadOnlyList<ProductDto> Search(SearchCriteria criteria, SortOptions sort);

    ProductDto? GetById(string id);

    InventorySummaryDto GetSummary();

    int Reload();
}
