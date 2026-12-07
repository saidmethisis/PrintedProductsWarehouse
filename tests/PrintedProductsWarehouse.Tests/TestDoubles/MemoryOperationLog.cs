using PrintedProductsWarehouse.Service.Logging;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

internal sealed class MemoryOperationLog : IOperationLog
{
    public List<string> Records { get; } = [];

    public void Write(string message) => Records.Add(message);
}
