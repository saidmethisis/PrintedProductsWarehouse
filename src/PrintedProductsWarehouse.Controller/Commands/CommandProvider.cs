using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Controller.Commands;

/// <summary>
/// Maps command names to command objects. Adding a command means registering one more
/// object here; the controller and the other commands stay unchanged.
/// </summary>
public sealed class CommandProvider
{
    private readonly Dictionary<string, ICommand> commands = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<CommandInfo> registered = [];
    private readonly ICommand unknown = new UnknownCommand();

    /// <summary>
    /// Creates the provider with the standard commands.
    /// </summary>
    public CommandProvider(IServiceFactory serviceFactory)
    {
        ArgumentNullException.ThrowIfNull(serviceFactory);
        var service = serviceFactory.CreateProductService();

        Register(new HelpCommand(() => Commands));
        Register(new ListCommand(service));
        Register(new FindCommand(service));
        Register(new ShowCommand(service));
        Register(new StatsCommand(service));
        Register(new ReloadCommand(service));
        Register(new ExitCommand());
    }

    /// <summary>Descriptions of the registered commands, in registration order.</summary>
    public IReadOnlyList<CommandInfo> Commands => registered.AsReadOnly();

    /// <summary>
    /// Returns the command with the name (case-insensitive), or the fallback for unknown names.
    /// </summary>
    public ICommand GetCommand(string? name) =>
        name is not null && commands.TryGetValue(name, out var command) ? command : unknown;

    private void Register(ICommand command)
    {
        commands.Add(command.Info.Name, command);
        registered.Add(command.Info);
    }
}
