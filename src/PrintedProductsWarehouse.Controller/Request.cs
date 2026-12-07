namespace PrintedProductsWarehouse.Controller;

public sealed class Request
{
    public Request(string? command, IEnumerable<string>? parameters = null)
    {
        Command = command?.Trim() ?? string.Empty;
        Parameters = parameters?.ToArray() ?? [];
    }

    public string Command { get; }

    public IReadOnlyList<string> Parameters { get; }

    public bool IsEmpty => Command.Length == 0;
}
