using System.Globalization;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

/// <summary>
/// Base parser for product records. Every record starts with the shared columns
/// <c>Id;Title;Category;Publisher;Price;Quantity</c>, followed by type-specific columns.
/// </summary>
/// <typeparam name="T">Type of product produced.</typeparam>
public abstract class ProductRecordParser<T> : IRecordParser<T>
    where T : PrintedProduct
{
    /// <summary>Number of shared columns at the start of each record.</summary>
    protected const int CommonFieldCount = 6;

    /// <summary>Number of type-specific columns that follow the shared ones.</summary>
    protected abstract int SpecificFieldCount { get; }

    /// <inheritdoc />
    public T Parse(IReadOnlyList<string> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);

        var expected = CommonFieldCount + SpecificFieldCount;
        if (fields.Count != expected)
        {
            throw new FormatException($"Expected {expected} fields, but found {fields.Count}.");
        }

        var common = new CommonFields(
            Id: fields[0],
            Title: fields[1],
            Category: ParseEnum<ProductCategory>(fields[2], "Category"),
            Publisher: fields[3],
            Price: ParseDecimal(fields[4], "Price"),
            Quantity: ParseInt(fields[5], "Quantity"));

        return Create(common, new FieldReader(fields, CommonFieldCount));
    }

    /// <summary>
    /// Creates the product from the shared fields and the remaining type-specific fields.
    /// </summary>
    protected abstract T Create(CommonFields common, FieldReader specific);

    /// <summary>Parses an integer written with invariant culture.</summary>
    /// <exception cref="FormatException">When the text is not an integer.</exception>
    protected internal static int ParseInt(string text, string fieldName) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be an integer, but was '{text}'.");

    /// <summary>Parses a decimal number written with invariant culture (dot as separator).</summary>
    /// <exception cref="FormatException">When the text is not a number.</exception>
    protected internal static decimal ParseDecimal(string text, string fieldName) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be a number, but was '{text}'.");

    /// <summary>Parses a date in <c>yyyy-MM-dd</c> format.</summary>
    /// <exception cref="FormatException">When the text is not a valid date.</exception>
    protected internal static DateOnly ParseDate(string text, string fieldName) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be a date in format yyyy-MM-dd, but was '{text}'.");

    /// <summary>Parses an enum member by name, ignoring case. Numeric values are rejected.</summary>
    /// <exception cref="FormatException">When the text is not a member name.</exception>
    protected internal static TEnum ParseEnum<TEnum>(string text, string fieldName)
        where TEnum : struct, Enum
    {
        var isName = text.Length > 0 && char.IsLetter(text[0]);
        if (isName && Enum.TryParse<TEnum>(text, ignoreCase: true, out var value) && Enum.IsDefined(value))
        {
            return value;
        }

        throw new FormatException(
            $"{fieldName} must be one of {string.Join(", ", Enum.GetNames<TEnum>())}, but was '{text}'.");
    }

    /// <summary>
    /// Values of the shared columns.
    /// </summary>
    protected internal sealed record CommonFields(
        string Id,
        string Title,
        ProductCategory Category,
        string Publisher,
        decimal Price,
        int Quantity);

    /// <summary>
    /// Sequential typed access to the type-specific columns of a record.
    /// </summary>
    protected internal sealed class FieldReader(IReadOnlyList<string> fields, int start)
    {
        private int position = start;

        /// <summary>Reads the next field as text.</summary>
        public string Text() => fields[position++];

        /// <summary>Reads the next field as an integer.</summary>
        public int Int(string fieldName) => ParseInt(Text(), fieldName);

        /// <summary>Reads the next field as a date.</summary>
        public DateOnly Date(string fieldName) => ParseDate(Text(), fieldName);

        /// <summary>Reads the next field as an enum member.</summary>
        public TEnum Enum<TEnum>(string fieldName)
            where TEnum : struct, System.Enum => ParseEnum<TEnum>(Text(), fieldName);
    }
}
