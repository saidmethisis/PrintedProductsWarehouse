using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class ReloadCommand(IProductService service) : ServiceCommand(service)
{
    public override CommandInfo Info { get; } = new(
        "reload",
        "reload",
        "Read the data files again after they were changed.");

    protected override Response ExecuteCore(Request request)
    {
        RequireNoParameters(request);

        var count = Service.Reload();
        return Response.Info($"Inventory reloaded: {count} product(s).");
    }
}
