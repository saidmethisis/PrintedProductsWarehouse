using PrintedProductsWarehouse.Service;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Shows inventory totals.
/// </summary>
public sealed class StatsCommand(IProductService service) : ServiceCommand(service)
{
    /// <inheritdoc />
    public override CommandInfo Info { get; } = new(
        "stats",
        "stats",
        "Show stock totals: titles, units, value, low and empty stock.");

    /// <inheritdoc />
    protected override Response ExecuteCore(Request request)
    {
        RequireNoParameters(request);

        return Response.SummaryOf(Service.GetSummary());
    }
}
