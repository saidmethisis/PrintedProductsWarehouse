using System.Globalization;
using PrintedProductsWarehouse.Domain.Parsing;
using PrintedProductsWarehouse.Domain.ValueObjects;

namespace PrintedProductsWarehouse.Controller.Parsing;

public static class ValueParser
{
    public const char RangeSeparator = ';';

    public static TEnum ParseEnum<TEnum>(string text, string parameterName)
        where TEnum : struct, Enum
    {
        if (InvariantParser.TryParseEnum<TEnum>(text, out var value))
        {
            return value;
        }

        throw new InvalidRequestException(
            $"Invalid {parameterName} '{text}'. Use one of: {InvariantParser.DescribeNames<TEnum>().ToLowerInvariant()}.");
    }

    public static Range<decimal> ParseDecimalRange(string text, string parameterName) =>
        ParseRange(text, parameterName, 0m, decimal.MaxValue, TryParseDecimal);

    public static Range<int> ParseIntRange(string text, string parameterName) =>
        ParseRange(text, parameterName, 0, int.MaxValue, TryParseInt);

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
            throw new InvalidRequestException(string.Create(
                CultureInfo.InvariantCulture,
                $"Invalid {parameterName}: minimum {min} is greater than maximum {max}."));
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
        InvariantParser.TryParseDecimal(text.Replace(',', '.'), out value);

    private static bool TryParseInt(string text, out int value) =>
        InvariantParser.TryParseInt(text, out value);
}
