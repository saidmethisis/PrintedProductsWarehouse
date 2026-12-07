namespace PrintedProductsWarehouse.Service.Logging;

/// <summary>
/// Destination for records about service operations. The service layer only decides
/// what to record; where the records go (file, console, memory) is chosen at startup.
/// </summary>
public interface IOperationLog
{
    /// <summary>Stores one record.</summary>
    void Write(string message);
}
