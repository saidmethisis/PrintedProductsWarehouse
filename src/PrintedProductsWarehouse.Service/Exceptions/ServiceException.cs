namespace PrintedProductsWarehouse.Service.Exceptions;

/// <summary>
/// Thrown when a service operation fails, for example because the data cannot be read.
/// </summary>
public class ServiceException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public ServiceException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and the original error.</summary>
    public ServiceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
