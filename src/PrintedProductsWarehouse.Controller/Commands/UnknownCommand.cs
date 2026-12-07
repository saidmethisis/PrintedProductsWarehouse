namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class UnknownCommand : ICommand
{
    public CommandInfo Info { get; } = new("unknown", string.Empty, "Handles unrecognised commands.");

    public Response Execute(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Response.Error($"Unknown command '{request.Command}'. Type 'help' to see the available commands.");
    }
}
