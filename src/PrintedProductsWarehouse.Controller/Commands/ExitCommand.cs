namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Ends the application.
/// </summary>
public sealed class ExitCommand : ICommand
{
    /// <inheritdoc />
    public CommandInfo Info { get; } = new("exit", "exit", "Close the application.");

    /// <inheritdoc />
    public Response Execute(Request request) => Response.Exit("Goodbye!");
}
