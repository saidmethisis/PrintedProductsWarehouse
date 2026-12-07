using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Service.Models;

/// <summary>
/// Conditions of a product search. Every condition is optional; the ones that are set are combined with AND.
/// </summary>
public sealed record SearchCriteria
{
    /// <summary>Exact product ID (case-insensitive).</summary>
    public string? Id { get; init; }

    /// <summary>Text the title must contain.</summary>
    public string? Title { get; init; }

    /// <summary>Text the author must contain. Only books have an author.</summary>
    public string? Author { get; init; }

    /// <summary>Text the publisher must contain.</summary>
    public string? Publisher { get; init; }

    /// <summary>Product type.</summary>
    public ProductType? Type { get; init; }

    /// <summary>Product category.</summary>
    public ProductCategory? Category { get; init; }

    /// <summary>Unit price range.</summary>
    public Range<decimal>? Price { get; init; }

    /// <summary>Stock quantity range.</summary>
    public Range<int>? Quantity { get; init; }

    /// <summary>Publication year range.</summary>
    public Range<int>? Year { get; init; }

    /// <summary>
    /// Stock condition: <c>true</c> returns only products with at least one unit in stock,
    /// <c>false</c> only products that are out of stock, <c>null</c> does not filter by stock.
    /// </summary>
    public bool? InStock { get; init; }

    /// <summary>Whether no condition is set.</summary>
    public bool IsEmpty => this == new SearchCriteria();
}
