namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class ExitCommand : ICommand
{
    public CommandInfo Info { get; } = new("exit", "exit", "Close the application.");

    public Response Execute(Request request) => Response.Exit("Goodbye!");
}
