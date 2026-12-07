using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Service whose every operation throws the given exception.
/// </summary>
internal sealed class ThrowingProductService(Exception exception) : IProductService
{
    public IReadOnlyList<ProductDto> GetAll(SortOptions sort) => throw exception;

    public IReadOnlyList<ProductDto> Search(SearchCriteria criteria, SortOptions sort) => throw exception;

    public ProductDto? GetById(string id) => throw exception;

    public InventorySummaryDto GetSummary() => throw exception;

    public int Reload() => throw exception;
}
