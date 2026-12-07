using PrintedProductsWarehouse.Domain.Parsing;

namespace PrintedProductsWarehouse.Main.Config;

/// <summary>
/// Reads <see cref="AppConfiguration"/> from a properties file: one <c>key=value</c> per line,
/// lines starting with <c>#</c> are comments. Unknown keys and invalid values are reported as errors,
/// so a typo in the configuration never goes unnoticed.
/// </summary>
public static class ConfigurationManager
{
    private delegate AppConfiguration Setter(AppConfiguration config, string value);

    private static readonly Dictionary<string, Setter> Setters = new(StringComparer.OrdinalIgnoreCase)
    {
        ["app.name"] = (c, v) => c with { AppName = v },
        ["app.version"] = (c, v) => c with { AppVersion = v },
        ["app.created"] = (c, v) => c with { CreatedOn = ParseDate(v, "app.created") },
        ["developer.name"] = (c, v) => c with { DeveloperName = v },
        ["developer.email"] = (c, v) => c with { DeveloperEmail = v },
        ["source.format"] = (c, v) => c with { DataFormat = ParseFormat(v) },
        ["source.directory"] = (c, v) => c with { DataDirectory = v },
        ["source.books"] = (c, v) => c with { BooksFile = v },
        ["source.magazines"] = (c, v) => c with { MagazinesFile = v },
        ["source.newspapers"] = (c, v) => c with { NewspapersFile = v },
        ["cache.enabled"] = (c, v) => c with { CacheEnabled = ParseBool(v, "cache.enabled") },
        ["stock.lowThreshold"] = (c, v) => c with { LowStockThreshold = ParseNonNegativeInt(v, "stock.lowThreshold") },
        ["log.enabled"] = (c, v) => c with { LogEnabled = ParseBool(v, "log.enabled") },
        ["log.file"] = (c, v) => c with { LogFile = v },
    };

    /// <summary>
    /// Reads the configuration from a file.
    /// </summary>
    /// <exception cref="ConfigurationException">When the file is missing, unreadable or invalid.</exception>
    public static AppConfiguration Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new ConfigurationException($"Configuration file not found: {path}");
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ConfigurationException($"Cannot read configuration file {path}: {ex.Message}", ex);
        }

        return Parse(lines, Path.GetFileName(path));
    }

    /// <summary>
    /// Builds the configuration from the lines of a properties file.
    /// </summary>
    /// <param name="lines">Lines of the file.</param>
    /// <param name="sourceName">Name used in error messages.</param>
    /// <exception cref="ConfigurationException">When a line is invalid.</exception>
    public static AppConfiguration Parse(IEnumerable<string> lines, string sourceName = "configuration")
    {
        ArgumentNullException.ThrowIfNull(lines);

        var config = new AppConfiguration();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var lineNumber = 0;

        foreach (var rawLine in lines)
        {
            lineNumber++;
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var separator = line.IndexOf('=');
            if (separator <= 0)
            {
                throw Error(sourceName, lineNumber, $"expected key=value, but was '{line}'.");
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();

            if (!Setters.TryGetValue(key, out var setter))
            {
                throw Error(sourceName, lineNumber, $"unknown setting '{key}'.");
            }

            if (value.Length == 0)
            {
                throw Error(sourceName, lineNumber, $"setting '{key}' has no value.");
            }

            if (!seen.Add(key))
            {
                throw Error(sourceName, lineNumber, $"setting '{key}' is repeated.");
            }

            try
            {
                config = setter(config, value);
            }
            catch (FormatException ex)
            {
                throw Error(sourceName, lineNumber, ex.Message);
            }
        }

        return config;
    }

    private static ConfigurationException Error(string sourceName, int lineNumber, string message) =>
        new($"{sourceName}, line {lineNumber}: {message}");

    private static DateOnly ParseDate(string value, string key) =>
        InvariantParser.TryParseDate(value, out var date)
            ? date
            : throw new FormatException($"{key} must be a date in format {InvariantParser.DateFormat}, but was '{value}'.");

    private static bool ParseBool(string value, string key) =>
        bool.TryParse(value, out var result)
            ? result
            : throw new FormatException($"{key} must be true or false, but was '{value}'.");

    private static int ParseNonNegativeInt(string value, string key) =>
        InvariantParser.TryParseInt(value, out var result) && result >= 0
            ? result
            : throw new FormatException($"{key} must be a non-negative integer, but was '{value}'.");

    private static DataFormat ParseFormat(string value) =>
        InvariantParser.TryParseEnum<DataFormat>(value, out var format)
            ? format
            : throw new FormatException($"source.format must be csv or json, but was '{value}'.");
}
