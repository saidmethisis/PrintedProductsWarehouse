namespace PrintedProductsWarehouse.Controller.Parsing;

public sealed class CommandArguments
{
    private readonly Dictionary<string, string> values;

    private CommandArguments(Dictionary<string, string> values)
    {
        this.values = values;
    }

    public IReadOnlyCollection<string> Keys => values.Keys;

    public bool IsEmpty => values.Count == 0;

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

    public string? Get(string key) => values.GetValueOrDefault(key);
}
