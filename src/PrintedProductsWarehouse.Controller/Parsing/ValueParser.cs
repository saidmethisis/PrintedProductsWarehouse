using System.Globalization;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Controller.Parsing;

/// <summary>
/// Converts parameter values typed by the user into typed values.
/// </summary>
public static class ValueParser
{
    /// <summary>Separator between the bounds of a range.</summary>
    public const char RangeSeparator = ';';

    /// <summary>
    /// Parses an enum member by name, ignoring case.
    /// </summary>
    /// <exception cref="InvalidRequestException">When the text is not a member name.</exception>
    public static TEnum ParseEnum<TEnum>(string text, string parameterName)
        where TEnum : struct, Enum
    {
        var isName = text.Length > 0 && char.IsLetter(text[0]);
        if (isName && Enum.TryParse<TEnum>(text, ignoreCase: true, out var value) && Enum.IsDefined(value))
        {
            return value;
        }

        throw new InvalidRequestException(
            $"Invalid {parameterName} '{text}'. Use one of: {string.Join(", ", Enum.GetNames<TEnum>()).ToLowerInvariant()}.");
    }

    /// <summary>
    /// Parses a decimal range: <c>min;max</c>, <c>min;</c> (no upper bound), <c>;max</c> (lower bound 0)
    /// or a single value (exact match). Both dot and comma are accepted as decimal separators.
    /// </summary>
    /// <exception cref="InvalidRequestException">When the text is not a valid range.</exception>
    public static Range<decimal> ParseDecimalRange(string text, string parameterName) =>
        ParseRange(text, parameterName, 0m, decimal.MaxValue, TryParseDecimal);

    /// <summary>
    /// Parses an integer range in the same forms as <see cref="ParseDecimalRange"/>.
    /// </summary>
    /// <exception cref="InvalidRequestException">When the text is not a valid range.</exception>
    public static Range<int> ParseIntRange(string text, string parameterName) =>
        ParseRange(text, parameterName, 0, int.MaxValue, TryParseInt);

    /// <summary>
    /// Parses <c>yes/no</c>, <c>true/false</c> or <c>1/0</c>.
    /// </summary>
    /// <exception cref="InvalidRequestException">When the text is not a recognised flag.</exception>
    public static bool ParseFlag(string text, string parameterName) => text.ToLowerInvariant() switch
    {
        "yes" or "true" or "1" => true,
        "no" or "false" or "0" => false,
        _ => throw new InvalidRequestException($"Invalid {parameterName} '{text}'. Use yes or no."),
    };

    private delegate bool TryParser<T>(string text, out T value);

    private static Range<T> ParseRange<T>(
        string text,
        string parameterName,
        T lowest,
        T highest,
        TryParser<T> tryParse)
        where T : IComparable<T>
    {
        var parts = text.Split(RangeSeparator);
        if (parts.Length > 2)
        {
            throw new InvalidRequestException(
                $"Invalid {parameterName} '{text}'. Use min;max, min;, ;max or a single value.");
        }

        var minText = parts[0].Trim();
        var maxText = parts.Length == 2 ? parts[1].Trim() : minText;

        if (minText.Length == 0 && maxText.Length == 0)
        {
            throw new InvalidRequestException($"Invalid {parameterName} '{text}'. At least one bound is needed.");
        }

        var min = ParseBound(minText, lowest, parameterName, tryParse);
        var max = ParseBound(maxText, highest, parameterName, tryParse);

        if (min.CompareTo(max) > 0)
        {
            throw new InvalidRequestException($"Invalid {parameterName}: minimum {min} is greater than maximum {max}.");
        }

        return new Range<T>(min, max);
    }

    private static T ParseBound<T>(string text, T whenEmpty, string parameterName, TryParser<T> tryParse)
    {
        if (text.Length == 0)
        {
            return whenEmpty;
        }

        return tryParse(text, out var value)
            ? value
            : throw new InvalidRequestException($"Invalid {parameterName} value '{text}': a number is expected.");
    }

    private static bool TryParseDecimal(string text, out decimal value) =>
        decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value);

    private static bool TryParseInt(string text, out int value) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
}
