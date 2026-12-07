namespace PrintedProductsWarehouse.DAL;

/// <summary>
/// Thrown when data cannot be read: the file is missing, unreadable or contains malformed records.
/// </summary>
public class DaoException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public DaoException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and the original error.</summary>
    public DaoException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
