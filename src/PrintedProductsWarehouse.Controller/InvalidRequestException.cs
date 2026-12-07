namespace PrintedProductsWarehouse.Controller;

/// <summary>
/// Thrown when user input or command parameters are malformed.
/// </summary>
public class InvalidRequestException : Exception
{
    /// <summary>Creates the exception with a message for the user.</summary>
    public InvalidRequestException(string message)
        : base(message)
    {
    }
}
