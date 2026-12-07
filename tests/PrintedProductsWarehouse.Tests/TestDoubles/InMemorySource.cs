using System.Collections;
using PrintedProductsWarehouse.DAL.Sources;
using PrintedProductsWarehouse.Domain.Entities;

namespace PrintedProductsWarehouse.Tests.TestDoubles;

/// <summary>
/// Source backed by a list; counts how many times it was read and can simulate a failure.
/// </summary>
internal sealed class InMemorySource<T>(IEnumerable<T> items, string location = "in-memory") : ISource<T>
    where T : PrintedProduct
{
    private readonly List<T> items = items.ToList();

    public string Location => location;

    public int ReadCount { get; private set; }

    public Exception? FailWith { get; set; }

    public IEnumerator<T> GetEnumerator()
    {
        ReadCount++;
        if (FailWith is not null)
        {
            throw FailWith;
        }

        return items.ToList().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
