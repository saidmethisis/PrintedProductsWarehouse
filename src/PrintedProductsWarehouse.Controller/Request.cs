namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// A parsed user request: command name and its parameters.
/// </summary>
public sealed class Request
{
    /// <summary>
    /// Creates a request.
    /// </summary>
    /// <param name="command">Command name; <c>null</c> is treated as empty.</param>
    /// <param name="parameters">Command parameters; <c>null</c> is treated as none.</param>
    public Request(string? command, IEnumerable<string>? parameters = null)
    {
        Command = command?.Trim() ?? string.Empty;
        Parameters = parameters?.ToArray() ?? [];
    }

    /// <summary>Name of the command, as typed by the user.</summary>
    public string Command { get; }

    /// <summary>Parameters of the command.</summary>
    public IReadOnlyList<string> Parameters { get; }

    /// <summary>Whether the request has no command.</summary>
    public bool IsEmpty => Command.Length == 0;
}
