namespace PrintedProductsWarehouse.Service.Exceptions;

/// <summary>
/// Thrown when the input of a service operation breaks a business rule.
/// </summary>
public class ValidationException : ServiceException
{
    /// <summary>Creates the exception with a message describing the broken rule.</summary>
    public ValidationException(string message)
        : base(message)
    {
    }
}
