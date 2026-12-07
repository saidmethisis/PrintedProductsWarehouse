using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Reads the data files again, discarding cached data.
/// </summary>
public sealed class ReloadCommand(IProductService service) : ServiceCommand(service)
{
    /// <inheritdoc />
    public override CommandInfo Info { get; } = new(
        "reload",
        "reload",
        "Read the data files again after they were changed.");

    /// <inheritdoc />
    protected override Response ExecuteCore(Request request)
    {
        if (request.Parameters.Count != 0)
        {
            throw new InvalidRequestException("This command takes no parameters.");
        }

        var count = Service.Reload();
        return Response.Info($"Inventory reloaded: {count} product(s).");
    }
}
