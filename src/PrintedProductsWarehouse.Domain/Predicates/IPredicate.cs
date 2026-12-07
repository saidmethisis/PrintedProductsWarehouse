namespace PrintedProductsWarehouse.Domain.Predicates;

/// <summary>
/// A condition that an item either satisfies or not (specification pattern).
/// Predicates can be combined with <see cref="PredicateExtensions"/>.
/// </summary>
public interface IPredicate<in T>
{
    bool Test(T item);
}
