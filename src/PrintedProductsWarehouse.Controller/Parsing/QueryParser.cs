using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Controller.Parsing;

public static class QueryParser
{
    public const string SortKey = "sort";

    public const string OrderKey = "order";

    public static IReadOnlyList<string> FilterKeys { get; } =
        ["id", "title", "author", "publisher", "type", "category", "price", "qty", "year", "instock"];

    public static IReadOnlyList<string> SortKeys { get; } = [SortKey, OrderKey];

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
            InStock = MapValue(arguments.Get("instock"), v => ValueParser.ParseFlag(v, "instock")),
        };
    }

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
