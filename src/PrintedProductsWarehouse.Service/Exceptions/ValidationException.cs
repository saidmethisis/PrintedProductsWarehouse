namespace PrintedProductsWarehouse.Service.Exceptions;

public class ValidationException : ServiceException
{
    public ValidationException(string message)
        : base(message)
    {
    }
}
