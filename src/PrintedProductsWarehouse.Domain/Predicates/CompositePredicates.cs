namespace PrintedProductsWarehouse.Domain.Predicates;

/// <summary>
/// Predicate that every item satisfies.
/// </summary>
public sealed class AnyPredicate<T> : IPredicate<T>
{
    /// <inheritdoc />
    public bool Test(T item) => true;
}

/// <summary>
/// Satisfied when all inner predicates are satisfied. With no inner predicates it is always satisfied.
/// </summary>
public sealed class AndPredicate<T> : IPredicate<T>
{
    private readonly IReadOnlyList<IPredicate<T>> predicates;

    /// <summary>Creates the conjunction of the given predicates.</summary>
    public AndPredicate(IEnumerable<IPredicate<T>> predicates)
    {
        ArgumentNullException.ThrowIfNull(predicates);
        this.predicates = predicates.ToList();

        if (this.predicates.Any(p => p is null))
        {
            throw new ArgumentException("Predicates must not contain null.", nameof(predicates));
        }
    }

    /// <inheritdoc />
    public bool Test(T item) => predicates.All(p => p.Test(item));
}

/// <summary>
/// Satisfied when at least one inner predicate is satisfied. With no inner predicates it is never satisfied.
/// </summary>
public sealed class OrPredicate<T> : IPredicate<T>
{
    private readonly IReadOnlyList<IPredicate<T>> predicates;

    /// <summary>Creates the disjunction of the given predicates.</summary>
    public OrPredicate(IEnumerable<IPredicate<T>> predicates)
    {
        ArgumentNullException.ThrowIfNull(predicates);
        this.predicates = predicates.ToList();

        if (this.predicates.Any(p => p is null))
        {
            throw new ArgumentException("Predicates must not contain null.", nameof(predicates));
        }
    }

    /// <inheritdoc />
    public bool Test(T item) => predicates.Any(p => p.Test(item));
}

/// <summary>
/// Negation of another predicate.
/// </summary>
public sealed class NotPredicate<T> : IPredicate<T>
{
    private readonly IPredicate<T> inner;

    /// <summary>Creates the negation of <paramref name="inner"/>.</summary>
    public NotPredicate(IPredicate<T> inner)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    /// <inheritdoc />
    public bool Test(T item) => !inner.Test(item);
}

/// <summary>
/// Fluent helpers for combining predicates.
/// </summary>
public static class PredicateExtensions
{
    /// <summary>Both predicates must be satisfied.</summary>
    public static IPredicate<T> And<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new AndPredicate<T>([left, right]);

    /// <summary>At least one predicate must be satisfied.</summary>
    public static IPredicate<T> Or<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new OrPredicate<T>([left, right]);

    /// <summary>The predicate must not be satisfied.</summary>
    public static IPredicate<T> Not<T>(this IPredicate<T> predicate) =>
        new NotPredicate<T>(predicate);
}
