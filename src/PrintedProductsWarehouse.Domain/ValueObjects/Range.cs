using System.Globalization;

namespace PrintedProductsWarehouse.Domain.ValueObjects;

public sealed record Range<T> where T : IComparable<T>
{
    public Range(T min, T max)
    {
        ArgumentNullException.ThrowIfNull(min);
        ArgumentNullException.ThrowIfNull(max);

        if (min.CompareTo(max) > 0)
        {
            throw new ArgumentException($"Range minimum ({min}) cannot be greater than maximum ({max}).");
        }

        Min = min;
        Max = max;
    }

    public T Min { get; }

    public T Max { get; }

    public bool Contains(T value) => value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"[{Min}; {Max}]");
}
