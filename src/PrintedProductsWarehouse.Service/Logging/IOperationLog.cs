namespace PrintedProductsWarehouse.Service.Logging;

/// <summary>
/// Destination for records about service operations. The service layer only decides
/// what to record; where the records go (file, console, memory) is chosen at startup.
/// </summary>
public interface IOperationLog
{
    void Write(string message);
}
