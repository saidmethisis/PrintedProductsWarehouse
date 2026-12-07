using System.Globalization;

namespace PrintedProductsWarehouse.Domain.Parsing;

/// <summary>
/// Culture-independent parsing of the text values used by the domain: enum member names,
/// dates, integers and decimals. Shared by every layer that reads text (data files,
/// configuration, user input), so all of them accept exactly the same formats.
/// Each layer wraps a failed parse into its own exception type.
/// </summary>
public static class InvariantParser
{
    /// <summary>Date format used in data files and configuration.</summary>
    public const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Parses an enum member by its exact name, ignoring case. Numbers and comma-separated
    /// lists of names (which <see cref="Enum.TryParse{TEnum}(string, bool, out TEnum)"/> would accept) are rejected.
    /// </summary>
    public static bool TryParseEnum<TEnum>(string? text, out TEnum value)
        where TEnum : struct, Enum
    {
        var name = Enum.GetNames<TEnum>()
            .FirstOrDefault(n => string.Equals(n, text?.Trim(), StringComparison.OrdinalIgnoreCase));

        if (name is null)
        {
            value = default;
            return false;
        }

        value = Enum.Parse<TEnum>(name);
        return true;
    }

    /// <summary>
    /// Lists the member names of an enum, for error messages.
    /// </summary>
    public static string DescribeNames<TEnum>()
        where TEnum : struct, Enum =>
        string.Join(", ", Enum.GetNames<TEnum>());

    /// <summary>Parses a date in <see cref="DateFormat"/>.</summary>
    public static bool TryParseDate(string? text, out DateOnly value) =>
        DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);

    /// <summary>Parses an integer written without culture-specific symbols.</summary>
    public static bool TryParseInt(string? text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

    /// <summary>Parses a decimal number with a dot as the decimal separator.</summary>
    public static bool TryParseDecimal(string? text, out decimal value) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
}
