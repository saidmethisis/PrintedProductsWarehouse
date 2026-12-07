using System.Globalization;

namespace PrintedProductsWarehouse.Domain.ValueObjects;

/// <summary>
/// Closed interval [Min; Max] of comparable values.
/// </summary>
/// <typeparam name="T">Type of the bounds.</typeparam>
public sealed record Range<T> where T : IComparable<T>
{
    /// <summary>
    /// Creates a range.
    /// </summary>
    /// <exception cref="ArgumentException">When <paramref name="min"/> is greater than <paramref name="max"/>.</exception>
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

    /// <summary>Lower bound, inclusive.</summary>
    public T Min { get; }

    /// <summary>Upper bound, inclusive.</summary>
    public T Max { get; }

    /// <summary>
    /// Checks whether the value lies inside the range, bounds included.
    /// </summary>
    public bool Contains(T value) => value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

    /// <inheritdoc />
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"[{Min}; {Max}]");
}
