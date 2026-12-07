using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Shows all details of one product. The ID can be given as is (<c>show BK-0001</c>)
/// or in the same form as a filter (<c>show id=BK-0001</c>).
/// </summary>
public sealed class ShowCommand(IProductService service) : ServiceCommand(service)
{
    private const string IdPrefix = "id=";

    /// <inheritdoc />
    public override CommandInfo Info { get; } = new(
        "show",
        "show <id>",
        "Show full details of one product, for example: show BK-0001.");

    /// <inheritdoc />
    protected override Response ExecuteCore(Request request)
    {
        if (request.Parameters.Count != 1)
        {
            throw new InvalidRequestException("Exactly one product ID is expected.");
        }

        var id = request.Parameters[0];
        if (id.StartsWith(IdPrefix, StringComparison.OrdinalIgnoreCase))
        {
            id = id[IdPrefix.Length..];
        }

        var product = Service.GetById(id);

        return product is null
            ? Response.Error($"Product '{id}' was not found.")
            : Response.ProductDetails(product);
    }
}
