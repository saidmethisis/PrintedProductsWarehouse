using PrintedProductsWarehouse.Domain.Entities;
using PrintedProductsWarehouse.Domain.Parsing;

namespace PrintedProductsWarehouse.DAL.Sources.Csv;

public abstract class ProductRecordParser<T> : IRecordParser<T>
    where T : PrintedProduct
{
    protected const int CommonFieldCount = 6;

    protected abstract int SpecificFieldCount { get; }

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

    protected abstract T Create(CommonFields common, FieldReader specific);

    protected internal static int ParseInt(string text, string fieldName) =>
        InvariantParser.TryParseInt(text, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be an integer, but was '{text}'.");

    protected internal static decimal ParseDecimal(string text, string fieldName) =>
        InvariantParser.TryParseDecimal(text, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be a number, but was '{text}'.");

    protected internal static DateOnly ParseDate(string text, string fieldName) =>
        InvariantParser.TryParseDate(text, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be a date in format {InvariantParser.DateFormat}, but was '{text}'.");

    protected internal static TEnum ParseEnum<TEnum>(string text, string fieldName)
        where TEnum : struct, Enum =>
        InvariantParser.TryParseEnum<TEnum>(text, out var value)
            ? value
            : throw new FormatException($"{fieldName} must be one of {InvariantParser.DescribeNames<TEnum>()}, but was '{text}'.");

    protected internal sealed record CommonFields(
        string Id,
        string Title,
        ProductCategory Category,
        string Publisher,
        decimal Price,
        int Quantity);

    protected internal sealed class FieldReader(IReadOnlyList<string> fields, int start)
    {
        private int position = start;

        public string Text() => fields[position++];

        public int Int(string fieldName) => ParseInt(Text(), fieldName);

        public DateOnly Date(string fieldName) => ParseDate(Text(), fieldName);

        public TEnum Enum<TEnum>(string fieldName)
            where TEnum : struct, System.Enum => ParseEnum<TEnum>(Text(), fieldName);
    }
}
