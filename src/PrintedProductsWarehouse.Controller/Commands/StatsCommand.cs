using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class StatsCommand(IProductService service) : ServiceCommand(service)
{
    public override CommandInfo Info { get; } = new(
        "stats",
        "stats",
        "Show stock totals: titles, units, value, low and empty stock.");

    protected override Response ExecuteCore(Request request)
    {
        RequireNoParameters(request);

        return Response.SummaryOf(Service.GetSummary());
    }
}
