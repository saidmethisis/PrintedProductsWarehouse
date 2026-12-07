using PrintedProductsWarehouse.Service.Logging;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Operation log that keeps records in memory.
/// </summary>
internal sealed class MemoryOperationLog : IOperationLog
{
    public List<string> Records { get; } = [];

    public void Write(string message) => Records.Add(message);
}
