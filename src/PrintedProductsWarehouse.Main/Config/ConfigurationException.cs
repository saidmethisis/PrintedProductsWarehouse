namespace PrintedProductsWarehouse.Main.Config;

/// <summary>
/// Thrown when the configuration file is missing or contains invalid settings.
/// </summary>
public class ConfigurationException : Exception
{
    /// <summary>Creates the exception with a message.</summary>
    public ConfigurationException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and the original error.</summary>
    public ConfigurationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
