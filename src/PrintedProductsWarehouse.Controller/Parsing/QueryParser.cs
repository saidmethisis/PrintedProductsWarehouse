using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Controller.Parsing;

/// <summary>
/// Builds search criteria and sort options from command arguments.
/// </summary>
public static class QueryParser
{
    /// <summary>Key of the sort field parameter.</summary>
    public const string SortKey = "sort";

    /// <summary>Key of the sort direction parameter.</summary>
    public const string OrderKey = "order";

    /// <summary>Keys of the filter parameters.</summary>
    public static IReadOnlyList<string> FilterKeys { get; } =
        ["id", "title", "author", "publisher", "type", "category", "price", "qty", "year", "instock"];

    /// <summary>Keys of the sorting parameters.</summary>
    public static IReadOnlyList<string> SortKeys { get; } = [SortKey, OrderKey];

    /// <summary>
    /// Builds search criteria from the filter parameters that were given.
    /// </summary>
    /// <exception cref="InvalidRequestException">When a value cannot be parsed.</exception>
    public static SearchCriteria ParseCriteria(CommandArguments arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        return new SearchCriteria
        {
            Id = arguments.Get("id"),
            Title = arguments.Get("title"),
            Author = arguments.Get("author"),
            Publisher = arguments.Get("publisher"),
            Type = MapValue(arguments.Get("type"), v => ValueParser.ParseEnum<ProductType>(v, "type")),
            Category = MapValue(arguments.Get("category"), v => ValueParser.ParseEnum<ProductCategory>(v, "category")),
            Price = MapReference(arguments.Get("price"), v => ValueParser.ParseDecimalRange(v, "price")),
            Quantity = MapReference(arguments.Get("qty"), v => ValueParser.ParseIntRange(v, "qty")),
            Year = MapReference(arguments.Get("year"), v => ValueParser.ParseIntRange(v, "year")),
            InStockOnly = arguments.Get("instock") is { } flag && ValueParser.ParseFlag(flag, "instock"),
        };
    }

    /// <summary>
    /// Builds sort options; missing values default to ID and ascending order.
    /// </summary>
    /// <exception cref="InvalidRequestException">When a value cannot be parsed.</exception>
    public static SortOptions ParseSort(CommandArguments arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        var field = arguments.Get(SortKey) is { } fieldText
            ? ValueParser.ParseEnum<SortField>(fieldText.Equals("qty", StringComparison.OrdinalIgnoreCase) ?nameof(SortField.Quantity) : fieldText, SortKey)
            : SortField.Id;

        var direction = arguments.Get(OrderKey)?.ToLowerInvariant() switch
        {
            null or "asc" => SortDirection.Ascending,
            "desc" => SortDirection.Descending,
            var other => throw new InvalidRequestException($"Invalid order '{other}'. Use asc or desc."),
        };

        return new SortOptions(field, direction);
    }

    private static T? MapValue<T>(string? text, Func<string, T> parse)
        where T : struct =>
        text is null ? null : parse(text);

    private static T? MapReference<T>(string? text, Func<string, T> parse)
        where T : class =>
        text is null ? null : parse(text);
}
