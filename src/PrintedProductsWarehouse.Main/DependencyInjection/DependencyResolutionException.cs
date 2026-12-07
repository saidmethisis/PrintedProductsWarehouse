namespace PrintedProductsWarehouse.Main.DependencyInjection;

public sealed class DependencyResolutionException : Exception
{
    public DependencyResolutionException(string message)
        : base(message)
    {
    }
}
