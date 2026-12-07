namespace PrintedProductsWarehouse.DAL;

public class DaoException : Exception
{
    public DaoException(string message)
        : base(message)
    {
    }

    public DaoException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
