namespace PrintedProductsWarehouse.Domain.Predicates;

public abstract class CompositePredicate<T> : IPredicate<T>
{
    protected CompositePredicate(IEnumerable<IPredicate<T>> predicates)
    {
        ArgumentNullException.ThrowIfNull(predicates);
        Predicates = predicates.ToList();

        if (Predicates.Any(p => p is null))
        {
            throw new ArgumentException("Predicates must not contain null.", nameof(predicates));
        }
    }

    protected IReadOnlyList<IPredicate<T>> Predicates { get; }

    public abstract bool Test(T item);
}

public sealed class AndPredicate<T>(IEnumerable<IPredicate<T>> predicates) : CompositePredicate<T>(predicates)
{
    public override bool Test(T item) => Predicates.All(p => p.Test(item));
}

public sealed class OrPredicate<T>(IEnumerable<IPredicate<T>> predicates) : CompositePredicate<T>(predicates)
{
    public override bool Test(T item) => Predicates.Any(p => p.Test(item));
}

public sealed class NotPredicate<T> : IPredicate<T>
{
    private readonly IPredicate<T> inner;

    public NotPredicate(IPredicate<T> inner)
    {
        this.inner = inner ?? throw new ArgumentNullException(nameof(inner));
    }

    public bool Test(T item) => !inner.Test(item);
}

public static class PredicateExtensions
{
    public static IPredicate<T> And<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new AndPredicate<T>([left, right]);

    public static IPredicate<T> Or<T>(this IPredicate<T> left, IPredicate<T> right) =>
        new OrPredicate<T>([left, right]);

    public static IPredicate<T> Not<T>(this IPredicate<T> predicate) =>
        new NotPredicate<T>(predicate);
}
