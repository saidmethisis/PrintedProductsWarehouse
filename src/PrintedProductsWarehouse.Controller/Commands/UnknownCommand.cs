namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Fallback for names that match no command.
/// </summary>
public sealed class UnknownCommand : ICommand
{
    /// <inheritdoc />
    public CommandInfo Info { get; } = new("unknown", string.Empty, "Handles unrecognised commands.");

    /// <inheritdoc />
    public Response Execute(Request request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Response.Error($"Unknown command '{request.Command}'. Type 'help' to see the available commands.");
    }
}
