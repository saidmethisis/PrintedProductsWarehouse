namespace PrintedProductsWarehouse.Controller.Parsing;

/// <summary>
/// Command parameters in the form <c>key=value</c>. Keys are case-insensitive and may appear once.
/// </summary>
public sealed class CommandArguments
{
    private readonly Dictionary<string, string> values;

    private CommandArguments(Dictionary<string, string> values)
    {
        this.values = values;
    }

    /// <summary>Keys that were given.</summary>
    public IReadOnlyCollection<string> Keys => values.Keys;

    /// <summary>Whether no parameter was given.</summary>
    public bool IsEmpty => values.Count == 0;

    /// <summary>
    /// Parses the parameters and checks that only known keys are used.
    /// </summary>
    /// <param name="parameters">Parameters of the request.</param>
    /// <param name="allowedKeys">Keys the command understands.</param>
    /// <exception cref="InvalidRequestException">When a parameter is not <c>key=value</c>, the key is unknown,
    /// the value is empty or a key is repeated.</exception>
    public static CommandArguments Parse(IEnumerable<string> parameters, IReadOnlyCollection<string> allowedKeys)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(allowedKeys);

        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var parameter in parameters)
        {
            var separator = parameter.IndexOf('=');
            if (separator <= 0)
            {
                throw new InvalidRequestException($"Parameter '{parameter}' must look like key=value.");
            }

            var key = parameter[..separator].Trim();
            var value = parameter[(separator + 1)..].Trim();

            if (!allowedKeys.Contains(key, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidRequestException(
                    $"Unknown parameter '{key}'. Allowed: {string.Join(", ", allowedKeys)}.");
            }

            if (value.Length == 0)
            {
                throw new InvalidRequestException($"Parameter '{key}' needs a value.");
            }

            if (!values.TryAdd(key, value))
            {
                throw new InvalidRequestException($"Parameter '{key}' is given more than once.");
            }
        }

        return new CommandArguments(values);
    }

    /// <summary>Returns the value of the key, or <c>null</c> when it was not given.</summary>
    public string? Get(string key) => values.GetValueOrDefault(key);
}
