using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Service.Models;

public sealed record SearchCriteria
{
    public string? Id { get; init; }

    public string? Title { get; init; }

    public string? Author { get; init; }

    public string? Publisher { get; init; }

    public ProductType? Type { get; init; }

    public ProductCategory? Category { get; init; }

    public Range<decimal>? Price { get; init; }

    public Range<int>? Quantity { get; init; }

    public Range<int>? Year { get; init; }

    public bool? InStock { get; init; }

    public bool IsEmpty => this == new SearchCriteria();
}
