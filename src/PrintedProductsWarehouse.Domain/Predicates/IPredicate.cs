namespace PrintedProductsWarehouse.Domain.Predicates;

/// <summary>
/// A condition that an item either satisfies or not (specification pattern).
/// Predicates can be combined with <see cref="PredicateExtensions"/>.
/// </summary>
/// <typeparam name="T">Type of the checked item.</typeparam>
public interface IPredicate<in T>
{
    /// <summary>
    /// Checks the item.
    /// </summary>
    /// <returns><c>true</c> when the item satisfies the condition.</returns>
    bool Test(T item);
}
