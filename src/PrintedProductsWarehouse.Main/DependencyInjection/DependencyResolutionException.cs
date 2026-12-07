namespace PrintedProductsWarehouse.Main.DependencyInjection;

/// <summary>
/// Thrown when the container is set up incorrectly: a service is registered twice,
/// is not registered at all, or services depend on each other in a cycle.
/// </summary>
public sealed class DependencyResolutionException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public DependencyResolutionException(string message)
        : base(message)
    {
    }
}
