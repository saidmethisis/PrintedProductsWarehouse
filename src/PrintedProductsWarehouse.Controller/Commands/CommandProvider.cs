using PrintedProductsWarehouse.Service.Factory;

namespace PrintedProductsWarehouse.Controller.Commands;

public sealed class CommandProvider
{
    private readonly Dictionary<string, ICommand> commands = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<CommandInfo> registered = [];
    private readonly ICommand unknown = new UnknownCommand();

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

    public IReadOnlyList<CommandInfo> Commands => registered.AsReadOnly();

    public ICommand GetCommand(string? name) =>
        name is not null && commands.TryGetValue(name, out var command) ? command : unknown;

    private void Register(ICommand command)
    {
        commands.Add(command.Info.Name, command);
        registered.Add(command.Info);
    }
}
