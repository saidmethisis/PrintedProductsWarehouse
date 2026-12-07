namespace PrintedProductsWarehouse.Domain.Predicates;

/// <summary>
/// Base for predicates built from several inner predicates.
/// </summary>
public abstract class CompositePredicate<T> : IPredicate<T>
{
    /// <summary>Stores the inner predicates.</summary>
    /// <exception cref="ArgumentException">When the list contains <c>null</c>.</exception>
    protected CompositePredicate(IEnumerable<IPredicate<T>> predicates)
    {
        ArgumentNullException.ThrowIfNull(predicates);
        Predicates = predicates.ToList();

        if (Predicates.Any(p => p is null))
        {
            throw new ArgumentException("Predicates must not contain null.", nameof(predicates));
        }
    }

    /// <summary>The inner predicates.</summary>
    protected IReadOnlyList<IPredicate<T>> Predicates { get; }

    /// <inheritdoc />
    public abstract bool Test(T item);
}

/// <summary>
/// Satisfied when all inner predicates are satisfied. With no inner predicates it is always satisfied.
/// </summary>
public sealed class AndPredicate<T>(IEnumerable<IPredicate<T>> predicates) : CompositePredicate<T>(predicates)
{
    /// <inheritdoc />
    public override bool Test(T item) => Predicates.All(p => p.Test(item));
}

/// <summary>
/// Satisfied when at least one inner predicate is satisfied. With no inner predicates it is never satisfied.
/// </summary>
public sealed class OrPredicate<T>(IEnumerable<IPredicate<T>> predicates) : CompositePredicate<T>(predicates)
{
    /// <inheritdoc />
    public override bool Test(T item) => Predicates.Any(p => p.Test(item));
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
