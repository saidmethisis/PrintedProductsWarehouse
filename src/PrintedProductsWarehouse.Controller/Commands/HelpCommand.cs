namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class HelpCommand : ICommand
{
    private readonly Func<IReadOnlyList<CommandInfo>> commands;

    public HelpCommand(Func<IReadOnlyList<CommandInfo>> commands)
    {
        this.commands = commands ?? throw new ArgumentNullException(nameof(commands));
    }

    public CommandInfo Info { get; } = new("help", "help", "Show this list of commands.");

    public Response Execute(Request request) => Response.Help("Available commands:", commands());
}
