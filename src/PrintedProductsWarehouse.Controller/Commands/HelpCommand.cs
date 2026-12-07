namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Lists the available commands.
/// </summary>
public sealed class HelpCommand : ICommand
{
    private readonly Func<IReadOnlyList<CommandInfo>> commands;

    /// <summary>
    /// Creates the command.
    /// </summary>
    /// <param name="commands">Returns the commands to describe; evaluated on every execution.</param>
    public HelpCommand(Func<IReadOnlyList<CommandInfo>> commands)
    {
        this.commands = commands ?? throw new ArgumentNullException(nameof(commands));
    }

    /// <inheritdoc />
    public CommandInfo Info { get; } = new("help", "help", "Show this list of commands.");

    /// <inheritdoc />
    public Response Execute(Request request) => Response.Help("Available commands:", commands());
}
