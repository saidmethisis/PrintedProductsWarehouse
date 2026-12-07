using PrintedProductsWarehouse.Controller.Parsing;
using PrintedProductsWarehouse.Service;
using PrintedProductsWarehouse.Service.Models;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Shows every product, optionally only one type, in the selected order.
/// </summary>
public sealed class ListCommand(IProductService service) : ServiceCommand(service)
{
    private static readonly string[] AllowedKeys = ["type", .. QueryParser.SortKeys];

    /// <inheritdoc />
    public override CommandInfo Info { get; } = new(
        "list",
        "list [type=book|magazine|newspaper] [sort=id|title|type|category|publisher|year|price|qty] [order=asc|desc]",
        "Show all products in the selected order.");

    /// <inheritdoc />
    protected override Response ExecuteCore(Request request)
    {
        var arguments = CommandArguments.Parse(request.Parameters, AllowedKeys);
        var sort = QueryParser.ParseSort(arguments);
        var criteria = QueryParser.ParseCriteria(arguments);

        var products = criteria.IsEmpty
            ? Service.GetAll(sort)
            : Service.Search(criteria, sort);

        var message = products.Count == 0
            ? (criteria.IsEmpty ? "The inventory is empty." : "No products match the selected type.")
            : $"{products.Count} product(s), sorted by {Describe(sort)}:";

        return Response.ProductList(message, products);
    }

    private static string Describe(SortOptions sort) =>
        $"{sort.Field.ToString().ToLowerInvariant()} ({(sort.Direction == SortDirection.Ascending ? "ascending" : "descending")})";
}
