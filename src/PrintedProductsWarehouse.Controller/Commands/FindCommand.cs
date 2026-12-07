using PrintedProductsWarehouse.Controller.Parsing;
using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Searches products by any combination of filters.
/// </summary>
public sealed class FindCommand(IProductService service) : ServiceCommand(service)
{
    private static readonly string[] AllowedKeys = [.. QueryParser.FilterKeys, .. QueryParser.SortKeys];

    /// <inheritdoc />
    public override CommandInfo Info { get; } = new(
        "find",
        "find <filter=value>... [sort=field] [order=asc|desc]",
        "Search by id, title, author, publisher, type, category, price, qty, year, instock (yes = in stock, no = out of stock). " +
        "Ranges: price=10;50, price=10; (from), price=;50 (up to), year=2020 (exact). " +
        "Text with spaces in quotes: title=\"war and peace\".");

    /// <inheritdoc />
    protected override Response ExecuteCore(Request request)
    {
        var arguments = CommandArguments.Parse(request.Parameters, AllowedKeys);
        var criteria = QueryParser.ParseCriteria(arguments);

        if (criteria.IsEmpty)
        {
            throw new InvalidRequestException("Specify at least one filter (use 'list' to see everything).");
        }

        var products = Service.Search(criteria, QueryParser.ParseSort(arguments));

        var message = products.Count == 0
            ? "No products match the search."
            : $"Found {products.Count} product(s):";

        return Response.ProductList(message, products);
    }
}
