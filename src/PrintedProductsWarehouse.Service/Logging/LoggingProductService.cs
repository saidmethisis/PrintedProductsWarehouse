using System.Diagnostics;
using System.Globalization;
using PrintedProductsWarehouse.Domain.ValueObjects;
using PrintedProductsWarehouse.Service.Dto;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Service.Logging;

public sealed class LoggingProductService : IProductService
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss";

    private readonly IProductService inner;
    private readonly IOperationLog log;
    private readonly TimeProvider clock;

    public LoggingProductService(IProductService inner, IOperationLog log, TimeProvider? clock = null)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
        this.log = log ?? throw new ArgumentNullException(nameof(log));
        this.clock = clock ?? TimeProvider.System;
    }

    public IReadOnlyList<ProductDto> GetAll(SortOptions sort) =>
        Run($"GetAll({Describe(sort)})", () => inner.GetAll(sort), CountResults);

    public IReadOnlyList<ProductDto> Search(SearchCriteria criteria, SortOptions sort) =>
        Run($"Search({Describe(criteria)}; {Describe(sort)})", () => inner.Search(criteria, sort), CountResults);

    public ProductDto? GetById(string id) =>
        Run($"GetById({id})", () => inner.GetById(id), product => product is null ? "not found" : "found");

    public InventorySummaryDto GetSummary() =>
        Run("GetSummary()", inner.GetSummary, summary => $"{summary.TotalTitles} title(s)");

    public int Reload() =>
        Run("Reload()", inner.Reload, count => $"{count} product(s) loaded");

    private T Run<T>(string operation, Func<T> call, Func<T, string> describeResult)
    {
        var started = clock.GetTimestamp();
        try
        {
            var result = call();
            Write(operation, $"OK, {describeResult(result)}", started);
            return result;
        }
        catch (Exception ex)
        {
            Write(operation, $"FAILED, {ex.GetType().Name}: {ex.Message}", started);
            throw;
        }
    }

    private void Write(string operation, string outcome, long started)
    {
        var elapsed = clock.GetElapsedTime(started);
        var timestamp = clock.GetLocalNow().ToString(TimestampFormat, CultureInfo.InvariantCulture);
        log.Write(string.Create(
            CultureInfo.InvariantCulture,
            $"{timestamp} | {operation} | {outcome} | {elapsed.TotalMilliseconds:0} ms"));
    }

    private static string CountResults(IReadOnlyList<ProductDto> products) => $"{products.Count} result(s)";

    private static string Describe(SortOptions? sort) =>
        sort is null ? "no sort" : $"sort={sort.Field} {sort.Direction}";

    private static string Describe(SearchCriteria? criteria)
    {
        if (criteria is null)
        {
            return "no criteria";
        }

        var parts = new List<string>();
        AddIfSet(parts, "id", criteria.Id);
        AddIfSet(parts, "title", criteria.Title);
        AddIfSet(parts, "author", criteria.Author);
        AddIfSet(parts, "publisher", criteria.Publisher);
        AddIfSet(parts, "type", criteria.Type);
        AddIfSet(parts, "category", criteria.Category);
        AddIfSet(parts, "price", DescribeRange(criteria.Price, decimal.MaxValue));
        AddIfSet(parts, "qty", DescribeRange(criteria.Quantity, int.MaxValue));
        AddIfSet(parts, "year", DescribeRange(criteria.Year, int.MaxValue));
        AddIfSet(parts, "instock", criteria.InStock);

        return parts.Count == 0 ? "no filters" : string.Join(", ", parts);
    }

    private static string? DescribeRange<T>(Range<T>? range, T unbounded)
        where T : IComparable<T> =>
        range is null
            ? null
            : string.Create(
                CultureInfo.InvariantCulture,
                $"{range.Min};{(range.Max.CompareTo(unbounded) == 0 ? string.Empty : range.Max.ToString())}");

    private static void AddIfSet(List<string> parts, string name, object? value)
    {
        if (value is not null)
        {
            parts.Add(string.Create(CultureInfo.InvariantCulture, $"{name}={value}"));
        }
    }
}
